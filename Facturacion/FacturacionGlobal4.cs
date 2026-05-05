using Core.Modelos;
using Profact.TimbraCFDI40;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using static Facturacion.DatosFacturacion;

namespace Facturacion
{
    public partial class FacturacionGlobal4 : Form
    {
        private int ta          = 0;
        private decimal tu      = 0;
        private decimal de      = 0;
        private decimal st      = 0;
        private decimal iva     = 0;
        private decimal ieps    = 0;
        private decimal tl      = 0;
        private int tm          = 0;
        private int id_sesion   = Sesion.usuario.idUsuario;
        private int id_sucursal = Sesion.usuario.idSucursal;

        private Stack idma                                 = new Stack();
        private DatosFacturacion.Receptor    receptor      = new DatosFacturacion.Receptor();
        private DatosFacturacion.Emisor      emisor        = new DatosFacturacion.Emisor();
        private DatosFacturacion.Comprobante comprobante   = new DatosFacturacion.Comprobante();
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();
        private DatosFacturacion.Concepto[]  concepto;

        public FacturacionGlobal4()
        {
            InitializeComponent();
            actualizar_totales();
            Datos_Facturacion();
            //Datos_FacturacionPrueba();
        }

        private void Limpiar_Todo()
        {
            dgwArt.Rows.Clear();
            limpiar_totales();

            comprobante = new DatosFacturacion.Comprobante();
            concepto    = new DatosFacturacion.Concepto[1];
        }

