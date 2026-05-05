using System;
using System.Collections;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using Core.Modelos;
using Profact.TimbraCFDI40;
using System.IO;
using System.Xml.Serialization;
using RestSharp.Serializers;

namespace Facturacion
{
    public partial class FacturarVenta4 : Form
    {
        private int bandera    = 0;
        private int     ta     = 0;
        private decimal tu     = 0;
        private decimal de     = 0;
        private decimal st     = 0;
        private decimal iva    = 0;
        private decimal ieps   = 0;
        private decimal tl     = 0;
        private string tickets = "";
        private int id_sesion  = Sesion.usuario.idUsuario;

        private int id_cons = 0;

        private bool permiteFactura = false;

        private Stack idma                                 = new Stack();
        private DatosFacturacion.Receptor    receptor      = new DatosFacturacion.Receptor();
        private DatosFacturacion.Emisor      emisor        = new DatosFacturacion.Emisor();
        private DatosFacturacion.Comprobante comprobante   = new DatosFacturacion.Comprobante();
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();
        private DatosFacturacion.Concepto[]  concepto;

        bool aceptoTicket = false;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL = 0x0002;
        const int WM_HOTKEY   = 0x0312;

        public FacturarVenta4()
        {
            InitializeComponent();
            GetUsoCFDI();
            //GetEmisorPrueba();

            GetEmisor();  //Producción
            actualizar_totales();
            txtRFC.TextChanged += new EventHandler(actualizar_receptor);
            txtTicket.KeyDown  += new KeyEventHandler(cmdAgregarTicket_KeyDown);


            if(Sesion.usuario.RFC!=null || Sesion.usuario.RFC != "0")
            {
                txtRFC.Text=Sesion.usuario.RFC;
                //actualizar_receptor();

                Sesion.usuario.RFC = "0";
            }


            permiteFactura = validarPermiteFacturar();


        }

        private bool validarPermiteFacturar()
        {

            permiteFactura = false;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select valor from variable_config where nombre='FACTURAR_MES_ANTERIOR'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    permiteFactura = Convert.ToBoolean(dr[0].ToString());
                }

                bd.Cerrar();
                return permiteFactura;
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void GetEmisor()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado," +
                             "password_key FROM configuracion_facturacion WHERE id_configuracion_facturacion = 1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc = dr[0].ToString();
                    emisor.Nombre = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial = dr[3].ToString();
                    emisor.Contrasena = dr[4].ToString();
                    emisor.RutaCer = dr[5].ToString();
                    emisor.RutaKey = dr[6].ToString();
                    emisor.RutaGuardado = dr[7].ToString();
                    emisor.PwdKey = dr[8].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public FacturarVenta4(bool bNota)
        {

        }

        private void Limpiar_Todo()
        {
            dgwArt.Rows.Clear();
            limpiar_totales();
            limpiar_cliente();

            txtRFC.Text = "";
            tickets     = "";
            comprobante = new DatosFacturacion.Comprobante();
            concepto    = new DatosFacturacion.Concepto[1];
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

            actualizar_totales();
        }

        private void actualizar_totales()
        {
            txtTA.Text   = ta.ToString();
            txtTU.Text   = tu.ToString();
            txtDE.Text   = string.Format("{0:C2}", de);
            txtST.Text   = string.Format("{0:C2}", st);
            txtIVA.Text  = string.Format("{0:C2}", iva);
            txtIEPS.Text = string.Format("{0:C2}", ieps);
            txtTL.Text   = string.Format("{0:C2}", (st + iva + ieps) - de);
        }

        private void GetEmisorPrueba()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT rfc,razon_social,regimen,usuario,contrasena,ruta_file_cer,ruta_file_key,ruta_guardado," +
                             "password_key FROM configuracion_facturacion WHERE id_configuracion_facturacion = 1;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc           = "KAHO641101B39";
                    emisor.Nombre        = "ACCEM SERVICIOS EMPRESARIALES SC";
                    emisor.RegimenFiscal = "601";
                    emisor.Credencial    = "mvpNUXmQfK8";
                    emisor.Contrasena    = "12345678a";
                    emisor.RutaCer       = "C:\\Sinfonia\\aaa010101aaa__csd_01.cer";
                    emisor.RutaKey       = "C:\\Sinfonia\\aaa010101aaa__csd_01.key";
                    emisor.RutaGuardado  = "C:\\Sinfonia\\Facturacion\\";
                    emisor.PwdKey        = "12345678a";
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetUsoCFDI()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                ComboboxItem items    = new ComboboxItem();

                items.Text  = "Seleccioné un uso de CFDI";
                items.Value = "0";

                cmbUso.Items.Add(items);

                string sql = "SELECT clave_sat, descripcion FROM uso_cfdi ORDER BY descripcion ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboboxItem item = new ComboboxItem();
                    item.Text         = dr[1].ToString();
                    item.Value        = dr[0].ToString();

                    cmbUso.Items.Add(item);
                }

                cmbUso.SelectedIndex = 0;

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo el catálogo de uso de CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void FacturarVenta4_Load(object sender, EventArgs e)
        {
            RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.B);
            var bmp   = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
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

