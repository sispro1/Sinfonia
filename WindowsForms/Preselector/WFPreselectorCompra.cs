using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using Repositorio.MovimientosAlmacen;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using WindowsForms.Modelos;
using Core.Exceptions;
using Core.Extensiones;
using Negocio.Preselector;
using WindowsForms.Auxiliares;
using WindowsForms.MovimientosAlmacen;
using Repositorio.Articulo;
using Repositorio.Configuraciones;
using Repositorio.EnlaceBanco;
using Repositorio.Promocion;
using Core.Interfaces.Logger;
using Repositorio.PuntoDeVenta;
using Core.Interfaces.Configuraciones;
using System.Runtime.InteropServices.ComTypes;


namespace WindowsForms.Preselector
{
    public partial class WFPreselectorCompra : Form
    {
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();

        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;

        public PlantillaPreselector plantilla;
        private EsquemaMovimientosAlmacen movimiento;
        private Pretransferencia pretransferencia;
        private Proveedor proveedor;
        private MovimientoAlmacenEncabezado movimientoAlmacen;
        private List<MovimientoAlmacenEncabezado> tickets;
        private IProveedorRepositorio iProveedor;
        private IPretransferenciaABC iPretransferencia;
        private IPretransferenciaDetalleABC iPretransferenciaDetalle;
        private IMovimientoAlmacenEncabezado iMovimientoAlmacen;
        private IMovimientoAlmacenDetalle iMovimientoAlmacenDetalle;
        private IOrdenCompraABC iOrdenCompra;
        private IOrdenCompraDetalle iOrdenCompraDetalle;
        private IFacturacionABC iFacturacion;
        private BusquedaPreselector busquedaPreselector;
        private Dictionary<String, DataTable> checkArticulos;
        private DataTable gridArticulos;
        private CheckBox chkSeleccionado;
        private List<CheckBox> listaCheckArticulos;
        private List<CheckBox> listaCheckOrigenes;
        private EsquemaSelectorOrigen selector = 0;
        private IMovimientoAlmacenTipo iMovimientoAlmacenTipo;
        int idPremov = 0;
        IVariablesConfiguracion iVariables;
        bool PermiteLibre = false;

        public WFPreselectorCompra(EsquemaMovimientosAlmacen movimiento, IProveedorRepositorio iProveedor, IPretransferenciaABC iPretransferencia, IMovimientoAlmacenEncabezado iMovimientoAlmacen, IMovimientoAlmacenDetalle iMovimientoAlmacenDetalle, IOrdenCompraABC iOrdenCompra, IFacturacionABC iFacturacion, IOrdenCompraDetalle iOrdenCompraDetalle, IPretransferenciaDetalleABC iPretransferenciaDetalle, IMovimientoAlmacenTipo iMovimientoAlmacenTipo)
        {
            InitializeComponent();
            this.movimiento = movimiento;
            plantilla = PlantillaPreselector.obtenerPlantilla(movimiento);
            this.iVariables = new DAOVariableConfiguracion();
            this.iProveedor = iProveedor;
            this.iPretransferencia = iPretransferencia;
            this.iPretransferenciaDetalle = iPretransferenciaDetalle;
            this.iMovimientoAlmacen = iMovimientoAlmacen;
            this.iMovimientoAlmacenDetalle = iMovimientoAlmacenDetalle;
            this.iMovimientoAlmacenTipo = iMovimientoAlmacenTipo;
            this.iOrdenCompra = iOrdenCompra;
            this.iOrdenCompraDetalle = iOrdenCompraDetalle;
            this.iFacturacion = iFacturacion;
            this.daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
            busquedaPreselector = new BusquedaPreselector(iProveedor, iPretransferencia, iMovimientoAlmacen, iOrdenCompra, iFacturacion);
            //tbBuscador1.Focus();
            this.Hide();

        }

        private void WFPreselectorCompra_Load(object sender, EventArgs e)
        {
            //if (plantilla != null)
            //{   
            //    pintarPlantilla();
            //    this.Show();
            //    gridArticulos = new DataTable();
            //    gridArticulos.Columns.Add("idPremovimiento");
            //    gridArticulos.Columns.Add("folio");            
            //    gridArticulos.Columns.Add("Destino");
            //    gridArticulos.Columns.Add("Fecha");
            //    gridArticulos.PrimaryKey = new DataColumn[] { gridArticulos.Columns["idPremovimiento"] };

            //    checkArticulos = new Dictionary<string, DataTable>();
            //    listaCheckArticulos = new List<CheckBox>();
            //    listaCheckOrigenes = new List<CheckBox>();
            //}
            //else
            //{
            //if (movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
            //{
            //    OrigenMovimiento om = new OrigenMovimiento(movimiento, EsquemaSelectorOrigen.Consulta, new List<int>(), new List<int>());
            //    enviarPrincipal(om);
            //}
            //else
            //{

            //libre(sender, e);
            //}
            //}

            //Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "PERMITE_TRANSFER_LIBRE");

            //if (res.isSuccess())
            //{
            //    PermiteLibre = Convert.ToBoolean(res.getResult().valor);

            //    //if(PermiteLibre || (Sesion.usuario.idPerfil==1 || Sesion.usuario.idPerfil==14))
            //    btnLibre.Visible = true;
            //    //else
            //    //btnLibre.Visible=false;
            //}
            //else
            //{
                btnLibre.Visible = false;
            //}

            //llenarDGV();
            llenarDGV(movimiento);

        }

