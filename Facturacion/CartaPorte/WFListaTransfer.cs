using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Facturacion.CartaPorte
{
    public partial class WFListaTransfer : Form
    {
        public WFListaTransfer()
        {
            InitializeComponent();

        }

        private void ButtonBuscar_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio = dateTimePicker1.Value;
            DateTime fechaFin = dateTimePicker2.Value;
            List<TransferSalida> resultados = ObtenerResultados();

            // Limpia las filas existentes
            dataGridViewResultados.Rows.Clear();

            // Añade los resultados al DataGridView
            foreach (var resultado in resultados)
            {
                int rowIndex = dataGridViewResultados.Rows.Add(false, resultado.IdMovimientoAlmacen, resultado.Folio, resultado.Observaciones,
                                                               resultado.FechaRegistro.ToString("dd/MM/yyyy"), resultado.IdSucursal, resultado.Nombre);
                // Añadimos el objeto TransferSalida como un valor de celda oculto
                dataGridViewResultados.Rows[rowIndex].Tag = resultado;
            }
        }





        private List<TransferSalida> ObtenerResultados()
        {
            List<TransferSalida> transferSalidas = new List<TransferSalida>();

            try
            {
                DateTime dfi = dateTimePicker1.Value;
                DateTime dff = dateTimePicker2.Value;
                string fi = dfi.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                string ff = dff.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture);
                Conexion.SqlServer bd = new Conexion.SqlServer();
                string sql = "select id_movimiento_almacen,folio,observaciones,fecha_registro,destino.id_sucursal,destino.nombre from movimiento_almacen ma inner join sucursal destino on ma.id_sucursal_destino= destino.id_sucursal  where id_movimiento_almacen_tipo=3 AND Convert(date,ma.fecha_registro) BETWEEN '" + fi + "' AND '" + ff + "' order by id_movimiento_almacen";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    TransferSalida ts = new TransferSalida
                    {
                        IdMovimientoAlmacen = dr.GetInt32(0),
                        Folio = dr.GetString(1),
                        Observaciones = dr.GetString(2),
                        FechaRegistro = dr.GetDateTime(3),
                        IdSucursal = dr.GetInt32(4),
                        Nombre = dr.GetString(5)
                    };
                    transferSalidas.Add(ts);
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return transferSalidas;
        }



        //private void ButtonAceptar_Click(object sender, EventArgs e)
        //{
        //    List<TransferSalida> seleccionados = new List<TransferSalida>();
        //    foreach (DataGridViewRow row in dataGridViewResultados.Rows)
        //    {
        //        if (Convert.ToBoolean(row.Cells[0].Value) == true)
        //        {
        //            seleccionados.Add((TransferSalida)row.DataBoundItem);
        //        }
        //    }

        //    // Aquí puedes manejar los elementos seleccionados según tus necesidades
        //}

        private void ButtonAceptar_Click(object sender, EventArgs e)
        {
            // Creamos una lista para almacenar los elementos seleccionados
            List<TransferSalida> seleccionados = new List<TransferSalida>();

            // Recorremos cada fila en el DataGridView
            foreach (DataGridViewRow row in dataGridViewResultados.Rows)
            {
                // Verificamos si el checkbox de la primera columna está marcado
                bool isChecked = Convert.ToBoolean(row.Cells[0].Value);
                if (isChecked)
                {
                    // Si está marcado, obtenemos el objeto TransferSalida desde la propiedad Tag de la fila
                    TransferSalida item = (TransferSalida)row.Tag;
                    seleccionados.Add(item);
                }
            }

            // Aquí puedes manejar los elementos seleccionados según tus necesidades
            MessageBox.Show($"Se seleccionaron {seleccionados.Count} elementos.", "Elementos Seleccionados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Dispose();
            this.Close();

            FormDetalles obj = new FormDetalles(seleccionados);
            obj.StartPosition = FormStartPosition.CenterParent;
            obj.ShowDialog();
        }




    }


    public class TransferSalida
    {
        public int IdMovimientoAlmacen { get; set; }
        public string Folio { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int IdSucursal { get; set; }
        public string Nombre { get; set; }

        public string DisplayText => $"{Folio} - {Nombre} - {FechaRegistro.ToShortDateString()}";
    }
}
