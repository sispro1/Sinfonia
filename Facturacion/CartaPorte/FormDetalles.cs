using Facturacion.CartaPorte;
using Facturacion;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;


namespace Facturacion.CartaPorte
{








    public partial class FormDetalles : Form
    {
        private List<TransferSalida> seleccionados;
        private int rowIndexFromMouseDown;
        private Rectangle dragBoxFromMouseDown;
        private BindingList<ResumenDestino> bindingListResumen;
        private List<ResumenDestino> resumenes;
        private int idSucursalOrigen;
        List<DetalleMovimiento> detalles;
        string ruta = "";

        public FormDetalles(List<TransferSalida> seleccionados)
        {
            InitializeComponent();
            this.seleccionados = seleccionados;
            CargarDetalles();
            CargarConductores();
            CargarCamiones();
            idSucursalOrigen = Core.Modelos.Sesion.usuario.idSucursal;
            dateTimePicker1.Format= DateTimePickerFormat.Time;
        }

        private void CargarDetalles()
        {
            detalles = ObtenerDetalles(seleccionados);
            //dataGridViewDetalles.DataSource = detalles;

            List<ResumenDestino> resumen = CrearResumen(detalles);
            //dataGridViewResumen.DataSource = resumen;

            bindingListResumen = new BindingList<ResumenDestino>(resumen);
            dataGridViewResumen.DataSource = bindingListResumen;
            this.dataGridViewResumen.Columns["IdSucursal"].Visible = false;
            ActualizarIndices();
        }

        private void CargarConductores()
        {
            List<Conductor> conductores = ObtenerConductores();
            comboBoxConductores.DataSource = conductores;
            comboBoxConductores.DisplayMember = "nombreCompleto";
            comboBoxConductores.ValueMember = "idConductor";


        }

        private void CargarCamiones()
        {
            List<Camion> camiones = ObtenerCamiones();
            comboBoxCamiones.DataSource = camiones;
            comboBoxCamiones.DisplayMember = "Display";  // Mostrar Marca, Submarca y Año
            comboBoxCamiones.ValueMember = "idCamion";
        }