        private void pintarPlantilla()
        {
            if (plantilla != null)
            {
                this.Text = plantilla.movimiento;

                btnLibre.Visible = plantilla.btnLibre;
                //btnArchivo.Visible = plantilla.btnArchivo;
                //btnArchivo.Location = new System.Drawing.Point(14 + ((plantilla.btnLibre ? 1 : 0) * 115), 15);
                //btnConsulta.Visible = plantilla.btnConsulta;
                //tbConsulta.Visible = plantilla.btnConsulta;
                if (plantilla.btnConsulta)
                {
                    cargarUltimoFolio();
                }

                //lbBuscador1.Text = plantilla.labelBuscador1;
                //lbBuscador2.Visible = plantilla.tbBuscador2;
                //lbBuscador2.Text = plantilla.labelBuscador2;
                //lupita1.Visible = plantilla.tbBuscador2 && plantilla.lupita;
                //lupita2.Visible = plantilla.lupita;


                //tbBuscador1.Size = new System.Drawing.Size(plantilla.tamañoBuscador1, 20);
                //tbBuscador1.MaxLength = plantilla.caracteresBuscador1;
                //tbBuscador2.Visible = plantilla.tbBuscador2;


                //lbOrigen.Text = plantilla.labelOrigen;
            }
        }

        private void cargarUltimoFolio()
        {
            Result<String> res = iMovimientoAlmacen.ultimoFolio((int)movimiento);
            if (res.isSuccess())
            {
                //tbConsulta.Text = res.getResult();
            }
        }

        private void atajosForm(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                limpiar(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                if (btnContinuar.Enabled)
                {
                    continuar(sender, e);
                }
            }
            else if (e.Control && e.KeyCode == Keys.L)
            {
                if (btnLibre.Visible)
                {
                    libre(sender, e);
                }
            }
            else if (e.Control && e.KeyCode == Keys.K)
            {
                //if (btnArchivo.Visible)
                //{
                //    archivo(sender,e);
                //}                
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                //if (btnConsulta.Visible)
                //{
                //    consulta(sender,e);
                //}                
            }
            else if (e.Control && e.KeyCode == Keys.P)
            {
                //if (btnArchivo.Visible)
                //{
                //    archivo(sender, e);
                //}
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar(sender, e);
            }
        }

        private void cerrar(object sender, EventArgs e)
        {
            //bool cerrar = false;
            //if (!tbBuscador1.Text.Equals("") || !tbConsulta.Text.Equals(""))
            //{
            //    DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    cerrar = dRes == DialogResult.Yes;
            //}
            //else
            //{
            //    cerrar = true;
            //}
            //if (cerrar)
            //{
            this.Close();
            //}            
        }

        private void limpiar(object sender, EventArgs e)
        {
            //bool limpiar = false;
            //if (!tbBuscador1.Text.Equals("") || !tbConsulta.Text.Equals("")) {
            //    DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    limpiar = dRes == DialogResult.Yes;
            //}
            //else
            //{
            //    limpiar = true;
            //}

            //if (limpiar)
            //{
            //    proveedor = new Proveedor();
            //    tbBuscador1.Enabled = true;
            //    tbBuscador2.Enabled = true;
            //    tbBuscador1.Text = "";
            //    tbBuscador2.Text = "";
            //    tbConsulta.Text = "";
            //    checkArticulos.Clear();
            //    dgvArticulos.DataSource = null;
            //    gridArticulos.Clear();

            //    pnlArticulos.Controls.Clear();
            //    pnlOrigen.Controls.Clear();

            //    habilitarBoton(btnBuscar,false);
            //    habilitarBoton(btnContinuar, false);
            //    tbBuscador1.Focus();
            //}            
        }