        private void picBuscar_Click(object sender, EventArgs e)
        {
            BuscarCliente bc = new BuscarCliente("factura4");
            bc.StartPosition = FormStartPosition.CenterScreen;
            bc.ShowDialog();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            UnregisterHotKey(this.Handle, 0);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY && (int)m.WParam == 0)
            {
                BuscarCliente bc = new BuscarCliente("factura4");
                bc.StartPosition = FormStartPosition.CenterScreen;
                bc.ShowDialog();
            }

            base.WndProc(ref m);
        }

        private void actualizar_receptor(object sender, EventArgs e)
        {
            actualizar_receptor();
        }

        private void actualizar_receptor()
        {
            string rfc = txtRFC.Text.Trim();

            if (rfc.Length > 0)
            {
                try
                {
                    limpiar_cliente();

                    Conexion.SqlServer bd = new Conexion.SqlServer();

                    //string sql = "SELECT id_cliente,cliente.nombre,razon_social,rfc,email,CONCAT(calle,' ',no_exterior,' '," +
                    //             "no_interior,' ',colonia.nombre,', ',estado.nombre,', ',municipio.nombre,' CP ',cp.nombre) AS 'direccion' " +
                    //             "FROM cliente, datos_facturacion, cp, estado, municipio, colonia WHERE cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion " +
                    //             "AND datos_facturacion.id_cp = cp.id_cp AND datos_facturacion.id_estado = estado.id_estado AND datos_facturacion.id_municipio = municipio.id_municipio " +
                    //             "AND datos_facturacion.id_colonia = colonia.id_colonia AND rfc = '" + rfc + "'";


                    string sql = "SELECT id_cliente,cli.nombre,razon_social,rfc,email,CONCAT(calle,' ',no_exterior,' ',no_interior,' ',col.nombre,', ',edo.nombre,', ',mun.nombre,' CP ',cp.nombre) AS 'direccion',cp.nombre 'DireccionFiscal',isnull(reg.c_RegimenFiscal,0) as 'id_Regimen_Fiscal' from cliente cli inner join  datos_facturacion df on cli.id_datos_facturacion=df.id_datos_facturacion inner join  cp on df.id_cp=cp.id_cp inner join estado edo on df.id_estado = edo.id_estado inner join municipio mun on df.id_municipio=mun.id_municipio inner join  colonia col on df.id_colonia=col.id_colonia left outer join  cat_RegimenFiscal reg on df.id_Regimen_Fiscal=reg.id_RegimenFiscal" + 
                        " where rfc = '" + rfc + "'";
                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        receptor.IdCliente = dr[0].ToString();
                        receptor.Nombre = dr[1].ToString();
                        receptor.RazonSocial = dr[2].ToString();
                        receptor.Rfc = dr[3].ToString();
                        receptor.Correo = dr[4].ToString();
                        receptor.Direccion = dr[5].ToString();
                        receptor.DomicilioFiscalReceptor = dr[6].ToString(); //VERSION 4
                        receptor.RegimenFiscalReceptor = dr[7].ToString(); //VERSION 4
                    }

                    if (dr.HasRows)
                    {
                        if (receptor.RegimenFiscalReceptor == "0")
                        {
                            //Sesion.usuario.RFC = receptor.Rfc;
                            //SendKeys.Send("^(u)");

                            MessageBox.Show("El receptor no cuenta con todos los datos necesarios para facturar, actualice los datos del cliente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            limpiar_cliente();


                        }
                    }

                    bd.Cerrar();

                    txtRFC.Text = receptor.Rfc;
                    txtRZ.Text = receptor.RazonSocial;
                    txtDF.Text = receptor.Direccion;


                }
                catch (Exception)
                {
                    limpiar_cliente();
                    txtRFC.Text = "";
                    MessageBox.Show("No se actualizó el receptor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void limpiar_cliente()
        {
            try
            {
                txtRZ.Text = "";
                txtDF.Text = "";
                receptor   = new DatosFacturacion.Receptor();
            }
            catch (Exception)
            {
                MessageBox.Show("Error al limpiar cliente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdLimpiarCliente_Click(object sender, EventArgs e)
        {
            limpiar_cliente();
            txtRFC.Text = "";
        }

        private void cmdAgregarTicket_Click(object sender, EventArgs e)
        {
            string folio = txtTicket.Text;

            if(folio.Length > 0)
            {
                agregar_ticket(folio);
            }
            else
            {
                MessageBox.Show("Escriba un ticket válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmdAgregarTicket_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string folio = txtTicket.Text.Trim();

                if (folio.Length > 0)
                {
                    agregar_ticket(folio);
                }
                else
                {
                    MessageBox.Show("Escriba un ticket válido", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void agregar_ticket(string folio)
        {
            try
            {
                if (!validarMesAnterior(folio))
                {
                    if (bandera > 3)
                    {
                        MessageBox.Show("Por seguridad no se pueden agregar más de 3 tickets", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (BuscarTicketGrid(folio))
                        {
                            MessageBox.Show("El ticket ya esta fue agregado en la tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtTicket.Clear();
                            txtTicket.Focus();
                        }
                        else
                        {
                            Conexion.SqlServer bd = new Conexion.SqlServer();

                            //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo', art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                            //             "cantidad - ISNULL((SELECT SUM(temp.cantidad) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Cantidad',um.descripcion AS 'Unidad', " +
                            //             "CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario', " +
                            //             "um.clave_sat AS 'Unidad SAT',(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.subtotal, 4) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp " +
                            //             "WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), iva, 4) - ISNULL((SELECT SUM(temp.iva) " +
                            //             "FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS', " +
                            //             "CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS', " +
                            //             "CONVERT(NUMERIC(20, 4), importe, 4) - ISNULL((SELECT SUM(temp.importe) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Importe', " +
                            //             "art.clave_sat AS 'Clave Articulo SAT',CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 2),0, 2) END AS 'Descuento', " +
                            //             "ISNULL(id_facturacion, '0') AS 'ID Facturacion',ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion', " +
                            //             "dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',ma.id_movimiento_almacen AS 'IDMA', ((CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.subtotal, 4) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0)) * (1+(tasa_ieps /100)) as 'subtotal mas ieps' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                            //             "INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen " +
                            //             "INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE id_movimiento_almacen_tipo = 12 AND fecha_devuelto IS NULL AND ma.folio = '" + folio + "' AND " +
                            //             "mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)";


                            string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo', art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', cantidad - ISNULL((SELECT SUM(temp.cantidad) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Cantidad',um.descripcion AS 'Unidad', CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario', um.clave_sat AS 'Unidad SAT',(CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.subtotal, 4) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), iva, 4) - ISNULL((SELECT SUM(temp.iva) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS', CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS', CONVERT(NUMERIC(20, 4), importe, 4) - ISNULL((SELECT SUM(temp.importe) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Importe', art.clave_sat AS 'Clave Articulo SAT',CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 2),0, 2) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion',ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion', dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',ma.id_movimiento_almacen AS 'IDMA', ((CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.subtotal, 4) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0)) * (1+(tasa_ieps /100)) as 'subtotal mas ieps',ISNULL(art.Contiene,0) as 'Contiene', ieps.cuota FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago inner join impuesto ieps on art.id_ieps_venta=ieps.id_impuesto WHERE id_movimiento_almacen_tipo = 12 AND fecha_devuelto IS NULL AND ma.folio = '" + folio + "' AND mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)";


                            bd.Conectar();

                            SqlDataReader dr = bd.consulta_sql(sql);


                            string uuidAcepto = "";
                            if (dr.HasRows)
                            {
                                while (dr.Read())
                                {
                                    if (dr[17].ToString() == "0" && dr[18].ToString() == "0")
                                    {
                                        id_cons = 0;
                                        if (BuscarTicketFPSAT(dr[20].ToString()))
                                        {
                                            bd.Cerrar();
                                            txtTicket.Clear();
                                            txtTicket.Focus();
                                            MessageBox.Show("La forma de pago del ticket es diferente al anterior", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }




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
                                            dr[8].ToString(),
                                            "$" + dr[7].ToString(),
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
                                            dr[24].ToString(),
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
                                    else
                                    {

                                        if (dr[17].ToString() != "0")
                                        {
                                            bd.Cerrar();
                                            txtTicket.Clear();
                                            txtTicket.Focus();
                                            MessageBox.Show("El ticket ya fue facturado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                        else if (dr[18].ToString() != "0")//De la consulta de arriba la columna 18 significa si hay un número de consolidación, si es diferente de 0 es que ya está en la global
                                        {
                                            //La primera vez siempre va entrar en este if porque se inicializa la variable con false
                                            if (!aceptoTicket)
                                            {//Le dice al usuario que el ticket ya está consolidado y le pregunta si quiere facturarar
                                                DialogResult dRes = MessageBox.Show("Este ticket ya fue facturado en una consolidación ¿Desea Facturarlo?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                                if (dRes == DialogResult.Yes)
                                                {
                                                    //Si si quiere facturar busca primero si hay facturas pendientes. Esto significa que va a buscar en la tabla de facturas por cancelar
                                                    //facturas que estén estus en 0 y devuelve el count si es mayor a 0 entra
                                                    if (VerificarFacturaPendiente())
                                                    {
                                                        MessageBox.Show("Aun no se timbra una consolidación pendiente, Intentalo de nuevo en 5 minutos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        return;
                                                    }
                                                    //cambia la variable para que la siguiente partida entre en el otro if
                                                    aceptoTicket = true;
                                                    uuidAcepto = dr[1].ToString(); //Alamcena el folio
                                                    id_cons = Convert.ToInt32(dr[18].ToString());//Toma el id de consolidación
                                                    if (BuscarTicketFPSAT(dr[20].ToString()))//Veulve a buscar si hay forma de pago diferentes aunque no sé si es necesario si es la primer vez que entra,
                                                                                            //estaría comparado con nada
                                                    {
                                                        bd.Cerrar();
                                                        txtTicket.Clear();
                                                        txtTicket.Focus();
                                                        MessageBox.Show("La forma de pago del ticket es diferente al anterior", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        return;
                                                    }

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
                                                        dr[8].ToString(),
                                                        "$" + dr[7].ToString(),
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
                                                        dr[24].ToString(),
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
                                                    continue;
                                                }
                                                else
                                                {
                                                    bd.Cerrar();
                                                    txtTicket.Clear();
                                                    txtTicket.Focus();
                                                    MessageBox.Show("Este ticket ya fue facturado", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                    return;
                                                }
                                            }
                                            //Luego entra este if si la varaible es true y el folio del ticket es el mismo supongo que es la partida por cada artículo.
                                            else if (aceptoTicket && uuidAcepto == dr[1].ToString())
                                            {   //Busca si hay formas de pago diferentes
                                                if (BuscarTicketFPSAT(dr[20].ToString()))
                                                {
                                                    bd.Cerrar();
                                                    txtTicket.Clear();
                                                    txtTicket.Focus();
                                                    MessageBox.Show("La forma de pago del ticket es diferente al anterior", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                    return;
                                                }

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
                                                    dr[8].ToString(),
                                                    "$" + dr[7].ToString(),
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
                                                    dr[24].ToString(),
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


                                    }
                                }

                                bd.Cerrar();

                                if (comprobante.FormaPagoNom == "SANTANDER" || comprobante.FormaPagoNom == "BANAMEX")
                                {
                                    Conexion.SqlServer bd2 = new Conexion.SqlServer();

                                    sql = "select top(1) ma.folio,case when ts.AidLabel like'Credit%' then '04' else '28' end from movimiento_almacen ma  inner join transaccion_banco t on ma.id_movimiento_almacen=t.id_ticket inner join transaccionSantander ts on t.id_transaccion=ts.idTransaccion where folio = '" + folio + "' order by importe desc";

                                    bd.Conectar();

                                    SqlDataReader dr2 = bd.consulta_sql(sql);

                                    if (dr2.HasRows)
                                    {
                                        while (dr2.Read())
                                        {
                                            comprobante.FormaPago = dr2[1].ToString();
                                        }

                                    }

                                    bd2.Cerrar();

                                }

                                actualizar_totales();
                                txtTicket.Clear();
                                txtTicket.Focus();

                                tickets = tickets + "," + folio;
                                bandera = bandera + 1;
                            }
                            else
                            {
                                MessageBox.Show("No se encontró información del ticket", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("NO SE PERMITE FACTURAR TICKETS DE MES O MESES ANTERIORES", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al agregar el ticket", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool validarMesAnterior(string folio)
        {
            bool esMesAnterior = false;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "exec verificarMesTicket '"+folio+"'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    esMesAnterior = Convert.ToBoolean(dr[0].ToString());
                }

                bd.Cerrar();
                if (permiteFactura)
                {
                    esMesAnterior = false;
                }
                return esMesAnterior;

                
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos de la variable FACTURAR_MES_ANTERIOR", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return esMesAnterior;
            }
        }

        private bool VerificarFacturaPendiente()
        {
            bool resultado = false;

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select count(*) from FacturasPorCancelar where estatus=0";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);
                int contador = 0;
                while (dr.Read())
                {
                     contador= Convert.ToInt32(dr[0].ToString());
                   
                }

                bd.Cerrar();

                if (contador > 0)
                {
                    resultado = true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                resultado = false;  
            }

            return resultado;
        }

        private Boolean BuscarTicketGrid(string folio)
        {
            foreach (DataGridViewRow row in dgwArt.Rows)
            {
                if (row.Cells["Ticket"].Value.ToString() == folio)
                {
                    return true;
                }
            }
            return false;
        }

        private Boolean BuscarTicketFPSAT(string fpsat)
        {
            foreach (DataGridViewRow row in dgwArt.Rows)
            {
                if (row.Cells["FPSAT"].Value.ToString() != fpsat)
                {
                    return true;
                }
            }
            return false;
        }

        private void cmdLimpiarVenta_Click(object sender, EventArgs e)
        {
            dgwArt.Rows.Clear();
            limpiar_totales();
            tickets = "";
        }

        private void cmdFacturar_Click(object sender, EventArgs e)
        {
            DialogResult opt = DialogResult.OK;

            if (tl > 2000 && comprobante.FormaPago == "01")
            {
                opt = MessageBox.Show("AVISAR AL CLIENTE QUE UNA FACTURA PAGADA EN EFECTIVO MAYOR A $2,000.00 MXN NO ES DEDUCIBLE.\n ¿CONTINUAR CON EL PROCESO DE FACTURACIÓN?", "Advertencia De Facturación", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }

            if (opt == DialogResult.OK)
            {
                if (receptor.IdCliente == null)
                {
                    MessageBox.Show("No se ha seleccionado un cliente", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (dgwArt.Rows.Count > 0)
                    {
                        string cfdi = (cmbUso.SelectedItem as ComboboxItem).Value.ToString();

                        if (cfdi == "0")
                        {
                            MessageBox.Show("Seleccioné un uso de CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            comprobante.Total     = (st + iva + ieps) - de; //tl;
                            comprobante.SubTotal  = st;
                            comprobante.Descuento = de;
                            comprobante.UsoCFDI   = cfdi;
                            getIDUsoCFDI(cfdi);
                            GetDatosFacturarVenta();
                            timbrar_factura();
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se ha agregado un ticket", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void getIDUsoCFDI(string cfdi)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT id_uso_cfdi,descripcion FROM uso_cfdi WHERE clave_sat='" + cfdi+"';";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    comprobante.IDUsoCFDI  = dr[0].ToString();
                    comprobante.UsoCFDINom = dr[1].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se actualizó el id de uso de CFDI", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiar_ticket()
        {
            string ban = tickets.Substring(0, 1);

            if (ban == ",")
            {
                tickets = tickets.Remove(0, 1);
            }

            comprobante.Folio = tickets;
        }

        private void GetDatosFacturarVenta()
        {
            try
            {
                limpiar_ticket();
                int x = 0;

                concepto = new DatosFacturacion.Concepto[ta];

                foreach (DataGridViewRow row in dgwArt.Rows)
                {
                    //Datos del concepto
                    concepto[x]                  = new DatosFacturacion.Concepto();
                    concepto[x].Cantidad         = decimal.Parse(row.Cells["Cant"].Value.ToString());
                    concepto[x].Unidad           = row.Cells["Unid"].Value.ToString();
                    concepto[x].ClaveUnidad      = row.Cells["UnidSAT"].Value.ToString();
                    concepto[x].NoIdentificacion = row.Cells["Clave"].Value.ToString();
                    //Comprobante.Conceptos[i].Descripcion = concepto[i].Descripcion;
                    //if (concepto[x].NoIdentificacion == "QF202A")
                    //{
                    //    //concepto[i].ValorUnitario = (concepto[i].ValorUnitario + Convert.ToDecimal(0.06));

                    //    row.Cells["Costo"].Value="$"+ (decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1)) + Convert.ToDecimal(0.06));
                    //}
                    //else
                    //{
                        
                    //}
                    concepto[x].Descripcion      = row.Cells["Nombre"].Value.ToString();
                    concepto[x].ValorUnitario = decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1));
                    concepto[x].Importe =          decimal.Parse(row.Cells["Cant"].Value.ToString()) * decimal.Parse(row.Cells["Costo"].Value.ToString().Remove(0, 1));//decimal.Parse(row.Cells["Sub"].Value.ToString().Remove(0, 1));
                    concepto[x].ClaveProdServ    = row.Cells["ClaveSAT"].Value.ToString();
                    concepto[x].contiene = decimal.Parse(row.Cells["Contiene"].Value.ToString());
                    concepto[x].Descuento        = decimal.Parse(row.Cells["des"].Value.ToString().Remove(0,1));
                    concepto[x].BaseIVA = concepto[x].Importe * (1 + (decimal.Parse(row.Cells["TIEPS"].Value.ToString()) / 100));
                    concepto[x].ObjetoImp = "02"; //VERSION 4


                    //Impuestos del concepto
                    concepto[x].Impuestos    = new DatosFacturacion.Impuestos[2];
                    concepto[x].Impuestos[0] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[1] = new DatosFacturacion.Impuestos();

                    concepto[x].Impuestos[0].Impuesto   = "002";
                    concepto[x].Impuestos[0].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIVA"].Value.ToString()));
                    concepto[x].Impuestos[0].Importe = concepto[x].BaseIVA * decimal.Parse(concepto[x].Impuestos[0].TasaOCuota);//  decimal.Parse(row.Cells["CIVA"].Value.ToString().Remove(0, 1));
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
                    else { 
                        concepto[x].Impuestos[1].TasaOCuota = (CerosDecimal((decimal.Parse(row.Cells["TIEPS"].Value.ToString()) * 100) * concepto[x].contiene));
                        concepto[x].Impuestos[1].Base = concepto[x].Cantidad;
                        concepto[x].Impuestos[1].Importe = concepto[x].Impuestos[1].Base * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);
                        //concepto[x].Impuestos[1].Base = concepto[x].Cantidad;
                    }//decimal.Parse(row.Cells["CIEPS"].Value.ToString().Remove(0, 1));
                    
                    
                    //Obtenermos la lista de id_movimiento_almacen para actulizar su id de facturacion
                    if (!idma.Contains(row.Cells["id_mov_alm"].Value.ToString()))
                    {
                        idma.Push(row.Cells["id_mov_alm"].Value.ToString());
                    }

                    x++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se obtuvieron los datos de venta", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timbrar_factura()
        {
            decimal SumIVA  = decimal.Parse("0.00");
            decimal SumIEPS = decimal.Parse("0.00");
            decimal ti      = decimal.Parse("0.00");
            decimal tb = decimal.Parse("0.00");
            Stack iva       = new Stack();
            Stack ieps      = new Stack();
            Stack iepsCuota = new Stack();
            Loader loader   = new Loader();
            Thread lda      = new Thread(loader.Abrir);
            Thread ldc      = new Thread(loader.Cerrar);

            if (lda.ThreadState == ThreadState.Unstarted)
            {
                lda.Start();
            }

            try
            {
                //Obtenemos la configuracion de la facturacion
                Configuracion config = new Configuracion();

                //Inicializamos el conector el parámetro indica el ambiente en el que se utilizará 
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
                Comprobante.Total = 0;// Redondeo(comprobante.Total);
                Comprobante.SubTotal = 0;//Redondeo(comprobante.SubTotal);
                Comprobante.Descuento           = Redondeo(comprobante.Descuento);
                Comprobante.DescuentoSpecified  = true;
                Comprobante.LugarExpedicion     = comprobante.LugarExpedicion;
                //Comprobante.CondicionesDePago   = "Condiciones de Pago";
                Comprobante.Moneda              = "MXN";
                Comprobante.TipoDeComprobante   = "I";
                Comprobante.TipoCambio          = 1;
                Comprobante.TipoCambioSpecified = true;
                Comprobante.Exportacion         = "01";

                //Llenamos datos del emisor
                //if (config.Conector())
                //{
                //Datos del emisor productivo
                Comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
                Comprobante.Emisor.Rfc = emisor.Rfc;
                Comprobante.Emisor.Nombre = emisor.Nombre;
                Comprobante.Emisor.RegimenFiscal = emisor.RegimenFiscal;

                //}
                //else
                //{
                //    //Datos del emisor de prueba
                //Comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
                //Comprobante.Emisor.Rfc = "IVD920810GU2";
                //Comprobante.Emisor.Nombre = "INNOVACION VALOR Y DESARROLLO";
                //Comprobante.Emisor.RegimenFiscal = "601";
                //}



                //Llena datos del receptor
                Comprobante.Receptor         = new Profact.TimbraCFDI40.ComprobanteReceptor();
                Comprobante.Receptor.Rfc     = receptor.Rfc;
                Comprobante.Receptor.Nombre  = receptor.RazonSocial;
                Comprobante.Receptor.UsoCFDI = comprobante.UsoCFDI;
                Comprobante.Receptor.RegimenFiscalReceptor = receptor.RegimenFiscalReceptor;
                Comprobante.Receptor.DomicilioFiscalReceptor = receptor.DomicilioFiscalReceptor.Trim();


                if (Sesion.usuario.idSucursal == 19 || Sesion.usuario.idSucursal == 12)
                {
                    if (Comprobante.Receptor.Rfc == "FJC780315E91")
                    {
                        Comprobante.FormaPago = "99";
                        Comprobante.MetodoPago = "PPD";
                    }
                }

                if (Sesion.usuario.idSucursal == 16)
                {
                    if (Comprobante.Receptor.Rfc == "AEF881205H7A")
                    {
                        Comprobante.FormaPago = "99";
                        Comprobante.MetodoPago = "PPD";
                    }
                }



                if (Sesion.usuario.idSucursal == 18)
                {
                    if (Comprobante.Receptor.Rfc == "EMA950906L79")
                    {
                        Comprobante.FormaPago = "99";
                        Comprobante.MetodoPago = "PPD";
                    }
                }

                if (Comprobante.Receptor.Rfc == "RCO690103FE3")
                {
                    Comprobante.FormaPago = "99";
                    Comprobante.MetodoPago = "PPD";
                }

                
                if(Sesion.usuario.idSucursal == 55)
                {
                    if(Comprobante.Receptor.Rfc == "BED080804B33")
                    {
                        Comprobante.FormaPago = "99";
                        Comprobante.MetodoPago = "PPD";
                    }
                }


                //if (comprobante.FormaPagoNom == "CONSUMO INTERNO")
                //{
                //    Comprobante.FormaPago = "17";
                //    Comprobante.MetodoPago = "PUE";
                //    Comprobante.Receptor.UsoCFDI = "G03";
                //}



                //Llenamos los conceptos
                Comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[concepto.Length];

                for (int i = 0; i < concepto.Length; i++)
                {
                    Comprobante.Conceptos[i]                    = new Profact.TimbraCFDI40.ComprobanteConcepto();
                    Comprobante.Conceptos[i].NoIdentificacion   = concepto[i].NoIdentificacion;
                    Comprobante.Conceptos[i].Cantidad           = concepto[i].Cantidad;
                    Comprobante.Conceptos[i].Unidad             = concepto[i].Unidad;
                    Comprobante.Conceptos[i].ClaveUnidad        = concepto[i].ClaveUnidad;
                    Comprobante.Conceptos[i].Descripcion        = concepto[i].Descripcion;
                    
                    Comprobante.Conceptos[i].ValorUnitario = concepto[i].ValorUnitario;
                    

                    Comprobante.Conceptos[i].Importe = Redondeo(concepto[i].Importe);
                    Comprobante.SubTotal += Comprobante.Conceptos[i].Importe;
                    Comprobante.Conceptos[i].ClaveProdServ      = concepto[i].ClaveProdServ =="1010101"?"01010101": concepto[i].ClaveProdServ;
                    Comprobante.Conceptos[i].Descuento          = Math.Truncate(concepto[i].Descuento * 1000000 / 1000000);
                    if (concepto[i].Descuento > 0)
                    {
                        Comprobante.Conceptos[i].Descuento = Comprobante.Conceptos[i].Importe;
                    }

                    Comprobante.Conceptos[i].DescuentoSpecified = true;
                    Comprobante.Conceptos[i].ObjetoImp=concepto[i].ObjetoImp;


                    Comprobante.Conceptos[i].Impuestos              = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestos();
                    Comprobante.Conceptos[i].Impuestos.Traslados    = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado[2];
                    Comprobante.Conceptos[i].Impuestos.Traslados[0] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                    Comprobante.Conceptos[i].Impuestos.Traslados[1] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();

                   

                    for (int j = 0; j < concepto[i].Impuestos.Length; j++)
                    {
                       
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Impuesto            = concepto[i].Impuestos[j].Impuesto;
                        if (!concepto[i].Impuestos[j].cuota)
                        {
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].TipoFactor = "Tasa";
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].Importe = Redondeo(concepto[i].Impuestos[j].Importe);
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuota = concepto[i].Impuestos[j].TasaOCuota;
                        }

                        else
                        {
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].TipoFactor = "Cuota";
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].Importe = Redondeo(concepto[i].Impuestos[j].Importe);
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuota = concepto[i].Impuestos[j].TasaOCuota;
                        }
                        //Comprobante.Conceptos[i].Impuestos.Traslados[j].Importe             = Redondeo(concepto[i].Impuestos[j].Importe);
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].ImporteSpecified    = true;
                        //Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuota          = concepto[i].Impuestos[j].TasaOCuota;
                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuotaSpecified = true;


                        if (concepto[i].Impuestos[j].Impuesto == "002")
                        {
                            if (concepto[i].BaseIVA != 0) { 
                            Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Redondeo(concepto[i].BaseIVA );
                            }
                            else
                            {
                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = concepto[i].Importe;
                            }
                            SumIVA = SumIVA + concepto[i].Impuestos[j].Importe;

                            if (!iva.Contains(concepto[i].Impuestos[j].TasaOCuota))
                            {
                                iva.Push(concepto[i].Impuestos[j].TasaOCuota);
                            }
                        }
                        else
                        {

                            if (!concepto[i].Impuestos[j].cuota)
                            {

                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Redondeo(concepto[i].Importe);
                                SumIEPS = SumIEPS + concepto[i].Impuestos[j].Importe;

                                if (!ieps.Contains(concepto[i].Impuestos[j].TasaOCuota))
                                {
                                    ieps.Push(concepto[i].Impuestos[j].TasaOCuota);
                                }

                            }
                            else
                            {
                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Redondeo(concepto[i].Cantidad);
                                SumIEPS = SumIEPS + concepto[i].Impuestos[j].Importe;

                                if (!iepsCuota.Contains(concepto[i].Impuestos[j].TasaOCuota))
                                {
                                    iepsCuota.Push(concepto[i].Impuestos[j].TasaOCuota);
                                }
                            }
                        }


                    }
                }

                int TotIVA  = iva.Count;
                int TotIEPS = ieps.Count;
                int TotIEPSCuota = iepsCuota.Count;
                int TotImp  = TotIVA + TotIEPS+TotIEPSCuota;
                int band    = 0;

                //Llenamos el total de impuestos por tipo
                Comprobante.Impuestos           = new Profact.TimbraCFDI40.ComprobanteImpuestos();
                Comprobante.Impuestos.Traslados = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado[TotImp];

                for (int x = 0; x < TotIVA; x++)
                {
                    Comprobante.Impuestos.Traslados[band]            = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto   = "002";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = iva.Pop().ToString();
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Importe    = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                }

                for (int x = 0; x < TotIEPS; x++)
                {
                    Comprobante.Impuestos.Traslados[band]            = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto   = "003";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = ieps.Pop().ToString();
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Importe    = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                }

                for (int x = 0; x < TotIEPSCuota; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Cuota";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = iepsCuota.Pop().ToString();
                    Comprobante.Impuestos.Traslados[band].TasaOCuotaSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].ImporteSpecified = true;
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                }


                for (int i = 0; i < TotImp; i++)
                {
                    for (int j = 0; j < concepto.Length; j++)
                    {
                        for (int k = 0; k < concepto[j].Impuestos.Length; k++)
                        {
                            if (Comprobante.Impuestos.Traslados[i].Impuesto == concepto[j].Impuestos[k].Impuesto &&
                                Comprobante.Impuestos.Traslados[i].TasaOCuota == concepto[j].Impuestos[k].TasaOCuota)
                            {
                                Comprobante.Impuestos.Traslados[i].Importe = Redondeo(Comprobante.Impuestos.Traslados[i].Importe + concepto[j].Impuestos[k].Importe);
                                //Comprobante.Impuestos.Traslados[i].TasaOCuota =  concepto[j].Impuestos[k].TasaOCuota;
                                //Comprobante.Impuestos.Traslados[i].TasaOCuotaSpecified = true;
                                Comprobante.Impuestos.Traslados[i].Base = Comprobante.Impuestos.Traslados[i].Base + (Redondeo(concepto[j].Impuestos[k].Base));
                                if(concepto[j].Impuestos[k].TasaOCuota == "0.800000")
                                {
                                    tb = tb + Redondeo(concepto[j].Impuestos[k].Base);
                                }
                                ti = ti + Redondeo(concepto[j].Impuestos[k].Importe);
                                //Comprobante.Impuestos.Traslados[i].Importe = Redondeo(concepto[j].Impuestos[k].Importe);
                                //Comprobante.Impuestos.Traslados[i].ImporteSpecified = true;



                            }
                        }
                    }
                }



                band = 0;
                for (int x = 0; x < TotIVA; x++)
                {
                   
                    Comprobante.Impuestos.Traslados[band].Base = Redondeo(Comprobante.Impuestos.Traslados[band].Base);

                    band++;
                }

                for (int x = 0; x < TotIEPS; x++)
                {
                    
                    Comprobante.Impuestos.Traslados[band].Base = Redondeo(Comprobante.Impuestos.Traslados[band].Base);

                band++;
                }


                for (int x = 0; x < TotIEPSCuota; x++)
                {

                    Comprobante.Impuestos.Traslados[band].Base = Redondeo(Comprobante.Impuestos.Traslados[band].Base);

                    band++;
                }

                //Llenamos la suma del total de impuestos
                Comprobante.Impuestos.TotalImpuestosTrasladados          = Redondeo(ti);
                Comprobante.Impuestos.TotalImpuestosTrasladadosSpecified = true;

                Comprobante.Total = Comprobante.SubTotal + Comprobante.Impuestos.TotalImpuestosTrasladados - Comprobante.Descuento;



                //StreamWriter MyFile = new StreamWriter(@"C:\Datos\XML" + DateTime.Now.Second + ".xml");

                //XmlSerializer Serializer = new XmlSerializer(typeof(Profact.TimbraCFDI40.Comprobante));
                //Serializer.Serialize(MyFile, Comprobante);

                //MyFile.Close();

                //    Timbramos el CFDI por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;
                resultadoTimbre = conector.TimbraCFDI(Comprobante);

                //    Verificamos el resultado

                if (resultadoTimbre.Exitoso)
                {
                  //  Obtenemos los datos del timbrado
                    string folioFiscal = resultadoTimbre.FolioUUID;
                    string noCertificado = resultadoTimbre.No_Certificado;
                    string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;
                    string fechaCert = resultadoTimbre.FechaCertificacion;
                    string selloCFDI = resultadoTimbre.SelloCFDI;
                    string selloSAT = resultadoTimbre.SelloSAT;
                    string cadena = resultadoTimbre.CadenaTimbre;


                  //  Variables para guardado
                    string error = "";
                    string ruta = "C:\\Sinfonia\\Facturas\\";
                    string xml = ruta + resultadoTimbre.FolioUUID + ".xml";
                    string pdf = ruta + resultadoTimbre.FolioUUID + ".pdf";
                    string qr = "..\\Facturas\\" + resultadoTimbre.FolioUUID + ".jpg";
                    string cor = config.Correo(receptor.Correo);
                    int longCor = cor.Length;

                 // Guardamos xml cfdi
                    if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el xml";
                    }

                  // Guardamos el código bidimensional
                    if (!resultadoTimbre.GuardaCodigoBidimensional(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el código bidimensional";
                    }




                   // Generamos el archivo pdf
                    try
                    {
                        //if (!genPDF.GenerarPDF(pdf, xml, qr, comprobante.UsoCFDINom, comprobante.FormaPagoNom, "factura", ""))
                        //{
                        //    error = ", ocurrio un error al generar el pdf";
                        //    pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                        //}
                        if (!genPDF.GenerarPDFiText(pdf, xml, qr, comprobante.UsoCFDINom, comprobante.FormaPagoNom, "factura", ""))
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

                 //   Guardamos los datos de facturacion
                    if (!guardar_factura(folioFiscal, Comprobante.SubTotal, SumIVA, SumIEPS, Comprobante.Descuento, Comprobante.Total))
                    {
                        error = ", no se guardaron los datos de facturación";
                    }

                    //Aquía ctualiza la tabla facturas por cancelar
                    if (aceptoTicket && id_cons != 0)
                    {
                        FacturacionGlobalAsync objFact = new FacturacionGlobalAsync(id_cons);

                        Thread hilo = new Thread(objFact.facturarGlobal);
                        hilo.Start();

                    }


                  //  Enviamos el correo con los resultados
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
                    comprobante = new DatosFacturacion.Comprobante();
                }
                else
                {
                    if (ldc.ThreadState == ThreadState.Unstarted)
                    {
                        ldc.Start();
                    }

                    MessageBox.Show(resultadoTimbre.Descripcion + " " + resultadoTimbre.Detalle, "Error De Timbrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    comprobante = new DatosFacturacion.Comprobante();
                }
            }
            catch (Exception ex)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde" + ex.Message, "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        public Boolean guardar_factura(string ff,decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "INSERT INTO facturacion(folio_fiscal,fecha_generado,subtotal,iva,ieps,descuento,total,id_cliente,id_usuario,id_uso_cfdi) " +
                             "VALUES('"+ff+"',GETDATE(),"+sub+","+niva+","+nieps+","+descu+","+tot+","+receptor.IdCliente+","+id_sesion+","+ comprobante.IDUsoCFDI + "); SELECT @@IDENTITY;";

                bd.Conectar();
                bd.Begin();
                bd.Command(sql);

                int id_facturacion = bd.Transaccion(sql);
                int TotIDMA        = idma.Count;

                for (int x = 0; x < TotIDMA; x++)
                {
                    string id = idma.Pop().ToString();
                    sql       = "UPDATE movimiento_almacen SET id_facturacion = " + id_facturacion + ", id_consolidacion=null WHERE id_movimiento_almacen = "+id+"; SELECT @@ROWCOUNT;";

                    bd.Command(sql);

                    int rows = bd.Transaccion(sql);
                }

                bd.Commit();
                bd.Cerrar();

                return true;
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }

        public decimal Redondeo(decimal val)
        {
            decimal x = Math.Truncate(val * 100) / 100;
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

        private void FacturarVenta4_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Hide();
            this.Parent = null;
            e.Cancel = true;
        }
    }
}