        private void ButtonCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private List<DetalleMovimiento> ObtenerDetalles(List<TransferSalida> seleccionados)
        {
            List<DetalleMovimiento> detalles = new List<DetalleMovimiento>();
            Conexion.SqlServer bd = new Conexion.SqlServer();

            foreach (var seleccionado in seleccionados)
            {
                try
                {
                    string sql = @"SELECT ma.id_movimiento_almacen, mad.id_movimiento_almacen_detalle, art.id_articulo, art.clave, art.desc_super, 
                                   art.desc_mayoreo, art.clave_sat, Convert(decimal(10,2),round((ISNULL(art.peso, 1)/relacion_venta)*cantidad,2)) AS peso, art.relacion_venta, mad.cantidad, mad.costo_unitario, 
                                   um.descripcion, um.clave_sat, ma.id_sucursal_destino, destino.nombre,ma.folio
                                   FROM movimiento_almacen_detalle mad
                                   INNER JOIN movimiento_almacen ma ON mad.id_movimiento_almacen = ma.id_movimiento_almacen
                                   INNER JOIN articulo art ON mad.id_articulo = art.id_articulo
                                   INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida
                                   INNER JOIN sucursal destino ON ma.id_sucursal_destino = destino.id_sucursal
                                   WHERE ma.id_movimiento_almacen = " + seleccionado.IdMovimientoAlmacen;

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        DetalleMovimiento detalle = new DetalleMovimiento
                        {
                            IdMovimientoAlmacen = dr.GetInt32(0),
                            IdMovimientoAlmacenDetalle = dr.GetInt32(1),
                            IdArticulo = dr.GetInt32(2),
                            Clave = dr.GetString(3),
                            DescSuper = dr.GetString(4),
                            DescMayoreo = dr.GetString(5),
                            ClaveSat = dr.GetString(6) == "1010101" ? "01010101" : dr.GetString(6),
                            Peso = dr.GetDecimal(7),
                            RelacionVenta = dr.GetDecimal(8),
                            Cantidad = dr.GetDecimal(9),
                            CostoUnitario = dr.GetDecimal(10),
                            DescripcionUnidad = dr.GetString(11),
                            ClaveSatUnidad = dr.GetString(12),
                            IdSucursalDestino = dr.GetInt32(13),
                            NombreDestino = dr.GetString(14),
                            Folio = dr.GetString(15),
                        };
                        detalles.Add(detalle);
                    }

                    bd.Cerrar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar los detalles del movimiento: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return detalles;
        }

        private List<ResumenDestino> CrearResumen(List<DetalleMovimiento> detalles)
        {
            var resumen = detalles
                .GroupBy(d => new { d.IdSucursalDestino, d.NombreDestino })
                .Select(g => new ResumenDestino
                {
                    Index = 0,
                    IdSucursal = g.Key.IdSucursalDestino,
                    NombreDestino = g.Key.NombreDestino,
                    NumeroArticulos = g.Select(d => d.IdArticulo).Distinct().Count(),
                    SumaPesos = g.Sum(d => d.Peso),
                    Folios = string.Join(", ", g.Select(d => d.Folio).Distinct()),
                    Distancia = 0,
                    HoraLlegada = ""
                })
                .ToList();

            return resumen;
        }


        // Eventos de arrastre y soltar

        private void dataGridViewResumen_MouseDown(object sender, MouseEventArgs e)
        {
            rowIndexFromMouseDown = dataGridViewResumen.HitTest(e.X, e.Y).RowIndex;
            if (rowIndexFromMouseDown != -1)
            {
                Size dragSize = SystemInformation.DragSize;
                dragBoxFromMouseDown = new Rectangle(new Point(e.X - (dragSize.Width / 2), e.Y - (dragSize.Height / 2)), dragSize);
            }
            else
                dragBoxFromMouseDown = Rectangle.Empty;
        }

        private void dataGridViewResumen_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                if (dragBoxFromMouseDown != Rectangle.Empty && !dragBoxFromMouseDown.Contains(e.X, e.Y))
                {
                    DragDropEffects dropEffect = dataGridViewResumen.DoDragDrop(dataGridViewResumen.Rows[rowIndexFromMouseDown], DragDropEffects.Move);
                }
            }
        }

        private void dataGridViewResumen_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void dataGridViewResumen_DragDrop(object sender, DragEventArgs e)
        {
            Point clientPoint = dataGridViewResumen.PointToClient(new Point(e.X, e.Y));
            int rowIndexOfItemUnderMouseToDrop = dataGridViewResumen.HitTest(clientPoint.X, clientPoint.Y).RowIndex;

            if (e.Effect == DragDropEffects.Move && rowIndexOfItemUnderMouseToDrop != -1)
            {
                ResumenDestino rowToMove = bindingListResumen[rowIndexFromMouseDown];
                bindingListResumen.RemoveAt(rowIndexFromMouseDown);
                bindingListResumen.Insert(rowIndexOfItemUnderMouseToDrop, rowToMove);
                ActualizarIndices();  // Actualizar los índices después de la operación de arrastre
            }
        }

        private void ActualizarIndices()
        {
            for (int i = 0; i < dataGridViewResumen.Rows.Count; i++)
            {
                dataGridViewResumen.Rows[i].Cells["Index"].Value = i + 1;
            }
        }


