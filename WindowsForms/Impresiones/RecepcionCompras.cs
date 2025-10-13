using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.Impresiones
{
    public partial class RecepcionCompras : Form
    {
        private int idMA = 0;
        private string sql = "";
        public DatosCompra.Datos datos = new DatosCompra.Datos();
        //public DatosCompra.Datos datosCompra = new DatosCompra.Datos();
        public DatosCompra.Articulos[] articulos;
        public DatosCompra.Totales[] totales;

        public RecepcionCompras(int idMA)
        {
            this.idMA = idMA;
            InitializeComponent();
        }

        private void RecepcionCompras_Load(object sender, EventArgs e)
        {
            var bmp = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());

            getDatosCompra();

            DatosBindingSource.DataSource = datos;
            ArticulosBindingSource.DataSource = articulos;
            TotalesBindingSource.DataSource = totales;

            // this.datosCompra = datos;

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

        public void getDatosCompra()
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();
                SqlDataReader dr;
                int x = 0;
                int y = 0;

                bd.Conectar();

                //Datos De La Compra
                sql = "SELECT Sucursal,Recepcion,Proveedor,RFC,Almacen,Folio_Fiscal,Factura,Fecha_Compra,Total_Letra,SUM(Total_Articulos) AS 'Total_Articulos',Observaciones,SUM(Cantidad) AS 'Cantidad' FROM ( " +
                       "SELECT CONCAT(suc.id_sucursal, ' SUCURSAL ', suc.nombre) AS 'Sucursal',CONCAT('RECEPCIÓN DE COMPRA NO. ', folio) AS 'Recepcion',CONCAT(prov.nombre, ' - ', prov.clave) AS 'Proveedor', " +
                       "rfc AS 'RFC',CONCAT(alm.clave, ' ', alm.nombre) AS 'Almacen',ma.folio_fiscal AS 'Folio_Fiscal',codigo_autorizacion AS 'Factura',FORMAT(ma.fecha_registro, 'dd/MM/yyyy HH:mm') AS 'Fecha_Compra', " +
                       "dbo.fnCantidadConLetra(total_neto) AS 'Total_Letra',COUNT(*) AS 'Total_Articulos',REPLACE(REPLACE(REPLACE(observaciones, CHAR(9), ''), CHAR(10), ''), CHAR(13), '') AS 'Observaciones', " +
                       "CONVERT(DECIMAL(20, 2), SUM(cantidad / art.relacion_venta)) AS 'Cantidad' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                       "INNER JOIN almacen alm ON mad.id_almacen = alm.id_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN proveedor prov ON ma.id_proveedor = prov.id_proveedor " +
                       "INNER JOIN datos_facturacion df ON prov.id_datos_facturacion = df.id_datos_facturacion INNER JOIN sucursal suc ON ma.id_sucursal = suc.id_sucursal WHERE ma.id_movimiento_almacen = " + idMA + " " +
                       "GROUP BY suc.id_sucursal,suc.nombre,folio, prov.nombre,prov.clave,rfc,ma.folio_fiscal,codigo_autorizacion,ma.fecha_registro,mad.es_mayoreo,total_neto,observaciones,alm.clave,alm.nombre) tbl " +
                       "GROUP BY Sucursal, Recepcion, Proveedor, RFC, Almacen, Folio_Fiscal, Factura, Fecha_Compra, Total_Letra, Observaciones";

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    datos.suc = dr[0].ToString();
                    datos.rec = dr[1].ToString();
                    datos.prov = dr[2].ToString();
                    datos.rfc = dr[3].ToString();
                    datos.alm = dr[4].ToString();
                    datos.fol = dr[5].ToString();
                    datos.fac = dr[6].ToString();
                    datos.fecha = dr[7].ToString();
                    datos.totLet = dr[8].ToString();
                    datos.totArt = dr[9].ToString();
                    datos.obs = dr[10].ToString();
                    datos.cant = Convert.ToDecimal(dr[11].ToString());
                }

                dr.Close();

                articulos = new DatosCompra.Articulos[int.Parse(datos.totArt)];

                //Articulos De La Compra
                //sql = "SELECT Clave,Cantidad,Unidad_Medida,Descripcion,Factor_Venta,Costo_Unitario,Importe,(IEPS/Cantidad) AS IEPS,IVA,(Costo_Neto/Cantidad) As Costo_Neto,PMay,PSup,CASE WHEN PMay < Costo_Unitario OR PSup< Costo_Unitario THEN '*' ELSE '' END AS 'DIF' FROM ( " +
                //      "SELECT mad.consecutivo AS '#',art.clave AS 'Clave',CASE WHEN mad.es_mayoreo = 1 THEN cantidad / art.relacion_venta ELSE cantidad END AS 'Cantidad',CASE WHEN mad.es_mayoreo = 1 THEN umc.descripcion ELSE umv.descripcion END AS 'Unidad_Medida', " +
                //      "art.desc_mayoreo AS 'Descripcion',art.relacion_venta AS 'Factor_Venta',CASE WHEN mad.es_mayoreo = 1 THEN costo_unitario * art.relacion_venta ELSE costo_unitario END AS 'Costo_Unitario',mad.subtotal AS 'Importe',ieps AS 'IEPS',(mad.subtotal + ieps) * (tasa_iva /100) AS 'IVA', " +
                //      "mad.importe AS 'Costo_Neto',CASE WHEN mad.es_mayoreo = 1 THEN ((art.relacion_venta * (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC)) * ((impu.tasa /100)) + (art.relacion_venta * (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC))) * (1+(imp.tasa / 100)) " +
                //      "ELSE art.relacion_compra * ((SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC)) END AS 'PMay',CASE WHEN mad.es_mayoreo = 1 THEN(SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) * ((impu.tasa / 100)) + ((SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) *(1 + (imp.tasa / 100))) " +
                //      "ELSE(SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) END AS 'PSup' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen " +
                //      "INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN unidad_medida umc ON umc.id_unidad_medida = art.id_unidad_compra INNER JOIN unidad_medida umv ON umv.id_unidad_medida = art.id_unidad_venta " +
                //      "INNER JOIN impuesto impu ON impu.id_impuesto = art.id_ieps_venta INNER JOIN impuesto imp ON imp.id_impuesto = art.id_iva_venta " +
                //      "WHERE ma.id_movimiento_almacen = " + idMA + ") tbl ORDER BY Clave ASC";


                sql = "Select art.clave as Clave,(mad.cantidad/relacion_venta) as Cantidad,um.descripcion as Unidad_Medida,art.desc_mayoreo as Descripcion, art.relacion_venta as FactorVenta,mad.subtotal/ (mad.cantidad/relacion_venta) as Costo_Unitario, mad.subtotal as Importe,mad.ieps as IEPS,(mad.subtotal + ieps) * (tasa_iva /100) AS 'IVA', mad.importe /(mad.cantidad/relacion_venta)as Costo_Neto,case when impu.cuota=1 then (((art.relacion_venta * (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC)) + ((impu.tasa *isnull(art.contiene,0)))  * (1+(imp.tasa / 100)))) else (((art.relacion_venta * (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC)) * ((impu.tasa /100)) + (art.relacion_venta * (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden DESC))) * (1+(imp.tasa / 100))) end   AS 'PMay',case when impu.cuota=1 then  (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) + ((impu.tasa*isnull(art.contiene,0))) * (1 + (imp.tasa / 100)) else (SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) * ((impu.tasa / 100)) + ((SELECT TOP 1 precio_venta FROM articulo_precio WHERE id_articulo = art.id_articulo ORDER BY no_orden ASC) *(1 + (imp.tasa / 100))) end  AS 'PSup'   from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join articulo art on mad.id_articulo=art.id_articulo inner join unidad_medida um on art.id_unidad_compra=um.id_unidad_medida INNER JOIN impuesto impu ON impu.id_impuesto = art.id_ieps_venta INNER JOIN impuesto imp ON imp.id_impuesto = art.id_iva_venta WHERE ma.id_movimiento_almacen  = " + idMA + " ORDER BY Clave ASC";

                dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    articulos[x] = new DatosCompra.Articulos();
                    articulos[x].clave = dr[0].ToString();
                    articulos[x].cant = decimal.Parse(dr[1].ToString());
                    articulos[x].unid = dr[2].ToString();
                    articulos[x].desc = dr[3].ToString();
                    articulos[x].fv = Decimal.Round(decimal.Parse(dr[4].ToString()),1);
                    articulos[x].unit = decimal.Parse(dr[5].ToString());
                    articulos[x].imp = decimal.Parse(dr[6].ToString());
                    articulos[x].ieps = decimal.Parse(dr[7].ToString());
                    articulos[x].iva = decimal.Parse(dr[8].ToString());
                    articulos[x].neto = decimal.Parse(dr[9].ToString());
                    articulos[x].pmay = decimal.Parse(dr[10].ToString());
                    articulos[x].psup = decimal.Parse(dr[11].ToString());
                    string dif = articulos[x].pmay < articulos[x].neto ? "xx" : "";
                    // articulos[x].dif   = dr[12].ToString();
                    articulos[x].dif = dif;

                    x++;
                }

                dr.Close();

                //Obtener el numero de totales
                sql = "SELECT * FROM (SELECT CONCAT('Tasa IEPS ', tasa_ieps) AS 'Concepto',SUM(ieps) AS 'Importe' FROM movimiento_almacen ma " +
                      "INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen WHERE " +
                      "ma.id_movimiento_almacen = " + idMA + " GROUP BY tasa_ieps UNION " +
                      "SELECT CONCAT('Tasa IVA ', tasa_iva) AS 'Concepto',SUM(mad.subtotal + ieps)* (tasa_iva/100)  AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle " +
                      "mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen WHERE ma.id_movimiento_almacen = " + idMA + " GROUP BY tasa_iva UNION " +
                      "SELECT 'Subtotal' AS 'Concepto',SUM(mad.subtotal) AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON " +
                      "ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo " +
                      "WHERE ma.id_movimiento_almacen = " + idMA + " UNION " +
                      "SELECT 'Importe' AS 'Concepto',SUM(mad.importe) AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON " +
                      "ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo WHERE " +
                      "ma.id_movimiento_almacen = " + idMA + " ) tbl ORDER BY Concepto DESC;";

                dr = bd.consulta_sql(sql);

                dr.Read();
                dr.Close();

                dr = bd.consulta_sql("SELECT @@Rowcount;");

                dr.Read();

                totales = new DatosCompra.Totales[int.Parse(dr[0].ToString())];

                dr.Close();

                //Totales De La Compra
                sql = "SELECT * FROM (SELECT CONCAT('Tasa IEPS ', tasa_ieps) AS 'Concepto',SUM(ieps) AS 'Importe' FROM movimiento_almacen ma " +
                      "INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen WHERE " +
                      "ma.id_movimiento_almacen = " + idMA + " GROUP BY tasa_ieps UNION " +
                      "SELECT CONCAT('Tasa IVA ', tasa_iva) AS 'Concepto',SUM(mad.subtotal + ieps)* (tasa_iva/100) AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle " +
                      "mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen WHERE ma.id_movimiento_almacen = " + idMA + " GROUP BY tasa_iva UNION " +
                      "SELECT 'Subtotal' AS 'Concepto',SUM(mad.subtotal) AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON " +
                      "ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo " +
                      "WHERE ma.id_movimiento_almacen = " + idMA + " UNION " +
                      "SELECT 'Total' AS 'Concepto',SUM(mad.importe) AS 'Importe' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON " +
                      "ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN articulo art ON mad.id_articulo = art.id_articulo WHERE " +
                      "ma.id_movimiento_almacen = " + idMA + " ) tbl ORDER BY Concepto ASC;";

                dr = bd.consulta_sql(sql);

                decimal total = 0;

                while (dr.Read())
                {
                    totales[y] = new DatosCompra.Totales();
                    totales[y].con = dr[0].ToString();
                    totales[y].imp = decimal.Parse(dr[1].ToString());

                    if (totales[y].con != "Total")
                    {
                        total += decimal.Parse(dr[1].ToString());
                    }

                        if (totales[y].con == "Total")
                    {
                        totales[y].imp = total;
                    }

                    y++;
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
