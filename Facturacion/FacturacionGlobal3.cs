using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Threading;
using Core.Modelos;
using Profact.TimbraCFDI33;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using System.Linq;
using static Facturacion.DatosFacturacion;
using System.Data;

namespace Facturacion
{
    public partial class FacturacionGlobal3 : Form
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


        List<suc> sucursales=    new List<suc>();
        List<int> meses=new List<int>();

        int mes;

        public FacturacionGlobal3()
        {
            InitializeComponent();
            actualizar_totales();
            Datos_Facturacion();
        }

        private void Limpiar_Todo()
        {
            dgwArt.Rows.Clear();
            limpiar_totales();

            comprobante = new DatosFacturacion.Comprobante();
            concepto    = new DatosFacturacion.Concepto[1];
        }

        private void FacturacionGlobal_Load(object sender, EventArgs e)
        {
            var bmp      = new Bitmap(Facturacion.Properties.Resources.sinfonia);
            this.Icon    = Icon.FromHandle(bmp.GetHicon());
            //dtpFec.Value = DateTime.Now;

            llenarListaSucursales();
        }

        private void llenarListaSucursales()
        {
            sucursales = new List<suc>();

            suc obj = new suc();







            ////obj = new suc();
            ////obj.Nombre = "PV_CAQUERETARO180122";
            ////obj.numero = 576;
            ////sucursales.Add(obj);


            ////obj = new suc();
            ////obj.Nombre = "PV_CHAVARRIA";
            ////obj.numero = 10;
            ////sucursales.Add(obj);

            ////obj = new suc();
            ////obj.Nombre = "PV_CORPORATIVO";
            ////obj.numero = 10;
            //sucursales.Add(obj);





















            //obj = new suc();
            //obj.Nombre = "PV_SAUCILLO";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SAUCILLO2";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TECAMAC2";
            //obj.numero = 552;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TEPEJIC";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TEXCOCO";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "pv_tlahuac";
            //obj.numero = 430;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TLAPACOYA";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TLAXCALA";
            //obj.numero = 347;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TULA";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_TULYEHUALCO";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_VIAMORELOS";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_XALOSTOC";
            //obj.numero = 433;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_ZARAGOZA";
            //obj.numero = 10;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_ZUMPANGO";
            //obj.numero = 10;
            //sucursales.Add(obj);


            //////////////////////////////////////////////////////////

            //obj = new suc();
            //obj.Nombre = "PV_NEZAMEX";
            //obj.numero = 158;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_ECATEPEC";
            //obj.numero = 58;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CUAUTLA";
            //obj.numero = 84;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CHALCO";
            //obj.numero = 177;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_HUIXTOCO";
            //obj.numero = 247;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_AYOTLA";
            //obj.numero = 50;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_GALEANA";
            //obj.numero = 368;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CHAPINGO2";
            //obj.numero = 71;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANJOSE2";
            //obj.numero = 92;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANJUAN";
            //obj.numero = 29;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_PACHUCA";
            //obj.numero = 65;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_PUEBLA";
            //obj.numero = 43;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_JUAREZTEX";
            //obj.numero = 61;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CHOLULA";
            //obj.numero = 39;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_QUERETARO";
            //obj.numero = 88;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANMARTIN";
            //obj.numero = 81;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_APIZACO";
            //obj.numero = 71;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CAYETANO";
            //obj.numero = 28;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_MIXQUIAHUALA";
            //obj.numero = 127;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_HUICHAPAN";
            //obj.numero = 73;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANTALUCIA";
            //obj.numero = 20;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_CALPULALPAN";
            //obj.numero = 49;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_NATIVITAS";
            //obj.numero = 48;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_JARDINES";
            //obj.numero = 41;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_HUIXCOLOTLA";
            //obj.numero = 70;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANTAFE";
            //obj.numero = 55;
            //sucursales.Add(obj);
            obj = new suc();
            obj.Nombre = "PV_ACTOPAN";
            obj.numero = 82;
            sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_SANMATEO";
            //obj.numero = 51;
            //sucursales.Add(obj);
            obj = new suc();
            obj.Nombre = "PV_AMEALCO";
            obj.numero = 56;
            sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_HUAMANTLA";
            //obj.numero = 58;
            //sucursales.Add(obj);
            //obj = new suc();
            //obj.Nombre = "PV_AQUILES";
            //obj.numero = 54;
            //sucursales.Add(obj);


            ////mes = 1;

            meses = new List<int>();

            meses.Add(1);
            meses.Add(2);
            meses.Add(3);
            meses.Add(4);
            meses.Add(5);
            meses.Add(6);
            meses.Add(7);
            meses.Add(8);
            meses.Add(9);
            meses.Add(10);
            meses.Add(11);
            meses.Add(12);


            comboBox1.DataSource= meses;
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
                //dgwArt.Rows.Clear();
                //limpiar_totales();

                string mes = comboBox1.Text;

                //DateTime val = dtpFec.Value;
                //string fec   = val.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

                //if (fec.Length > 0)
                //{
                    Consolidar_Ventas(mes);
                //}
                //else
                //{
                //    MessageBox.Show("Seleccioné una fecha válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            }
        }