        private void continuar(object sender, EventArgs e)
        {
            //List<int> articulos = new List<int>();
            //List<int> origenes = new List<int>();

            //foreach (DataRow row in gridArticulos.Rows)
            //{
            //    int idOrigen = Convert.ToInt32(row["idOrigen"]);
            //    int idArticulo = Convert.ToInt32(row["idOrigenArticulo"]);
            //    if (!origenes.Contains(idOrigen))
            //    {
            //        origenes.Add(idOrigen);
            //    }

            //    if (!articulos.Contains(idArticulo))
            //    {
            //        articulos.Add(idArticulo);
            //    }
            //}
            //selector = EsquemaSelectorOrigen.Origenes;
            if (idPremov > 0)
            {
                if((int)movimiento == 1)
                {
                    try
                    {



                        OrigenMovimiento om = respuestaCompositor(idPremov);
                        if (om != null)
                        {
                            MessageBox.Show("La Partitura se ha guardado exitosamente.", "Partitura", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            enviarPrincipal(om);
                        }
                        else
                        {
                            selector = 0;
                            MessageBox.Show(Errores.REGISTRO_PARTITURA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                    catch (Exception ex)
                    {
                        selector = 0;
                        iLogger.LogException("Archivo partitura: Cargar partitura", ex.InnerException);
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                else
                {
                    try
                    {



                        OrigenMovimiento om = respuestaCompositorT(idPremov);
                        if (om != null)
                        {
                            MessageBox.Show("La Partitura se ha guardado exitosamente.", "Partitura", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            enviarPrincipal(om);
                        }
                        else
                        {
                            selector = 0;
                            MessageBox.Show(Errores.REGISTRO_PARTITURA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                    catch (Exception ex)
                    {
                        selector = 0;
                        iLogger.LogException("Archivo partitura: Cargar partitura", ex.InnerException);
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                //enviarPrincipal(idPremov);
            }
        }

        private OrigenMovimiento respuestaCompositor(int idPremov)
        {
        
            OrigenMovimiento om = null;
            om = crearOrigenMovimiento(ArchivoPartitura.cargarPartituraOrdenCompra(idPremov));    
            return om;
        
        }

        private OrigenMovimiento respuestaCompositorT(int idPremov)
        {

            OrigenMovimiento om = null;
            
            om = crearOrigenMovimiento(ArchivoPartitura.cargarPartituraOrdenTransfer(idPremov));
            return om;

        }

        private void libre(object sender, EventArgs e)
        {
            //bool libre = false;
            //if (!tbBuscador1.Text.Equals(""))
            //{
            //    DialogResult dRes = MessageBox.Show("Al pasar a la ventana principal se perderan los cambios ¿Esta seguro?", "Libre", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    libre = dRes == DialogResult.Yes;
            //}
            //else
            //{
            //    libre = true;
            //}

            //if(libre){
            Result<MovimientoAlmacenTipo> res = iMovimientoAlmacenTipo.consultaPorId((int)movimiento);
            selector = EsquemaSelectorOrigen.Libre;
            EsquemaModulos modulo = 0;
            //switch(movimiento){
            //    case EsquemaMovimientosAlmacen.Compra:
            //        modulo = EsquemaModulos.compras;
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //        modulo = EsquemaModulos.transfernciaSuccursalEntrada;
            //        break;
            //    case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
            //    case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
            //        modulo = EsquemaModulos.ajusteInventario;
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //        modulo = EsquemaModulos.devolucionProveedor;
            //        break;
            //    case EsquemaMovimientosAlmacen.AuditoriaSalida:
            //        modulo = EsquemaModulos.consumoInterno;
            //        break;
            //    case EsquemaMovimientosAlmacen.ConsumoInterno:
            //        modulo = EsquemaModulos.consumoInterno;
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
            modulo = EsquemaModulos.transferenciaSucursalSalida;
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
            //        modulo = EsquemaModulos.transferenciaAlmacen;
            //        break;
            //    case EsquemaMovimientosAlmacen.AuditoriaEntrada:
            //        modulo = EsquemaModulos.transferenciaA;
            //        break;
            //    case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
            //        modulo = EsquemaModulos.transferenciaA;
            //        break;
            //    case EsquemaMovimientosAlmacen.Venta:
            //        modulo = EsquemaModulos.venta;
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionCliente:
            //        modulo = EsquemaModulos.devolucionCliente;
            //        break;
            //    case EsquemaMovimientosAlmacen.Merma:
            //        modulo = EsquemaModulos.ajusteInventario;
            //        break;
            //}
            //if (movimiento.Equals(EsquemaMovimientosAlmacen.Compra) || movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada) || movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
            //{
            //    if (res.isSuccess())
            //    {
            //        if (res.getResult().autorizacion)
            //        {
            //            ControlAutorizacionesIU control = new ControlAutorizacionesIU(modulo, EsquemaPermisos.alta, "Autorizacion para editar");
            //            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            //            {
            //                if (autorizacion)
            //                {
            //                    enviarPrincipal(new List<int>(), new List<int>());
            //                }
            //                else
            //                {
            //                    selector = 0;
            //                    if (plantilla == null)
            //                    {
            //                        this.Hide();
            //                        this.Close();
            //                    }
            //                }
            //            });
            //            control.verificaAutorizacion();
            //        }
            //        else
            //        {
            //            enviarPrincipal(new List<int>(), new List<int>());
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        selector = 0;
            //        if (plantilla == null)
            //        {
            //            this.Hide();
            //            this.Close();
            //        }
            //    }
            //}
            //else
            //{
            enviarPrincipal(0);
            //}
            //}

        }

        private void archivo(object sender, EventArgs e)
        {
            //bool archivo = false;
            //if (!tbBuscador1.Text.Equals(""))
            //{
            //    DialogResult dRes = MessageBox.Show("Al pasar a la ventana principal se perderan los cambios ¿Esta seguro?", "Partitura", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    archivo = dRes == DialogResult.Yes;
            //}
            //else
            //{
            //    archivo = true;
            //}

            //if (archivo)
            //{
            //    selector = EsquemaSelectorOrigen.Archivo;
            //    Stream myStream = null;
            //    OpenFileDialog openFileDialog1 = new OpenFileDialog();

            //    openFileDialog1.InitialDirectory = "c:\\";
            //    openFileDialog1.Filter = "xml files (*.xml)|*.xml";
            //    openFileDialog1.FilterIndex = 2;
            //    openFileDialog1.RestoreDirectory = true;

            //    if (openFileDialog1.ShowDialog() == DialogResult.OK)
            //    {
            //        try
            //        {
            //            if ((myStream = openFileDialog1.OpenFile()) != null)
            //            {
            //                using (myStream)
            //                {
            //                    OrigenMovimiento om = respuestaCompositor(openFileDialog1.FileName);
            //                    if (om != null)
            //                    {
            //                        MessageBox.Show("La Partitura se ha guardado exitosamente.", "Partitura", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //                        enviarPrincipal(om);                                    
            //                    }
            //                    else
            //                    {
            //                        selector = 0;
            //                        MessageBox.Show(Errores.REGISTRO_PARTITURA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //                    }
            //                }
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            selector = 0;
            //            iLogger.LogException("Archivo partitura: Cargar partitura", ex.InnerException);
            //            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //}

        }

        private void consulta(object sender, EventArgs e)
        {
            //if (btnConsulta.Enabled)
            //{
            //    bool consulta = false;
            //    //if (!tbBuscador1.Text.Equals(""))
            //    //{
            //    //    DialogResult dRes = MessageBox.Show("Al pasar a la ventana principal se perderan los cambios ¿Esta seguro?", "Consulta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //    //    consulta = dRes == DialogResult.Yes;
            //    //}
            //    //else
            //    //{
            //    consulta = true;
            //    //}

            //    if (consulta)
            //    {
            //        selector = EsquemaSelectorOrigen.Consulta;
            //        bool valido = true;
            //        if (string.IsNullOrWhiteSpace(tbConsulta.Text))
            //        {
            //            valido = false;
            //        }
            //        if (valido)
            //        {
            //            Result<MovimientoAlmacenEncabezado> res = iMovimientoAlmacen.consultarInformacionPorFolioYTipo(tbConsulta.Text, (int)movimiento);

            //            if (res.isSuccess())
            //            {
            //                List<int> origen = new List<int>();
            //                origen.Add(res.getResult().idMovimiento);
            //                enviarPrincipal(0);
            //            }
            //            else
            //            {
            //                selector = 0;
            //                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            }
            //        }
            //        else
            //        {
            //            selector = 0;
            //            MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Folio"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }                
            //}            
        }

        private bool llenarOrigenes(Result<List<OrdenCompra>> result)
        {
            //if (result.isSuccess())
            //{
            //    CheckBox chk;
            //    int i = 0;
            //    foreach (var orden in result.getResult())
            //    {
            //        if (orden.id_estado == 1 || orden.id_estado == 2)
            //        {
            //            chk = new CheckBox();
            //            chk.Text = "Orden " + orden.folio;
            //            chk.Name = "chk_" + orden.id_orden_compra;
            //            chk.Location = new System.Drawing.Point(10, 10 + (23 * i));
            //            chk.AutoSize = true;
            //            chk.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //            chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
            //            pnlOrigen.Controls.Add(chk);
            //            listaCheckOrigenes.Add(chk);
            //            i++;
            //        }                    
            //    }
            //}
            return result.isSuccess();
        }

        private bool llenarOrigenes(List<MovimientoAlmacenEncabezado> list)
        {
            //String mensaje = "";
            //if (list.Count > 0)
            //{
            //    CheckBox chk;
            //    int i = 0;
            //    foreach (var movimiento in list)
            //    {
            //        if (!movimiento.devuelto)
            //        {
            //            chk = new CheckBox();
            //            chk.Text = "Ticket " + movimiento.folio;
            //            chk.Name = "chk_" + movimiento.idMovimiento;
            //            chk.Location = new System.Drawing.Point(10, 10 + (23 * i));
            //            chk.AutoSize = true;
            //            chk.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //            chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
            //            pnlOrigen.Controls.Add(chk);
            //            listaCheckOrigenes.Add(chk);
            //            i++;
            //        }
            //        else
            //        {
            //            mensaje += "El folio: " + movimiento.folio + " no tiene artículos por devolver.\n";
            //        }
            //    }

            //    if (!mensaje.Equals(""))
            //    {
            //        habilitarBoton(btnBuscar, true);
            //        tbBuscador1.Enabled = true;
            //        tbBuscador2.Enabled = true;
            //        MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}            

            return list.Count > 0;
        }

        private bool llenarOrigenes(Pretransferencia pre)
        {
            bool tieneOrigenes = false;

            //if (pre.fecha_cancelado == null && pre.fecha_fin_vigencia > DateTime.Now)
            //{               
            //    CheckBox chk;
            //    int i = 0;
            //    chk = new CheckBox();
            //    chk.Text = "Pretrans " + pre.folio;
            //    chk.Name = "chk_" + pre.id_pretransferencia;
            //    chk.Location = new System.Drawing.Point(10, 10 + (23 * i));
            //    chk.AutoSize = true;
            //    chk.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //    chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
            //    pnlOrigen.Controls.Add(chk);
            //    listaCheckOrigenes.Add(chk);
            //    tieneOrigenes = true;
            //}

            return tieneOrigenes;
        }

        private bool llenarOrigenes(MovimientoAlmacenEncabezado mov)
        {
            //if (mov != null)
            //{                
            //    CheckBox chk;
            //    int i = 0;
            //    chk = new CheckBox();
            //    chk.Text = "Compra " + mov.folio;
            //    chk.Name = "chk_" + mov.idMovimiento;
            //    chk.Location = new System.Drawing.Point(10, 10 + (23 * i));
            //    chk.AutoSize = true;
            //    chk.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //    chk.CheckedChanged += new EventHandler(cambioEstadoCheck);
            //    pnlOrigen.Controls.Add(chk);
            //    listaCheckOrigenes.Add(chk);
            //}
            return mov != null;
        }

        public void cambioEstadoCheck(object sender, EventArgs e)
        {
            //CheckBox chk = (CheckBox)sender;
            //if (chk.Checked)
            //{
            //    chkSeleccionado = chk;
            //    listaCheckOrigenes.ForEach(origen => { 
            //        if (origen != chk && origen.Checked)
            //            origen.Checked = false;
            //    });

            //    if(!checkArticulos.ContainsKey(chk.Name)){
            //        String[] ids = chk.Name.Split('_');
            //        Result<DataTable> res = null;
            //        int id = Convert.ToInt32(ids[1]);

            //        switch (movimiento)
            //        {
            //            case EsquemaMovimientosAlmacen.Compra:
            //                res = iOrdenCompraDetalle.consultaPorOrdenCompra(id);
            //                break;
            //            case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //                res = iPretransferenciaDetalle.consultaPorPretransferenciaDataTable(id);
            //                break;
            //            case EsquemaMovimientosAlmacen.DevolucionCliente:
            //                res = iMovimientoAlmacenDetalle.consultaPorIdMovimientoAlmacen(id);
            //                break;
            //            case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //                res = iMovimientoAlmacenDetalle.consultaPorIdMovimientoAlmacen(id);
            //                break;
            //        }
            //        if (res.isSuccess())
            //        {
            //            llenarArticulos(chk.Name,res.getResult());
            //        }
            //    }
            //    else
            //    {
            //        llenarArticulos(chk.Name, checkArticulos[chk.Name]);
            //    }
            //}
            //else
            //{
            //    pnlArticulos.Controls.Clear();
            //    if (chk == chkSeleccionado)
            //    {
            //        chkSeleccionado = null;
            //    }                
            //}
        }

        public void cambioEstadoCheckArticulos(object sender, EventArgs e)
        {
            //CheckBox chk = (CheckBox)sender;
            //String[] ids = chk.Name.Split('_');
            //DataRow temp = checkArticulos[chkSeleccionado.Name].Rows.Find(ids[2]);
            //temp["checked"] = chk.Checked;
            //CheckBox chkTodos = (CheckBox)pnlArticulos.Controls.Find("chkTodos", true)[0];
            //if (chk.Checked)
            //{
            //    if (gridArticulos.Rows.Find(ids[2]) == null)
            //    {
            //        DataRow row = gridArticulos.NewRow();
            //        row["idOrigen"] = ids[1];
            //        row["nombreOrigen"] = chkSeleccionado.Text;
            //        row["idOrigenArticulo"] = ids[2];
            //        row["descripcion"] = chk.Text;

            //        gridArticulos.Rows.Add(row);

            //        llenarDGV(gridArticulos);
            //        bool todos = true;
            //        listaCheckArticulos.ForEach(art =>
            //        {
            //            if (art != chk && !art.Checked)
            //                todos = false;
            //        });
            //        if (todos)
            //        {                        
            //            chkTodos.Checked = true;
            //        }
            //    }                

            //}
            //else
            //{
            //    chkTodos.Checked = false;
            //    DataRow row = gridArticulos.Rows.Find(ids[2]);
            //    if (row != null)
            //    {
            //        row.Delete();
            //        llenarDGV(gridArticulos);
            //    }                
            //}
        }

        private void llenarArticulos(String key, DataTable dt)
        {
            //    dt.PrimaryKey = new DataColumn[] { dt.Columns[0] };
            //    if (checkArticulos.ContainsKey(key))
            //    {
            //        checkArticulos[key] = dt;
            //    }
            //    else
            //    {                
            //        checkArticulos.Add(key, dt);
            //    }

            //    pnlArticulos.Controls.Clear();
            //    if (dt.Rows.Count > 0)
            //    {
            //        String[] idOrigen = chkSeleccionado.Name.Split('_');
            //        CheckBox chkTodos;
            //        chkTodos = new CheckBox();
            //        chkTodos.Text = "TODOS";
            //        chkTodos.Name = "chkTodos";
            //        chkTodos.Location = new System.Drawing.Point(10, 10);
            //        chkTodos.Click += new EventHandler(checkTodos);
            //        pnlArticulos.Controls.Add(chkTodos);
            //        listaCheckArticulos = new List<CheckBox>();
            //        bool todosChecked = true;
            //        CheckBox chk;

            //        bool hasChecked = dt.Columns.Contains("checked");
            //        if (!hasChecked)
            //        {
            //            dt.Columns.Add("checked");
            //        }

            //        int i = 1;
            //        foreach (DataRow row in dt.Rows)
            //        {
            //            chk = new CheckBox();
            //            chk.Text = row[2].ToString();
            //            chk.Name = "chk_" + idOrigen[1] + "_" + row[0];
            //            chk.Location = new System.Drawing.Point(10, 10 + (23 * i));
            //            chk.Size = new System.Drawing.Size(180, 24);
            //            chk.CheckedChanged += new EventHandler(cambioEstadoCheckArticulos);
            //            if (!hasChecked)
            //            {
            //                row["checked"] = false;
            //                todosChecked = false;
            //            }
            //            else
            //            {
            //                chk.Checked = Convert.ToBoolean(row["checked"]);
            //                if(!chk.Checked){
            //                    todosChecked = false;
            //                }
            //            }
            //            pnlArticulos.Controls.Add(chk);
            //            listaCheckArticulos.Add(chk);

            //            i++;
            //        }

            //        chkTodos.Checked = todosChecked;
            //    }                   
        }

        private void busquedaPorTextBox(object sender, EventArgs e)
        {
            //TextBox textBox = (TextBox) sender;
            //Result<Object> res = null;

            //if (!string.IsNullOrWhiteSpace(textBox.Text))
            //{                
            //    res = busquedaPreselector.busquedaSimple(movimiento,textBox);

            //    if (res.isSuccess())
            //    {
            //        pintarResultado(res.getResult());
            //    }
            //    else
            //    {
            //        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
            //        {
            //            MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //        habilitarBoton(btnBuscar, false);
            //    }
            //}

        }

        private void pintarResultado(Object resultado)
        {
            //String buscador1 = "";
            //String buscador2 = "";
            //habilitarBoton(btnBuscar,true);

            //switch (movimiento)
            //{
            //    case EsquemaMovimientosAlmacen.Compra:
            //        proveedor = (Proveedor)resultado;
            //        buscador1 = proveedor.clave;
            //        buscador2 = proveedor.nombre;
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //        pretransferencia = (Pretransferencia)resultado;
            //        buscador1 = pretransferencia.folio;
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionCliente:
            //        tickets = (List<MovimientoAlmacenEncabezado>)resultado;
            //        buscador1 = tbBuscador1.Text;
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //        movimientoAlmacen = (MovimientoAlmacenEncabezado)resultado;
            //        buscador1 = movimientoAlmacen.folio;
            //        break;
            //}

            //tbBuscador1.Text = buscador1;
            //tbBuscador2.Text = buscador2;

            //btnBuscar.Focus();
        }

        private void buscadorKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //busquedaPorTextBox(sender,e);
                buscarOrigenesEnter();
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                busquedaAvanzada(sender);
            }
        }

        private void busquedaAvanzada(Object sender)
        {
            //TextBox textBox = (TextBox)sender;
            //EsquemaBusquedaAvanzada esquema = 0;
            //switch (movimiento)
            //{
            //    case EsquemaMovimientosAlmacen.Compra:
            //        esquema = EsquemaBusquedaAvanzada.Proveedores;
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //        esquema = EsquemaBusquedaAvanzada.Pretransferencia;
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionCliente:
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //        esquema = EsquemaBusquedaAvanzada.Compras;
            //        break;
            //}

            //if (esquema != 0)
            //{
            //    WFBusquedaAvanzadaCatalogos wfBusquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, esquema, textBox.Text);
            //    wfBusquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(manejoResultadoBusquedaAvanzada);
            //    wfBusquedaAvanzada.ShowDialog();

            //    btnBuscar.Focus();
            //}            
        }

        public void manejoResultadoBusquedaAvanzada(String id)
        {
            Result<Object> res = busquedaPreselector.busquedaPorId(movimiento, id);
            if (res != null)
            {
                if (res.isSuccess())
                {
                    pintarResultado(res.getResult());
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void validarEntradaTexto(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 22)
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 3)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void buscarOrigenesEnter()
        {
            //try
            //{
            //    tbBuscador1.Text = proveedor.clave;
            //    tbBuscador2.Text = proveedor.nombre;

            //    checkArticulos.Clear();
            //    gridArticulos.Clear();
            //    dgvArticulos.DataSource = null;
            //    pnlArticulos.Controls.Clear();
            //    listaCheckOrigenes = new List<CheckBox>();
            //    pnlOrigen.Controls.Clear();
            //    bool exito = false;

            //    habilitarBoton(btnBuscar, false);
            //    tbBuscador1.Enabled = false;
            //    tbBuscador2.Enabled = false;

            //    switch (movimiento)
            //    {
            //        case EsquemaMovimientosAlmacen.Compra:
            //exito = llenarOrigenes(iOrdenCompra.consultaPorProveedor(proveedor.idProveedor));
            //            break;
            //        case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //            exito = llenarOrigenes(pretransferencia);
            //            break;
            //        case EsquemaMovimientosAlmacen.DevolucionCliente:
            //            exito = llenarOrigenes(tickets);
            //            break;
            //        case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //            exito = llenarOrigenes(movimientoAlmacen);
            //            break;
            //    }

            //    if (!exito)
            //    {
            //        habilitarBoton(btnBuscar, false);
            //        tbBuscador1.Enabled = true;
            //        tbBuscador2.Enabled = true;
            //        MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //catch (Exception)
            //{
            //    habilitarBoton(btnBuscar, false);
            //    tbBuscador1.Enabled = true;
            //    tbBuscador2.Enabled = true;
            //}
        }

        private void buscarOrigenes(object sender, EventArgs e)
        {
            //checkArticulos.Clear();
            //gridArticulos.Clear();
            //dgvArticulos.DataSource = null;
            //pnlArticulos.Controls.Clear();
            //listaCheckOrigenes = new List<CheckBox>();
            //pnlOrigen.Controls.Clear();      
            //bool exito = false;

            //habilitarBoton(btnBuscar, false);
            //tbBuscador1.Enabled = false;
            //tbBuscador2.Enabled = false;

            //switch (movimiento)
            //{
            //    case EsquemaMovimientosAlmacen.Compra:
            //        exito = llenarOrigenes(iOrdenCompra.consultaPorProveedor(proveedor.idProveedor));
            //        break;
            //    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
            //        exito = llenarOrigenes(pretransferencia);
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionCliente:
            //        exito = llenarOrigenes(tickets);
            //        break;
            //    case EsquemaMovimientosAlmacen.DevolucionProveedor:
            //        exito = llenarOrigenes(movimientoAlmacen);
            //        break;
            //}

            //if(!exito)
            //{
            //    habilitarBoton(btnBuscar, false);
            //    tbBuscador1.Enabled = true;
            //    tbBuscador2.Enabled = true;
            //    MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void llenarDGV(EsquemaMovimientosAlmacen mov)
        {

            if ((int)mov == 1)
            {
                dgvPremovimiento.DataSource = iOrdenCompra.consultaPreOrdenPendientes(mov).PreOrdenC;
            }
            else
            {
                dgvPremovimiento.DataSource = iOrdenCompra.consultaPreOrdenPendientes(mov).PreOrdenT;

            }

            //dgvPremovimiento.DataSource = iOrdenCompra.consultaPreOrdenPendientes();


            //habilitarBoton(btnContinuar, dt.Rows.Count > 0);

            //dgvPremovimiento.Columns["idPremovimiento"].Visible = false;
            //dgvPremovimiento.Columns["folio"].Visible = false;
            //dgvPremovimiento.Columns["nombreOrigen"].HeaderText = plantilla.headerOrigen;
            //dgvPremovimiento.Columns["descripcion"].HeaderText = "DESCRIPCIÓN";   


        }

        private void checkTodos(object sender, EventArgs e)
        {
            bool isCheck = ((CheckBox)sender).Checked;
            foreach (CheckBox chk in listaCheckArticulos)
            {
                if (chk.Checked != isCheck)
                {
                    chk.Checked = isCheck;
                }
            }
        }

        private OrigenMovimiento respuestaCompositor(String uri)
        {
            OrigenMovimiento om = null;
            switch (movimiento)
            {
                case EsquemaMovimientosAlmacen.Compra:
                    om = crearOrigenMovimiento(ArchivoPartitura.cargarPartituraOrdenCompra(uri));
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    om = crearOrigenMovimiento(ArchivoPartitura.cargarPartituraPretransferencia(uri));
                    break;
            }

            return om;
        }

        private OrigenMovimiento crearOrigenMovimiento(List<OrdenCompraDetalle> list)
        {
            List<int> articulos = new List<int>();
            List<int> origenes = new List<int>();
            if (list.Count > 0)
            {
                origenes.Add(list[0].id_orden_compra);
                foreach (var item in list)
                {
                    articulos.Add(item.id_orden_compra_detalle);
                }

                return new OrigenMovimiento(movimiento, EsquemaSelectorOrigen.Archivo, articulos, origenes);
            }
            else
            {
                return null;
            }

        }
        
        private OrigenMovimiento crearOrigenMovimiento(List<PretransferenciaDetalle> list)
        {
            List<int> articulos = new List<int>();
            List<int> origenes = new List<int>();
            if (list.Count > 0)
            {
                origenes.Add(list[0].id_pretransferencia);
                foreach (var item in list)
                {
                    articulos.Add(item.id_pretransferencia_detalle);
                }
                return new OrigenMovimiento(movimiento, EsquemaSelectorOrigen.Archivo, articulos, origenes);
            }
            else
            {
                return null;
            }
        }

        private void enviarPrincipal(int idPremov)
        {
            OrigenMovimiento om = new OrigenMovimiento(movimiento, selector, new List<int>(), new List<int>());
            WFMovimientoAlmacen movAlm = new WFMovimientoAlmacen(new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOOrdenCompra(), new DAOOrdenCompraDetalle(), new DAOPretransferencia(), om, new DAOSucursal(), new DAOAlmacen(), new DAOProveedor(), new DAODatosFacturacion(), new DAOCliente(), new DAOUnidadDeMedida(), new DAOImpuesto(), new DAOArticulo(), new DAOMovimientoAlmacenDetalleArticulo(), new DAOArticuloExistencia(), new DAOArticuloProveedor(), new DAOFolioFiscal(), new DAOMovimientoAlmacenReglas(), new DAOCaja(), new DAOArticuloAdicionales(), new DAOVariableConfiguracion(), new DAOPromocion(), new DAOTransaccionBanco(), new DAOUsuarioSantander(), new DAOTicketBancomer(), new DAOMovimientoCategoria(), idPremov,false);
            movAlm.StartPosition = FormStartPosition.CenterScreen;
            if (!movAlm.errorCargar)
            {
                movAlm.ShowDialog();
                this.Close();
            }
        }

        private void enviarPrincipal(OrigenMovimiento om)
        {
            WFMovimientoAlmacen movAlm = new WFMovimientoAlmacen(new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOOrdenCompra(), new DAOOrdenCompraDetalle(), new DAOPretransferencia(), om, new DAOSucursal(), new DAOAlmacen(), new DAOProveedor(), new DAODatosFacturacion(), new DAOCliente(), new DAOUnidadDeMedida(), new DAOImpuesto(), new DAOArticulo(), new DAOMovimientoAlmacenDetalleArticulo(), new DAOArticuloExistencia(), new DAOArticuloProveedor(), new DAOFolioFiscal(), new DAOMovimientoAlmacenReglas(), new DAOCaja(), new DAOArticuloAdicionales(), new DAOVariableConfiguracion(), new DAOPromocion(), new DAOTransaccionBanco(), new DAOUsuarioSantander(), new DAOTicketBancomer(), new DAOMovimientoCategoria(), 0,false);
            movAlm.StartPosition = FormStartPosition.CenterScreen;
            if (!movAlm.errorCargar)
            {
                movAlm.ShowDialog();
                this.Close();
            }
        }

        private void habilitarBoton(Button button, bool habilitar)
        {
            button.Enabled = habilitar;
            if (habilitar)
            {
                button.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                button.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            }
            else
            {
                button.BackColor = System.Drawing.SystemColors.ControlLight;
                button.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void tbConsulta_TextChanged(object sender, EventArgs e)
        {
            //btnConsulta.Enabled = !string.IsNullOrWhiteSpace(tbConsulta.Text);
        }

        private void dgvPremovimiento_SelectionChanged(object sender, EventArgs e)
        {

            string valor = "";
            foreach (DataGridViewRow row in dgvPremovimiento.SelectedRows)
            {


                valor = dgvPremovimiento.Rows[dgvPremovimiento.CurrentRow.Index].Cells[0].Value.ToString();

                string v = valor;


            }

            idPremov = valor == "" ? 0 : Convert.ToInt32(valor);



        }
    }


}
