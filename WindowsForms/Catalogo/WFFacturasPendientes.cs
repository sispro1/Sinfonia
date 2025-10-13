using Facturacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms.Catalogo
{
    public partial class WFFacturasPendientes : Form
    {
        public WFFacturasPendientes()
        {
            InitializeComponent();
        }

        private void WFFacturasPendientes_Load(object sender, EventArgs e)
        {
            CararFacturasPendientes();
        }

        private void CararFacturasPendientes()
        {
            try
            {


                Conexion.SqlServer bd = new Conexion.SqlServer();

                //string sql2 = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo', art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion', " +
                //             "cantidad - ISNULL((SELECT SUM(temp.cantidad) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Cantidad', " +
                //             "um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 2), costo_unitario, 2) END AS 'Costo Unitario',(CASE WHEN costo_unitario = 0 THEN " +
                //             "CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.subtotal, 2) END)-ISNULL((SELECT SUM(temp.subtotal) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Subtotal', " +
                //             "CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), iva, 2) - ISNULL((SELECT SUM(temp.iva) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IVA', " +
                //             "CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS', " +
                //             "CONVERT(NUMERIC(20, 2), importe, 2) - ISNULL((SELECT SUM(temp.importe) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', " +
                //             "CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento',ISNULL(id_facturacion, '0') AS 'ID Facturacion',ISNULL(id_consolidacion, '0') AS 'ID Consolidacion', " +
                //             "fp.descripcion AS 'Forma Pago',fp.clave_sat AS 'Forma Pago SAT',dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',ma.id_movimiento_almacen AS 'IDMA', " +
                //             "dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion' FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida " +
                //             "INNER JOIN articulo art ON mad.id_articulo = art.id_articulo INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE " +
                //             "mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC) AND id_movimiento_almacen_tipo = 12 AND " +
                //             "CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "' AND fecha_devuelto IS NULL AND id_facturacion IS NULL AND id_consolidacion IS NULL ORDER BY ma.folio ASC;";




                // string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 6),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END),6) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), mad.iva, 2) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 2), mad.importe, 2) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";
                string sql = "select * from facturasporcancelar where estatus=0";

                // solo lel ticket deseado  //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4), mad.cantidad * (CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'TRANSFERENCIAS ELECTRONICA DE FONDOS' AS 'Forma Pago',  '03' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen   WHERE ma.folio = 'v23200010858' group by ma.fecha_registro,ma.folio,mad.consecutivo,art.clave,art.desc_mayoreo,mad.cantidad,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,mad.iva,mad.ieps,mad.id_movimiento_almacen_detalle,mad.importe,art.clave_sat,mad.descuento,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen ORDER BY ma.folio ASC;";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);



                if (dr.HasRows)
                {



                    while (dr.Read())
                    {



                        dataGridView1.Rows.Add(
                            dr[1].ToString(),
                            dr[2].ToString()
                            //dr[3].ToString(),
                            //dr[15].ToString(),
                            //dr[4].ToString(),
                            //dr[5].ToString(),
                            //dr[6].ToString(),
                            //dr[7].ToString(),
                            //"$" + dr[8].ToString(),
                            //"$" + dr[9].ToString(),
                            //"$" + dr[16].ToString(),
                            //dr[10].ToString(),
                            //"$" + dr[11].ToString(),
                            //dr[12].ToString(),
                            //"$" + dr[13].ToString(),
                            //"$" + dr[14].ToString(),
                            //dr[19].ToString(),
                            //dr[20].ToString(),
                            //dr[23].ToString()
                        );


                    }

                    bd.Cerrar();
              

                }
                else
                {
                    

                    MessageBox.Show("No se encontró ventas para consolidar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {


                MessageBox.Show("Error al consolidar ventas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {

            string valor = "";
            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {


                valor = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].Value.ToString();

                string v = valor;


            }

          int  idPremov = valor == "" ? 0 : Convert.ToInt32(valor);

            //FacturacionGlobalAsync  obj = new FacturacionGlobalAsync(idPremov);

            FacturacionGlobalAsync fac = new FacturacionGlobalAsync(idPremov);
            string a = "";
            Thread hilo = new Thread(fac.facturarGlobal);
            hilo.Start();
            hilo.Join();



        }
    }
}