        private Boolean VerificarCajas()
        {
            //try
            //{
            //    DateTime val = dtpFec.Value;
            //    string fec = val.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);

            //    Conexion.SqlServer bd = new Conexion.SqlServer();
            //    Stack cajas           = new Stack(); ;
            //    string sql            = "SELECT no_caja FROM caja WHERE habilitada=1 AND id_sucursal="+id_sucursal+";";

            //    bd.Conectar();

            //    SqlDataReader dr = bd.consulta_sql(sql);

            //    while (dr.Read())
            //    {
            //        cajas.Push(dr[0].ToString());
            //    }

            //    bd.Cerrar();

            //    if (cajas.Count > 0)
            //    {
            //        if (val < DateTime.Now)
            //        {
            //            return true;
            //        }
            //        else
            //        {
            //            string msg = "Las siguientes cajas se encuentran abiertas:";

            //            for (int i = 0; i < cajas.Count; i++)
            //            {
            //                msg = msg + "\n " + cajas.Pop().ToString();
            //            }

            //            MessageBox.Show(msg, "Error De Consolidación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //            return false;
            //        }
                    
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("No se verificó el estado de las cajas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            //}
        }

        private void Consolidar_Ventas(string fecha)
        {
            Loader loader = new Loader();
            Thread lda    = new Thread(loader.Abrir);
            Thread ldc    = new Thread(loader.Cerrar);
            dgwArt.DataSource = null;

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                mes = Convert.ToInt32(fecha);

                Conexionn.SqlServer bd = new Conexionn.SqlServer();

                llenarListaSucursales();

                foreach (suc item in sucursales)
                {
                    try { 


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
                        // string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";

                        string sql = "SELECT top("+item.numero+") FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',1 AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'EFECTIVO' AS 'Forma Pago',  '01' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo      where  id_movimiento_almacen_tipo  in(11,9)  AND Month(CONVERT(date, ma.fecha_registro))="+mes+" and Year(CONVERT(date, ma.fecha_registro))=2022  ORDER BY ma.fecha_registro ASC; ";

                        //string sql = "SELECT  FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',ma.id_sucursal AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'EFECTIVO' AS 'Forma Pago',  '01' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo      where  id_movimiento_almacen_tipo  in(11,9)  AND Month(CONVERT(date, ma.fecha_registro))=" + mes + " and Year(CONVERT(date, ma.fecha_registro))=2022  ORDER BY ma.fecha_registro ASC; ";
                        // solo lel ticket deseado  //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4), mad.cantidad * (CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'TRANSFERENCIAS ELECTRONICA DE FONDOS' AS 'Forma Pago',  '03' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen   WHERE ma.folio = 'v23200010858' group by ma.fecha_registro,ma.folio,mad.consecutivo,art.clave,art.desc_mayoreo,mad.cantidad,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,mad.iva,mad.ieps,mad.id_movimiento_almacen_detalle,mad.importe,art.clave_sat,mad.descuento,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen ORDER BY ma.folio ASC;";
                        bd.Conectar(item.Nombre);

                    SqlDataReader dr = bd.consulta_sql(sql);

                    if (dr.HasRows)
                    {
                        while (dr.Read())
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
                                dr[23].ToString()
                            );

                            ta = ta + 1;
                            tu = tu + decimal.Parse(dr[5].ToString());
                            de = de + decimal.Parse(dr[16].ToString());
                            st = st + decimal.Parse(dr[9].ToString());
                            iva = iva + decimal.Parse(dr[11].ToString());
                            ieps = ieps + decimal.Parse(dr[13].ToString());
                            tl = tl + decimal.Parse(dr[14].ToString());
                        }

                        bd.Cerrar();
                        Total_Movimientos(fecha);
                        actualizar_totales();

                        if (ldc.ThreadState == ThreadState.Unstarted)
                        {
                            ldc.Start();
                        }
                    }
                    else
                    {
                        if (ldc.ThreadState == ThreadState.Unstarted)
                        {
                            ldc.Start();
                        }

                        //MessageBox.Show("No se encontró ventas para consolidar: " + item, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }catch(Exception ee)
            {

            }

                    }

            }
            catch (Exception)
            {
                if (ldc.ThreadState == ThreadState.Unstarted)
                {
                    ldc.Start();
                }

                MessageBox.Show("Error al consolidar ventas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            //dtpFec.Value = DateTime.Now;
        }

        private void Total_Movimientos(string fecha)
        {
            //try
            //{
            //    Conexion.SqlServer bd = new Conexion.SqlServer();

            //    string sql = "SELECT COUNT(folio) FROM movimiento_almacen WHERE id_movimiento_almacen_tipo=18 AND " +
            //                 "(id_facturacion IS NULL OR id_facturacion = '') AND(id_consolidacion IS NULL OR " +
            //                 "id_consolidacion = '') AND CONVERT(DATE, movimiento_almacen.fecha_registro) <= '" + fecha + "';";

            //    bd.Conectar();

            //    SqlDataReader dr = bd.consulta_sql(sql);

            //    while (dr.Read())
            //    {
            //        tm = (int)dr[0];
            //    }

            //    bd.Cerrar();
            //}
            //catch (Exception)
            //{
            //    MessageBox.Show("No se cargo el total de movimientos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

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
                    receptor.Nombre      = dr[1].ToString();
                    receptor.RazonSocial = dr[1].ToString();
                    receptor.Rfc         = dr[0].ToString();
                    receptor.Correo      = "sispro1@casavargas.com.mx";
                    receptor.Direccion   = "07300";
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
                    comprobante.UsoCFDI    = "G03";
                    comprobante.IDUsoCFDI  = "3";
                    comprobante.UsoCFDINom = "Gastos en general";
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
                    concepto[x].Descripcion = "Consumo interno";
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

                    concepto[x].Impuestos    = new DatosFacturacion.Impuestos[2];
                    concepto[x].Impuestos[0] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[1] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[0].Impuesto   = "002";
                    concepto[x].Impuestos[0].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIVA"].Value.ToString()));
                    concepto[x].Impuestos[0].Importe = concepto[x].BaseIVA * decimal.Parse(concepto[x].Impuestos[0].TasaOCuota); //decimal.Parse(row.Cells["CIVA"].Value.ToString().Remove(0, 1));
                    concepto[x].Impuestos[1].Impuesto   = "003";
                    concepto[x].Impuestos[1].TasaOCuota = CerosDecimal(decimal.Parse(row.Cells["TIEPS"].Value.ToString()));
                    concepto[x].Impuestos[1].Importe    = concepto[x].Importe * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);//decimal.Parse(row.Cells["CIEPS"].Value.ToString().Remove(0, 1));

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
                Profact.TimbraCFDI33.Comprobante Comprobante = new Profact.TimbraCFDI33.Comprobante();

                //Llenamos datos del comprobante
                //TIPO DE COMPROBANTE 
                //Ingreso: Factura 1, Rec honorarios 4, rec de arrendamiento 5, Rec donativos 7, Nota de cargo 3
                //Egreso: Nota de credito 2
                //Traslado: Carta porte  6
                Comprobante.Serie               = "CONSUMO";
                Comprobante.Folio               = mes.ToString();
                Comprobante.Version             = "3.3";
                Comprobante.Fecha               = DateTime.Now;
                Comprobante.FormaPago           = "17";
                Comprobante.FormaPagoSpecified  = true;
                Comprobante.MetodoPago          = "PUE";
                Comprobante.MetodoPagoSpecified = true;
                Comprobante.TipoDeComprobante   = "1";
                Comprobante.Total = 0;// comprobante.Total;
                Comprobante.SubTotal = 0;// comprobante.SubTotal;
                Comprobante.Descuento           = Redondeo(comprobante.Descuento);
                Comprobante.DescuentoSpecified  = true;
                Comprobante.LugarExpedicion = "07300";
                //Comprobante.LugarExpedicion     = "74325"; //comprobante.LugarExpedicion;
                Comprobante.CondicionesDePago   = "Condiciones de Pago";
                Comprobante.Moneda              = "MXN";
                Comprobante.TipoDeComprobante   = "I";
                Comprobante.TipoCambio          = 1;
                Comprobante.TipoCambioSpecified = true;

                //Llenamos datos del emisor
                //if (config.Conector())
                //{
                    //Datos del emisor productivo
                    Comprobante.Emisor = new Profact.TimbraCFDI33.ComprobanteEmisor();
                    Comprobante.Emisor.Rfc = emisor.Rfc;
                    Comprobante.Emisor.Nombre = emisor.Nombre;
                    Comprobante.Emisor.RegimenFiscal = emisor.RegimenFiscal;
                //}
                //else
                //{
                //    //Datos del emisor de prueba
                //    Comprobante.Emisor = new Profact.TimbraCFDI33.ComprobanteEmisor();
                //    Comprobante.Emisor.Rfc = "IVD920810GU2";
                //    Comprobante.Emisor.Nombre = "INNOVACION VALOR Y DESARROLLO";
                //    Comprobante.Emisor.RegimenFiscal = "601";
                //}


                //Llena datos del receptor
                Comprobante.Receptor         = new Profact.TimbraCFDI33.ComprobanteReceptor();
                Comprobante.Receptor.Rfc     = receptor.Rfc;
                Comprobante.Receptor.Nombre  = receptor.RazonSocial;
                Comprobante.Receptor.UsoCFDI = comprobante.UsoCFDI;
                // aqui receptor deseado Comprobante.Receptor.Rfc = "CFE090511JX0";
                //Comprobante.Receptor.Nombre = "COMERCIALIZADORA FERRAZZI SA DE CV";
                //Comprobante.Receptor.UsoCFDI = "G03";


                //Llenamos los conceptos

                List<int> listaMovimientosAlmacen = new List<int>();

                List<impuestoTotal> listIpuestos = new List<impuestoTotal>();

                //listaMovimientosAlmacen = (List<int>)concepto.Select(con => con.idma).Distinct();

                listaMovimientosAlmacen = (from con in concepto
                                           select con.idma).Distinct().ToList();

                Comprobante.Conceptos = new Profact.TimbraCFDI33.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                // Comprobante.Conceptos = new Profact.TimbraCFDI33.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                List<string> listaTasaIvaGlobal = new List<string>();
                List<string> listaTasaIEPSGlobal = new List<string>();

                /*Modif*/


                int cont = 0;
                int totImpuestos = 0;
                int totIVAS = 0;
                int totIEPS = 0;

                List<string> listaTasaIva = new List<string>();
                List<string> listaTasaIEPS = new List<string>();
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



                    Comprobante.Conceptos[cont] = new Profact.TimbraCFDI33.ComprobanteConcepto();
                    Comprobante.Conceptos[cont].NoIdentificacion = conceptoGeneral.NoIdentificacion;
                    Comprobante.Conceptos[cont].Cantidad = Math.Truncate(conceptoGeneral.Cantidad * 100) / 100;
                    Comprobante.Conceptos[cont].Unidad = conceptoGeneral.Unidad;
                    Comprobante.Conceptos[cont].ClaveUnidad = conceptoGeneral.ClaveUnidad;
                    Comprobante.Conceptos[cont].Descripcion = conceptoGeneral.Descripcion;
                    Comprobante.Conceptos[cont].ValorUnitario = Math.Truncate(ValorUnitario * 10000) / 10000;
                    Comprobante.Conceptos[cont].Importe = Math.Truncate((conceptoGeneral.Cantidad * Comprobante.Conceptos[cont].ValorUnitario) * 10000) / 10000;//  Math.Truncate(concepto[i].Importe * 100) /100  ;
                    Comprobante.SubTotal += Comprobante.Conceptos[cont].Importe;
                    Comprobante.Conceptos[cont].ClaveProdServ = conceptoGeneral.ClaveProdServ;
                    Comprobante.Conceptos[cont].Descuento = Math.Truncate(descuentoPorVenta * 10000) / 10000;
                    Comprobante.Conceptos[cont].DescuentoSpecified = true;

                   
                    


                   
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
                                    where con.Impuestos[1].Impuesto == "003"
                                    select con.Impuestos[1].TasaOCuota).Distinct().ToList();

                    foreach (string obj in listaTasaIEPS)
                    {
                        if (!listaTasaIEPSGlobal.Contains(obj))
                        {
                            listaTasaIEPSGlobal.Add(obj);
                        }
                    }

                    totImpuestos = (listaTasaIva.Count + listaTasaIEPS.Count);
                    totIVAS = listaTasaIva.Count;
                    Comprobante.Conceptos[cont].Impuestos = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestos();
                    Comprobante.Conceptos[cont].Impuestos.Traslados = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado[totImpuestos];
                    
                   

                    for (int j = 0; j < totImpuestos; j++)
                    {
                       

                        foreach(string tasa in listaTasaIva)
                        {
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();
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
                            



                                Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "003";
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";

                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;




                                decimal importeImpuesto = (from con in listaConceptosVenta
                                                           where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                                           select con.Impuestos[1].Importe).Sum();

                                decimal sumabaseIva = (from con in listaConceptosVenta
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






                        
                    }
                    cont++;
                }

                
                /*MODIF*/



                /*

                
                Comprobante.SubTotal = 0;


               



                

                                for (int i = 0; i < concepto.Length; i++)
                                {
                                    Comprobante.Conceptos[i] = new Profact.TimbraCFDI33.ComprobanteConcepto();
                                    Comprobante.Conceptos[i].NoIdentificacion = concepto[i].NoIdentificacion;
                                    Comprobante.Conceptos[i].Cantidad = Math.Truncate(concepto[i].Cantidad*100)/100;
                                    Comprobante.Conceptos[i].Unidad = concepto[i].Unidad;
                                    Comprobante.Conceptos[i].ClaveUnidad = concepto[i].ClaveUnidad;
                                    Comprobante.Conceptos[i].Descripcion = concepto[i].Descripcion;
                                    Comprobante.Conceptos[i].ValorUnitario =  Math.Truncate(concepto[i].ValorUnitario *10000)/10000;
                                    Comprobante.Conceptos[i].Importe =Math.Truncate(( Comprobante.Conceptos[i].Cantidad * Comprobante.Conceptos[i].ValorUnitario)*10000)/10000;//  Math.Truncate(concepto[i].Importe * 100) /100  ;
                                    Comprobante.SubTotal += Comprobante.Conceptos[i].Importe;
                                    Comprobante.Conceptos[i].ClaveProdServ = concepto[i].ClaveProdServ;
                                    Comprobante.Conceptos[i].Descuento = Math.Truncate(concepto[i].Descuento*10000)/10000;
                                    Comprobante.Conceptos[i].DescuentoSpecified = true;

                                    Comprobante.Conceptos[i].Impuestos = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestos();
                                    Comprobante.Conceptos[i].Impuestos.Traslados = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado[2];
                                    Comprobante.Conceptos[i].Impuestos.Traslados[0] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();
                                    Comprobante.Conceptos[i].Impuestos.Traslados[1] = new Profact.TimbraCFDI33.ComprobanteConceptoImpuestosTraslado();

                                    for (int j = 0; j < concepto[i].Impuestos.Length; j++)
                                    {

                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Impuesto = concepto[i].Impuestos[j].Impuesto;
                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TipoFactor = "Tasa";
                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].Importe = Math.Truncate(concepto[i].Impuestos[j].Importe * 10000) /10000; 
                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].ImporteSpecified = true;
                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuota = concepto[i].Impuestos[j].TasaOCuota;
                                        Comprobante.Conceptos[i].Impuestos.Traslados[j].TasaOCuotaSpecified = true;


                                        if (concepto[i].Impuestos[j].Impuesto == "002")
                                        {
                                            if (concepto[i].BaseIVA != 0)
                                            {
                                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Math.Truncate(concepto[i].BaseIVA*10000)/10000;
                                            }
                                            else
                                            {
                                                Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Math.Truncate(concepto[i].Importe*10000)/10000;
                                            }
                                            SumIVA = SumIVA + Math.Truncate(concepto[i].Impuestos[j].Importe*10000)/10000;

                                            if (!iva.Contains(concepto[i].Impuestos[j].TasaOCuota))
                                            {
                                                iva.Push(concepto[i].Impuestos[j].TasaOCuota);
                                            }
                                        }
                                        else
                                        {
                                            Comprobante.Conceptos[i].Impuestos.Traslados[j].Base = Math.Truncate(concepto[i].Importe*10000)/10000;
                                            SumIEPS = SumIEPS + Math.Truncate(concepto[i].Impuestos[j].Importe*10000)/10000;

                                            if (!ieps.Contains(concepto[i].Impuestos[j].TasaOCuota))
                                            {
                                                ieps.Push(concepto[i].Impuestos[j].TasaOCuota);
                                            }
                                        }


                                    }
                                }

                                */



                                int TotIVA = iva.Count;
                                int TotIEPS = ieps.Count;
                                int TotImp = TotIVA + TotIEPS;
                                int band = 0;
                
                                //Llenamos el total de impuestos por tipo
                                Comprobante.Impuestos = new Profact.TimbraCFDI33.ComprobanteImpuestos();
                                Comprobante.Impuestos.Traslados = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado[listaTasaIvaGlobal.Count+ listaTasaIEPSGlobal.Count];

                                for (int x = 0; x < listaTasaIvaGlobal.Count; x++)
                                {
                                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado();
                                    Comprobante.Impuestos.Traslados[band].Impuesto = "002";
                                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIvaGlobal[x];
                                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                                          

                                    band++;
                                }


                                for (int x = 0; x < listaTasaIEPSGlobal.Count; x++)
                                {
                                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI33.ComprobanteImpuestosTraslado();
                                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIEPSGlobal[x];
                                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");

                                    band++;
                                }

                                for (int i = 0; i < (listaTasaIvaGlobal.Count + listaTasaIEPSGlobal.Count); i++)
                                {
                                    for (int j = 0; j < Comprobante.Conceptos.Length;  j++)
                                    {

                        try {

                            for (int k = 0; k < Comprobante.Conceptos[j].Impuestos.Traslados.Length; k++)
                            {
                                if (Comprobante.Impuestos.Traslados[i].Impuesto == Comprobante.Conceptos[j].Impuestos.Traslados[k].Impuesto &&
                                    Comprobante.Impuestos.Traslados[i].TasaOCuota == Comprobante.Conceptos[j].Impuestos.Traslados[k].TasaOCuota)
                                {
                                    Comprobante.Impuestos.Traslados[i].Importe += Math.Truncate(Comprobante.Conceptos[j].Impuestos.Traslados[k].Importe * 10000) / 10000;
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



                                
                //Llenamos la suma del total de impuestos
                Comprobante.Impuestos.TotalImpuestosTrasladados = Math.Round(ti,2);
                Comprobante.Impuestos.TotalImpuestosTrasladadosSpecified = true;
                Comprobante.SubTotal = Math.Round(Comprobante.SubTotal,2,MidpointRounding.AwayFromZero);

                Comprobante.Total = Comprobante.SubTotal + Comprobante.Impuestos.TotalImpuestosTrasladados - Comprobante.Descuento;

                //StreamWriter MyFile = new StreamWriter(@"D:\XML"+DateTime.Now.Day+".xml");

                //XmlSerializer Serializer = new XmlSerializer(typeof(Profact.TimbraCFDI33.Comprobante));
                //Serializer.Serialize(MyFile, Comprobante);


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
                    //if (!guardar_factura(folioFiscal, Comprobante.SubTotal, SumIVA, SumIEPS, Comprobante.Descuento, Comprobante.Total))
                    //{
                    //    error = ", no se guardaron los datos de facturación";
                    //}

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

        public partial class impuestoTotal
        {

            public string tipoImpuesto { get; set; }
            public string tasaocuota { get; set; }
        }

        private Boolean guardar_factura(string ff, decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot)
        {
            Conexion.SqlServer bd   = new Conexion.SqlServer();
            DateTime val            = DateTime.Now;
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
    }

    internal class suc
    {
        public string Nombre { get; set; }
        public int numero { get; set; }

    }

}