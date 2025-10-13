using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.Impresiones
{
    public partial class Transferencias : Form
    {
        private int idMA                        = 0;
        private string sql                      = "";
        private DatosTransferencias.Datos datos = new DatosTransferencias.Datos();
        private DatosTransferencias.Articulos[] articulos;
        private DatosTransferencias.Totales[] totales;
        private bool esPremovimiento;

        public Transferencias(int idMA, bool _esPremovimiento)
        {
            this.idMA = idMA;
            this.esPremovimiento = _esPremovimiento;
            InitializeComponent();
        }

        private void Transferencias_Load(object sender, EventArgs e)
        {
            if (esPremovimiento)
            {
                this.rvReporte.LocalReport.ReportEmbeddedResource = "WindowsForms.Impresiones.Pretransferencias.rdlc";
            }
            else
            {
                this.rvReporte.LocalReport.ReportEmbeddedResource = "WindowsForms.Impresiones.Transferencias.rdlc";
            }
            var bmp = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            getDatosTransferencia();



            DatosBindingSource.DataSource = datos;
            ArticulosBindingSource.DataSource = articulos;
            TotalesBindingSource.DataSource = totales;

            rvReporte.SetDisplayMode(DisplayMode.PrintLayout);

            rvReporte.ZoomMode = ZoomMode.Percent;
            rvReporte.ZoomPercent = 100;

            rvReporte.RefreshReport();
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

        public void getDatosTransferencia()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                SqlDataReader dr;
                int x = 0;

                bd.Conectar();

                //Datos De La Compra
                if (!esPremovimiento)
                {
                    sql = "SELECT ma.id_movimiento_almacen AS 'idma',CONCAT(suc.id_sucursal,' ',suc.nombre) AS 'Sucursal',CASE WHEN mat.es_entrada=1 THEN 'Entrada' ELSE 'Salida' END AS 'Tipo', " +
                          "FORMAT(fecha_registro, 'dd/MM/yyyy hh:mm tt') AS 'Fecha',alm.nombre AS 'Almacen',folio AS 'Folio',referencia AS 'Referencia', " +
                          "suco.nombre AS 'Origen',sucd.nombre AS 'Destino',dbo.fnCantidadConLetra(ma.total_neto) AS 'Total Letra',COUNT(*) AS 'Articulos', " +
                          "ISNULL(ISNULL(REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''), ''), '') AS 'Observaciones' " +
                          "FROM movimiento_almacen ma INNER JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo " +
                          "INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN almacen alm ON ma.id_almacen = alm.id_almacen " +
                          "INNER JOIN sucursal suc ON ma.id_sucursal = suc.id_sucursal INNER JOIN sucursal suco ON ma.id_sucursal_origen = suco.id_sucursal " +
                          "INNER JOIN sucursal sucd ON ma.id_sucursal_destino = sucd.id_sucursal WHERE mad.id_movimiento_almacen = " + idMA + " GROUP BY suc.id_sucursal,suc.nombre, " +
                          "ma.id_movimiento_almacen,fecha_registro,mat.es_entrada,folio,observaciones,referencia,alm.nombre,suco.nombre,sucd.nombre,ma.subtotal, " +
                          "ma.descuento,ma.total_ieps,ma.total_iva,ma.total_neto;";

                }

                else
                {
                    sql = "SELECT ma.id_premovimiento_almacen AS 'idma',CONCAT(suc.id_sucursal,' ',suc.nombre) AS 'Sucursal',CASE WHEN mat.es_entrada=1 THEN 'Entrada' ELSE 'Salida' END AS 'Tipo', FORMAT(fecha_registro, 'dd/MM/yyyy hh:mm tt') AS 'Fecha',alm.nombre AS 'Almacen',folio AS 'Folio',referencia AS 'Referencia', suco.nombre AS 'Origen',sucd.nombre AS 'Destino',dbo.fnCantidadConLetra(ma.total_neto) AS 'Total Letra',COUNT(*) AS 'Articulos',ISNULL(ISNULL(REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), ''), ''), '') AS 'Observaciones' FROM premovimiento_almacen ma INNER JOIN movimiento_almacen_tipo mat ON ma.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo INNER JOIN premovimiento_almacen_detalle mad ON ma.id_premovimiento_almacen = mad.id_premovimiento_almacen INNER JOIN almacen alm ON ma.id_almacen = alm.id_almacen INNER JOIN sucursal suc ON ma.id_sucursal = suc.id_sucursal INNER JOIN sucursal suco ON ma.id_sucursal_origen = suco.id_sucursal INNER JOIN sucursal sucd ON ma.id_sucursal_destino = sucd.id_sucursal WHERE mad.id_premovimiento_almacen = " + idMA + " GROUP BY suc.id_sucursal,suc.nombre, ma.id_premovimiento_almacen,fecha_registro,mat.es_entrada,folio,observaciones,referencia,alm.nombre,suco.nombre,sucd.nombre,ma.subtotal, ma.descuento,ma.total_ieps,ma.total_iva,ma.total_neto";
                }

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    datos.idma   = dr[0].ToString();
                    datos.suc    = dr[1].ToString();
                    datos.tipo   = dr[2].ToString();
                    datos.fecha  = dr[3].ToString();
                    datos.alm    = dr[4].ToString();
                    datos.fol    = dr[5].ToString();
                    datos.refe   = dr[6].ToString();
                    datos.orig   = dr[7].ToString();
                    datos.dest   = dr[8].ToString();
                    datos.totLet = dr[9].ToString();
                    datos.totArt = dr[10].ToString();
                    datos.obs    = dr[11].ToString();
                }

                dr.Close();

                articulos = new DatosTransferencias.Articulos[int.Parse(datos.totArt)];

                //Articulos De La Compra
                if (!esPremovimiento)
                {
                    sql = "SELECT art.clave AS 'Clave',CONCAT(CONVERT(NUMERIC(10,2),ROUND(mad.cantidad/art.relacion_venta, 2)),' ',umc.descripcion) AS 'Cantidad Com', " +
                          "CONCAT(mad.cantidad, ' ', um.descripcion) AS 'Cantidad Ven',art.desc_mayoreo AS 'Descripcion',mad.costo_unitario AS 'Costo',mad.importe AS 'Importe' " +
                          "FROM movimiento_almacen_detalle mad INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN unidad_medida um ON " +
                          "mad.id_unidad_medida = um.id_unidad_medida INNER JOIN unidad_medida umc ON art.id_unidad_compra = umc.id_unidad_medida " +
                          "WHERE id_movimiento_almacen = " + idMA + " ORDER BY art.clave ASC";
                }
                else
                {
                    sql = "SELECT art.clave AS 'Clave',CONCAT(CONVERT(NUMERIC(10,2),ROUND(mad.cantidad/art.relacion_venta, 2)),' ',umc.descripcion) AS 'Cantidad Com', CONCAT(mad.cantidad, ' ', um.descripcion) AS 'Cantidad Ven',art.desc_mayoreo AS 'Descripcion',mad.costo_unitario AS 'Costo',mad.importe AS 'Importe' FROM premovimiento_almacen_detalle mad INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida INNER JOIN unidad_medida umc ON art.id_unidad_compra = umc.id_unidad_medida WHERE id_premovimiento_almacen = " + idMA + " ORDER BY art.clave ASC;";
                }

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    articulos[x]         = new DatosTransferencias.Articulos();
                    articulos[x].clave   = dr[0].ToString();
                    articulos[x].cantCom = dr[1].ToString();
                    articulos[x].cantVen = dr[2].ToString();
                    articulos[x].desc    = dr[3].ToString();
                    articulos[x].costo   = decimal.Parse(dr[4].ToString());
                    articulos[x].imp     = decimal.Parse(dr[5].ToString());

                    x++;
                }

                dr.Close();

                totales = new DatosTransferencias.Totales[5];

                //Totales De La Compra
                if (!esPremovimiento)
                {
                    sql = "SELECT ma.subtotal AS 'Subtotal',ma.descuento AS 'Descuento',ma.total_ieps AS 'IEPS', " +
                          "ma.total_iva AS 'IVA',ma.total_neto AS 'Total' FROM movimiento_almacen ma " +
                          "WHERE ma.id_movimiento_almacen = " + idMA;
                }
                else
                {
                    sql = "SELECT ma.subtotal AS 'Subtotal',ma.descuento AS 'Descuento',ma.total_ieps AS 'IEPS',ma.total_iva AS 'IVA',ma.total_neto AS 'Total' FROM premovimiento_almacen ma WHERE ma.id_premovimiento_almacen =" + idMA;
                }

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    totales[0]     = new DatosTransferencias.Totales();
                    totales[0].con = "Subtotal";
                    totales[0].imp = decimal.Parse(dr[0].ToString());
                    totales[1]     = new DatosTransferencias.Totales();
                    totales[1].con = "Descuento";
                    totales[1].imp = decimal.Parse(dr[1].ToString());
                    totales[2]     = new DatosTransferencias.Totales();
                    totales[2].con = "IEPS";
                    totales[2].imp = decimal.Parse(dr[2].ToString());
                    totales[3]     = new DatosTransferencias.Totales();
                    totales[3].con = "IVA";
                    totales[3].imp = decimal.Parse(dr[3].ToString());
                    totales[4]     = new DatosTransferencias.Totales();
                    totales[4].con = "Total";
                    totales[4].imp = decimal.Parse(dr[4].ToString());
                }

                dr.Close();
                bd.Cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}