using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Reportes
{
    public partial class Bitacora_de_Proveedores : Form
    {
        public Bitacora_de_Proveedores()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fecha = DateTime.Now;


         

            GenerarReporte();
        }

        private void GenerarReporte()
        {
            Loader loader = new Loader();
            Thread lda = new Thread(loader.Abrir);
            Thread ldc = new Thread(loader.Cerrar);

            Thread.Sleep(1000);

            try
            {
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();

                lda.Start();

                

                dataGridView1.Columns.Add("Hora de ingreso", "Hora de ingreso");
                dataGridView1.Columns.Add("Hora Final", "Hora de salida");
                dataGridView1.Columns.Add("Tiempo", "Min. Transcurridos");
                dataGridView1.Columns.Add("Proveedor", "Proveedor");
                dataGridView1.Columns.Add("Clave Proveedor", "Clave proveedor");
                dataGridView1.Columns.Add("Transportista", "Transportista");
                dataGridView1.Columns.Add("Nom. Recibió", "Nom. Recibió");
                //dataGridView1.Columns.Add("Cantidad", "Cantidad");
                dataGridView1.Columns.Add("Placa", "Placa");
                dataGridView1.Columns.Add("Numero de factura", "Numero de factura");


                Conexion.SqlServer bd = new Conexion.SqlServer();

                //string sql = "SELECT pro.id_promocion,pro.clave AS 'Clave',FORMAT(pro.vigencia_inicio,'dd/MM/yyyy') AS 'Fecha Inicio',FORMAT(pro.vigencia_fin,'dd/MM/yyyy') AS 'Fecha Fin', " +
                //             "CONCAT(prov.clave,' - ',prov.nombre) AS 'Proveedor',CONCAT(artr.clave,' - ',artr.desc_super) AS 'Regalo',SUM(pv.monto_cantidad * pv.aplicadas) AS 'Cantidad', " +
                //             "ISNULL(umr.descripcion,'-') AS 'Unidad' FROM promocion pro INNER JOIN proveedor prov ON pro.id_proveedor = prov.id_proveedor INNER JOIN promocion_venta pv " +
                //             "ON pro.id_promocion = pv.id_promocion LEFT JOIN promocion_regalo pr ON pro.id_promocion = pr.id_promocion LEFT JOIN articulo artr ON pr.id_articulo = artr.id_articulo " +
                //             "LEFT JOIN unidad_medida umr ON pr.id_unidad_medida = umr.id_unidad_medida WHERE CONVERT(DATE, pv.fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' " + param +
                //             "GROUP BY pro.id_promocion,pro.clave,pro.vigencia_inicio,pro.vigencia_fin,pro.nombre,prov.clave,prov.nombre,artr.clave,artr.desc_super,umr.descripcion ORDER BY pro.clave ASC;";


                //string sql = "select Fecha_entrada,Fecha_guardado, Nombre_porveedor,Clave_proveedor,Nom_transportista,Nom_recibido,Numero_Placa,Numero_Factura from bitacora_proveedor";
                string sql = "select CONVERT(char(8), Fecha_entrada, 108) AS [hh:mm:ss],CONVERT(char(8), Fecha_guardado, 108) AS [hh:mm:ss], DATEDIFF(MI, Fecha_entrada, Fecha_guardado), Nombre_porveedor,Clave_proveedor,Nom_transportista,Nom_recibido,Numero_Placa,Numero_Factura from bitacora_proveedor";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    dataGridView1.Rows.Add(
                        dr[0].ToString(),
                        dr[1].ToString(),
                        dr[2].ToString(),
                        dr[3].ToString(),
                        dr[4].ToString(),
                        dr[5].ToString(),
                        dr[6].ToString(),
                        dr[7].ToString(),
                        dr[8].ToString()

                    );
                }

                bd.Cerrar();

               // dataGridView1.Columns[0].Visible = false;

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }

                for (int i = 0; i < dataGridView1.Columns.Count - 1; i++)
                {
                    dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }

                dataGridView1.Columns[dataGridView1.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    int colw = dataGridView1.Columns[i].Width;
                    dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dataGridView1.Columns[i].Width = colw;
                }

                ldc.Start();
            }
            catch (Exception)
            {
                ldc.Start();
                MessageBox.Show("No se pudo generar la consulta o tabla", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