        private void FacturacionGlobal4_Load(object sender, EventArgs e)
        {
            var bmp      = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon    = Icon.FromHandle(bmp.GetHicon());
            //Cambio. El punto es que cada vez que entren a la ventana seleccione el día en el que no hay consolidación, forzando a que sólo se haga para el día.
            dtpFec.Value = ultima_consolidacion();

            if (Sesion.usuario.idUsuario == 1)
            {
                dtpFec.Enabled = true;
            }
            //dtpFec.Value = DateTime.Now;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmdConsolidarVentas_Click(object sender, EventArgs e)
        {
            

            if (VerificarCajas())
            {
                dgwArt.Rows.Clear();
                limpiar_totales();

                DateTime val = dtpFec.Value;
                string fec   = val.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

                if (fec.Length > 0)
                {
                    Consolidar_Ventas(fec);
                }
                else
                {
                    MessageBox.Show("Seleccioné una fecha válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Boolean VerificarCajas()
        {
            try
            {
                DateTime val = dtpFec.Value;
                string fec = val.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

                string hoy =DateTime.Now.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

                Conexion.SqlServer bd = new Conexion.SqlServer();
                Stack cajas           = new Stack(); 
                string sql            = "SELECT no_caja FROM caja WHERE habilitada=1 AND id_sucursal="+id_sucursal+";";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    cajas.Push(dr[0].ToString());
                }

                bd.Cerrar();

                if (cajas.Count > 0)
                {
                    if (Convert.ToDateTime(fec) < Convert.ToDateTime(hoy))
                    {
                        return true;
                    }
                    else
                    {
                        string msg = "Las siguientes cajas se encuentran abiertas:";

                        for (int i = 0; i < cajas.Count; i++)
                        {
                            msg = msg + "\n " + cajas.Pop().ToString();
                        }

                        MessageBox.Show(msg, "Error De Consolidación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }

                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se verificó el estado de las cajas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
        }

        private void Consolidar_Ventas(string fecha)
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql2 = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo', art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                             "cantidad - ISNULL((SELECT SUM(temp.cantidad) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Cantidad', " +
                             "um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 2), costo_unitario, 2) END AS 'Costo Unitario',(CASE WHEN costo_unitario = 0 THEN " +
                             "CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.subtotal, 2) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Subtotal', " +
                             "CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), iva, 2) - ISNULL((SELECT SUM(temp.iva) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IVA', " +
                             "CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS', " +
                             "CONVERT(NUMERIC(20, 2), importe, 2) - ISNULL((SELECT SUM(temp.importe) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', " +
                             "CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento',ISNULL(id_facturacion, '0') AS 'ID Facturacion',ISNULL(id_consolidacion, '0') AS 'ID Consolidacion', " +
                             "fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',ma.id_movimiento_almacen AS 'IDMA', " +
                             "dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida " +
                             "INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE " +
                             "mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC) AND id_movimiento_almacen_tipo = 12 AND " +
                             "CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "' AND fecha_devuelto IS NULL AND id_facturacion IS NULL AND id_consolidacion IS NULL ORDER BY ma.folio ASC;";




                // string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 6),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END),6) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), mad.iva, 2) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 2), mad.importe, 2) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";
                string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion', isnull(art.contiene,0) as contiene, ieps.cuota as cuota  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";

                // solo lel ticket deseado  //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4), mad.cantidad * (CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'TRANSFERENCIAS ELECTRONICA DE FONDOS' AS 'Forma Pago',  '03' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen   WHERE ma.folio = 'v23200010858' group by ma.fecha_registro,ma.folio,mad.consecutivo,art.clave,art.desc_mayoreo,mad.cantidad,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,mad.iva,mad.ieps,mad.id_movimiento_almacen_detalle,mad.importe,art.clave_sat,mad.descuento,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen ORDER BY ma.folio ASC;";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                

                if (dr.HasRows)
                {

                   

                    while (dr.Read())
                    {
                        bool isInt = Convert.ToInt32(decimal.Parse(dr[16].ToString())) == decimal.Parse(dr[16].ToString());
                        if (isInt)
                        {

                            comprobante.Folio = dr[24].ToString();
                            comprobante.Serie = dr[21].ToString();
                            comprobante.FormaPago = dr[20].ToString();
                            comprobante.FormaPagoNom = dr[19].ToString();
                            comprobante.LugarExpedicion = dr[22].ToString();


                            dgwArt.Rows.Add(
                                dr[1].ToString(),
                                dr[2].ToString(),
                                dr[3].ToString(),
                                dr[15].ToString(),
                                dr[4].ToString(),
                                dr[5].ToString(),
                                dr[6].ToString(),
                                dr[7].ToString(),
                                "$" + dr[8].ToString(),
                                "$" + dr[9].ToString(),
                                "$" + dr[16].ToString(),
                                dr[10].ToString(),
                                "$" + dr[11].ToString(),
                                dr[12].ToString(),
                                "$" + dr[13].ToString(),
                                "$" + dr[14].ToString(),
                                dr[19].ToString(),
                                dr[20].ToString(),
                                dr[23].ToString(),
                                dr[25].ToString(),
                                dr[26].ToString()
                            );

                            ta = ta + 1;
                            tu = tu + decimal.Parse(dr[5].ToString());
                            de = de + decimal.Parse(dr[16].ToString());
                            st = st + decimal.Parse(dr[9].ToString());
                            iva = iva + decimal.Parse(dr[11].ToString());
                            ieps = ieps + decimal.Parse(dr[13].ToString());
                            tl = tl + decimal.Parse(dr[14].ToString());
                        }
                    }

                    bd.Cerrar();
                    Total_Movimientos(fecha);
                    actualizar_totales();

                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }
                    cmdGenerarFacturaGlobal.PerformClick();
                }
                else
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show("No se encontró ventas para consolidar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error al consolidar ventas " +ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        private DateTime ultima_consolidacion()
        {
            DateTime dt = DateTime.Now.Date;
            SqlDataReader tb = null;
            try
            {
                tb = Tabla("SELECT MIN(CAST(fecha_registro AS date)) as Fecha FROM movimiento_almacen MA inner join movimiento_almacen_detalle MAD on MA.id_movimiento_almacen = MAD.id_movimiento_almacen WHERE id_consolidacion is null and id_movimiento_almacen_tipo = (select id_movimiento_almacen_tipo from movimiento_almacen_tipo where clave = 'V') and devuelto is null and id_facturacion is null and MAD.fecha_devuelto is null");
                if(tb.Read())
                {
                    
                    dt = Convert.ToDateTime(tb.GetValue(0));
                    dt = tb.IsDBNull(0) ? DateTime.Now.Date : Convert.ToDateTime(tb.GetValue(0));
                }
            }
            catch
            {
                
            }
            finally
            {
                if(tb != null) { tb.Close(); }
            }
            return dt;
        }

        private void limpiar_totales()
        {
            ta   = 0;
            tu   = 0;
            de   = 0;
            st   = 0;
            iva  = 0;
            ieps = 0;
            tl   = 0;
            tm   = 0;

            actualizar_totales();
        }

        private void actualizar_totales()
        {
            txtTM.Text   = tm.ToString();
            txtTA.Text   = ta.ToString();
            txtTU.Text   = tu.ToString();
            txtDE.Text   = string.Format("{0:C2}", de);
            txtST.Text   = string.Format("{0:C2}", st);
            txtIVA.Text  = string.Format("{0:C2}", iva);
            txtIEPS.Text = string.Format("{0:C2}", ieps);
            txtTL.Text   = string.Format("{0:C2}", (st+iva+ieps)-de);
        }

        public decimal Redondeo(decimal val)
        {
            decimal x = Math.Truncate(val * 100) /100;
            return Convert.ToDecimal(x.ToString("F", new System.Globalization.CultureInfo("en-US", false)));
        }

        private string CerosDecimal(decimal val)
        {
            try
            {
                string s = "0.000000";

                if (val > 0)
                {
                    decimal x = Convert.ToDecimal(val) / 100;
                    decimal p = Convert.ToDecimal(Math.Pow(10, 6));

                    x = Math.Floor(x * p) / p;
                    s = x.ToString().PadRight(8, '0');

                    int leng = x.ToString().Length;

                    if (leng > 8)
                    {
                        s = x.ToString().Remove(8 - (leng - 8));
                    }
                }

                return s;
            }
            catch (Exception)
            {
                return "0.000000";
            }
        }

        private void cmdLimpiarVentas_Click(object sender, EventArgs e)
        {
            dgwArt.Rows.Clear();
            limpiar_totales();
            dtpFec.Value = DateTime.Now;
        }

        private void Total_Movimientos(string fecha)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT COUNT(folio) FROM movimiento_almacen WHERE id_movimiento_almacen_tipo=12 AND " +
                             "(id_facturacion IS NULL OR id_facturacion = '') AND(id_consolidacion IS NULL OR " +
                             "id_consolidacion = '') AND CONVERT(DATE, movimiento_almacen.fecha_registro) <= '" + fecha + "';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    tm = (int)dr[0];
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el total de movimientos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        

        //private void Datos_FacturacionPrueba()
        //{

        //    try
        //    {
        //        Conexion.SqlServer bd = new Conexion.SqlServer();

        //        string sql = "SELECT configuracion_facturacion.rfc,configuracion_facturacion.razon_social,regimen,usuario," +
        //                     "contrasena,ruta_file_cer,ruta_file_key,ruta_guardado,password_key,id_cliente,cliente.nombre," +
        //                     "datos_facturacion.razon_social,datos_facturacion.rfc,email,CONCAT(calle, ' ', no_exterior, ' '," +
        //                     "no_interior, ' ', colonia.nombre, ', ', estado.nombre, ', ', municipio.nombre, ' CP ', cp.nombre) AS 'direccion' " +
        //                     "FROM configuracion_facturacion, cliente, datos_facturacion, cp, estado, municipio, colonia " +
        //                     "WHERE configuracion_facturacion.id_cliente_global = cliente.id_cliente AND " +
        //                     "cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion AND " +
        //                     "datos_facturacion.id_cp = cp.id_cp AND datos_facturacion.id_estado = estado.id_estado AND " +
        //                     "datos_facturacion.id_municipio = municipio.id_municipio AND datos_facturacion.id_colonia = colonia.id_colonia AND " +
        //                     "id_configuracion_facturacion = 1;";

        //        sql = "SELECT cf.rfc,cf.razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado,password_key,id_cliente,cli.nombre,df.razon_social,df.rfc,email,CONCAT(calle, ' ', no_exterior, ' ',no_interior, ' ', col.nombre, ', ', edo.nombre, ', ', mun.nombre, ' CP ', cp.nombre) AS 'direccion',cp.nombre,df.id_Regimen_Fiscal FROM configuracion_facturacion cf inner join cliente cli on cf.id_cliente_global=cli.id_cliente inner join datos_facturacion df on cli.id_datos_facturacion=df.id_datos_facturacion inner join  cp on df.id_cp=cp.id_cp inner join  estado edo on df.id_estado=edo.id_estado inner join municipio mun on df.id_municipio=mun.id_municipio inner join colonia col on df.id_colonia=col.id_colonia WHERE id_configuracion_facturacion = 1;";



        //        bd.Conectar();

        //        SqlDataReader dr = bd.consulta_sql(sql);

        //        while (dr.Read())
        //        {

        //            //emisor.Rfc = "KAHO641101B39";
        //            //                emisor.Nombre = "ACCEM SERVICIOS EMPRESARIALES SC";
        //            //                emisor.RegimenFiscal = "601";
        //            //                emisor.Credencial = "mvpNUXmQfK8";
        //            //                emisor.Contrasena = "12345678a";
        //            //                emisor.RutaCer = "C:\\Sinfonia\\aaa010101aaa__csd_01.cer";
        //            //                emisor.RutaKey = "C:\\Sinfonia\\aaa010101aaa__csd_01.key";
        //            //                emisor.RutaGuardado = "C:\\Sinfonia\\Facturacion\\";
        //            //                emisor.PwdKey = "12345678a";

        //            emisor.Rfc = "KAHO641101B39";
        //            emisor.Nombre = "ACCEM SERVICIOS EMPRESARIALES SC";
        //            emisor.RegimenFiscal = "601";
        //            emisor.Credencial = "mvpNUXmQfK8";
        //            emisor.Contrasena = "12345678a";
        //            emisor.RutaCer = "C:\\Sinfonia\\publicCer1.cer";
        //            emisor.RutaKey = "C:\\Sinfonia\\publicCer1.key";
        //            emisor.RutaGuardado = "C:\\Sinfonia\\Facturacion\\";
        //            emisor.PwdKey = "12345678a";
        //            receptor.IdCliente = dr[9].ToString();
        //            receptor.Nombre = dr[10].ToString();
        //            receptor.RazonSocial = dr[11].ToString();
        //            receptor.Rfc = dr[12].ToString();
        //            receptor.Correo = dr[13].ToString();
        //            receptor.Direccion = dr[14].ToString();
        //            receptor.DomicilioFiscalReceptor= dr[15].ToString();
        //            receptor.RegimenFiscalReceptor = "616";

        //        }

        //        bd.Cerrar();
        //    }
        //    catch (Exception)
        //    {
        //        MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //}
        private void Datos_Facturacion()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT configuracion_facturacion.rfc,configuracion_facturacion.razon_social,regimen,usuario," +
                             "contrasena,ruta_file_cer,ruta_file_key,ruta_guardado,password_key,id_cliente,cliente.nombre," +
                             "datos_facturacion.razon_social,datos_facturacion.rfc,email,CONCAT(calle, ' ', no_exterior, ' '," +
                             "no_interior, ' ', colonia.nombre, ', ', estado.nombre, ', ', municipio.nombre, ' CP ', cp.nombre) AS 'direccion' " +
                             "FROM configuracion_facturacion, cliente, datos_facturacion, cp, estado, municipio, colonia " +
                             "WHERE configuracion_facturacion.id_cliente_global = cliente.id_cliente AND " +
                             "cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion AND " +
                             "datos_facturacion.id_cp = cp.id_cp AND datos_facturacion.id_estado = estado.id_estado AND " +
                             "datos_facturacion.id_municipio = municipio.id_municipio AND datos_facturacion.id_colonia = colonia.id_colonia AND " +
                             "id_configuracion_facturacion = 1;";



                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc           = dr[0].ToString();
                    emisor.Nombre        = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial    = dr[3].ToString();
                    emisor.Contrasena    = dr[4].ToString();
                    emisor.RutaCer       = dr[5].ToString();
                    emisor.RutaKey       = dr[6].ToString();
                    emisor.RutaGuardado  = dr[7].ToString();
                    emisor.PwdKey        = dr[8].ToString();
                    receptor.IdCliente   = dr[9].ToString();
                    receptor.Nombre      = dr[10].ToString();
                    receptor.RazonSocial = dr[11].ToString();
                    receptor.Rfc         = dr[12].ToString();
                    receptor.Correo      = dr[13].ToString();
                    receptor.Direccion   = dr[14].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdGenerarFacturaGlobal_Click(object sender, EventArgs e)
        {
            if (receptor.IdCliente == null)
            {
                MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (dgwArt.Rows.Count > 0)
                {
                    comprobante.Total      = (st + iva + ieps) - de;
                    comprobante.SubTotal   = st;
                    comprobante.Descuento  = de;
                    comprobante.UsoCFDI    = "S01";
                    comprobante.IDUsoCFDI  = "22";
                    comprobante.UsoCFDINom = "Sin efectos fiscales";
                    GetDatosFacturarVenta();
                    timbrar_factura();
                }
                else
                {
                    MessageBox.Show("No se tienen ventas consolidadas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void GetDatosFacturarVenta()
        {
            try
            {
                int x = 0;

                concepto = new DatosFacturacion.Concepto[ta];

                foreach (DataGridViewRow row in dgwArt.Rows)
                {
                    //Datos del concepto
                    concepto[x]                  = new DatosFacturacion.Concepto();
                    concepto[x].Cantidad         = 1;
                    //concepto[x].Unidad           = "ACT";
                    concepto[x].ClaveUnidad      = "ACT";
                    //Aqui clave unidad deseada  concepto[x].ClaveUnidad = "XPK";
                    concepto[x].NoIdentificacion = row.Cells["Ticket"].Value.ToString();
                    concepto[x].Descripcion = "Venta";
                    // aqui descripcion del articulo deseadaconcepto[x].Descripcion      = "276 Despensas";
                    concepto[x].ValorUnitario    = decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1));
                    concepto[x].Importe = decimal.Parse(row.Cells["Cant"].Value.ToString()) * decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1));
                    // concepto[x].Importe          = decimal.Parse(row.Cells["Sub"].Value.ToString().Remove(0, 1));
                    concepto[x].ClaveProdServ    = "01010101";
                    // aqui claveprodserv  deseadaconcepto[x].ClaveProdServ = "50193100";
                    concepto[x].Descuento        = decimal.Parse(row.Cells["des"].Value.ToString().Remove(0, 1));
                    concepto[x].idma = Convert.ToInt32(row.Cells["id_mov_alm"].Value.ToString());
                    //Impuestos del concepto
                    concepto[x].BaseIVA = concepto[x].Importe * (1 + (decimal.Parse(row.Cells["TIEPS"].Value.ToString()) /100));
                    concepto[x].ObjetoImp = "02";

                    concepto[x].contiene= decimal.Parse(row.Cells["Contiene"].Value.ToString());

                    concepto[x].Impuestos    = new DatosFacturacion.Impuestos[2];
                    concepto[x].Impuestos[0] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[1] = new DatosFacturacion.Impuestos();

                    concepto[x].Impuestos[0].Impuesto   = "002";
                    concepto[x].Impuestos[0].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIVA"].Value.ToString()));
                    concepto[x].Impuestos[0].Importe = concepto[x].BaseIVA * decimal.Parse(concepto[x].Impuestos[0].TasaOCuota); //decimal.Parse(row.Cells["CIVA"].Value.ToString().Remove(0, 1));
                    concepto[x].Impuestos[0].Base = concepto[x].BaseIVA;
                    concepto[x].Impuestos[0].cuota = false;
                    concepto[x].Impuestos[1].Impuesto   = "003";
                    concepto[x].Impuestos[1].cuota = Boolean.Parse(row.Cells["Cuota"].Value.ToString());
                    if (!concepto[x].Impuestos[1].cuota)
                    {
                        concepto[x].Impuestos[1].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIEPS"].Value.ToString()));
                        concepto[x].Impuestos[1].Importe = concepto[x].Importe * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);
                        concepto[x].Impuestos[1].Base = concepto[x].Importe;
                    }
                    else
                    {
                        concepto[x].Impuestos[1].TasaOCuota = (CerosDecimal((decimal.Parse(row.Cells["TIEPS"].Value.ToString()) * 100) * concepto[x].contiene));
                        concepto[x].Impuestos[1].Base = concepto[x].Cantidad* decimal.Parse(row.Cells["Cant"].Value.ToString());
                        concepto[x].Impuestos[1].Importe = concepto[x].Impuestos[1].Base * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);
                        //concepto[x].Impuestos[1].Base = concepto[x].Cantidad;
                    }
                    //concepto[x].Impuestos[1].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIEPS"].Value.ToString()));
                    //concepto[x].Impuestos[1].Importe    = concepto[x].Importe * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);//decimal.Parse(row.Cells["CIEPS"].Value.ToString().Remove(0, 1));
                    //concepto[x].Impuestos[1].Base = concepto[x].Importe;

                    //Obtenermos la lista de id_movimiento_almacen para actulizar su id de facturacion
                    if (!idma.Contains(row.Cells["id_mov_alm"].Value.ToString()))
                    {
                        idma.Push(row.Cells["id_mov_alm"].Value.ToString());
                    }

                    x++;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se obtuvieron los datos de venta", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timbrar_factura()
        {
            decimal SumIVA  = decimal.Parse("0.00");
            decimal SumIEPS = decimal.Parse("0.00");
            decimal ti      = decimal.Parse("0.00");
            Stack iva       = new Stack();
            Stack ieps      = new Stack();
            Loader loader   = new Loader();
            Thread lda      = new Thread(loader.Abrir);
            Thread ldc      = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                //Obtenemos la configuracion de la facturacion
                Configuracion config = new Configuracion();

                // Inicializamos el conector el parámetro indica el ambiente en el que se utilizará
                //False = Ambiente de pruebas
                //True  = Ambiente de producción
                Conector conector = new Conector(config.Conector());

                //Establecemos las credenciales para el permiso de conexión
                //Ambiente de pruebas    = mvpNUXmQfK8=
                //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
                conector.EstableceCredenciales(config.Credencial());

                //Creamos un comprobante por medio de la entidad Comprobante
                Profact.TimbraCFDI40.Comprobante Comprobante = new Profact.TimbraCFDI40.Comprobante();

                //Llenamos datos del comprobante
                //TIPO DE COMPROBANTE 
                //Ingreso: Factura 1, Rec honorarios 4, rec de arrendamiento 5, Rec donativos 7, Nota de cargo 3
                //Egreso: Nota de credito 2
                //Traslado: Carta porte  6
                Comprobante.Serie               = comprobante.Serie;
                Comprobante.Folio               = comprobante.Folio;
                Comprobante.Version             = "4.0";
                Comprobante.Fecha               = DateTime.Now;
                Comprobante.FormaPago           = comprobante.FormaPago;
                Comprobante.FormaPagoSpecified  = true;
                Comprobante.MetodoPago          = "PUE";
                Comprobante.MetodoPagoSpecified = true;
                Comprobante.TipoDeComprobante   = "1";
                Comprobante.Total = 0;// comprobante.Total;
                Comprobante.SubTotal = 0;// comprobante.SubTotal;
                Comprobante.Descuento           = Redondeo(comprobante.Descuento);
                Comprobante.DescuentoSpecified  = true;
                Comprobante.LugarExpedicion = comprobante.LugarExpedicion;
                //Comprobante.LugarExpedicion     = "74325"; //comprobante.LugarExpedicion;
                //Comprobante.CondicionesDePago   = "Condiciones de Pago";
                Comprobante.Moneda              = "MXN";
                Comprobante.TipoDeComprobante   = "I";
                Comprobante.TipoCambio          = 1;
                Comprobante.TipoCambioSpecified = true;
                Comprobante.Exportacion = "01";
                Comprobante.InformacionGlobal = new Profact.TimbraCFDI40.ComprobanteInformacionGlobal();
                Comprobante.InformacionGlobal.Periodicidad = "01";
                Comprobante.InformacionGlobal.Meses = ConvertirMes(DateTime.Now.Month);
                Comprobante.InformacionGlobal.Año = Convert.ToInt16(DateTime.Now.Year);

                //Llenamos datos del emisor
                //if (config.Conector())
                //{
                    //Datos del emisor productivo
                    Comprobante.Emisor               = new Profact.TimbraCFDI40.ComprobanteEmisor();
                    Comprobante.Emisor.Rfc           = emisor.Rfc;
                    Comprobante.Emisor.Nombre        = emisor.Nombre;
                    Comprobante.Emisor.RegimenFiscal = emisor.RegimenFiscal;
                //}
                //else
                //{
                //    //Datos del emisor de prueba
                //    Comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
                //    Comprobante.Emisor.Rfc = "IVD920810GU2";
                //    Comprobante.Emisor.Nombre = "INNOVACION VALOR Y DESARROLLO";
                //    Comprobante.Emisor.RegimenFiscal = "601";
                //}

                //Llena datos del receptor
                Comprobante.Receptor         = new Profact.TimbraCFDI40.ComprobanteReceptor();
                Comprobante.Receptor.Rfc     = receptor.Rfc;
                Comprobante.Receptor.Nombre  = receptor.RazonSocial;
                Comprobante.Receptor.UsoCFDI = "S01";
                Comprobante.Receptor.DomicilioFiscalReceptor = Comprobante.LugarExpedicion;
                Comprobante.Receptor.RegimenFiscalReceptor = "616";



                // aqui receptor deseado Comprobante.Receptor.Rfc = "CFE090511JX0";
                //Comprobante.Receptor.Nombre = "COMERCIALIZADORA FERRAZZI SA DE CV";
                //Comprobante.Receptor.UsoCFDI = "G03";


                //Llenamos los conceptos

                List<int> listaMovimientosAlmacen = new List<int>();

                List<impuestoTotal> listIpuestos = new List<impuestoTotal>();

                //listaMovimientosAlmacen = (List<int>)concepto.Select(con => con.idma).Distinct();

                listaMovimientosAlmacen = (from con in concepto
                                           select con.idma).Distinct().ToList();

                Comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                // Comprobante.Conceptos = new Profact.TimbraCFDI33.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                List<string> listaTasaIvaGlobal = new List<string>();
                List<string> listaTasaIEPSGlobal = new List<string>();
                List<string> listaTasaIEPSGlobalCuota = new List<string>();

                /*Modif*/


                int cont = 0;
                int totImpuestos = 0;
                int totIVAS = 0;
                int totIEPS = 0;

                List<string> listaTasaIva = new List<string>();
                List<string> listaTasaIEPS = new List<string>();
                List<string> listaTasaIEPSCUOTA = new List<string>();
                foreach (int idma in listaMovimientosAlmacen)
                {

                    string numeroTicket = "";

                    decimal subtotal = 0;
                    decimal descuento = 0;

                    List<Concepto> listaConceptosVenta = new List<Concepto>();

                    listaConceptosVenta = (from comp in concepto
                                          where comp.idma==idma
                                          select comp).ToList();



                    Concepto conceptoGeneral = new Concepto();
                    conceptoGeneral = (from con in listaConceptosVenta
                                       select con).FirstOrDefault();
                    decimal ValorUnitario = (from con in listaConceptosVenta
                                             select con.Importe).Sum();
                    decimal descuentoPorVenta = (from con in listaConceptosVenta
                                                 
                                         select con.Descuento).Sum();



                    Comprobante.Conceptos[cont] = new Profact.TimbraCFDI40.ComprobanteConcepto();
                    Comprobante.Conceptos[cont].NoIdentificacion = conceptoGeneral.NoIdentificacion;
                    Comprobante.Conceptos[cont].Cantidad = Math.Truncate(conceptoGeneral.Cantidad * 100) / 100;
                    Comprobante.Conceptos[cont].Unidad = conceptoGeneral.Unidad;
                    Comprobante.Conceptos[cont].ClaveUnidad = conceptoGeneral.ClaveUnidad;
                    Comprobante.Conceptos[cont].Descripcion = conceptoGeneral.Descripcion;
                    Comprobante.Conceptos[cont].ValorUnitario = Math.Truncate(ValorUnitario * 10000) / 10000;
                    Comprobante.Conceptos[cont].Importe = Math.Truncate((conceptoGeneral.Cantidad * Comprobante.Conceptos[cont].ValorUnitario) * 10000) / 10000;//  Math.Truncate(concepto[i].Importe * 100) /100  ;
                    Comprobante.SubTotal += Comprobante.Conceptos[cont].Importe;
                    Comprobante.Conceptos[cont].ClaveProdServ = conceptoGeneral.ClaveProdServ;
                //    Comprobante.Conceptos[cont].Descuento = Math.Round(descuentoPorVenta, 2);
                    Comprobante.Conceptos[cont].Descuento = Math.Truncate(descuentoPorVenta * 10000) / 10000;
                    Comprobante.Conceptos[cont].DescuentoSpecified = true;
                    Comprobante.Conceptos[cont].ObjetoImp = "02";






                    //listaTasaIva = (List<decimal>)concepto[cont].Impuestos.Select(con => con.TasaOCuota).Distinct();

                    listaTasaIva =(from con in listaConceptosVenta
                                 where con.Impuestos[0].Impuesto=="002"
                                 select con.Impuestos[0].TasaOCuota).Distinct().ToList();
                    foreach(string obj in listaTasaIva)
                    {
                        if (!listaTasaIvaGlobal.Contains(obj))
                            {
                            listaTasaIvaGlobal.Add(obj);
                        }
                    }

                    listaTasaIEPS = (from con in listaConceptosVenta
                                    where con.Impuestos[1].Impuesto == "003" && !con.Impuestos[1].cuota
                                    select con.Impuestos[1].TasaOCuota).Distinct().ToList();

                    listaTasaIEPSCUOTA = (from con in listaConceptosVenta
                                     where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].cuota
                                     select con.Impuestos[1].TasaOCuota).Distinct().ToList();

                    foreach (string obj in listaTasaIEPS)
                    {
                        if (!listaTasaIEPSGlobal.Contains(obj))
                        {
                            listaTasaIEPSGlobal.Add(obj);
                        }
                    }


                    foreach (string obj in listaTasaIEPSCUOTA)
                    {
                        if (!listaTasaIEPSGlobalCuota.Contains(obj))
                        {
                            listaTasaIEPSGlobalCuota.Add(obj);
                        }
                    }



                    totImpuestos = (listaTasaIva.Count + listaTasaIEPS.Count+ listaTasaIEPSCUOTA.Count);
                    totIVAS = listaTasaIva.Count;
                    Comprobante.Conceptos[cont].Impuestos = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestos();
                    Comprobante.Conceptos[cont].Impuestos.Traslados = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado[totImpuestos];
                    
                   

                    for (int j = 0; j < totImpuestos; j++)
                    {
                       

                        foreach(string tasa in listaTasaIva)
                        {
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "002";
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;


                           
                                decimal importeImpuesto = (from con in listaConceptosVenta
                                                           where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                                           select con.Impuestos[0].Importe).Sum();

                            decimal sumabaseIva = 0;

                            if (tasa != "0.000000")
                            {
                                sumabaseIva = (from con in listaConceptosVenta
                                               where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                               select con.BaseIVA).Sum();
                            }
                            else
                            {
                                sumabaseIva = (from con in listaConceptosVenta
                                               where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                               select con.Importe).Sum();
                            }

                                if (sumabaseIva != 0)
                                {
                                    Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(sumabaseIva * 10000) / 10000;
                                }
                                else
                                {
                                    Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(importeImpuesto * 10000) / 10000;
                                }
                                SumIVA = SumIVA + Math.Truncate(concepto[cont].Impuestos[j].Importe * 10000) / 10000;

                                if (!iva.Contains(concepto[cont].Impuestos[0].TasaOCuota))
                                {
                                    iva.Push(concepto[cont].Impuestos[0].TasaOCuota);
                                }

                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Importe = Math.Truncate(importeImpuesto * 10000) / 10000;
                            j++;
                        }


                        foreach (string tasa in listaTasaIEPS)
                        {
                            



                                Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "003";

                            //if (!concepto[cont].Impuestos[j].cuota)
                            //{
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            //}
                            //else
                            //{
                                //Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Cuota";
                                //Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            //}

                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;



                            decimal importeImpuesto = 0;
                            decimal sumabaseIva = 0;



                             importeImpuesto = (from con in listaConceptosVenta
                                                           where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                                           select con.Impuestos[1].Importe).Sum();

                                 sumabaseIva = (from con in listaConceptosVenta
                                                       where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                                       select con.Importe).Sum();


                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(sumabaseIva * 10000) / 10000;
                                SumIEPS = SumIEPS + Math.Truncate(importeImpuesto * 10000) / 10000;

                                if (!ieps.Contains(concepto[cont].Impuestos[1].TasaOCuota))
                                {
                                    ieps.Push(concepto[cont].Impuestos[1].TasaOCuota);
                                }

                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Importe = Math.Truncate(importeImpuesto * 10000) / 10000;
                                j++;

                            
                        }

                        foreach (string tasa in listaTasaIEPSCUOTA)
                        {




                            Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "003";

                            //if (!concepto[cont].Impuestos[j].cuota)
                            //{
                            //    Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";
                            //    Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            //}
                            //else
                            //{
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Cuota";
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            //}

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;



                            decimal importeImpuesto = 0;
                            decimal sumabaseIva = 0;



                            importeImpuesto = (from con in listaConceptosVenta
                                               where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                               select con.Impuestos[1].Importe).Sum();

                            sumabaseIva = (from con in listaConceptosVenta
                                           where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                           select con.Impuestos[1].Base).Sum();


                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(sumabaseIva * 10000) / 10000;
                            SumIEPS = SumIEPS + Math.Truncate(importeImpuesto * 10000) / 10000;

                            if (!ieps.Contains(concepto[cont].Impuestos[1].TasaOCuota))
                            {
                                ieps.Push(concepto[cont].Impuestos[1].TasaOCuota);
                            }

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Importe = Math.Truncate(importeImpuesto * 10000) / 10000;
                            j++;


                        }







                    }
                    cont++;
                }

                
               



                                int TotIVA = iva.Count;
                                int TotIEPS = listaTasaIEPS.Count;
                                int TotIEPSCuota = listaTasaIEPSCUOTA.Count;
                                int TotImp = TotIVA + TotIEPS+TotIEPSCuota;
                                int band = 0;
                
                                //Llenamos el total de impuestos por tipo
                                Comprobante.Impuestos = new Profact.TimbraCFDI40.ComprobanteImpuestos();
                                Comprobante.Impuestos.Traslados = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado[listaTasaIvaGlobal.Count+ listaTasaIEPSGlobal.Count+listaTasaIEPSGlobalCuota.Count];

                                for (int x = 0; x < listaTasaIvaGlobal.Count; x++)
                                {
                                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                                    Comprobante.Impuestos.Traslados[band].Impuesto = "002";
                                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIvaGlobal[x];
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;   
                                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");


                    band++;
                                }


                                for (int x = 0; x < listaTasaIEPSGlobal.Count; x++)
                                {
                                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";//cambiar aqui
                                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIEPSGlobal[x];
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;
                    
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                                }

                for (int x = 0; x < listaTasaIEPSGlobalCuota.Count; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Cuota";//cambiar aqui
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIEPSGlobalCuota[x];
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;

                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                }

                for (int i = 0; i < (listaTasaIvaGlobal.Count + listaTasaIEPSGlobal.Count+listaTasaIEPSGlobalCuota.Count); i++)
                                {
                                    for (int j = 0; j < Comprobante.Conceptos.Length;  j++)
                                    {

                        try {

                            for (int k = 0; k < Comprobante.Conceptos[j].Impuestos.Traslados.Length; k++)
                            {
                                if (Comprobante.Impuestos.Traslados[i].Impuesto == Comprobante.Conceptos[j].Impuestos.Traslados[k].Impuesto &&
                                    Comprobante.Impuestos.Traslados[i].TasaOCuota == Comprobante.Conceptos[j].Impuestos.Traslados[k].TasaOCuota)
                                {

                                    if(Comprobante.Conceptos[j].Impuestos.Traslados[k].Impuesto=="003" && Comprobante.Conceptos[j].Impuestos.Traslados[k].TasaOCuota=="0.080000" )
                                    {
                                        decimal a = Comprobante.Conceptos[j].Impuestos.Traslados[k].Base;
                                    }
                                    Comprobante.Impuestos.Traslados[i].Importe += Math.Truncate(Comprobante.Conceptos[j].Impuestos.Traslados[k].Importe * 10000) / 10000;
                                    Comprobante.Impuestos.Traslados[i].Base = Comprobante.Impuestos.Traslados[i].Base + (Math.Truncate(Comprobante.Conceptos[j].Impuestos.Traslados[k].Base * 10000) / 10000);
                                    //Comprobante.Impuestos.Traslados[i].Importe += concepto[j].Impuestos[k].Importe;
                                    // Comprobante.Impuestos.Traslados[i].Importe= Math.Round(Comprobante.Impuestos.Traslados[i].Importe,2);
                                    //  ti = ti + Comprobante.Impuestos.Traslados[i].Importe;// Math.Truncate(concepto[j].Impuestos[k].Importe *10000)/10000;
                                }
                            }
                        }

                        catch ( Exception ex)
                        {

                        }
                       
                                    }
                                }

                                ti = 0;
                                foreach(var a in Comprobante.Impuestos.Traslados)
                                {
                    
                     a.Importe =Math.Round(a.Importe,2,MidpointRounding.AwayFromZero);
                    ti = ti + a.Importe;
                }

                band = 0;
                for (int x = 0; x < TotIVA; x++)
                {

                    Comprobante.Impuestos.Traslados[band].Base = Comprobante.Impuestos.Traslados[band].Base;

                    band++;
                }

                for (int x = 0; x < TotIEPS; x++)
                {

                    Comprobante.Impuestos.Traslados[band].Base = Comprobante.Impuestos.Traslados[band].Base;

                    band++;
                }


                foreach (var item in Comprobante.Impuestos.Traslados)
                {
                    item.Base = Math.Round(item.Base, 2, MidpointRounding.AwayFromZero);
                }


                //Llenamos la suma del total de impuestos
                Comprobante.Impuestos.TotalImpuestosTrasladados = Math.Round(ti,2);
                Comprobante.Impuestos.TotalImpuestosTrasladadosSpecified = true;
                Comprobante.SubTotal = Math.Round(Comprobante.SubTotal,2,MidpointRounding.AwayFromZero);

                Comprobante.Total = Comprobante.SubTotal + Comprobante.Impuestos.TotalImpuestosTrasladados - Comprobante.Descuento;

                //StreamWriter MyFile = new StreamWriter(@"C:\SInfonia\XML" + DateTime.Now.Hour + ".xml");
                //XmlSerializer Serializer = new XmlSerializer(typeof(Profact.TimbraCFDI40.Comprobante));
                //Serializer.Serialize(MyFile, Comprobante);
                //MyFile.Close();
                //string aaaa = "";


                //Timbramos el CFDI por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;
                resultadoTimbre = conector.TimbraCFDI(Comprobante);

               // Verificamos el resultado
                if (resultadoTimbre.Exitoso)                            
                {
                    //Obtenemos los datos del timbrado
                    string folioFiscal = resultadoTimbre.FolioUUID;
                    string noCertificado = resultadoTimbre.No_Certificado;
                    string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;
                    string fechaCert = resultadoTimbre.FechaCertificacion;
                    string selloCFDI = resultadoTimbre.SelloCFDI;
                    string selloSAT = resultadoTimbre.SelloSAT;
                    string cadena = resultadoTimbre.CadenaTimbre;

                    //Variables para guardado
                    string error = "";
                    string ruta = "C:\\Sinfonia\\Facturas\\";
                    string xml = ruta + resultadoTimbre.FolioUUID + ".xml";
                    string pdf = ruta + resultadoTimbre.FolioUUID + ".pdf";
                    string qr = "..\\Facturas\\" + resultadoTimbre.FolioUUID + ".jpg";
                    string cor = config.Correo(receptor.Correo);
                    int longCor = cor.Length;

                    //Guardamos xml cfdi
                    if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el xml";
                    }

                    //Guardamos el código bidimensional
                    if (!resultadoTimbre.GuardaCodigoBidimensional(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el código bidimensional";
                    }

                    //Generamos el archivo pdf
                    try
                    {
                        if (!genPDF.GenerarPDF(pdf, xml, qr, comprobante.UsoCFDINom, comprobante.FormaPagoNom, "factura", ""))
                        {
                            error = ", ocurrio un error al generar el pdf";
                            pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                        }
                    }
                    catch (Exception)
                    {
                        error = ", ocurrio un error al generar el pdf";
                        pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                    }

                    //Guardamos los datos de facturacion
                    if (!guardar_factura(folioFiscal, Comprobante.SubTotal, SumIVA, SumIEPS, Comprobante.Descuento, Comprobante.Total))
                    {
                        error = ", no se guardaron los datos de facturación";
                    }

                    //Enviamos el correo con los resultados
                    if (longCor > 0)
                    {
                        Correo correo = new Correo(pdf, xml, cor);
                        Thread envio = new Thread(correo.enviar);

                        envio.Start();
                        envio.Join();

                        if (correo.Error() != null)
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            MessageBox.Show("Timbrado Exitoso, " + correo.Error().Message + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            if (error == "")
                            {
                                MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                    }
                    else
                    {
                        if (ldc.ThreadState == ThreadState.Unstarted)
                        {
                            ldc.Start();
                        }

                        Limpiar_Todo();

                        MessageBox.Show("Timbrado Exitoso, el cliente no tiene un correo registrado" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show(resultadoTimbre.Descripcion, "Error De Timbrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde", "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ConvertirMes(int month)
        {
            if (month.ToString().Length == 1)
            {
                return "0" + month.ToString();
            }
            else
            {
                return month.ToString();
            }
        }

        public partial class impuestoTotal
        {
            public string tipoImpuesto { get; set; }
            public string tasaocuota { get; set; }
        }

        private Boolean guardar_factura(string ff, decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot)
        {
            Conexion.SqlServer bd   = new Conexion.SqlServer();
            DateTime val            = dtpFec.Value;
            string id_consolidacion = "";
            string folio            = "";
            string sql              = "";
            string id               = "";
            int id_facturacion      = 0;
            int TotIDMA             = idma.Count;

            try
            {
                bd.Conectar();

                sql = "INSERT INTO facturacion(folio_fiscal,fecha_generado,subtotal,iva,ieps,descuento,total,id_cliente,id_usuario,id_uso_cfdi) " +
                      "VALUES('" + ff + "',GETDATE()," + sub + "," + niva + "," + nieps + "," + descu + "," + tot + "," + receptor.IdCliente + "," + 
                      id_sesion + "," + comprobante.IDUsoCFDI + "); SELECT @@IDENTITY;";

                bd.Command(sql);

                id_facturacion = bd.Transaccion(sql);

                SqlParameter[] param =
                {
                    new SqlParameter("@idSucursal", id_sucursal),
                    new SqlParameter("@idAutorizo", id_sesion),
                    new SqlParameter("@idFacturacion", id_facturacion),
                    new SqlParameter("@fecha", val),
                    new SqlParameter("@numMov", tm)
                };

                SqlDataReader dr = bd.consulta_sp("spGuardarConsolidacion", param);

                while (dr.Read())
                {
                    id_consolidacion = dr[0].ToString();
                    folio            = dr[1].ToString();
                }

                dr.Close();

                for (int x = 0; x < TotIDMA; x++)
                {
                    id  = idma.Pop().ToString();
                    sql = "UPDATE movimiento_almacen SET id_consolidacion = " + id_consolidacion +" WHERE id_movimiento_almacen = " + id + "; SELECT @@ROWCOUNT;";

                    bd.Command(sql);
                    bd.Transaccion(sql);
                }

                bd.Cerrar();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        public void Ejecuta(string Consulta, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            Comando.CommandTimeout = TO;
            Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public SqlDataReader Tabla(string Consulta, bool Leer = false, bool Suc = false, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);

            Comando.CommandTimeout = TO;
            if (Leer)
            {
                SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
                Regis.Read();
                return Regis;
            }
            else
            {
                return Comando.ExecuteReader(CommandBehavior.CloseConnection);
            }
        }



    }





    public partial class Registros
    {
        public string Ticket { get; set; }
        public string Cons { get; set; }
        public string Clave { get; set; }
        public string ClaveSAT { get; set; }
        public string Nombre { get; set; }
        public decimal Cant { get; set; }
        public string Unid { get; set; }
        public string UnidSAT { get; set; }
        public decimal Costo { get; set; }
        public decimal Sub { get; set; }
        public decimal Des { get; set; }
        public decimal TIVA { get; set; }
        public decimal CIVA { get; set; }
        public decimal TIEPS { get; set; }
        public decimal CIEPS { get; set; }
        public decimal Total { get; set; }
        public string FP { get; set; }
        public string FPSAT { get; set; }
        public int id_mov_al { get; set; }

        public decimal contiene { get; set; }

        public bool cuota { get; set; }


    }
}