        private List<Conductor> ObtenerConductores()
        {
            List<Conductor> conductores = new List<Conductor>();
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "SELECT idConductor, nombreCompleto, rfc, curp, licencia, tipoLicencia, vigenciaLicencia FROM conductores where activo=1 ";

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    Conductor conductor = new Conductor
                    {
                        idConductor = dr.GetInt32(0),
                        nombreCompleto = dr.GetString(1),
                        rfc = dr.GetString(2),
                        curp = dr.GetString(3),
                        licencia = dr.GetString(4),
                        tipoLicencia = dr.GetString(5),
                        vigenciaLicencia = dr.GetDateTime(6)
                    };
                    conductores.Add(conductor);
                }

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los conductores: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return conductores;
        }

        private List<Camion> ObtenerCamiones()
        {
            List<Camion> camiones = new List<Camion>();
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                string sql = "SELECT idCamion, ConfigVehicular, pesobruto, pesoCarga, placa, anioModelo, marca, submarca, tarjetaCirculacion, serie, Aseguradora, Poliza FROM camiones where activo=1";

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    Camion camion = new Camion
                    {
                        idCamion = dr.GetInt32(0),
                        ConfigVehicular = dr.GetString(1),
                        pesobruto = dr.GetDecimal(2),
                        pesoCarga = dr.GetDecimal(3),
                        placa = dr.GetString(4),
                        anioModelo = dr.GetInt32(5),
                        marca = dr.GetString(6),
                        submarca = dr.GetString(7),
                        tarjetaCirculacion = dr.GetString(8),
                        serie = dr.GetString(9),
                        Aseguradora = dr.GetString(10),
                        Poliza = dr.GetString(11)
                    };
                    camiones.Add(camion);
                }

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los camiones: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return camiones;
        }



        private void AceptarRutas_Click(object sender, EventArgs e)
        {
            resumenes = new List<ResumenDestino>();

            
            int i = 0;

            foreach (DataGridViewRow row in dataGridViewResumen.Rows)
            {
                if (row.IsNewRow) continue;

                ResumenDestino resumen = new ResumenDestino
                {
                    Index = Convert.ToInt32(row.Cells["Index"].Value),
                    IdSucursal = Convert.ToInt32(row.Cells["IdSucursal"].Value),
                    NombreDestino = row.Cells["NombreDestino"].Value.ToString(),
                    NumeroArticulos = Convert.ToInt32(row.Cells["NumeroArticulos"].Value),
                    SumaPesos = Convert.ToDecimal(row.Cells["SumaPesos"].Value),
                    Folios = row.Cells["Folios"].Value.ToString(),
                    Distancia = Convert.ToDecimal(row.Cells["Distancia"].Value),
                    HoraLlegada = row.Cells["HoraLlegada"].Value.ToString()
                };

                ruta += i == 0 ? resumen.NombreDestino : "-" + resumen.NombreDestino;
                i++;
                resumenes.Add(resumen);
            }
            DialogResult result = MessageBox.Show("¿Estas seguro que el orden de los destinos es : " + ruta, "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question); ;

            if (result == DialogResult.OK)
            {
                calcularDistanciaHora();

                gbPaso1.Enabled = false;
                gbPaso2.Enabled = true;
            }
            // Aquí puedes procesar la lista resumenes según sea necesario

        }

        private void calcularDistanciaHora()
        {


            int idAnterior = 0;
            int contador = 0;
            DateTime HoraAnterior = dateTimePicker1.Value;
            DateTime HoraLLegada;
            List<DistanciaHora> lstDistancias = new List<DistanciaHora>();
            foreach (ResumenDestino item in resumenes)
            {
                DistanciaHora dist = obtenerDistancisPorID(idAnterior, item.IdSucursal);
                lstDistancias.Add(dist);
                idAnterior = item.IdSucursal;

                item.Distancia = dist.distanciaDestino;
                item.tiempo = dist.HoraLlegada;
                if (contador == 0)
                {
                    
                    HoraLLegada = dateTimePicker1.Value.AddHours(Convert.ToDouble(item.tiempo));
                    item.HoraLlegada = HoraLLegada.ToString("HH:mm");
                    contador++;
                    HoraAnterior = HoraLLegada;
                }
                else
                {
                    HoraLLegada = HoraAnterior.AddHours(Convert.ToDouble(Convert.ToDouble(item.tiempo) + Convert.ToDouble(1.5)));
                    item.HoraLlegada = HoraLLegada.ToString("HH:mm");
                    contador++;
                    HoraAnterior = HoraLLegada;
                }
                
                
                

            }

            dataGridViewResumen.DataSource = resumenes;
            dataGridViewResumen.ReadOnly = true;

        }

        private DistanciaHora obtenerDistancisPorID(int idAnterior, int idSucursal)
        {
            DistanciaHora diatancia = null;
            Conexion.SqlServer bd = new Conexion.SqlServer();

            int origen = idAnterior == 0 ? idSucursalOrigen : idAnterior;

            try
            {
                string sql = "select distancia,horas from RutasSucursales where (id_sucursal_origen=" + origen + " and id_sucursal_Destino=" + idSucursal + ") or (id_sucursal_origen=" + idSucursal + " and id_sucursal_Destino=" + origen + ")";

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    diatancia = new DistanciaHora
                    {

                        idDestino = idSucursal,
                        distanciaDestino = dr.GetDecimal(0),
                        HoraLlegada = dr.GetDecimal(1)


                    };

                }

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los conductores: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return diatancia;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Conductor conductorSeleccionado = comboBoxConductores.SelectedItem as Conductor;
            Camion camionSeleccionado = comboBoxCamiones.SelectedItem as Camion;

            if (conductorSeleccionado != null)
            {
                MessageBox.Show($"Conductor seleccionado: {conductorSeleccionado.nombreCompleto}");
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un conductor.");
            }

            if (camionSeleccionado != null)
            {
                MessageBox.Show($"Camión seleccionado: {camionSeleccionado.Display}");
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un camión.");
            }

            ServicioCartaPorte obj = new ServicioCartaPorte(detalles, resumenes, conductorSeleccionado, camionSeleccionado, dateTimePicker1.Value,ruta);
            obj.GenerarCartaPorte();
            this.Close();
            ReporteCartaPorte ventana = new ReporteCartaPorte();
            ventana.StartPosition = FormStartPosition.CenterParent;
            ventana.ShowDialog();

            
        }





    }




    public class DetalleMovimiento
    {
        public int IdMovimientoAlmacen { get; set; }
        public int IdMovimientoAlmacenDetalle { get; set; }
        public int IdArticulo { get; set; }
        public string Clave { get; set; }
        public string DescSuper { get; set; }
        public string DescMayoreo { get; set; }
        public string ClaveSat { get; set; }
        public decimal Peso { get; set; }
        public decimal RelacionVenta { get; set; }
        public decimal Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public string DescripcionUnidad { get; set; }
        public string ClaveSatUnidad { get; set; }
        public int IdSucursalDestino { get; set; }
        public string NombreDestino { get; set; }
        public string Folio { get; set; }
    }

    public class ResumenDestino
    {
        public int Index { get; set; }
        public int IdSucursal { get; set; }
        public string NombreDestino { get; set; }
        public int NumeroArticulos { get; set; }
        public decimal SumaPesos { get; set; }
        public string Folios { get; set; }

        public decimal Distancia { get; set; }

        public string HoraLlegada { get; set; }

        public decimal tiempo { get; set; }
    }

    public class Conductor
    {
        public int idConductor { get; set; }
        public string nombreCompleto { get; set; }
        public string rfc { get; set; }
        public string curp { get; set; }
        public string licencia { get; set; }
        public string tipoLicencia { get; set; }
        public DateTime vigenciaLicencia { get; set; }
    }

    // Clase Camion con la propiedad Display
    public class Camion
    {
        public int idCamion { get; set; }
        public string ConfigVehicular { get; set; }
        public decimal pesobruto { get; set; }
        public decimal pesoCarga { get; set; }
        public string placa { get; set; }
        public int anioModelo { get; set; }
        public string marca { get; set; }
        public string submarca { get; set; }
        public string tarjetaCirculacion { get; set; }
        public string serie { get; set; }
        public string Aseguradora { get; set; }
        public string Poliza { get; set; }

        public string Display
        {
            get
            {
                return $"{marca} {anioModelo} ({placa})";
            }
        }




    }

    public class DistanciaHora
    {
        public int idDestino { get; set; }
        public decimal distanciaDestino { get; set; }
        public decimal HoraLlegada { get; set; }

    }

}


