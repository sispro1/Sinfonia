using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.Modelos;
using WindowsForms.Extensiones;
using Core.Interfaces.Repositorio;
using System.Threading.Tasks;
using Core.Modelos;
using WindowsForms.Auxiliares;
using Core.Interfaces.Articulo;
using Repositorio.Catalogo;
using Repositorio.MovimientosAlmacen;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Repositorio;
using WindowsForms.Loader;
using Negocio.Preselector;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using FabricaEnlaceBanco.Controladores;
using Core.Interfaces.Promocion;
using WindowsForms.PuntoDeVenta;
using Repositorio.MovimientosCaja;
using Core.Interfaces.PuntoDeVenta;
using System.Data.SqlClient;
using WindowsForms.Impresiones;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Drawing.Printing;
using Reportes;
using FunGenerales;
using System.Text;
using Repositorio.EnlaceBanco;
using System.Runtime.Serialization;
using System.Net;
using System.IO;
using System.Runtime.Serialization.Json;
using Profact.TimbraCFDI.Complementos.Aerolineas;
using System.Data;
using Repositorio.Extensions.DatabaseExtensions;
using System.Runtime.InteropServices;
using MySqlX.XDevAPI;
using Profact.TimbraCFDI.wsReference33;

namespace WindowsForms.MovimientosAlmacen
{
    public partial class WFMovimientoAlmacen : WindowsFormMonitoreable, IMensajesEnPuntoVenta
    {
        IMovimientoAlmacenEncabezado iMAE;
        IMovimientoAlmacenDetalle iMAD;
        IOrdenCompraABC iOC;
        IOrdenCompraDetalle iOCD;
        IPretransferenciaABC iPretransferencia;
        IPretransferenciaDetalleABC iPretransferenciaDetalle;
        OrigenMovimiento orgMov;
        ISucursal iSuc;
        IMovimientoCategoria iMovCat;
        IAlmacenABC iAlmacen;
        int idProveedor = 0;
        int idCliente = 0;
        ControladorEncabezado ctlEncabezado = new ControladorEncabezado();
        List<int> lstOrdenes = new List<int>();
        List<TransaccionBanco> lstTB = new List<TransaccionBanco>();
        IProveedorRepositorio iProveedor;
        IFolioFiscal iFolioFiscal;
        IDatosFacturacion iDF;
        ICliente iCliente;
        IImpuestoRespositorio iImpuesto;
        IArticuloInfoGeneralABC iAIG;
        IArticuloExistenciaABC iArticuloExistencia;
        IMovimientoAlmacenReglas iReglas;
        IArticuloAdicionalesABC iArticuloAdicionales;
        ICajaRepositorio iCaja;
        IArticuloProveedorABC iAP;
        IVariablesConfiguracion iVC;
        ITransaccionBanco iTB;
        IUsuarioSantander iUS;
        IPromocion iPromocion;
        ITicketBancomer iTicketBancomer;
        IVenta iV;
        ControladorDetalle ctlDetalle;
        ControladorDetalleArticulo ctlDetalleArticulo;
        ControladorTotales ctlTotales;
        ControladorEnlaces ctlEnlaces;
        List<Control> lstControlesEncabezado = new List<Control>();
        List<Control> lstControlesDetalle = new List<Control>();
        MovimientoAlmacenReglas reglas = null;
        string folioGenerado;
        string folioGenerado2;
        string folioImprimir;
        string fechaImprimir;
        int idDatosFacturacion = 0;
        int PremovimientoSalida = 0;
        //FolioFiscal
        int idFolioFiscal;
        //CONSTANTES PARA TABLA ARTICULOS
        int _ivaTasa = 0;
        int _iepsTasa = 1;
        const int _IdArticulo = 2;
        const int _IdUnidadMedida = 3;
        const int _Consecutivo = 4;
        const int _Clave = 5;
        const int _Nombre = 6;
        const int _Cantidad = 7;
        const int _Unidad = 8;
        const int _Costo = 9;
        const int _Subtotal = 10;
        const int _IVA_CALCULADO = 11;
        const int _IEPS_CALCULADO = 12;
        const int _Importe = 13;
        const int _IdMovimientoAlmacenDetalle = 14;
        const int _esUnidadCompra = 15;
        const int _relacionVenta = 16;
        const int _idProveedor = 17;
        const int _claveFamilia = 17;
        const int _claveAgrupador = 18;
        const int _claveLinea = 19;
        WFLoader l;
        private bool cargo = true;
        private bool esPremovimiento = false;
        public bool errorCargar = false;
        public string mensajeError = "";
        List<UnidadDeMedida> unidades = null;
        int tipoMonitoreo = 0;
        private DatosCompra.Datos datos = new DatosCompra.Datos();
        private DatosCompra.Articulos[] articulos;
        private DatosCompra.Totales[] totales;
        bool PermiteLibre = false;

        string AndroidID = "";


        bool PermiteCompraLibre = false;

        bool TransaccionSantander = false;

        private string VComercio;
        private string VCliente;
        //private frmXML frmxml = new frmXML();
        private string XML = "";
        private string numeroOperacion = "";
        private string autorizacion = "";

        private bool aplicaFirma = false;

        ParametrosSantander transSantander;
        ITransaccionBanco iTrans;
        bool imprimirVale = false;
        decimal totalVale = 0;

        bool compraCompleta = false;
        bool vieneDeGuardar = false;

        bool transferCompleta = false;



        int idmovAlmacen = 0;


        string s1 = "";

        string nomRecibo = "";

        public WFMovimientoAlmacen(IMovimientoAlmacenEncabezado _iMAE, IMovimientoAlmacenDetalle _iMAD, IOrdenCompraABC _iOC, IOrdenCompraDetalle _iOCD, IPretransferenciaABC _iPretransferencia, OrigenMovimiento _orgMov, ISucursal _iSuc, IAlmacenABC _iAlmacen, IProveedorRepositorio _iProveedor, IDatosFacturacion _iDF, ICliente _iCliente, IUnidadesDeMedida _iUM, IImpuestoRespositorio _iImpuesto, IArticuloInfoGeneralABC _iAIG, IMovimientoAlmacenDetalleArticulo _iMovAlmDetArt, IArticuloExistenciaABC _iArticuloExistencia, IArticuloProveedorABC _iAP, IFolioFiscal _iFolioFiscal, IMovimientoAlmacenReglas _iReglas, ICajaRepositorio iCaja, IArticuloAdicionalesABC _iArticuloAdicional, IVariablesConfiguracion iVC, IPromocion _iPromocion, ITransaccionBanco _iTB, IUsuarioSantander _iUS, ITicketBancomer _iTicketBancomer, IMovimientoCategoria _iMovCat, int _idPremovimiento, bool _transaccionSantander)
        {
            folioImprimir = "";
            fechaImprimir = "";
            this.iMAE = _iMAE;
            this.iMAD = _iMAD;
            this.iOC = _iOC;
            this.iOCD = _iOCD;
            this.iPretransferencia = _iPretransferencia;
            this.iPretransferenciaDetalle = new DAOPretrasnferenciaDetalle();
            this.orgMov = _orgMov;
            this.iSuc = _iSuc;
            this.iAlmacen = _iAlmacen;
            this.iProveedor = _iProveedor;
            this.iDF = _iDF;
            this.iCliente = _iCliente;
            this.iImpuesto = _iImpuesto;
            this.iAIG = _iAIG;
            this.iArticuloExistencia = _iArticuloExistencia;
            this.iFolioFiscal = _iFolioFiscal;
            this.iReglas = _iReglas;
            this.iCaja = iCaja;
            this.iArticuloAdicionales = _iArticuloAdicional;
            this.iAP = _iAP;
            this.iVC = iVC;
            this.iTB = _iTB;
            this.iUS = _iUS;
            this.iPromocion = _iPromocion;
            this.iTicketBancomer = _iTicketBancomer;
            this.iMovCat = _iMovCat;
            this.PremovimientoSalida = _idPremovimiento;
            this.TransaccionSantander = _transaccionSantander;


            iV = new Repositorio.PuntoDeVenta.DAOVenta();

            iTrans = new DAOTransaccionBanco();

            Result<List<UnidadDeMedida>> resUn = _iUM.consultarCatalogoCompleto();



            if (resUn.isSuccess())
            {
                unidades = resUn.getResult();
            }

            InitializeComponent();
            cargarUltimoFolio();
            validacionesOrigen();
            cargarCombos();
            CargarPuedeAgregarLibre();
            cmbTipoMovimiento.DataSource = Enum.GetValues(typeof(EsquemaMovimientosAlmacen));
            cmbOrigen.DataSource = Enum.GetValues(typeof(EsquemaSelectorOrigen));
            cmbTipoMovimiento.SelectedIndexChanged += cmbSelectedIndexChanged;
            cmbOrigen.SelectedIndexChanged += cmbSelectedIndexChanged;
            if (PremovimientoSalida != 0)
            {
                esPremovimiento = true;
            }
            cargo = ctlEncabezado.construirVista(iMAE, _iOC, _iPretransferencia, orgMov.movimiento, orgMov.selectorOrigen, orgMov.listaOrigenes, lstControlesEncabezado, gpInfoGeneral.Width, proveedorErrores, iProveedor, orgMov.listaArticulos.Count, esPremovimiento);
            ctlEncabezado.cambioAlmacen += cambioAlmacenSeleccionado;
            buscarReglasMovimientoAlmacen();
            obtenerControlesDetalle();
            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Merma) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.ConsumoInterno))
            {
                lblTipo.Visible = true;
                cmbTipo.Visible = true;
                llenarComboTipo((int)orgMov.movimiento);
            }
            ctlDetalle = new ControladorDetalle(iMAE, iMAD, iOC, iOCD, iPretransferencia, iAIG, orgMov, lstControlesDetalle, dgvArticulos, tbClaveArticulo, tbNombreArticulo, tbCantidad, tbCosto, tbDescuento, tbImporte, lblIVA, tbIVA, lblIEPS, tbIEPS, cmbUnidad, btnAgregar, btnEliminar, btnLimpiarDetalle, iArticuloExistencia, _iUM, _iAP, iArticuloAdicionales, PremovimientoSalida,PermiteLibre, tbClave);
            ctlDetalle.articuloAgregado += articuloAgregado;
            ctlDetalle.cambioFila += cambioFila;
            ctlDetalle.gridRepintado += gridRepintado;
            ctlDetalle.ultimaFilaEliminada += accionesGridVacio;
            ctlDetalle.articuloBuscado += articuloBuscado;
            ctlDetalleArticulo = new ControladorDetalleArticulo(tbRelacionCompraVenta, tbExistenciaActual, tbPrecioVentaCompra, chkPreciosCostosUnidad, _iMovAlmDetArt, lblPrecio);
            ctlDetalleArticulo.cambioCheckPreciosCostosUC += cambioCheckPreciosCostosUC;
            ctlTotales = new ControladorTotales(tbTotalArticulos, tbTotalCantidad, tbTotalDesc, tbSubtotal, tbIVATotales, tbIEPSTotales, tbTotal);
            cargarTodo();
            this.Text = obtenerNombreMovimiento();

            if (orgMov.listaOrigenes.Count > 0)
            {
                idmovAlmacen = orgMov.listaOrigenes[0];
            }

            if (errorCargar || !cargo || ctlDetalle.errorCarga)
            {
                mensajeError += ctlEncabezado.mensajeError + ctlDetalle.mensajeError;
                errorCargar = true;
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            centrarLetreroTipoMovimiento();
            mostrarBotonReimprimir();
            cambiarAltoPantalla();
            estiloGrid();

            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.ConsumoInterno))
            {
                chkPre.Visible = true;

            }
            else
            {
                chkPre.Visible = false;
                esPremovimiento = false;

            }

            if (!orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.ConsumoInterno) && !orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Merma) && !orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
            {
                lblTipo.Visible = false;
                cmbTipo.Visible = false;

            }
            //else
            //{
            //    lblTipo.Visible = true;
            //    cmbTipo.Visible = true;

            //    llenarComboTipo((int)orgMov.movimiento);
            //}

            if (PremovimientoSalida != 0)
            {
                lblTipo.Visible = false;
                cmbTipo.Visible = false;
            }
            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra) && idmovAlmacen > 0)
            {

                if (!btnGuardar.Visible)
                {
                    btnImprimirSello.Visible = true;
                    chcompleto.Visible = true;
                }
            }

            
            if (PremovimientoSalida != 0)
            {
                buscarPremovimiento(PremovimientoSalida);

                cmbTipoMovimiento.Visible = false;
                lblTipoMovimiento.Visible = false;
                cmbTipo.Visible = false;
                lblTipo.Visible = false;
                tbObservaciones.Enabled = true;
            }

          



           

            btnQR.Visible = false;
        }

        private void CargarPuedeAgregarLibre()
        {
            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PERMITE_TRANSFER_LIBRE");

            if (res.isSuccess())
            {
                PermiteLibre = Convert.ToBoolean(res.getResult().valor);

                
            }
            
        }

        private void cargarIngresarCompraLibre()
        {
                Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "PERMITE_COMPRA_LIBRE");

                if (res.isSuccess())
                {
                    PermiteCompraLibre = Convert.ToBoolean(res.getResult().valor);


                }


        }

        private void llenarComboTipo(int id_tipoMov)
        {
            Result<List<MovAlmCat>> resS = iMovCat.consultarPorClave(id_tipoMov);

            if (resS.isSuccess())
            {
                List<MovAlmCat> lstSucursales = resS.getResult();
                lstSucursales.Insert(0, new MovAlmCat(0, "-- Seleccione --"));


                cmbTipo.DataSource = lstSucursales;
                cmbTipo.DisplayMember = "nombreMovCat";
                cmbTipo.ValueMember = "IdMovAlmCat";
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalgo", "MovimientoCategoria");
                errorCargar = true;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            iniciarMonitoreoPorTipoMov();

            tbCosto.ReadOnly = true;
        }

        private void iniciarMonitoreoPorTipoMov()
        {
            switch (orgMov.movimiento)
            {
                case EsquemaMovimientosAlmacen.Compra:
                    tipoMonitoreo = (int)EsquemaModulos.compras;
                    // btnImprimirEtiqueta.Visible = true;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    tipoMonitoreo = (int)EsquemaModulos.transfernciaSuccursalEntrada;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    tipoMonitoreo = (int)EsquemaModulos.transferenciaSucursalSalida;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                    tipoMonitoreo = (int)EsquemaModulos.transferenciaAlmacen;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada:
                    tipoMonitoreo = (int)EsquemaModulos.transferenciaAlmacen;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida:
                    tipoMonitoreo = (int)EsquemaModulos.transferenciaAlmacen;
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                    tipoMonitoreo = (int)EsquemaModulos.auditoria;
                    break;
                case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                    tipoMonitoreo = (int)EsquemaModulos.auditoria;
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    tipoMonitoreo = (int)EsquemaModulos.devolucionCliente;
                    break;
                case EsquemaMovimientosAlmacen.AjusteInventario:
                    tipoMonitoreo = (int)EsquemaModulos.ajusteInventario;
                    break;
                case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
                    tipoMonitoreo = (int)EsquemaModulos.ajusteInventario;
                    break;
                case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
                    tipoMonitoreo = (int)EsquemaModulos.ajusteInventario;
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    tipoMonitoreo = (int)EsquemaModulos.devolucionProveedor;
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaSalida:
                    tipoMonitoreo = (int)EsquemaModulos.auditoria;
                    break;
                case EsquemaMovimientosAlmacen.Venta:
                    tipoMonitoreo = (int)EsquemaModulos.venta;
                    break;
                case EsquemaMovimientosAlmacen.Merma:
                    tipoMonitoreo = (int)EsquemaModulos.merma;
                    break;
                case EsquemaMovimientosAlmacen.ConsumoInterno:
                    tipoMonitoreo = (int)EsquemaModulos.auditoria;
                    break;
                case EsquemaMovimientosAlmacen.Caducado:
                    tipoMonitoreo = (int)EsquemaModulos.caducado;
                    break;
            }

            this.iniciarMonitoreo(tipoMonitoreo);
        }

        private void estiloGrid()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvArticulos.DefaultCellStyle = dataGridViewCellStyle2;
        }

        private void cambiarAltoPantalla()
        {
            int alto = 0;
            alto += this.gpInfoGeneral.Height;
            alto += this.gbListaArticulos.Height;
            alto += this.groupBox2.Height;
            alto += 100;
            this.Height = alto;
        }

        private void mostrarBotonReimprimir()
        {
            //if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
            {
                if (orgMov.listaOrigenes.Count > 0)
                {
                    int idMovAlm = orgMov.listaOrigenes[0];
                    Result<List<TransaccionBanco>> res = iTB.consultarTransaccionBanco(idMovAlm);

                    if (res.isSuccess())
                    {
                        lstTB = res.getResult();
                        btnReimprimir.Visible = true;

                        /*if (lstTB[0].banco.Equals(BancosEnlace.Santander.ToString()))
                            ctlEnlaces = new ControladorEnlaces(this, iTB, iUS, iVC, BancosEnlace.Santander);
                        else if (lstTB[0].banco.Equals(BancosEnlace.Bancomer.ToString()))
                            ctlEnlaces = new ControladorEnlaces(this, iTB, iUS, iVC, BancosEnlace.Bancomer);
                        Result<bool> resEB = ctlEnlaces.realizaEnlanceBanco();
                        if (resEB.isSuccess())
                            btnReimprimir.Visible = true;
                        */
                    }
                }
            }
            else if (orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta) && PremovimientoSalida == 0)
            {
                btnReimprimir.Visible = true;
                btnReimprimir.Text = "Reimprimir";

                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                {
                    btnImprimirSello.Visible = true;
                }
            }
            else if (PremovimientoSalida != 0)
            {
                btnReimprimir.Visible = true;
                this.btnReimprimir.Location = new System.Drawing.Point(300, 10);

                btnReimprimir.Text = "Imprimir premovimiento";
            }
            /*if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta)) {
                int idMovAlm = orgMov.listaOrigenes[0];
                Result<List<FormatoTicketBancomer>> resticketBancomer = iTicketBancomer.consultarPorIdMovimientoCaja
            }*/
        }

        public void centrarLetreroTipoMovimiento()
        {
            int x, l;
            x = btnConsultar.Location.X + btnConsultar.Size.Width;
            l = (btnPartitura.Visible ? btnPartitura.Location.X : btnGuardar.Location.X) - x;
            this.lblTipoMovimiento.Location = new System.Drawing.Point(x, 9);
            this.lblTipoMovimiento.Size = new System.Drawing.Size(l, 39);
        }

        void articuloBuscado(int idArticulo)
            {
            Result<VariableConfiguracion> res = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "MOSTRAR_EXISTENCIA");

            if (res.isSuccess())
            {
                if (res.getResult().valor.ToUpper().Equals("TRUE"))
                {
                    ctlDetalleArticulo.llenarDetalleArticulo(idArticulo);
                }
            }
        }

        private void articuloAgregado()
        {
            if (orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Origenes) || orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Archivo))
            {
                chkSoloProveedor.Enabled = false;
                tbClave.Enabled = false;
                tbNombreProveedor.Enabled = false;
            }
            else
            {
                cmbAlmacen.Enabled = false;
                cmbAlmacenOrigen.Enabled = false;
                chkSoloProveedor.Enabled = false;
                tbClave.Enabled = false;
                tbNombreProveedor.Enabled = false;
            }

            ctlDetalleArticulo.limpiarDetalleArticulo();
        }

        /// <summary>
        /// Valida las reglas entre el tipo de movimiento y el selector de origen con los datos enviados del preselector
        /// </summary>
        private void validacionesOrigen()
        {
            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
            {
                if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
                {
                    //this.Close();
                    MessageBox.Show("Solo hay Consulta en Venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                if (orgMov.listaOrigenes.Count > 1)
                {
                    MessageBox.Show("En Consulta solo debe de haber un folio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //this.Close();
                }
            }
            if (orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                btnGuardar.Visible = false;
                btnLimpiar.Visible = false;
            }
        }

        /// <summary>
        /// Cambia la cadena de ids de origenes a una lista de enteros
        /// </summary>
        private void obtenerOrdenes()
        {
            if (!string.IsNullOrWhiteSpace(tbIDs.Text))
            {
                string[] ordenes = tbIDs.Text.Split(',');
                orgMov.listaOrigenes.Clear();
                foreach (string id in ordenes)
                {
                    orgMov.listaOrigenes.Add(Convert.ToInt32(id));
                }
            }
        }

        private void cargarTodo()
        {
            obtenerOrdenes();
            validacionesOrigen();
            obtenerControlesEncabezado();
            reiniciarControles();
            cargo = ctlEncabezado.construirVista(iMAE, iOC, iPretransferencia, orgMov.movimiento, orgMov.selectorOrigen, orgMov.listaOrigenes, lstControlesEncabezado, gpInfoGeneral.Width, proveedorErrores, iProveedor, orgMov.listaArticulos.Count, esPremovimiento);
            obtenerControlesDetalle();


            if (ctlEncabezado.mae != null)
            {
                folioImprimir = ctlEncabezado.mae.folio;
                fechaImprimir = ctlEncabezado.mae.fechaRegistro.ToString("dd/MM/yyyy hh:mm:ss tt");
            }




            //obtenerIDsArts();
            //if (!orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
            ctlDetalle.llenarGrid(esPremovimiento);

            if ((esPremovimiento && Sesion.usuario.idPerfil == 14) || PremovimientoSalida != 0)
            {
                btnGuardar.Visible = true;
                btnLimpiar.Visible = true;
            }
        }

        /// <summary>
        /// Cambia la cadena de ids de artículos a una lista de enteros
        /// </summary>
        private void obtenerIDsArts()
        {
            string[] IDsArts = tbIDsArts.Text.Split(',');
            orgMov.listaArticulos.Clear();

            foreach (string ID in IDsArts)
            {
                if (!string.IsNullOrWhiteSpace(ID))
                {
                    orgMov.listaArticulos.Add(Convert.ToInt32(ID));
                }
            }
        }

        /// <summary>
        /// Llena la lista de controles del detalle de artículo
        /// </summary>
        private void obtenerControlesDetalle()
        {
            lstControlesDetalle.Clear();

            foreach (Control control in gbListaArticulos.Controls)
            {
                lstControlesDetalle.Add(control);
            }
        }

        /// <summary>
        /// Llena todos los combobox de la pantalla
        /// </summary>
        private void cargarCombos()
        {
            //ENCABEZADO
            Result<List<Sucursal>> resS = iSuc.consultarCatalogoCompleto();

            if (resS.isSuccess())
            {
                List<Sucursal> lstSucursales = resS.getResult();
                var miSucursal = lstSucursales.FirstOrDefault(s => s.IdSucursal == Sesion.usuario.idSucursal);
                if (miSucursal != null) lstSucursales.Remove(miSucursal);
                lstSucursales.Insert(0, new Sucursal(0, "-- Seleccione --"));

                cmbSucursalDestino.DataSource = lstSucursales;
                cmbSucursalDestino.DisplayMember = "Nombre";
                cmbSucursalDestino.ValueMember = "IdSucursal";

                cmbSucursalOrigen.DataSource = lstSucursales;
                cmbSucursalOrigen.DisplayMember = "Nombre";
                cmbSucursalOrigen.ValueMember = "IdSucursal";
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalgo", "Sucursal");
                errorCargar = true;
            }

            Result<List<Almacen>> resA = iAlmacen.consultarCatalogoCompleto();

            if (resA.isSuccess())
            {
                List<Almacen> lstAlmacenes = resA.getResult();
                List<Almacen> lstAlms = new List<Almacen>();
                //lstAlmacenes.Insert(0, new Almacen(0, "-- Seleccione --"));
                lstAlms.Add(new Almacen(0, "vacio", "-- Seleccione --", false, true));

                foreach (Almacen alm in lstAlmacenes)
                {

                    if (alm.Activo) lstAlms.Add(alm);
                }

                if ((Sesion.usuario.idPerfil != 1 && Sesion.usuario.idPerfil != 14))
                {
                    lstAlms = (from a in lstAlms
                               where a.IdAlmacen != 3 && !a.Clave.EndsWith("0") && !a.Clave.EndsWith("7")
                               select a).ToList();
                }

                cmbAlmacen.DataSource = lstAlms;
                cmbAlmacen.DisplayMember = "Nombre";
                cmbAlmacen.ValueMember = "IdAlmacen";

                List<Almacen> lstAlmacenesOrigen = lstAlms.ToList();
                cmbAlmacenOrigen.DataSource = lstAlmacenesOrigen;
                cmbAlmacenOrigen.DisplayMember = "Nombre";
                cmbAlmacenOrigen.ValueMember = "IdAlmacen";

                List<Almacen> lstAlmacenesDestino = lstAlms.ToList();
                cmbAlmacenDestino.DataSource = lstAlmacenesDestino;
                cmbAlmacenDestino.DisplayMember = "Nombre";
                cmbAlmacenDestino.ValueMember = "IdAlmacen";
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalgo", "Almacén");
                errorCargar = true;
            }
        }

        /// <summary>
        /// Llena la lista de controles del encabezado
        /// </summary>
        private void obtenerControlesEncabezado()
        {
            lstControlesEncabezado.Clear();

            foreach (Control control in gpInfoGeneral.Controls)
            {
                lstControlesEncabezado.Add(control);
            }
        }

        /// <summary>
        /// Oculta todos los controles del encabezado y los quita el errorProvider 
        /// </summary>
        private void reiniciarControles()
        {
            foreach (Control control in lstControlesEncabezado)
            {
                //control.Text = "";
                control.Visible = false;
                proveedorErrores.SetError(control, "");
            }
        }

        private void cerrar()
        {
            if (ctlEncabezado.sinCambios() && ctlDetalle.sinCambios())
            {
                this.Close();
            }
            else
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void limpiar()
        {
            orgMov = new OrigenMovimiento(orgMov.movimiento, EsquemaSelectorOrigen.Libre, new List<int>(), new List<int>());

            if (ctlEncabezado.sinCambios() && ctlDetalle.sinCambios())
            {
                ctlEncabezado.limpiar();
                ctlEncabezado.establecerOrigenYListas(orgMov.selectorOrigen, orgMov.listaOrigenes);
                ctlDetalle.limpiarSP();
                ctlDetalle.limpiarGdvArticulos();
                ctlDetalle.establecerOrigenYListas(orgMov.selectorOrigen, orgMov.listaOrigenes, orgMov.listaArticulos);
                ctlTotales.limpiarCampos();
                ctlDetalleArticulo.limpiarDetalleArticulo();
            }
            else
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    ctlEncabezado.limpiar();
                    ctlEncabezado.establecerOrigenYListas(orgMov.selectorOrigen, orgMov.listaOrigenes);
                    ctlDetalle.limpiarSP();
                    ctlDetalle.limpiarGdvArticulos();
                    ctlDetalle.establecerOrigenYListas(orgMov.selectorOrigen, orgMov.listaOrigenes, orgMov.listaArticulos);
                    ctlTotales.limpiarCampos();
                    ctlDetalleArticulo.limpiarDetalleArticulo();
                }
            }
        }

        private void cambioAlmacenSeleccionado(int idAlmacen)
        {
            ctlDetalleArticulo.establecerIdAlmacenActual(idAlmacen);
        }

        private void cmbSelectedIndexChanged(object sender, EventArgs e)
        {
            EsquemaMovimientosAlmacen ema = (EsquemaMovimientosAlmacen)cmbTipoMovimiento.SelectedValue;
            orgMov.movimiento = ema;
            EsquemaSelectorOrigen eso = (EsquemaSelectorOrigen)cmbOrigen.SelectedValue;
            orgMov.selectorOrigen = eso;
            cargarTodo();

            if (!eso.Equals(EsquemaSelectorOrigen.Libre))
            {
                if (string.IsNullOrWhiteSpace(tbIDs.Text))
                {
                    MessageBox.Show("Lista vacía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    obtenerOrdenes();
                    bool cargo = ctlEncabezado.construirVista(iMAE, iOC, iPretransferencia, ema, eso, orgMov.listaOrigenes, lstControlesEncabezado, gpInfoGeneral.Width, proveedorErrores, iProveedor, orgMov.listaArticulos.Count, esPremovimiento);

                    if (!cargo)
                    {
                        ctlEncabezado.limpiar();
                        MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                tbClave.Text = "";
                tbClave.Enabled = false;
                tbNombreProveedor.Text = "";
                tbNombreProveedor.Enabled = false;
                chkSoloProveedor.Checked = false;
            }
            else
            {
                bool cargo = ctlEncabezado.construirVista(iMAE, iOC, iPretransferencia, ema, eso, lstOrdenes, lstControlesEncabezado, gpInfoGeneral.Width, proveedorErrores, iProveedor, orgMov.listaArticulos.Count, esPremovimiento);

                if (!cargo)
                {
                    ctlEncabezado.limpiar();
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                tbClave.Text = "";
                tbClave.Enabled = true;
                tbNombreProveedor.Text = "";
                tbNombreProveedor.Enabled = true;
            }
            if (eso.Equals(EsquemaSelectorOrigen.Consulta))
            {
                btnGuardar.Visible = false;
                btnLimpiar.Visible = false;
            }
            else
            {
                btnGuardar.Visible = true;
                btnLimpiar.Visible = true;
            }
        }

        private void btnGuardarClick(object sender, EventArgs e)
        {
            if (reglas != null)
            {
                guardar();
            }
            else
            {
                MessageBox.Show(Errores.REGLAS_MA_NO_CARGADAS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private bool revisarDevolucionPromocion()
        {
            try
            {
                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                {
                    Conexion.SqlServer bd = new Conexion.SqlServer();
                    MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                    MovimientoAlmacenEncabezado mae = ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(orgMov.movimiento, idProveedor, idCliente, mat, 0);
                    List<Tuple<string, int, double, double, int>> arts = ctlDetalle.obtenerListaArticulos();
                    int idMA = Convert.ToInt32(mae.idReferencia);

                    bd.Conectar();

                    for (int i = 0; i < arts.Count; i++)
                    {
                        if (arts[i].Item4 != 0)
                        {
                            string sql = "SELECT * FROM dbo.fnObtnerPromocionArticuloTicket(" + idMA.ToString() + "," + arts[i].Item2.ToString() + "," + arts[i].Item5.ToString() + "," + arts[i].Item3.ToString() + ")";
                            SqlDataReader dr = bd.consulta_sql(sql);

                            while (dr.Read())
                            {
                                if (Convert.ToInt32(dr[0].ToString()) == 0)
                                {
                                    arts.RemoveAt(i);
                                    i--;
                                }
                                else
                                {
                                    for (int x = 0; x < arts.Count; x++)
                                    {
                                        if (arts[x].Item4 == 0)
                                        {
                                            if (Convert.ToInt32(dr[0].ToString()) == arts[x].Item2 &&
                                                Convert.ToDouble(dr[1].ToString()) == arts[x].Item3 &&
                                                Convert.ToDouble(dr[2].ToString()) == arts[x].Item4 &&
                                                Convert.ToInt32(dr[3].ToString()) == arts[x].Item5)
                                            {
                                                arts.RemoveAt(i);
                                                i--;
                                                arts.RemoveAt(x - 1);
                                                x--;
                                            }
                                        }
                                    }
                                }
                            }

                            dr.Close();
                        }
                    }

                    bd.Cerrar();

                    for (int i = 0; i < arts.Count; i++)
                    {
                        if (arts[i].Item4 == 0)
                        {
                            MessageBox.Show("El artículo " + arts[i].Item1.ToString() + " es de promoción y no se encontro el artículo que lo regalo", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("El artículo " + arts[i].Item1.ToString() + " es de promoción y no se encontro el artículo que regalo", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    if (arts.Count > 0)
                    {
                        MessageBox.Show("No se puede guardar el movimiento por que los artículos con promociones a devolver deben estar completos. Artículo que se compro y artículo(s) que se regalo.", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrio un error al validar si existen promociones", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /*if (!orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
            return true;
        bool devolucionPromocion = true;
        bool errorPD = false;
        string mensaje = string.Empty;
        MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
        MovimientoAlmacenEncabezado mae = ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(orgMov.movimiento, idProveedor, idCliente, mat, 0);
        Result<List<PromocionVenta>> resPV = iPromocion.consultaPromocionVentaPorMovimiento(Convert.ToInt32(mae.idReferencia));
        if (resPV.isSuccess())
        {
            List<PromocionVenta> lstPD = new List<PromocionVenta>();
            List<PromocionVenta> lstPV = resPV.getResult();
            foreach (PromocionVenta pv in lstPV)
            {
                Result<Core.Modelos.Promocion> resP = iPromocion.consultaPromocionId(pv.idPromocion);
                if (resP.isSuccess())
                {
                    Result<List<PromocionCompra>> resPC = iPromocion.consultaPromocionCompra(pv.idPromocion);
                    if (resPC.isSuccess())
                    {
                        Result<List<PromocionCompra>> resPR = iPromocion.consultaPromocionRegalo(pv.idPromocion);
                        if (resPR.isSuccess())
                        {
                            Core.Modelos.Promocion promocion = resP.getResult();
                            List<PromocionCompra> lstPC = resPC.getResult();
                            List<PromocionCompra> lstPR = resPR.getResult();

                            foreach (PromocionCompra pc in lstPR)
                            {
                                if (pc.esMayoreo)
                                    pc.cantidad = pc.cantidad * pc.relacionVenta;
                            }

                            List<string> lstClaves = ctlDetalle.obtenerListaClaves();
                            IEnumerable<string> clavesEncontradasR = lstPR.Select(x => x.clave).Intersect(lstClaves);
                            IEnumerable<string> clavesEncontradasC;
                            List<Tuple<string, int, int>> lstIAC = new List<Tuple<string, int, int>>();
                            if (clavesEncontradasR.Count() == lstPR.Count)
                            {
                                switch (promocion.idPromocionTipo)
                                {
                                    //Artículo
                                    case 1:
                                        clavesEncontradasC = lstPC.Select(x => x.clave).Intersect(lstClaves);
                                        //Condición (A y B)
                                        if (promocion.idPromocionCondicion == 1)
                                        {
                                            if (clavesEncontradasC.Count() == lstPC.Count)
                                            {
                                                List<MovimientoAlmacenDetalle> lstMAD = ctlDetalle.obtenerListaDetalles(mae.idMovimiento);
                                                MovimientoAlmacenDetalle mad = null;
                                                decimal cantidad = 0;
                                                int promocionesDevueltas = 0;
                                                int promocionesADevolver = 0;
                                                foreach (PromocionCompra pc in lstPC)
                                                {
                                                    cantidad = lstMAD.FindAll(a => a.idArticulo == pc.idArticulo && a.costoUnitario > 0).Sum(a => a.cantidad);
                                                    promocionesADevolver = Convert.ToInt32(Decimal.Truncate(cantidad / pc.cantidad));
                                                    if (promocionesADevolver > pv.aplicadas)
                                                        promocionesADevolver = pv.aplicadas;
                                                    if (promocionesDevueltas == 0)
                                                        promocionesDevueltas = promocionesADevolver;                                                                
                                                    else if (promocionesADevolver != promocionesDevueltas)
                                                    {
                                                        mensaje = Errores.DEVOLUCION_PROMOCION;
                                                        promocionesDevueltas = 0;
                                                        errorPD = true;
                                                        break;
                                                    }
                                                }
                                                foreach (PromocionCompra pc in lstPR)
                                                {
                                                    mad = lstMAD.Find(a => a.idArticulo == pc.idArticulo && a.costoUnitario == 0);
                                                    if (mad != null)
                                                    {
                                                        if (promocionesDevueltas != 0)
                                                        {
                                                            promocionesADevolver = Convert.ToInt32(Decimal.Truncate(mad.cantidad / pc.cantidad));
                                                            if (promocionesADevolver > pv.aplicadas)
                                                                promocionesADevolver = pv.aplicadas;
                                                            if (promocionesADevolver != promocionesDevueltas)
                                                            {
                                                                promocionesDevueltas = 0;
                                                                errorPD = true;
                                                                break;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            mensaje = Errores.DEVOLUCION_PROMOCION;
                                                            promocionesDevueltas = 0;
                                                            errorPD = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                                if (promocionesDevueltas > 0)
                                                    lstPD.Add(new PromocionVenta(pv.idPromocionVenta, pv.aplicadas - promocionesDevueltas));
                                            }
                                            else
                                            {
                                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                                errorPD = true;
                                            }
                                        }
                                        //Condición (A o B)
                                        else if (promocion.idPromocionCondicion == 2)
                                        {
                                            if (clavesEncontradasC.Count() > 0)
                                            {
                                                List<MovimientoAlmacenDetalle> lstMAD = ctlDetalle.obtenerListaDetalles(mae.idMovimiento);
                                                MovimientoAlmacenDetalle mad = null;
                                                decimal cantidad = 0;
                                                int promocionesDevueltas = 0;
                                                int promocionesADevolver = 0;
                                                foreach (PromocionCompra pc in lstPC)
                                                {
                                                    cantidad = lstMAD.FindAll(a => a.idArticulo == pc.idArticulo && a.costoUnitario > 0).Sum(a => a.cantidad);
                                                    promocionesDevueltas += Convert.ToInt32(Decimal.Truncate(cantidad / pc.cantidad));
                                                }
                                                if (promocionesDevueltas > pv.aplicadas)
                                                    promocionesDevueltas = pv.aplicadas;
                                                foreach (PromocionCompra pc in lstPR)
                                                {
                                                    mad = lstMAD.Find(a => a.idArticulo == pc.idArticulo && a.costoUnitario == 0);
                                                    if (mad != null)
                                                    {
                                                        if (promocionesDevueltas != 0)
                                                        {
                                                            promocionesADevolver = Convert.ToInt32(Decimal.Truncate(mad.cantidad / pc.cantidad));
                                                            if (promocionesADevolver != promocionesDevueltas)
                                                            {
                                                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                                                promocionesDevueltas = 0;
                                                                errorPD = true;
                                                                break;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            mensaje = Errores.DEVOLUCION_PROMOCION;
                                                            promocionesDevueltas = 0;
                                                            errorPD = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                                if (promocionesDevueltas > 0)
                                                    lstPD.Add(new PromocionVenta(pv.idPromocionVenta, pv.aplicadas - promocionesDevueltas));
                                            }
                                            else
                                            {
                                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                                errorPD = true;
                                            }
                                        }
                                        break;
                                    //Agrupador Artículo
                                    case 2:
                                        lstIAC = ctlDetalle.obtenerIDsArticulosConAgrupadorCompra();
                                        break;
                                    //Familia
                                    case 3:
                                        lstIAC = ctlDetalle.obtenerIDsArticulosConFamiliaCompra();
                                        break;
                                    //Proveedor
                                    case 4:
                                        List<Tuple<string, int, int>> lstIACAux = ctlDetalle.obtenerIDsArticulosConLineaCompra();
                                        foreach (Tuple<string, int, int> t in lstIACAux)
                                        {
                                            Result<List<ArticuloProveedor>> resAP = iAP.consultaPorArticulo(t.Item2);
                                            if (resAP.isSuccess())
                                            {
                                                List<ArticuloProveedor> lstArtProv = resAP.getResult();
                                                foreach (ArticuloProveedor ap in lstArtProv)
                                                {
                                                    PromocionCompra promC = lstPC.First(x => x.clave == ap.clave);
                                                    if (promC != null)
                                                        lstIAC.Add(new Tuple<string, int, int>(promC.clave, t.Item2, t.Item3));
                                                }

                                            }
                                        }
                                        break;
                                    //Línea de Negocio
                                    case 5:
                                        lstIAC = ctlDetalle.obtenerIDsArticulosConLineaCompra();
                                        break;
                                    //Artículo Combinación
                                    case 6:
                                        clavesEncontradasC = lstPC.Select(x => x.clave).Intersect(lstClaves);
                                        if (clavesEncontradasC.Count() > 0)
                                        {
                                            List<MovimientoAlmacenDetalle> lstMAD = ctlDetalle.obtenerListaDetalles(mae.idMovimiento);
                                            MovimientoAlmacenDetalle mad = null;
                                            decimal cantidad = 0;
                                            decimal promDevueltas = 0;
                                            int promocionesADevolver = 0;
                                            foreach (PromocionCompra pc in lstPC)
                                            {
                                                cantidad = lstMAD.FindAll(a => a.idArticulo == pc.idArticulo && a.costoUnitario > 0).Sum(a => a.cantidad);
                                                promDevueltas += cantidad;
                                            }
                                            int promocionesDevueltas = Convert.ToInt32(Decimal.Truncate(promDevueltas / promocion.cantidad));
                                            if (promocionesDevueltas > pv.aplicadas)
                                                promocionesDevueltas = pv.aplicadas;
                                            if (promocionesDevueltas > 0)
                                            {
                                                foreach (PromocionCompra pc in lstPR)
                                                {
                                                    mad = lstMAD.Find(a => a.idArticulo == pc.idArticulo && a.costoUnitario == 0);
                                                    if (mad != null)
                                                    {
                                                        promocionesADevolver = Convert.ToInt32(Decimal.Truncate(mad.cantidad / pc.cantidad));
                                                        if (promocionesADevolver != promocionesDevueltas)
                                                        {
                                                            mensaje = Errores.DEVOLUCION_PROMOCION;
                                                            promocionesDevueltas = 0;
                                                            errorPD = true;
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                                promocionesDevueltas = 0;
                                                errorPD = true;
                                                break;
                                            }
                                            if (promocionesDevueltas > 0)
                                                lstPD.Add(new PromocionVenta(pv.idPromocionVenta, pv.aplicadas - promocionesDevueltas));
                                        }
                                        else
                                        {
                                            mensaje = Errores.DEVOLUCION_PROMOCION;
                                            errorPD = true;
                                        }
                                        break;
                                    default:
                                        break;
                                }
                                if (promocion.idPromocionTipo == 2 || promocion.idPromocionTipo == 3 | promocion.idPromocionTipo == 4 || promocion.idPromocionTipo == 5)
                                {
                                    int interseccion = lstPC.Select(x => x.clave).Intersect(lstIAC.Select(y => y.Item1)).Count();
                                    if ((promocion.idPromocionCondicion == 1 && interseccion == lstPC.Count) || (promocion.idPromocionCondicion == 2 && interseccion > 0))
                                    {
                                        int promocionesDevueltas = 0;
                                        int promocionesADevolver = 0;
                                        foreach (PromocionCompra pc in lstPC)
                                        {
                                            promocionesADevolver = lstIAC.FindAll(a => a.Item1 == pc.clave).Sum(t => t.Item3);
                                            promocionesADevolver = Convert.ToInt32(Decimal.Truncate(promocionesADevolver / pc.cantidad));
                                            if (promocionesADevolver > pv.aplicadas)
                                                promocionesADevolver = pv.aplicadas;
                                            if (promocionesDevueltas == 0)
                                                promocionesDevueltas = promocionesADevolver;
                                            else if (promocionesADevolver != promocionesDevueltas)
                                            {
                                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                                promocionesDevueltas = 0;
                                                errorPD = true;
                                                break;
                                            }
                                        }
                                        List<Tuple<string, int, int>> lstAR = ctlDetalle.obtenerIDsArticulosRegalo();
                                        foreach (PromocionCompra pc in lstPR)
                                        {
                                            Tuple<string, int, int> tAR = lstAR.Find(t => t.Item2 == pc.idArticulo);
                                            if (tAR != null)
                                            {
                                                if (promocionesDevueltas != 0)
                                                {
                                                    promocionesADevolver = Convert.ToInt32(Decimal.Truncate(tAR.Item3 / pc.cantidad));
                                                    if (promocionesADevolver > pv.aplicadas)
                                                        promocionesADevolver = pv.aplicadas;
                                                    if (promocionesADevolver != promocionesDevueltas)
                                                    {
                                                        promocionesDevueltas = 0;
                                                        errorPD = true;
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    mensaje = Errores.DEVOLUCION_PROMOCION;
                                                    promocionesDevueltas = 0;
                                                    errorPD = true;
                                                    break;
                                                }
                                            }
                                            if (promocionesDevueltas > 0)
                                                lstPD.Add(new PromocionVenta(pv.idPromocionVenta, pv.aplicadas - promocionesDevueltas));
                                        }
                                    }
                                }
                            }
                            else
                            {
                                mensaje = Errores.DEVOLUCION_PROMOCION;
                                errorPD = true;
                            }
                        }
                        else
                        {
                            if (!resPR.getError()._message.Equals(Errores.SIN_RESULTADOS))
                            {
                                errorPD = true;
                                mensaje = Errores.SIN_CONSULTA;
                            }
                        }
                    }
                    else
                    {
                        if (!resPC.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            errorPD = true;
                            mensaje = Errores.SIN_CONSULTA;
                        }

                    }
                }
                else
                {
                    if (!resP.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        errorPD = true;
                        mensaje = Errores.SIN_CONSULTA;
                    }

                }
            }
            if (lstPD.Count > 0)
            {
                Result<bool> resPA = iPromocion.actualizarPromocionAplicadas(lstPD);
                if (!resPA.isSuccess())
                {
                    errorPD = true;
                    mensaje = Errores.SIN_ACTUALIZAR;
                }
            }
            else
            {
                errorPD = true;
                mensaje = Errores.DEVOLUCION_PROMOCION;
            }
        }
        if (errorPD)
        {
            devolucionPromocion = false;
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return devolucionPromocion;*/
        //}

        private List<MovimientoAlmacenDetalle> listaDetallesAUnidadVenta(List<MovimientoAlmacenDetalle> lstMAD)
        {
            List<MovimientoAlmacenDetalle> nuevaListaMAD = new List<MovimientoAlmacenDetalle>();

            foreach (MovimientoAlmacenDetalle mad in lstMAD)
            {
                MovimientoAlmacenDetalle movAD = nuevaListaMAD.Find(m => m.idArticulo == mad.idArticulo);

                if (movAD != null)
                { }
            }

            return nuevaListaMAD;
        }

        /// <summary>
        /// Función asociada al evento "Leave" de los controles tipo TextBox y ComboBoxm se encarga de validar que lo ingresado sea correcto
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void controlLeave(object sender, EventArgs e)
        {
            if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                Control c = (Control)sender;
                string value = "0";

                switch (c.Name)
                {
                    case "tbTipoMov":
                    case "tbFolio":
                    case "tbUsuario":
                    case "tbFolioFiscal":
                    case "tbCodigoAutorizacion":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                            c.ValidaAlfanumerico(proveedorErrores);
                        break;

                    case "tbAlmacenes":
                    case "cmbSucursalOrigen":
                    case "cmbAlmacenDestino":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                            c.ValidaAlfanumerico(proveedorErrores);
                        break;
                    case "cmbSucursalDestino":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                            if (string.IsNullOrWhiteSpace(c.ValidaAlfanumerico(proveedorErrores)))
                                if (Sesion.usuario.idSucursal == (int)((ComboBox)c).SelectedValue)
                                {
                                    ((ComboBox)c).SelectedIndex = 0;
                                    MessageBox.Show(Errores.SUC_DESTINO_IGUAL, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                        break;
                    case "cmbAlmacen":
                        if (ctlDetalleArticulo != null)
                        {
                            if (((ComboBox)sender).SelectedValue != null)
                                value = ((ComboBox)sender).SelectedValue.ToString();
                            if (!ctlDetalle.verificarExistencia(Convert.ToInt32(value)))
                            {
                                ctlDetalle.establecerAlmacenOrigenActual(Convert.ToInt32(value));
                                ctlDetalleArticulo.establecerIdAlmacenActual(Convert.ToInt32(value));
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ((ComboBox)sender).SelectedIndexChanged -= controlLeave;
                                ((ComboBox)sender).SelectedValue = ctlDetalle.obtenerAlmacenActual();
                                ((ComboBox)sender).SelectedIndexChanged += controlLeave;
                            }

                        }
                        break;
                    case "cmbAlmacenOrigen":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                            c.ValidaAlfanumerico(proveedorErrores);

                        if (ctlDetalle != null)
                        {
                            if (((ComboBox)sender).SelectedValue != null)
                                value = ((ComboBox)sender).SelectedValue.ToString();
                            ctlDetalle.establecerAlmacenOrigenActual(Convert.ToInt32(value));
                            ctlDetalleArticulo.establecerIdAlmacenActual(Convert.ToInt32(value));
                        }
                        break;
                    case "tbClave":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                        {
                            if (string.IsNullOrWhiteSpace(c.ValidaAlfanumerico(proveedorErrores)))
                                buscarProveedorPorClave();
                        }
                        else
                        {
                            tbFolioFiscal.Text = "";
                        }
                        break;
                    case "tbNombreProveedor":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                        {
                            if (string.IsNullOrWhiteSpace(c.ValidaAlfanumericoConEspacio(proveedorErrores)))
                                buscarProveedorPorNombre();
                        }
                        else
                        {
                            tbFolioFiscal.Text = "";
                        }
                        break;
                    case "tbCliente":
                        if (string.IsNullOrWhiteSpace(c.ValidaCampoVacio(proveedorErrores)))
                        {
                            if (string.IsNullOrWhiteSpace(c.ValidaAlfanumericoConEspacio(proveedorErrores)))
                                buscarClientePorRazonSocial();
                        }
                        break;
                    case "tbCaja":
                        if (!string.IsNullOrWhiteSpace(c.Text))
                            c.ValidaAlfanumericoConEspacio(proveedorErrores);
                        break;
                    case "tbReferencia":
                        if (!string.IsNullOrWhiteSpace(c.Text))
                            c.ValidaAlfanumericoConComa(proveedorErrores);
                        break;
                    default:
                        break;
                }
            }
            //if (orgMov.movimiento != EsquemaMovimientosAlmacen.Compra)
            //{
            //    btnImprimirSello.Visible = false;
            //    chcompleto.Visible = true;
            //}
        }

        private void buscarClientePorRazonSocial()
        {
            string error = "";

            if (!string.IsNullOrWhiteSpace(tbCliente.Text))
            {
                Result<DatosFacturacion> resCPRS = iDF.buscarPorRazonSocial(tbCliente.Text);

                if (resCPRS.isSuccess())
                {
                    DatosFacturacion datosFac = resCPRS.getResult();
                    Result<Cliente> resC = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);

                    if (resC.isSuccess())
                    {
                        Cliente cliente = resC.getResult();
                        idCliente = cliente.idCliente;
                    }
                    else
                    {
                        if (resC.getError()._message == Errores.SIN_RESULTADOS)
                        {
                            idCliente = 0;
                            error = Errores.CLIENTE_NO_EXISTE.Replace(":cliente", tbCliente.Text);
                            MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            proveedorErrores.SetError(tbCliente, error);
                        }
                    }
                }
                else
                {
                    idCliente = 0;

                    if (resCPRS.getError()._message == Errores.SIN_RESULTADOS)
                    {
                        error = Errores.CLIENTE_NO_EXISTE.Replace(":cliente", tbCliente.Text);
                        MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        proveedorErrores.SetError(tbCliente, error);
                    }
                }

                ctlEncabezado.establecerIdCliente(idCliente);
            }
        }

        private void buscarClientePorIDFac(int idFac)
        {
            string error = "";
            Result<Cliente> resC = iCliente.consultarPorIdFacturacion(idFac);

            if (resC.isSuccess())
            {
                Cliente cliente = resC.getResult();
                idCliente = cliente.idCliente;

                Result<DatosFacturacion> resDF = iDF.buscarPorId(idFac);

                if (resDF.isSuccess())
                {
                    tbCliente.Text = resDF.getResult().razonSocial;
                }
                else
                {
                    idCliente = 0;
                    error = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Datos facturación del cliente");
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                idCliente = 0;

                if (resC.getError()._message == Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(resC.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    error = Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Cliente");
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            ctlEncabezado.establecerIdCliente(idCliente);
        }

        private void buscarProveedorPorNombre()
        {
            Result<Proveedor> res = iProveedor.consultarPorNombre(tbClave.Text);

            if (res.isSuccess())
            {

                cargarIngresarCompraLibre();


                if (((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra)) && (((EsquemaSelectorOrigen)orgMov.selectorOrigen).Equals(EsquemaSelectorOrigen.Libre)) && !res.getResult().recibeLibre) && !PermiteCompraLibre)
                {
                    MessageBox.Show("Este proveedor no permite Recibir Compra de manera Libre, Comunicate con el COMPRADOR a cargo de este proveedor y solicita su Orden De Compra", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    llenarProveedor(res, "avanzada");
                }
                //llenarProveedor(res, "nombre");
            }
            else
            {
                tbFolioFiscal.Text = "";
                idProveedor = 0;
                tbClave.Text = "";
            }
        }

        private void buscarProveedorPorClave()
        {
            Result<Proveedor> res = iProveedor.consultarPorClave(tbClave.Text);

            if (res.isSuccess())
                            {
                cargarIngresarCompraLibre();

                if (((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra)) && (((EsquemaSelectorOrigen)orgMov.selectorOrigen).Equals(EsquemaSelectorOrigen.Libre)) && !res.getResult().recibeLibre) && !PermiteCompraLibre)
                {
                    MessageBox.Show("Este proveedor no permite Recibir Compra de manera Libre, Comunicate con el COMPRADOR a cargo de este proveedor y solicita su Orden De Compra", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    llenarProveedor(res, "avanzada");
                }
                //llenarProveedor(res, "clave");
            }
            else
            {
                tbFolioFiscal.Text = "";
                idProveedor = 0;
                tbNombreProveedor.Text = "";
            }
        }

        private void llenarProveedor(Result<Proveedor> res, string tipo)
        {
            if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                tbFolioFiscal.Text = "";
            }

            Proveedor prov = res.getResult();
            idProveedor = prov.idProveedor;
            idDatosFacturacion = prov.idDatosFacturacion;

            if (tipo.Equals("nombre"))
            {
                tbClave.Text = prov.clave;
            }
            else if (tipo.Equals("clave"))
            {
                tbNombreProveedor.Text = prov.nombre;
            }
            else
            {
                tbClave.Text = prov.clave;
                tbNombreProveedor.Text = prov.nombre;
            }

            proveedorErrores.SetError(tbClave, "");
            proveedorErrores.SetError(tbNombreProveedor, "");
            ctlDetalle.establecerIdProveedor(prov.idProveedor);
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
            {
                cerrar();
            }

            if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
            {
                if (e.Control && e.KeyCode == Keys.N)
                {
                    limpiar();
                }

                if (e.Control && e.KeyCode == Keys.G)
                {
                    guardar();
                }

                if (e.Control && e.KeyCode == Keys.A)
                {
                    ctlDetalle.permisoAgregarArticulo();
                }

                if (e.Control && e.KeyCode == Keys.E)
                {
                    ctlDetalle.eliminarArticulo();
                }

                if (e.Control && e.KeyCode == Keys.R)
                {
                    ctlDetalle.limpiar();
                }

                else if (e.Control && e.KeyCode == Keys.F)
                {
                    if (btnConsultar.Enabled)
                    {
                        consultar(sender, e);
                    }
                }
            }
        }

        private Boolean validarDevolucion(string clave)
        {
            try
            {
                int num = 0;
                MySQL bd = new MySQL();
                string sql = "UPDATE expense SET aplicado=1 WHERE aplicado=0 AND code='" + clave + "'";

                bd.conectar();

                MySqlDataReader rd = bd.consulta(sql);
                num = rd.RecordsAffected;

                rd.Close();
                bd.cerrar();

                if (num > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void guardar()
        {
            string mensajeError = "";
            string msgError = "";
            autorizacion = "";
            mensajeError += ctlEncabezado.validarCampos(chkSoloProveedor.Checked,PremovimientoSalida);

            if (mensajeError.Equals(""))
            {
                if (ctlDetalle.hayArticulos())
                {
                    if (revisarDevolucionPromocion())
                    {
                        bool puedeGuardar = true;

                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor) && tbClave.Text != "CHE001")
                        {
                            string clave = Microsoft.VisualBasic.Interaction.InputBox("Clave de Autorización", "", "");

                            


                            RespuestaDevolucion resp = validarClaveDevolucion(clave);

                            if (resp != null)
                            {
                                puedeGuardar = resp.success;
                                msgError=resp.message;
                                autorizacion = clave;
                            }
                        }    

                        

                        /*if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                        {
                            string clave = Interaction.InputBox("Por favor introduzca la clave proporcionada por quien le dio autorización", "Confirmación De Autorización");

                            if (validarDevolucion(clave))
                            {
                                EsquemaModulos em = tipoMovAEsquemaModulo((EsquemaMovimientosAlmacen)cmbTipoMovimiento.SelectedValue);

                                if (((EsquemaSelectorOrigen)cmbOrigen.SelectedValue).Equals(EsquemaSelectorOrigen.Libre))
                                {
                                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(em, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                                    control.verificaAutorizacion();
                                }
                                else
                                {
                                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(em, EsquemaPermisos.edicion, "Autorización para actualizar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                                    control.verificaAutorizacion();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al procesar la clave o no válida", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {*/

                        if (puedeGuardar) {
                            EsquemaModulos em = tipoMovAEsquemaModulo((EsquemaMovimientosAlmacen)cmbTipoMovimiento.SelectedValue);

                            if (((EsquemaSelectorOrigen)cmbOrigen.SelectedValue).Equals(EsquemaSelectorOrigen.Libre))
                            {
                                ControlAutorizacionesIU control = new ControlAutorizacionesIU(em, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                                control.verificaAutorizacion();
                            }
                            else
                            {
                                ControlAutorizacionesIU control = new ControlAutorizacionesIU(em, EsquemaPermisos.edicion, "Autorización para actualizar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                                control.verificaAutorizacion();
                            }

                        }
                        else
                        {
                            if (msgError.Equals("")) msgError = "Hubo un error al validar el código de autorización";
                            MessageBox.Show(msgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        //}
                    }
                }
                else
                {
                    MessageBox.Show("No se ha agregado ningún artículo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RespuestaDevolucion validarClaveDevolucion(string clave)
        {
           


            RespuestaDevolucion cr = null;
            try
            {
                //string nombre = txtNombre.Text;
                //string apPaterno = txtPaterno.Text;
                //string materno = txtMaterno.Text;
                //string genero = cmbGenero.Text;
                //string telefono = txtTelefono.Text;
                //string cp = txtCP.Text;
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                //string region = obtenerRegion(cveSucursal);
                //int saldo = iNoIntentos > 0 ? 0 : 1;

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string pass = "V=.a{Xf}e0CR";
                //string type = "gasto";
                string codigo = "cve_sucursal=" + cveSucursal + "&monto=" + Convert.ToDouble(tbTotal.Text.Replace("$","")) + "&code=" + clave + "&pass=" + "78sin.cV4Rg45" + "&cvepro=" + tbClave.Text;
                byte[] postBytes = Encoding.ASCII.GetBytes(codigo);


                //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/devolucionproveedor.php");
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/devolucionproveedor.php");
                webRequest.Headers.Add("user", "ACVprogrammer");
                webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
                webRequest.Method = "POST";
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.ContentLength = postBytes.Length;
                Stream requestStream = webRequest.GetRequestStream();

                requestStream.Write(postBytes, 0, postBytes.Length);
                requestStream.Close();

                HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
                Stream responseDataStream = webResponse.GetResponseStream();
                StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
                DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(RespuestaDevolucion));
                cr = (RespuestaDevolucion)js.ReadObject(responseDataStream);

                readerResponseDataStream.Close();
                webResponse.Close();

                return cr;
            }
            catch (Exception ex)
            {


            }
            return cr;


        }

        private void realizarAccionGuardar(bool tienePermiso)
        {
            if (tienePermiso)
            {


                if (ValidarTransferenciaCorporativo()) 
                {


                    esPremovimiento = false;


                    if (!((EsquemaSelectorOrigen)cmbOrigen.SelectedValue).Equals(EsquemaSelectorOrigen.Consulta))
                    {
                        MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                        EsquemaMovimientosAlmacen movAlm;
                        movAlm = orgMov.movimiento;

                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                        {
                            movAlm = EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida;
                        }
                        else if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                        {
                            if (ctlDetalle.esEntrada())
                            {
                                movAlm = EsquemaMovimientosAlmacen.AjusteInventarioEntrada;
                            }
                            else
                            {
                                movAlm = EsquemaMovimientosAlmacen.AjusteInventarioSalida;
                                Result<MovimientoAlmacenReglas> result = iReglas.obtenerReglas((int)movAlm);
                                reglas = result.getResult();
                                ctlDetalle.establecerReglas(reglas);
                            }
                        }

                        //Objeto para guardar encabezado
                        MovimientoAlmacenEncabezado mae = ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(movAlm, idProveedor, idCliente, mat, 0);

                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor))
                            mae.codigoAutorizacion = autorizacion;

                        if (!ctlDetalle.verificarExistencia(mae.idAlmacen))
                        {
                            ctlDetalle.establecerAlmacenOrigenActual(mae.idAlmacen);
                            //Objetos para guardar detalle
                            List<MovimientoAlmacenDetalle> mad = ctlDetalle.obtenerListaDetalles(mae.idMovimiento);
                            //Lista ID's artículos de artículos mandados del preselector
                            List<ListaIDs> lstIDsArtsPre = new List<ListaIDs>();
                            foreach (int id in orgMov.listaArticulos)
                                lstIDsArtsPre.Add(new ListaIDs(id));
                            //Lista ID's origenes
                            List<ListaIDs> lstIDsOri = new List<ListaIDs>();
                            foreach (int id in orgMov.listaOrigenes)
                                lstIDsOri.Add(new ListaIDs(id));
                            //Objeto para guardar
                            MovimientoAlmacen ma = new MovimientoAlmacen(mae, mad);

                            IGuardarMovimientoAlmacen iMA = new DAOMovimientoAlmacen();
                            Result<Tuple<int, string>> resG = null;
                            if (Sesion.usuario.idPerfil != 14 && movAlm == EsquemaMovimientosAlmacen.ConsumoInterno)
                            {
                                resG = iMA.guardarPremovimiento(ma, lstIDsArtsPre, lstIDsOri, iMAE, iArticuloExistencia, iMAD, iAIG, iOCD, iOC, iPretransferencia, iFolioFiscal, iCaja, orgMov.listaOrigenes, idFolioFiscal, iAP);
                            }
                            else
                            {
                                if (PremovimientoSalida != 0)
                                {
                                    ma.mae.referencia = ctlEncabezado.mae.folio;
                                }
                                resG = iMA.guardar(ma, lstIDsArtsPre, lstIDsOri, iMAE, iArticuloExistencia, iMAD, iAIG, iOCD, iOC, iPretransferencia, iFolioFiscal, iCaja, orgMov.listaOrigenes, idFolioFiscal, iAP);
                            }

                            if (resG.isSuccess())
                            {
                                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                                {
                                    Tuple<int, string> tupla = resG.getResult();
                                    int idMovimientoAlmacen = tupla.Item1;
                                    string folioSalida = tupla.Item2;
                                    Result<MovimientoAlmacenReglas> result = iReglas.obtenerReglas((int)EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada);
                                    if (result.isSuccess())
                                        reglas = result.getResult();
                                    ctlDetalle.establecerReglas(reglas);
                                    ctlDetalle.establecerAlmacenOrigenActual(Convert.ToInt32(cmbAlmacenDestino.SelectedValue));
                                    mae = ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada, idProveedor, idCliente, mat, idMovimientoAlmacen);
                                    int idAlm = mae.idAlmacen;
                                    mae.idAlmacen = mae.idAlmacenOrigen;
                                    mae.idAlmacenOrigen = idAlm;
                                    mad = ctlDetalle.obtenerListaDetalles(mae.idMovimiento);
                                    ma = new MovimientoAlmacen(mae, mad);
                                    resG = iMA.guardar(ma, lstIDsArtsPre, lstIDsOri, iMAE, iArticuloExistencia, iMAD, iAIG, iOCD, iOC, iPretransferencia, iFolioFiscal, iCaja, orgMov.listaOrigenes, idFolioFiscal, iAP);
                                    if (resG.isSuccess())
                                    {
                                        folioGenerado = resG.getResult().Item2;

                                        string folioEntrada = resG.getResult().Item2;
                                        folioGenerado2 = folioSalida;
                                        string mensaje = "Guardado exitoso.\nFolios Generados: " + folioSalida + ", " + folioEntrada;
                                        MessageBox.Show(mensaje, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                                        {
                                            Transferencias trans = new Transferencias(resG.getResult().Item1, false);
                                            trans.StartPosition = FormStartPosition.CenterScreen;
                                            trans.ShowDialog();
                                        }
                                        else
                                        {
                                            generarFormato(0);
                                        }

                                        this.Close();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Error al guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                                else
                                {
                                    folioGenerado = resG.getResult().Item2;
                                    folioImprimir = folioGenerado;
                                    string mensaje = "Guardado exitoso.\nFolio Generado: " + resG.getResult().Item2;
                                    MessageBox.Show(mensaje, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                    decimal monto = guardarValeDevolucion(resG.getResult().Item1);

                                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                                    {
                                        DialogResult dRes = MessageBox.Show("¿Desea imprimir el movimiento?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                        if (dRes == DialogResult.Yes)
                                        {
                                            RecepcionCompras rc = new RecepcionCompras(resG.getResult().Item1);
                                            rc.StartPosition = FormStartPosition.CenterScreen;
                                            rc.ShowDialog();
                                        }
                                    }
                                    else
                                    {
                                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                                        {
                                            Transferencias trans = new Transferencias(resG.getResult().Item1, false);
                                            trans.StartPosition = FormStartPosition.CenterScreen;
                                            trans.ShowDialog();
                                        }
                                        else
                                        {
                                            generarFormato(0, true);
                                        }
                                    }

                                    generarPartitura();
                                    ActualizarStatus(PremovimientoSalida);

                                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                                    {
                                        verificarTicketDevueltoCredito(resG.getResult().Item1);
                                    }

                                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                                    {

                                        MessageBox.Show("Verifica que la impresora de ETIQUETAS este lista para imprimir, se imprimirá enseguida", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                                        compraCompleta = false;
                                        Sello();

                                    }

                                    //else if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                                    //{
                                    //    MessageBox.Show("Verifica que la impresora de ETIQUETAS este lista para imprimir, se imprimirá enseguida", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                                    //    string folio = resG.getResult().Item2;
                                    //    folioImprimir = folio;

                                    //    AndroidID = "";

                                    //    Conexion.SqlServer bd = new Conexion.SqlServer();

                                    //    bd.Conectar();

                                    //        string sql = "select isnull(codigo_autorizacion,'') from movimiento_almacen where folio='" + folio + "'";
                                    //        SqlDataReader dr = bd.consulta_sql(sql);

                                    //        while (dr.Read())
                                    //        {
                                    //            AndroidID = dr[0].ToString();
                                    //        }

                                    //        dr.Close();

                                    //        bd.Cerrar();


                                    //        //compraCompleta = false;
                                    //        Sello();
                                        


                                        
                                    //}
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Error al guardar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Por el momento los movimientos a corporativo estan desactivados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Sello()
        {
            if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra)))
            {

                vieneDeGuardar = true;

                preguntaEtiqueta:

                DialogResult dRes1 = MessageBox.Show("¿La compra llego COMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes1 == DialogResult.Yes)
                {

                    DialogResult dRes2 = MessageBox.Show("Has seleccionado que la compra llego COMPLETA, no podras corregir la etiqueta despues de este punto, ¿Confirmas que esta COMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes2 == DialogResult.Yes)
                    {
                        string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "", "");

                        nomRecibo = respuesta;
                        compraCompleta = true;
                        printDocument1.PrinterSettings.PrinterName = "SELLO";
                        printDocument1.Print();
                        System.Threading.Thread.Sleep(500);
                        printDocument1.Print();
                        //printDocument2.PrinterSettings.PrinterName = "SELLO";
                        //printDocument2.Print();
                    }
                    else
                    {
                        goto preguntaEtiqueta;
                    }
                }
                else
                {
                    DialogResult dRes3 = MessageBox.Show("Has seleccionado qu la compra llego INCOMPLETA, no podras corregir la etiqueta despues de este punto, ¿Confirmas que esta INCOMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes3 == DialogResult.Yes)
                    {
                        string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "", "");

                        nomRecibo = respuesta;
                        compraCompleta = false;

                        printDocument1.PrinterSettings.PrinterName = "SELLO";
                        printDocument1.Print();
                        printDocument1.Print();
                        printDocument2.PrinterSettings.PrinterName = "SELLO";
                        printDocument2.Print();
                        printDocument2.Print();

                    }
                    else
                    {
                        goto preguntaEtiqueta;
                    }
                }

            }
            else if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)))
            {
            preguntaEtiqueta2:
                transferCompleta = false;

                DialogResult dRes1 = MessageBox.Show("¿La Transferencia llego COMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes1 == DialogResult.Yes)
                {

                    DialogResult dRes2 = MessageBox.Show("Has seleccionado que la TRANSFERENCIA llego COMPLETA, no podras corregir la etiqueta despues de este punto, ¿Confirmas que esta COMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes2 == DialogResult.Yes)
                    {
                        transferCompleta = true;
                        string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "", "");

                        nomRecibo = respuesta;
                        compraCompleta = true;
                        printDocument1.PrinterSettings.PrinterName = "SELLO";
                        printDocument1.Print();
                        //printDocument1.Print();
                        //printDocument2.PrinterSettings.PrinterName = "SELLO";
                        //printDocument2.Print();
                    }
                    else
                    {
                        goto preguntaEtiqueta2;
                    }
                }
                else
                {
                    DialogResult dRes3 = MessageBox.Show("Has seleccionado que la TRANSFERENCIA llego INCOMPLETA, no podras corregir la etiqueta despues de este punto, ¿Confirmas que esta INCOMPLETA?", "Confirmación De Impresión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes3 == DialogResult.Yes)
                    {
                        transferCompleta = false;
                        string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "", "");

                        nomRecibo = respuesta;
                        compraCompleta = false;

                        printDocument1.PrinterSettings.PrinterName = "SELLO";
                        printDocument1.Print();
                        //printDocument1.Print();
                        printDocument2.PrinterSettings.PrinterName = "SELLO";
                        printDocument2.Print();
                        //printDocument2.Print();

                    }
                    else
                    {
                        goto preguntaEtiqueta2;
                    }
                }
            }


        }

            private void verificarTicketDevueltoCredito(int idMovimiento_almacen)
            {
                try
                {
                    Result<decimal> res = iV.guardarDevolucionCredito(idMovimiento_almacen);
                }

                catch (Exception ex)
                {

                }

            }

            private bool ValidarTransferenciaCorporativo()
            {
                bool resultado = false;
                if (Sesion.usuario.idPerfil != 1)
                {
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                    {


                        int idSucursalDestino = (int)((ComboBox)cmbSucursalDestino).SelectedValue;


                        if (idSucursalDestino == 15)
                        {


                            string Cuerpo = "";

                            Cuerpo += "El usuario: " + Sesion.usuario.nombreUsuario + " de la sucursal:" + Sesion.usuario.sucursal + " intentó realizar una transferencia a Corporativo con los siguientes articulos: " + "<br> <br>  <br>";
                            Cuerpo += "Clave:   Cantidad: <br>";

                            foreach (DataGridViewRow r in dgvArticulos.Rows)
                            {

                                string clave = "";
                                string cant = "";
                                string unidad = "";

                                clave = r.Cells[_Clave].Value.ToString();
                                cant = r.Cells[_Cantidad].Value.ToString();
                                unidad = r.Cells[_Unidad].Value.ToString();



                                Cuerpo += clave + "->  " + cant + " " + unidad + "<br>";


                            }





                            Correo correo = new Correo(Sesion.usuario.nombreUsuario, Sesion.usuario.sucursal, Cuerpo, 1);

                            correo.enviarTransferencias();

                        if (Sesion.usuario.idUsuario == 10) resultado = true;
                        }

                        else
                        {

                            resultado = true;
                        }

                    }
                    else
                    {
                        resultado = true;
                    }
                }
                else 
                {
                    resultado = true;
                }



                return resultado;


            }

            private void ActualizarStatus(int premovimientoSalida)
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {

                    iMAE.actualizaeEstatusPremovimiento(premovimientoSalida);

                }
                catch (Exception)
                {

                    bd.Cerrar();


                }
            }

            private void buscarPremovimiento(int id_premovimiento)
            {
                bool valido = true;
                //if (chkPre.Checked && chkPre.Visible == true)
                //{
                //    esPremovimiento = true;

                //}
                //else
                //{
                //    esPremovimiento = false;

                //}
                //if (esPremovimiento && Sesion.usuario.idPerfil == 14)
                //{
                //    btnGuardar.Visible = true;
                //    btnLimpiar.Visible = true;
                //}


                //if (string.IsNullOrWhiteSpace(tbConsulta.Text))
                //{
                //    valido = false;
                //}
                if (id_premovimiento != 0)
                {
                    esPremovimiento = true;
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.ConsumoInterno) && orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Merma))
                    {
                        lblTipo.Visible = true;
                        cmbTipo.Visible = true;
                    }
                    else
                    {
                        lblTipo.Visible = false;
                        cmbTipo.Visible = false;
                    }

                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                    {
                        btnImprimirSello.Visible = true;
                        chcompleto.Visible = true;
                    }

                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                {
                    lblTipo.Visible = true;
                    cmbTipo.Visible= true;
                }

                    int idMovimientoAlmacen = (int)orgMov.movimiento;

                    idmovAlmacen = idMovimientoAlmacen;                //if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AuditoriaEntrada))
                                                                       //    idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada;
                                                                       //else
                                                                       //    idMovimientoAlmacen = (int)orgMov.movimiento;
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                    {
                        string letraMovimiento = tbConsulta.Text.Substring(0, 1);
                        if (letraMovimiento.Equals("E"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada;
                        else if (letraMovimiento.Equals("S"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida;
                    }
                    else if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                    {
                        string letraMovimiento = tbConsulta.Text.Substring(0, 1);
                        if (letraMovimiento.Equals("J"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.AjusteInventarioEntrada;
                        else if (letraMovimiento.Equals("H"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.AjusteInventarioSalida;
                    }
                    else if (idMovimientoAlmacen == (int)EsquemaMovimientosAlmacen.Venta)
                    {
                        btnPartitura.Text = "Reimprimir Venta";
                        btnPartitura.Visible = true;
                    }
                    Result<MovimientoAlmacenEncabezado> res = null;

                    //if (idMovimientoAlmacen == (int)EsquemaMovimientosAlmacen.ConsumoInterno && chkPre.Checked)
                    //{
                    //res = iMAE.consultarInformacionPremovimientoPorid(id_premovimiento);
                    res = iMAE.consultarInformacionPorIdMovimientoPre(id_premovimiento);
                    //}

                    //else
                    //{
                    //    res = iMAE.consultarInformacionPorFolioYTipo(tbConsulta.Text, idMovimientoAlmacen);
                    //}


                    if (res.isSuccess())
                    {
                        folioGenerado = res.getResult().folio;
                        List<int> origenes = new List<int>();
                        origenes.Add(res.getResult().idMovimiento);
                        orgMov = new OrigenMovimiento(orgMov.movimiento, EsquemaSelectorOrigen.Consulta, new List<int>(), origenes);
                        ctlDetalle.actualizarOrigenMovimiento(orgMov);

                        cargarTodo();
                        if (esPremovimiento)
                        {
                            ctlDetalle.soloLectura(false);

                        }
                        else
                        {
                            ctlDetalle.soloLectura(true);
                        }

                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida) && PremovimientoSalida == 0)
                        {
                            btnPartitura.Visible = true;
                        }
                        mostrarBotonReimprimir();

                        ctlDetalle.establecerAlmacenOrigenActual(res.getResult().idAlmacen);
                    }
                    else
                    {
                        btnPartitura.Visible = false;
                        ctlEncabezado.limpiarConsulta();
                        ctlDetalle.limpiarConsulta();
                        ctlDetalle.limpiarGdvArticulos();
                        ctlDetalleArticulo.limpiarDetalleArticulo();
                        ctlTotales.limpiarCampos();
                        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Folio"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private EsquemaModulos tipoMovAEsquemaModulo(EsquemaMovimientosAlmacen esquemaMovimientosAlmacen)
            {
                switch (esquemaMovimientosAlmacen)
                {
                    case EsquemaMovimientosAlmacen.Compra:
                        return EsquemaModulos.compras;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        return EsquemaModulos.transfernciaSuccursalEntrada;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                        return EsquemaModulos.transferenciaAlmacen;
                    case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                        return EsquemaModulos.transferenciaA;
                    case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                        return EsquemaModulos.transferenciaA;
                    case EsquemaMovimientosAlmacen.DevolucionCliente:
                        return EsquemaModulos.devolucionCliente;
                    case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
                    case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
                        return EsquemaModulos.ajusteInventario;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                        return EsquemaModulos.transferenciaSucursalSalida;
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        return EsquemaModulos.devolucionProveedor;
                    case EsquemaMovimientosAlmacen.AuditoriaSalida:
                        return EsquemaModulos.consumoInterno;
                    case EsquemaMovimientosAlmacen.ConsumoInterno:
                        return EsquemaModulos.consumoInterno;
                    case EsquemaMovimientosAlmacen.Venta:
                        return EsquemaModulos.venta;
                    case EsquemaMovimientosAlmacen.Caducado:
                        return EsquemaModulos.caducado;
                    default:
                        return EsquemaModulos.venta;

                }
            }

            private void btnLimpiarClick(object sender, EventArgs e)
            {
                limpiar();
            }

            private void btnCancelarClick(object sender, EventArgs e)
            {
                cerrar();
            }

            private void chkSoloProveedor_CheckedChanged(object sender, EventArgs e)
            {
                if (chkSoloProveedor.Checked)
                {
                    ctlEncabezado.habilitarProveedor();
                }
                else
                {
                    ctlEncabezado.inhabilitarProveedor();
                    ctlDetalle.establecerIdProveedor(0);
                }

                ctlDetalle.establecerSoloProveedor(chkSoloProveedor.Checked);
            }

            private void tbKeyPress(object sender, KeyPressEventArgs e)
            {
                if (((TextBox)sender).Name.Equals("tbObservaciones"))
                {
                    if (char.IsSymbol(e.KeyChar))
                    {
                        e.Handled = true;
                    }
                }
                else if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar) || e.KeyChar == 32)
                {
                    e.Handled = true;
                }
            }

            private void tbFoliFiscalKeyPress(object sender, KeyPressEventArgs e)
            {
                e.Handled = true;
            }

            public void proveedorKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
            {
                if (e.Control && e.KeyCode == Keys.B)
                {
                    string prov = ((TextBox)sender).Text.TrimStart().TrimEnd().ToUpper();
                    WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                        new DAOBusquedaAvanzadaCatalogos(),
                        EsquemaBusquedaAvanzada.Proveedores,
                        prov);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(obtenerIDProveedor);
                    busquedaAvanzada.ShowDialog();//Mostar la ventana
                }
            }

            public void tbFolioFiscalFocus(object sender, System.EventArgs e)
            {
                ctlDetalle.limpiarSP();
                Clipboard.Clear();
                if (!string.IsNullOrWhiteSpace(tbNombreProveedor.Text))
                {
                    string folio = (tbNombreProveedor).Text.TrimStart().TrimEnd().ToUpper();
                    WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                        new DAOBusquedaAvanzadaCatalogos(),
                        EsquemaBusquedaAvanzada.FolioFiscal,
                        folio);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(obtenerIDFolioFiscal);
                    if (tbCodigoAutorizacion.Enabled)
                        tbCodigoAutorizacion.Select();
                    else
                        tbClaveArticulo.Select();
                    busquedaAvanzada.ShowDialog();//Mostar la ventana
                }
                else
                {
                    if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
                    {
                        if (tbCodigoAutorizacion.Enabled)
                            tbCodigoAutorizacion.Select();
                        else
                            tbClaveArticulo.Select();
                        MessageBox.Show(Errores.NO_PROVEEDOR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }

            private void obtenerIDFolioFiscal(string id)
            {
                int idFolio = Int32.Parse(id);
                Result<FolioFiscal> res = iFolioFiscal.consultarPorId(Convert.ToInt32(id));

                if (res.isSuccess())
                {
                    FolioFiscal ff = res.getResult();
                    tbFolioFiscal.Text = ff.folioFiscal;
                    idFolioFiscal = ff.id;
                }
            }

            private void obtenerIDProveedor(string id)
            {
                idProveedor = Int32.Parse(id);
                Result<Proveedor> resultP = iProveedor.consultarPorId(Convert.ToInt32(id));

                if (resultP.isSuccess())
                {
                    cargarIngresarCompraLibre();

                    if (((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra)) && (((EsquemaSelectorOrigen)orgMov.selectorOrigen).Equals(EsquemaSelectorOrigen.Libre)) && !resultP.getResult().recibeLibre) && !PermiteCompraLibre)
                    {
                        MessageBox.Show("Este proveedor no permite Recibir Compra de manera Libre, Comunicate con el COMPRADOR a cargo de este proveedor y solicita su Orden De Compra", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        llenarProveedor(resultP, "avanzada");
                    }


                }
                else
                {
                    idProveedor = 0;
                    Error error = resultP.getError();

                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            /// <summary>
            /// Cuando una fila nueva es seleccionado en el DataGridView, actualiza los datos del detalle de artículos
            /// </summary>
            /// <param name="idArticulo"></param>
            private void cambioFila(int idArticulo)
            {
                ctlDetalleArticulo.llenarDetalleArticulo(idArticulo);
            }

            private void cambioCheckPreciosCostosUC(bool check)
            { }

            private List<ArticuloCantidades> generarListaArticuloCantidades()
            {
                List<ArticuloCantidades> articulos = new List<ArticuloCantidades>();
                ArticuloCantidades a;
                int cantidad = 0;
                foreach (DataGridViewRow r in dgvArticulos.Rows)
                {
                    //a = new ArticuloCantidades(decimal.Parse(r.Cells[_Cantidad].Value.ToString()), decimal.Parse(r.Cells[_Costo].Value.ToString()), decimal.Parse(r.Cells[_Descuento].Value.ToString()), decimal.Parse(r.Cells[_IVA].Value.ToString()), decimal.Parse(r.Cells[_IEPS].Value.ToString()), decimal.Parse(r.Cells[_Importe].Value.ToString()));
                    int idUnidad = Int32.Parse(r.Cells[_IdUnidadMedida].Value.ToString());
                    if (unidades != null)
                    {
                        UnidadDeMedida u = unidades.Find(x => x.idUnidadDeMedida == idUnidad);
                        if (u.pesable)
                        {
                            cantidad = 1;
                        }
                        else
                        {
                            decimal cantidadDec = Decimal.Parse(r.Cells[_Cantidad].Value.ToString());
                            cantidad = (int)cantidadDec;
                            if (cantidadDec % 1 > 0)
                            {
                                cantidad++;
                            }
                        }
                    }
                    else
                    {
                        cantidad = Int32.Parse(r.Cells[_Cantidad].Value.ToString());
                    }
                    a = new ArticuloCantidades(cantidad, decimal.Parse(r.Cells[_Costo].Value.ToString()) * decimal.Parse(r.Cells[_Cantidad].Value.ToString()), decimal.Parse(r.Cells["DESCUENTO"].Value.ToString()), decimal.Parse(r.Cells[_IVA_CALCULADO].Value.ToString()), decimal.Parse(r.Cells[_IEPS_CALCULADO].Value.ToString()), decimal.Parse(r.Cells[_Importe].Value.ToString()));
                    articulos.Add(a);
                }
                return articulos;
            }

            private void gridRepintado()
            {
                ctlTotales.llenarTotales(generarListaArticuloCantidades());
            }

            private void accionesGridVacio()
            {
                ctlTotales.limpiarCampos();
                ctlDetalleArticulo.limpiarDetalleArticulo();
                cmbAlmacen.Enabled = true;
                cmbAlmacenOrigen.Enabled = true;
                chkSoloProveedor.Enabled = true;
                tbClave.Enabled = true;
                tbNombreProveedor.Enabled = true;
            }

            private void tbClave_Leave(object sender, EventArgs e)
            {
                if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
                {
                    if (string.IsNullOrWhiteSpace(tbClave.ValidaCampoVacio(proveedorErrores)))
                    {
                        if (string.IsNullOrWhiteSpace(tbClave.ValidaAlfanumerico(proveedorErrores)))
                            if (idProveedor != 0)
                                ctlDetalle.dgvArticulosSoloProveedor(idProveedor);
                    }
                }
            }

            private void tbNombreProveedor_Leave(object sender, EventArgs e)
            {
                if (!orgMov.selectorOrigen.Equals(EsquemaSelectorOrigen.Consulta))
                {
                    if (string.IsNullOrWhiteSpace(tbNombreProveedor.ValidaCampoVacio(proveedorErrores)))
                    {
                        if (string.IsNullOrWhiteSpace(tbNombreProveedor.ValidaAlfanumerico(proveedorErrores)))
                            if (idProveedor != 0)
                                ctlDetalle.dgvArticulosSoloProveedor(idProveedor);
                    }
                }
            }

            private void tbClienteKeyDown(object sender, KeyEventArgs e)
            {
                if (e.Control && e.KeyCode == Keys.B)
                {
                    string texto = ((TextBox)sender).Text.Trim().ToUpper();
                    WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Cliente, texto);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(establecerIdCliente);
                    busquedaAvanzada.ShowDialog();
                }
            }

            private void establecerIdCliente(string idFactIdCliente)
            {
                int id = Convert.ToInt32((idFactIdCliente.Split(','))[0]);
                buscarClientePorIDFac(id);
            }

            #region busqueda reglas background
            private void buscarReglasMovimientoAlmacen()
            {
                BackgroundWorker bgw = new BackgroundWorker();
                bgw.DoWork += buscaReglasEnBackground;
                bgw.RunWorkerAsync(new List<object> { iReglas, orgMov.movimiento });
                bgw.RunWorkerCompleted += busquedaReglasCompletada;
            }

            private void buscaReglasEnBackground(object sender, DoWorkEventArgs e)
            {
                Result<MovimientoAlmacenReglas> result;
                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                    result = iReglas.obtenerReglas((int)EsquemaMovimientosAlmacen.AjusteInventarioEntrada);
                else if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                    result = iReglas.obtenerReglas((int)EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida);
                else
                    result = iReglas.obtenerReglas((int)orgMov.movimiento);
                e.Result = result;
            }

            private void busquedaReglasCompletada(object sender, RunWorkerCompletedEventArgs e)
            {
                Result<MovimientoAlmacenReglas> res = (Result<MovimientoAlmacenReglas>)e.Result;
                if (res.isSuccess())
                {
                    reglas = res.getResult();
                    ctlEncabezado.pintarFolioGenerico(reglas.clave, Sesion.usuario.idSucursal, Sesion.usuario.idCaja);
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                        lblTipoMovimiento.Text = "Entrada/Salida";
                    else if (reglas.esEntrada)
                        lblTipoMovimiento.Text = "Entrada";
                    else
                        lblTipoMovimiento.Text = "Salida";
                }
                else
                {
                    reglas = null;
                    MessageBox.Show("Error al consutlar las reglas del movimiento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //return;
                    this.Close();
                }
                ctlDetalle.establecerReglas(reglas);
            }
            #endregion

            private void consultar(object sender, EventArgs e)
            {
                bool valido = true;
                if (chkPre.Checked && chkPre.Visible == true)
                {
                    esPremovimiento = true;

                }
                else
                {
                    esPremovimiento = false;

                }
                if (esPremovimiento && Sesion.usuario.idPerfil == 14)
                {
                    btnGuardar.Visible = true;
                    btnLimpiar.Visible = true;
                }


                if (string.IsNullOrWhiteSpace(tbConsulta.Text))
                {
                    valido = false;
                }
                if (valido)
                {
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.ConsumoInterno) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Merma) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                    {
                        lblTipo.Visible = true;
                        cmbTipo.Visible = true;
                    }
                    else
                    {
                        lblTipo.Visible = false;
                        cmbTipo.Visible = false;
                    }

                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                    {
                        btnImprimirSello.Visible = true;
                        chcompleto.Visible = true;
                    }

                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                {
                    cmbTipo.Visible=true;
                    lblTipo.Visible = true;
                }

                    int idMovimientoAlmacen = (int)orgMov.movimiento;

                    idmovAlmacen = idMovimientoAlmacen;                //if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AuditoriaEntrada))
                                                                       //    idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada;
                                                                       //else
                                                                       //    idMovimientoAlmacen = (int)orgMov.movimiento;
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                    {
                        string letraMovimiento = tbConsulta.Text.Substring(0, 1);
                        if (letraMovimiento.Equals("E"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada;
                        else if (letraMovimiento.Equals("S"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida;
                    }
                    else if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.AjusteInventario))
                    {
                        string letraMovimiento = tbConsulta.Text.Substring(0, 1);
                        if (letraMovimiento.Equals("J"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.AjusteInventarioEntrada;
                        else if (letraMovimiento.Equals("H"))
                            idMovimientoAlmacen = (int)EsquemaMovimientosAlmacen.AjusteInventarioSalida;
                    }
                    else if (idMovimientoAlmacen == (int)EsquemaMovimientosAlmacen.Venta)
                    {
                        btnPartitura.Text = "Reimprimir Venta";
                        btnPartitura.Visible = true;
                    }
                    Result<MovimientoAlmacenEncabezado> res = null;

                    if (idMovimientoAlmacen == (int)EsquemaMovimientosAlmacen.ConsumoInterno && chkPre.Checked)
                    {
                        res = iMAE.consultarInformacionPorFolioYTipoPre(tbConsulta.Text, idMovimientoAlmacen);
                    }

                    else
                    {
                        res = iMAE.consultarInformacionPorFolioYTipo(tbConsulta.Text, idMovimientoAlmacen);
                    }


                    if (res.isSuccess())
                    {
                        folioGenerado = res.getResult().folio;
                        List<int> origenes = new List<int>();
                        origenes.Add(res.getResult().idMovimiento);
                        orgMov = new OrigenMovimiento(orgMov.movimiento, EsquemaSelectorOrigen.Consulta, new List<int>(), origenes);
                        ctlDetalle.actualizarOrigenMovimiento(orgMov);

                        cargarTodo();
                        if (esPremovimiento)
                        {
                            ctlDetalle.soloLectura(false);

                        }
                        else
                        {
                            ctlDetalle.soloLectura(true);
                        }

                        if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                        {
                            btnPartitura.Visible = true;
                        }
                        mostrarBotonReimprimir();

                        ctlDetalle.establecerAlmacenOrigenActual(res.getResult().idAlmacen);
                    }
                    else
                    {
                        btnPartitura.Visible = false;
                        ctlEncabezado.limpiarConsulta();
                        ctlDetalle.limpiarConsulta();
                        ctlDetalle.limpiarGdvArticulos();
                        ctlDetalleArticulo.limpiarDetalleArticulo();
                        ctlTotales.limpiarCampos();
                        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    if (idmovAlmacen == 3)
                    {
                        btnQR.Visible = true;
                    }
                    else
                    {
                        btnQR.Visible = false;
                    }
                    tbCosto.ReadOnly = true;
                }
                else
                {
                    MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Folio"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                tbCosto.ReadOnly = true;
            }
            private void tbConsulta_TextChanged(object sender, EventArgs e)
            {
                btnConsultar.Enabled = !string.IsNullOrWhiteSpace(tbConsulta.Text);
            }

            private void generarFormato(decimal monto, bool esReimpresionVale = false)
            {
                try
                {
                    MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                    MovimientoAlmacenEncabezado mae = ctlEncabezado.mae != null ? ctlEncabezado.mae : ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(orgMov.movimiento, idProveedor, idCliente, mat, 0);
                    List<FormatoMovimientoAlmacenDetalle> lstFMAD = ctlDetalle.obtenerFMAD();
                    FormatoMovimientoAlmacen fma = new FormatoMovimientoAlmacen(orgMov.movimiento);
                    Sucursal sucOrigen = (Sucursal)cmbSucursalOrigen.SelectedItem;
                    Sucursal sucDestino = (Sucursal)cmbSucursalDestino.SelectedItem;

                    fma.almacen = ((Almacen)cmbAlmacen.SelectedItem).Nombre;
                    fma.articulos = lstFMAD;
                    fma.caja = Sesion.usuario.caja;
                    fma.cajero = Sesion.usuario.nombreUsuario;
                    fma.claveProveedor = tbClave.Text;
                    fma.proveedor = tbNombreProveedor.Text;
                    fma.cliente = tbCliente.Text; //Razón Social del cliente

                    if (!string.IsNullOrEmpty(tbNombreProveedor.Text) || idProveedor != 0)
                    {
                        buscarProveedorPorClave();

                        Result<DatosFacturacion> res = iDF.buscarPorId(idDatosFacturacion);

                        if (res.isSuccess())
                        {
                            DatosFacturacion df = res.getResult();
                            fma.ciudad = df.idMunicipio.ToString();
                            fma.colonia = df.idColonia.ToString();
                            fma.cpostal = df.idCP.ToString();
                            string numInt = "No. Int: ";
                            numInt = df.numInt.Equals("0") ? "" : numInt + df.numInt.ToString();
                            fma.direccion = df.calle + ", No. Ext: " + df.numExt + numInt;
                            fma.rfc = df.rfc;
                        }
                        else
                        {
                            MessageBox.Show("Error al obtener datos facturación proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    String txtFecha = tbFecha.Text.Trim();

                    try
                    {
                        fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        }
                        catch (Exception)
                        {
                            fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }

                    fma.folioFactura = tbFolioFiscal.Text;
                    fma.descuento = 0;
                    fma.ieps = mat.ieps;
                    fma.iva = mat.iva;
                    fma.subTotal = mat.subtotal;
                    fma.total = mat.total;
                    fma.movimiento = orgMov.movimiento;
                    fma.observaciones = tbObservaciones.Text;
                    fma.referencia = folioGenerado2 != null && !folioGenerado2.Equals("") ? folioGenerado2 : tbReferencia.Text;
                    fma.tiendaDestino = sucDestino.Nombre;
                    fma.tiendaOrigen = sucOrigen.IdSucursal == 0 ? Sesion.usuario.sucursal : sucOrigen.Nombre;
                    fma.documento = folioGenerado != null ? folioGenerado : mae.folio;
                    fma.vendedor = Sesion.usuario.nombreUsuario;

                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                    {
                        fma.almacenDestino = ((Almacen)cmbAlmacenDestino.SelectedItem).Nombre;
                        fma.almacenOrigen = ((Almacen)cmbAlmacenOrigen.SelectedItem).Nombre;
                    }

                    DAOBitacoraImpresion daoBitacora = new DAOBitacoraImpresion();
                    GenerarPDF generarPDF = new GenerarPDF();
                    EsquemaImpresion tipoImpresion = EsquemaImpresion.movimientoAlmacen;

                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
                    {
                        tipoImpresion = EsquemaImpresion.ventaTicket;
                    }

                    ControlImpresion control = new ControlImpresion(tipoImpresion, fma, generarPDF, daoBitacora);
                    control.imprimir();

                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                    {
                        if (esReimpresionVale)
                        {
                            try
                            {
                                fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            }
                            catch (Exception)
                            {
                                try
                                {
                                    fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                }
                                catch (Exception)
                                {
                                    fma.fechaMovimiento = DateTime.ParseExact(txtFecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                                }
                            }
                        }
                        else
                        {
                            fma.total = monto;
                        }

                        if (imprimirVale)
                        {
                            //fma.subTotal = totalVale;
                            fma.total = totalVale;
                            control = new ControlImpresion(EsquemaImpresion.valeDevolucion, fma, generarPDF, daoBitacora);
                            control.imprimir(esReimpresionVale);
                        }
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Error al generar formato del movimiento de almacén", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void codigoAutorizacion_keypress(object sender, System.Windows.Forms.KeyPressEventArgs e)
            {
                if (e.KeyChar == '\r')
                {
                    if (!string.IsNullOrWhiteSpace(tbCodigoAutorizacion.Text))
                    {
                        l = new WFLoader(tbCodigoAutorizacion.Text);
                        l.codigoVerificado += checarRespuestaVerificacion;
                        l.Show();
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_VACIO, "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }




            private void checarRespuestaVerificacion(string s)
            {
                MessageBox.Show(s, "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            private decimal guardarValeDevolucion(int idMovimiento)
            {
                decimal monto = 0;

                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                {
                    MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                    MovimientoAlmacenEncabezado mae = ctlEncabezado.obtenerModeloMovimientoAlmacenEncabezado(orgMov.movimiento, idProveedor, idCliente, mat, 0);
                    monto = mat.total;
                    Result<List<TransaccionBanco>> res = iTB.consultarTransaccionBancoPorTicket(mae.referencia);

                    if (res.isSuccess())
                    {
                        decimal comisionTotal = 0;
                        decimal total = 0;
                        decimal tarjeta = 0;

                        foreach (TransaccionBanco tb in res.getResult())
                        {
                            comisionTotal += tb.comision;
                            transSantander = new ParametrosSantander();
                            //CancelarSantander(tb);
                            //tarjeta += tb.importe;
                        }

                        Result<MovimientoAlmacenEncabezado> resMAE = iMAE.consultarInformacionPorFolio(mae.referencia);

                        if (resMAE.isSuccess())
                            total = resMAE.getResult().totalNeto;
                        decimal totalSinComision = total - comisionTotal;
                        decimal porcentajeVentaDevuelta = mat.total / totalSinComision * 100;
                        decimal porcentajeComisionDevuelta = comisionTotal * porcentajeVentaDevuelta / 100;
                        monto = mat.total - porcentajeComisionDevuelta;

                        monto = monto - tarjeta;
                    }

                    if (monto > 0)
                    {
                        //Cambio booleano para imprimir vale
                        imprimirVale = true;
                        totalVale = monto;
                        ControlValeDevolucion.guardar(idMovimiento, folioGenerado, monto, idCliente, mae.idUsuarioAutorizo);
                    }
                }

                return monto;
            }

            private void CancelarSantander(TransaccionBanco tb)
            {
                if (tb.numeroOperacion != "" && tb.numeroAutorizacion != "")
                {
                    Terminal.cpIntegraEMV.sndCancelacion(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, tb.importe.ToString().Replace(",", ""), tb.numeroOperacion, tb.numeroAutorizacion); ;
                    validaRespuesta(tb.idTransaccion);
                }

            }


            private void validaRespuesta(int idTransaccion)
            {
                switch (Terminal.cpIntegraEMV.getRspDsResponse())
                {
                    case "approved":  //Transacción Aprobada
                        transSantander.response = Terminal.cpIntegraEMV.getRspDsResponse();
                        transSantander.NOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                        transSantander.NAutorizacion = Terminal.cpIntegraEMV.getRspAuth();
                        transSantander.CDResp = Terminal.cpIntegraEMV.getRspCdResponse();
                        transSantander.Ref = Terminal.cpIntegraEMV.getTx_Reference();
                        transSantander.Arqc = Terminal.cpIntegraEMV.getRspArqc();
                        transSantander.Aid = Terminal.cpIntegraEMV.getRspAppid();
                        transSantander.AidLabel = Terminal.cpIntegraEMV.getRspAppidlabel();
                        transSantander.getRspDsOperationType = Terminal.cpIntegraEMV.getRspDsOperationType();

                        if (Terminal.cpIntegraEMV.getRspVoucherCliente() != "")
                        {
                            VComercio = Terminal.cpIntegraEMV.getRspVoucherComercio();
                            VCliente = Terminal.cpIntegraEMV.getRspVoucherCliente() + Terminal.cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
                        }
                        //this.CmdVoucher.Enabled = true;
                        imprVoucher();
                        Result<int> respT = iTrans.guardarSantander(transSantander, idTransaccion);
                        //CmdXML.Enabled = true;

                        if (aplicaFirma)
                        {

                            //******************************************************************************************
                            //Se solicita la Firma en Panel
                            StringBuilder textoAgua = new StringBuilder();
                            textoAgua.Append("Folio: " + Terminal.cpIntegraEMV.getRspOperationNumber());
                            textoAgua.Append("\nAuth: " + Terminal.cpIntegraEMV.getRspAuth());
                            textoAgua.Append("\nImporte: " + Terminal.cpIntegraEMV.getTx_Amount());
                            textoAgua.Append("\nFecha: " + Terminal.cpIntegraEMV.getRspDate());
                            textoAgua.Append("\nMerchant: " + Terminal.cpIntegraEMV.getRspDsMerchant());
                            textoAgua.Append("\n ");
                            textoAgua.Append("\n___________________");
                            textoAgua.Append("\nFIRMA DIGITALIZADA:");

                            bool IsChipAndPin = false;
                            bool esQPS = false;
                            string cadenaHexFirma = string.Empty;
                            string strHexFirmaPanel = string.Empty;
                            string ipFirmaPanel = Terminal.Url; ;

                            if (Terminal.cpIntegraEMV.chkCc_IsPin().Equals("01"))
                                IsChipAndPin = true;

                            if (Terminal.cpIntegraEMV.getRspVoucher().Contains("@cnn Autorizado sin Firma ") && !IsChipAndPin)
                                esQPS = true;


                            //Se detecta el dispositivo desde donde se ejecuta PcPay
                            if (Terminal.cpIntegraEMV.EsTouch())
                            {
                                //MessageBox.Show("El dispositivo SI es Touch");

                                //Se llama el Form para la firma
                                Terminal.cpIntegraEMV.ObtieneFirmaPanel(textoAgua.ToString());

                                //Se valida si hay error
                                //Si no hay error, se obtiene la cadena string de la firma digital
                                if (string.IsNullOrEmpty(Terminal.cpIntegraEMV.Error()))
                                {
                                    strHexFirmaPanel = Terminal.cpIntegraEMV.TextoHEXFirmaPanel();

                                    //Se guarda la firma en base de datos
                                    numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                                    if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                                    {
                                        //MessageBox.Show("Firma guardada correctamente");
                                        //txtMail.Visible = true;
                                        //lblMail.Visible = true;
                                        //btnMail.Visible = true;
                                    }
                                    else
                                        MessageBox.Show("No se pudo guardar la firma correctamente");
                                }
                                else
                                    MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());


                            }
                            else
                            {
                                //MessageBox.Show("El dispositivo NO es Touch");

                                if (Terminal.cpIntegraEMV.getRspSoportaFirmaPanel())
                                {
                                    //MessageBox.Show("El dispositivo SI soporta firma en panel");

                                    //se pide la firma en la PinPad
                                    strHexFirmaPanel = Terminal.cpIntegraEMV.sndObtieneFirmaPanel(false, textoAgua.ToString(), Terminal.cpIntegraEMV.getRspVoucher(),
                                                                                                 IsChipAndPin, Terminal.cpIntegraEMV.chkPp_Trademark(), 1, esQPS);


                                    //Se valida si hay error
                                    //Si no hay error, se obtiene la cadena string de la firma digital
                                    if (!strHexFirmaPanel.Contains("Error"))
                                    {
                                        //Se guarda la firma en base de datos
                                        numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                                        if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                                        {
                                            //txtMail.Visible = true;
                                            //lblMail.Visible = true;
                                            //btnMail.Visible = true;
                                        }
                                        else
                                            MessageBox.Show("No se pudo guardar la firma correctamente");
                                    }
                                    else
                                        MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());
                                }
                                else
                                {
                                    // MessageBox.Show("El dispositivo NO soporta firma en panel");
                                }

                            }

                        }

                        break;

                    case "denied":
                        string a = Terminal.cpIntegraEMV.getRspDsResponse() + " NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
                        " CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
                        " Ref = " + Terminal.cpIntegraEMV.getTx_Reference() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
                        MessageBox.Show(a);
                        break;

                    case "error":
                        a = Terminal.cpIntegraEMV.getRspDsResponse() + " DescError = " + Terminal.cpIntegraEMV.getRspDsError() +
                        " CodError =  " + Terminal.cpIntegraEMV.getRspCdError() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();

                        MessageBox.Show(a);
                        break;

                    default:

                        a = "Ocurrio un problema de conexion" + Terminal.cpIntegraEMV.getRspDsError();
                        MessageBox.Show(a);
                        break;
                }
                //this.CmdXML.Enabled = true;
                XML = Terminal.cpIntegraEMV.getRspXML();

                //se limpia la transacción DCC
                Terminal.cpIntegraEMV.dbgClearDCC();
            }


            private void imprVoucher()
            {
                if (Terminal.cpIntegraEMV.chkPp_Printer() == "1")
                {
                    string voucher = Terminal.cpIntegraEMV.getRspVoucher();
                    Terminal.cpIntegraEMV.dbgPrintVoucher(voucher);
                }
                else
                {
                    if (VCliente != "")
                    {
                        MessageBox.Show(VComercio);
                        MessageBox.Show(VCliente);
                    }
                    else
                    {
                        MessageBox.Show(Terminal.cpIntegraEMV.getRspVoucher());
                    }
                }
            }

            private String obtenerNombreMovimiento()
            {
                String titulo = "";
                switch (orgMov.movimiento)
                {
                    case EsquemaMovimientosAlmacen.AjusteInventario:
                        titulo = "Ajuste de Inventario";
                        break;
                    case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
                        titulo = "Ajuste de Inventario Entrada";
                        break;
                    case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
                        titulo = "Ajuste de Inventario Salida";
                        break;
                    case EsquemaMovimientosAlmacen.Compra:
                        titulo = "Compra";
                        break;
                    case EsquemaMovimientosAlmacen.AuditoriaSalida:
                        titulo = "Auditoria Salida";
                        break;
                    case EsquemaMovimientosAlmacen.DevolucionCliente:
                        titulo = "Devolución Cliente";
                        break;
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        titulo = "Devolución a Proveedor";
                        break;
                    case EsquemaMovimientosAlmacen.Merma:
                        titulo = "Merma";
                        break;
                    case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                        titulo = "Auditoria Entrada";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada:
                        titulo = "Transferencia de Almacén Entrada";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                        titulo = "Tansferencia de Almacenes";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida:
                        titulo = "Transferencia de Almacén Salida";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaAutomaticaEnSuper:
                        titulo = "Transferencia Automática en Super";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        titulo = "Transferencia de Sucursal Entrada";
                        break;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                        titulo = "Transferencia de Sucursal Salida";
                        break;
                    case EsquemaMovimientosAlmacen.Venta:
                        titulo = "Venta";
                        break;
                    case EsquemaMovimientosAlmacen.ConsumoInterno:
                        titulo = "Consumo Interno";
                        break;
                    case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                        titulo = "Consumo Interno/Merma (ENT)";
                        break;
                    case EsquemaMovimientosAlmacen.Caducado:
                        titulo = "Caducado";
                        break;
                }
                return titulo;
            }

        private  void generarPartitura()
        {
            if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
            {                
                Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "DIAS_VIGENCIA_PARTITURA");

                if (res.isSuccess())
                {
                    Sucursal destino = ((Sucursal)cmbSucursalDestino.SelectedItem);
                    string claveSucursal, ClaveSucursalOrigen, ClaveSucursalDestino;

                    claveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                    ClaveSucursalOrigen = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                    ClaveSucursalDestino = destino.ClaveSucursal.Length == 1 ? "0" + destino.ClaveSucursal : destino.ClaveSucursal;
                    int vigencia = Convert.ToInt32(res.getResult().valor);
                    ArchivoPretransferencia archivo = new ArchivoPretransferencia(vigencia);
                    MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                    List<ArchivoArticulo> detalle = ctlDetalle.obtenerDetallaPartitura();

                    archivo.ClaveSucursal = claveSucursal;
                    archivo.ClaveSucursalOrigen = ClaveSucursalOrigen;
                    archivo.ClaveSucursalDestino = destino.ClaveSucursal;
                    archivo.Descuento = 0;
                    archivo.Fecha = DateTime.Now;
                    //archivo.FechaFinVigencia      = pendiente
                    archivo.Folio = folioGenerado;
                    archivo.Observaciones = tbObservaciones.Text;
                    archivo.Subtotal = mat.subtotal;
                    archivo.TotalNeto = mat.total;
                    archivo.Articulos = detalle;
                    archivo.Estado = "PENDIENTE";

                    if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 14)
                    {

                        DialogResult dRes = MessageBox.Show("¿Desea crear Partitura?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (dRes == DialogResult.Yes)
                        {
                            String ruta = obtenerRuta(folioGenerado);

                            if (!string.IsNullOrWhiteSpace(ruta))
                            {
                                ArchivoPartitura.generarPartitura(archivo, ruta);
                            }
                        }
                        else
                        {
                            Gen_preOrdenTransfer(archivo);
                        }                        
                    }
                    else
                    {
                        Gen_preOrdenTransfer(archivo);
                    }

                }
                else
                {
                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private async void Gen_preOrdenTransfer(ArchivoPretransferencia archivo)
        {
            string cvs = "";
            string cvsd = "";
            string ip = "";
            string cadena = "";
            string id_pretrans = "";
            string queryCabeceraString = "";
            string queryDetalleString = "";

            // 1. Limpieza de clave de sucursal
            if (archivo.ClaveSucursalDestino.Length < 2) archivo.ClaveSucursalDestino = "0" + archivo.ClaveSucursalDestino;
            cvs = archivo.ClaveSucursal.StartsWith("0") ? archivo.ClaveSucursal.TrimStart('0') : archivo.ClaveSucursal;
            cvsd = archivo.ClaveSucursalDestino.StartsWith("0") ? archivo.ClaveSucursalDestino.TrimStart('0') : archivo.ClaveSucursalDestino;
            try
            {
                // --- PASO 1: OBTENER DATOS DE LA SUCURSAL DESTINO ---
                //using (SqlConnection conn = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion()))
                //{
                //    string queryBusqueda = "SELECT direccion_ip, nombre_bd, contrasena FROM sucursal WHERE clave_sucursal = @cvs";
                //    using (SqlCommand command = new SqlCommand(queryBusqueda, conn))
                //    {
                //        command.Parameters.AddWithValue("@cvs", cvsd);
                //        conn.Open();
                //        using (SqlDataReader reader = command.ExecuteReader())
                //        {
                //            if (reader.Read())
                //            {
                //                ip = reader.GetString(0);
                //                cadena = $"Data Source={reader[0]};Initial Catalog={reader[1]};Persist Security Info=true;User ID=sa;Password={reader[2]};";
                //            }
                //        }
                //    }
                //}

                //if (string.IsNullOrEmpty(cadena)) throw new Exception("No se encontró la configuración de la sucursal destino.");

                // --- PASO 2: CONSTRUIR QUERYS DE RESPALDO (FORMATO TEXTO PARA WEB/DIRECTO) ---
                // Usamos formato ISO y comillas simples para evitar errores de sintaxis
                queryCabeceraString = $"EXECUTE spGuardarpreOrdentransferencia '{cvs}', '{archivo.Folio}', " +
                                      $"{archivo.Subtotal.ToString()}, " +
                                      $"{archivo.Descuento.ToString()}, " +
                                      $"{archivo.TotalNeto.ToString()}, " +
                                      $"'{cvs}', '{cvsd}', " +
                                      $"'{archivo.FechaFinVigencia:yyyy-MM-dd HH:mm:ss}';";

                foreach (var AA in archivo.Articulos)
                {
                    // Usamos '**' como marcador para el ID que aún no conocemos
                    queryDetalleString += $"EXECUTE sp_preOrden_transferencia_detalle_Insert '**', '{AA.ClaveArticulo}', " +
                                          $"{AA.Cantidad.ToString()}, " +
                                          $"{AA.CostoUnitario.ToString()}, " +
                                          $"'{AA.DescripcionUnidadMedida}', " +
                                          $"{AA.Descuento.ToString()}, " +
                                          $"{AA.Importe.ToString()}, " +
                                          $"{AA.Iva.ToString()}, " +
                                          $"{AA.Ieps.ToString()};";
                }


                //throw new Exception("Simulación de error para probar generación de partitura y envío a web.");
                // --- PASO 3: INTENTO DE INSERCIÓN DIRECTA (PLAN A) ---
                if (/*Funciones.Conecta(ip)*/ false)
                {
                    using (SqlConnection conn2 = new SqlConnection(cadena))
                    {
                        conn2.Open();
                        using (SqlTransaction tra = conn2.BeginTransaction())
                        {
                            try
                            {
                                // Insertar Cabecera y obtener ID
                                using (SqlCommand cmdCab = new SqlCommand(queryCabeceraString, conn2, tra))
                                {
                                    var res = cmdCab.ExecuteScalar();
                                    if (res == null || res == DBNull.Value) throw new Exception("DB no generó ID.");
                                    id_pretrans = res.ToString();
                                }

                                // Reemplazar marcador en el string de detalles e insertar bloque
                                string queryDetalleFinal = queryDetalleString.Replace("**", id_pretrans);
                                using (SqlCommand cmdDet = new SqlCommand(queryDetalleFinal, conn2, tra))
                                {
                                    cmdDet.ExecuteNonQuery();
                                }

                                tra.Commit();
                                MessageBox.Show("Transferencia guardada exitosamente en sucursal.");
                            }
                            catch (Exception ex)
                            {
                                tra.Rollback();
                                await Funciones.EnvWeb(cvsd, queryCabeceraString + queryDetalleString, 3);
                            }
                        }
                    }
                }
                else
                {
                    //throw new Exception("Sin conexión directa con IP: " + ip);
                    await Funciones.EnvWeb(archivo.ClaveSucursalDestino, queryCabeceraString + queryDetalleString, 3);

                }
            }
            catch
            {
                string ruta = @"C:\Sinfonia\Colectores_Salida\";
                if (!Directory.Exists(ruta)) Directory.CreateDirectory(ruta);
                MessageBox.Show("No fue posible generar el pendiente WEB, se generó la partitura en la carpeta " + ruta + " . Comunicarse con Pogramación");
                ArchivoPartitura.generarPartitura(archivo, ruta);
                //await Funciones.EnvWeb(cvsd, queryCabeceraString + queryDetalleString, 3);
            }
        }

        private void transmitirPreTransferencia()
            {
                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                {
                    DialogResult dRes = MessageBox.Show("¿Desea crear Partitura?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dRes == DialogResult.Yes)
                    {
                        String ruta = obtenerRuta(folioGenerado);

                        if (!string.IsNullOrWhiteSpace(ruta))
                        {
                            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "DIAS_VIGENCIA_PARTITURA");

                            if (res.isSuccess())
                            {
                                Sucursal destino = ((Sucursal)cmbSucursalDestino.SelectedItem);
                                string claveSucursal, ClaveSucursalOrigen, ClaveSucursalDestino;

                                claveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                                ClaveSucursalOrigen = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                                ClaveSucursalDestino = destino.ClaveSucursal.Length == 1 ? "0" + destino.ClaveSucursal : destino.ClaveSucursal;
                                int vigencia = Convert.ToInt32(res.getResult().valor);
                                ArchivoPretransferencia archivo = new ArchivoPretransferencia(vigencia);
                                MovimientoAlmacenTotales mat = ctlTotales.obtenerTotales();
                                List<ArchivoArticulo> detalle = ctlDetalle.obtenerDetallaPartitura();

                                archivo.ClaveSucursal = claveSucursal;
                                archivo.ClaveSucursalOrigen = ClaveSucursalOrigen;
                                archivo.ClaveSucursalDestino = destino.ClaveSucursal;
                                archivo.Descuento = 0;
                                archivo.Fecha = DateTime.Now;
                                //archivo.FechaFinVigencia      = pendiente
                                archivo.Folio = folioGenerado;
                                archivo.Observaciones = tbObservaciones.Text;
                                archivo.Subtotal = mat.subtotal;
                                archivo.TotalNeto = mat.total;
                                archivo.Articulos = detalle;
                                archivo.Estado = "PENDIENTE";

                                ArchivoPartitura.generarPartitura(archivo, ruta);
                            }
                            else
                            {
                                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }

            private String obtenerRuta(String fileName)
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "XML Document|*.xml";
                saveFileDialog1.Title = "Guardar Partitura";
                saveFileDialog1.FileName = fileName;
                saveFileDialog1.ShowDialog();

                // If the file name is not an empty string open it for saving.  
                return saveFileDialog1.FileName;
            }

            private void btnPartitura_Click(object sender, EventArgs e)
            {
                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
                {
                    reimprimir();
                }
                else
                {
                    generarPartitura();
                }
            }

            /// <summary>
            /// Reimpresion del movimiento venta
            /// </summary>
            private void reimprimir()
            {
                TotalesPV totales = new TotalesPV(Convert.ToDecimal(tbIVATotales.Text.Replace("$", "")), Convert.ToDecimal(tbIEPSTotales.Text.Replace("$", "")), Convert.ToDecimal(tbTotal.Text.Replace("$", "")), 0, 0, Int32.Parse(tbTotalCantidad.Text), Int32.Parse(tbTotalArticulos.Text));
                Result<Sucursal> resSuc = iSuc.consultarPorId(ctlEncabezado.mae.idSucursal);

                if (resSuc.isSuccess())
                {
                    ControladorImprimirVenta.imprimirTicket(ctlEncabezado.mae, resSuc.getResult().Nombre, totales, new GenerarPDF(), new DAOBitacoraImpresion(), iVC, new DAOMovimientoCaja(), iMAD, EsquemaModulos.venta);
                }
                else
                {
                    MessageBox.Show(Errores.IMPRESION, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void cargarUltimoFolio()
            {
                Result<String> res = iMAE.ultimoFolio((int)orgMov.movimiento);

                if (res.isSuccess())
                {
                    tbConsulta.Text = res.getResult();
                }
            }




            private void btnReimprimir_Click(object sender, EventArgs e)
            {
                //if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
                if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Venta))
                {
                    WFTransaccionesBanco wfTB = new WFTransaccionesBanco(tbFolio.Text, iTB, iTicketBancomer);
                    wfTB.ShowDialog();
                }
                else
                {
                    if (orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                    {
                        RecepcionCompras rc = new RecepcionCompras(ctlEncabezado.mae.idMovimiento);
                        rc.StartPosition = FormStartPosition.CenterScreen;
                        rc.ShowDialog();
                        //rc.getDatosCompra();
                        //this.datos = rc.datos;
                        //this.articulos = rc.articulos;
                        //this.totales = rc.totales;


                        //PrintPreviewDialog vprevia = new PrintPreviewDialog();
                        //vprevia.Document = prnCompras;
                        //vprevia.Top = 0;
                        //vprevia.Width = 600;
                        //vprevia.Height = 670;
                        //vprevia.ShowDialog();

                    }
                    else
                    {
                        if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada) || orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida)) | PremovimientoSalida != 0)
                        {
                            Transferencias trans = new Transferencias(ctlEncabezado.mae.idMovimiento, PremovimientoSalida != 0 ? true : false);
                            trans.StartPosition = FormStartPosition.CenterScreen;
                            trans.ShowDialog();
                        }
                        else
                        {
                            generarFormato(0, true);
                        }
                    }
                }
            }

            public void mostrarMensajeMB(string mensaje)
            {
                //wfAviso.ocultarAviso();
                MessageBox.Show(mensaje, "Aviso!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }

            public void mostrarMensajePV(TipoMensajePV tipo, string mensaje)
            { }

            public void mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra)
            { }

            public void mostrarMensajeError(Error error)
            {
                //wfAviso.ocultarAviso();
                MessageBox.Show(error._message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            public bool mostrarMensajeRespuesta(string titulo, string mensaje)
            {
                //wfAviso.ocultarAviso();
                DialogResult dRes = MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    return true;
                }

                else
                {
                    return false;
                }
            }



            /******************************IMPRIMIR EN MATRIZ DE PUNTO*************************************************/


            private void prnCompras_PrintPage(object sender, PrintPageEventArgs e)
            {

                string Razon = "";
                string Direc1 = "";
                string Direc2 = "";
                string Tel = "";
                Font fntT = new Font("Arial", 8, FontStyle.Bold);
                Font fntTA = new Font("Arial", 8, FontStyle.Regular);
                Font fntTC = new Font("Arial", 8, FontStyle.Bold);
                Font fntTD = new Font("Arial", 8, FontStyle.Regular);
                Font fntCB = new Font("Arial", 8, FontStyle.Bold);
                Font fntC = new Font("Arial", 8, FontStyle.Regular);
                Rectangle Rec = new Rectangle(10, 5, 60, 80);
                //e.Graphics.DrawImage(picLogo.Image, Rec);
                Rec.X += Rec.Width;
                Rec.Height = 30;
                //TB = BD.Tabla("SELECT Razon,Direccion,Colonia,Cd,Telefono FROM Clientes WHERE Cliente='" + cmbCliente.Text + "'", true);
                //if (TB.HasRows)
                //{
                //    Razon = TB.GetString(1);
                //    Direc1 = TB.GetString(1);
                //    if (!TB.GetString(2).Equals("")) Direc1 += ",  COLONIA " + TB.GetString(2);
                //    Direc2 = TB.GetString(3);
                //    Tel = TB.GetString(4);
                //}
                //TB.Close();

                ImpRec(e, ref Rec, "ABARROTES CASA VARGAS, S.A. DE C.V.", fntT, 4, false, Ancho: 680, Inicio: 40);
                ImpRec(e, ref Rec, datos.suc.ToUpper(), fntT, 4, false, Ancho: 680, Inicio: 40);
                ImpRec(e, ref Rec, datos.rec, fntT, 4, false, Ancho: 680, Inicio: 40);
                ImpRec(e, ref Rec, "PROVEEDOR", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.prov.ToUpper(), fntTA, 3, false, Ancho: 300);
                ImpRec(e, ref Rec, "FECHA COMPRA", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.fecha.ToUpper(), fntTA, 3, false, Ancho: 200, Inicio: 40);

                ImpRec(e, ref Rec, "RFC", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.rfc.ToUpper(), fntTA, 3, false, Ancho: 300);
                ImpRec(e, ref Rec, "FOLIO FISCAL", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.fol.ToUpper(), fntTA, 3, false, Ancho: 200, Inicio: 40);

                ImpRec(e, ref Rec, "ALMACEN", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.alm.ToUpper(), fntTA, 3, false, Ancho: 300);
                ImpRec(e, ref Rec, "FACTURA NO.", fntT, 3, false, Ancho: 100);
                ImpRec(e, ref Rec, datos.fac.ToUpper(), fntTA, 3, false, Ancho: 200, Inicio: 40);

                Rec.Y += 5;
                Rec.Height = 30;
                // ImpRec(e, ref Rec, "GANA-GANA DE REGALOS PARA CLIENTES DETALLISTAS", fntT, 4, false, Inicio: 60);
                //ImpRec(e, ref Rec, "Obsequio de aparatos y/o mercancia !GRATIS¡ PARA HACER CRECER SU NEGOCIO", fntTC, 1, false, Inicio: 40);
                ImpRec(e, ref Rec, "Clave", fntCB, 3, false, Ancho: 57);
                ImpRec(e, ref Rec, "Cant", fntCB, 3, false, Ancho: 35);
                ImpRec(e, ref Rec, "Un", fntCB, 3, false, Ancho: 25);
                ImpRec(e, ref Rec, "Descripción", fntCB, 3, false, Ancho: 220);
                ImpRec(e, ref Rec, "FV", fntCB, 3, false, Ancho: 25);
                ImpRec(e, ref Rec, "Cto Un", fntCB, 3, false, Ancho: 45);
                ImpRec(e, ref Rec, "Importe", fntCB, 3, false, Ancho: 65);
                ImpRec(e, ref Rec, "IEPS", fntCB, 3, false, Ancho: 50);
                ImpRec(e, ref Rec, "IVA", fntCB, 3, false, Ancho: 50);
                ImpRec(e, ref Rec, "Cto Neto", fntCB, 3, false, Ancho: 50);
                ImpRec(e, ref Rec, "PMay", fntCB, 3, false, Ancho: 50);
                ImpRec(e, ref Rec, "PSup", fntCB, 3, false, Ancho: 50);
                ImpRec(e, ref Rec, "  ", fntCB, 3, false, Ancho: 37, Inicio: 40);
                // ImpRec(e, ref Rec, "_____________________________________________________________________________", fntC, 3, false, Ancho: 780,Inicio:1);
                // ImpRec(e, ref Rec, /*dgrGG.CurrentRow.Cells[5].EditedFormattedValue.ToString()*/"1", fntCB, 4, false, Ancho: 90);
                //ImpRec(e, ref Rec, "de MERCANCIA SURTIDA Mayoreo y Menudeo", fntC, 3, false, Ancho: 350);
                //ImpRec(e, ref Rec, "No FOLIO", fntC, 5, false, Ancho: 80);
                //ImpRec(e, ref Rec, /*Convert.ToDouble(dgrGG.CurrentRow.Cells[0].Value).ToString("000#")*/"222", fntCB, 5, false, Ancho: 60, Inicio: 40);
                //ImpRec(e, ref Rec, "FECHA", fntC, 3, false, Ancho: 150);
                //ImpRec(e, ref Rec, /*dgrGG.CurrentRow.Cells[1].EditedFormattedValue.ToString()*/"333", fntCB, 4, false, Ancho: 120);
                //ImpRec(e, ref Rec, "SUCURSAL", fntC, 3, false, Ancho: 120);
                //ImpRec(e, ref Rec, Sesion.usuario.sucursal, fntCB, 3, false, Ancho: 150, Inicio: 40);
                //string Folio = "";
                ////ArrayList Folios = new ArrayList();
                //Int16 Ca = 0;
                //foreach (DataGridViewRow Re in dgrT.Rows)
                //{
                //    if (Ca < 2)
                //    {
                //        if (!Folio.Equals("")) Folio += ",  ";
                //        Folio += Re.Cells[0].Value.ToString() + "  $ " + Re.Cells[1].EditedFormattedValue.ToString();
                //        Ca += 1;
                //    }
                //    else
                //    {
                //        Folios.Add(Folio);
                //        Folio = Re.Cells[0].Value.ToString() + "  $ " + Re.Cells[1].EditedFormattedValue.ToString();
                //        Ca = 1;
                //    }
                //}
                //Folios.Add(Folio);
                //Rec.Y += 5;
                //Rec.Height = 20;

                Rec.Y += 5;
                Rec.Height = 20;
                foreach (DatosCompra.Articulos articulo in articulos)
                {

                    ImpRec(e, ref Rec, articulo.clave, fntC, 3, false, Ancho: 57);
                    ImpRec(e, ref Rec, articulo.cant.ToString("0"), fntC, 3, false, Ancho: 35);
                    ImpRec(e, ref Rec, articulo.unid, fntC, 3, false, Ancho: 25);
                    ImpRec(e, ref Rec, articulo.desc, fntTD, 3, false, Ancho: 220);
                    ImpRec(e, ref Rec, articulo.fv.ToString(), fntC, 3, false, Ancho: 25);
                    ImpRec(e, ref Rec, articulo.unit.ToString("0.00"), fntC, 3, false, Ancho: 45);
                    ImpRec(e, ref Rec, articulo.imp.ToString("0.00"), fntC, 3, false, Ancho: 65);
                    ImpRec(e, ref Rec, articulo.ieps.ToString("0.00"), fntC, 3, false, Ancho: 50);
                    ImpRec(e, ref Rec, articulo.iva.ToString("0.00"), fntC, 3, false, Ancho: 50);
                    ImpRec(e, ref Rec, articulo.neto.ToString("0.00"), fntC, 3, false, Ancho: 50);
                    ImpRec(e, ref Rec, articulo.pmay.ToString("0.00"), fntC, 3, false, Ancho: 50);
                    ImpRec(e, ref Rec, articulo.psup.ToString("0.00"), fntC, 3, false, Ancho: 50);
                    ImpRec(e, ref Rec, articulo.dif, fntC, 3, false, Ancho: 37, Inicio: 40);

                }
                Rec.Y += 5;
                Rec.Height = 40;
                Rec.X = 20;
                ImpRec(e, ref Rec, "__________________________________________________________________________________", fntCB, 3, false, Ancho: 680);

                //foreach (DataGridViewRow Re in dgrE.Rows)
                //{
                //   ImpRec(e, ref Rec, Re.Cells[0].EditedFormattedValue.ToString(), fntC, 5, true, Ancho: 100);
                //   ImpRec(e, ref Rec, Re.Cells[1].EditedFormattedValue.ToString(), fntCB, 5, true, Ancho: 100, Inicio: 600);
                //}



            }

            public static void ImpRec(System.Drawing.Printing.PrintPageEventArgs e, ref System.Drawing.Rectangle Rec, String Tx, System.Drawing.Font fnt, Int16 Alinea = 0, Boolean Marco = true, Int16 Fondo = 0, Int16 Ancho = 0, Int16 Inicio = 0, Int16 Alto = 0, Int16 LColor = 0, Int16 MColor = 0)
            {
                StringFormat Pos = new StringFormat();
                if (Ancho != 0) Rec.Width = Ancho;
                Int32 Wa = Rec.Width;
                switch (Fondo)
                {
                    case 1:
                        e.Graphics.FillRectangle(Brushes.Green, Rec);
                        break;
                    case 2:
                        e.Graphics.FillRectangle(Brushes.Red, Rec);
                        break;
                    case 3:
                        e.Graphics.FillRectangle(Brushes.Blue, Rec);
                        break;
                    case 4:
                        e.Graphics.FillRectangle(Brushes.Yellow, Rec);
                        break;
                    case 5:
                        e.Graphics.FillRectangle(Brushes.Gainsboro, Rec);
                        break;
                    case 6:
                        e.Graphics.FillRectangle(Brushes.RoyalBlue, Rec);
                        break;
                    case 7:
                        e.Graphics.FillRectangle(Brushes.Orange, Rec);
                        break;
                    case 8:
                        e.Graphics.FillRectangle(Brushes.PaleGreen, Rec);
                        break;
                    case 9:
                        e.Graphics.FillRectangle(Brushes.Black, Rec);
                        break;
                }
                if (MColor == 0)
                {
                    if (Marco) e.Graphics.DrawRectangle(Pens.Gray, Rec);
                }
                else
                {
                    if (Marco) e.Graphics.DrawRectangle(Pens.Black, Rec);
                }
                switch (Alinea)
                {
                    case 0:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 1:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 2:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    case 3:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 4:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 5:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    case 6:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 7:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 8:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    default:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Far;
                        Rec.Width -= Alinea;
                        break;
                }
                switch (LColor)
                {
                    case 0:
                        e.Graphics.DrawString(Tx, fnt, Brushes.Black, Rec, Pos);
                        break;
                    case 1:
                        e.Graphics.DrawString(Tx, fnt, Brushes.RoyalBlue, Rec, Pos);
                        break;
                    case 2:
                        e.Graphics.DrawString(Tx, fnt, Brushes.Red, Rec, Pos);
                        break;
                    case 3:
                        e.Graphics.DrawString(Tx, fnt, Brushes.White, Rec, Pos);
                        break;
                    case 4:
                        e.Graphics.DrawString(Tx, fnt, Brushes.DarkGray, Rec, Pos);
                        break;
                }
                Rec.Width = Wa;
                if (Inicio == 0)
                {
                    Rec.X += Rec.Width;
                }
                else
                {
                    Rec.X = Inicio;
                    Rec.Y += Rec.Height + Alto;
                }
            }

            private void btnImprimirEtiqueta_Click(object sender, EventArgs e)
            {
                Sello rc = new Sello();
                rc.StartPosition = FormStartPosition.CenterScreen;
                rc.ShowDialog();
            }

            void IMensajesEnPuntoVenta.mostrarMensajePV(TipoMensajePV tipo, string mensaje)
        {
                throw new NotImplementedException();
            }

            void IMensajesEnPuntoVenta.mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra)
        {
                throw new NotImplementedException();
            }

            void IMensajesEnPuntoVenta.mostrarMensajeMB(string mensaje)
        {
                throw new NotImplementedException();
            }

            void IMensajesEnPuntoVenta.mostrarMensajeError(Error error)
        {
                throw new NotImplementedException();
            }

            bool IMensajesEnPuntoVenta.mostrarMensajeRespuesta(string titulo, string mensaje)
        {
                throw new NotImplementedException();
            }

            void IMensajesEnPuntoVenta.Ejecutar(CodigoRespuesta3 texto, string telefono)
        {
                throw new NotImplementedException();
            }
            void IMensajesEnPuntoVenta.Ejecutar2(CodigoRespuesta3 texto, string telefono)
        {
                throw new NotImplementedException();
            }
            void IMensajesEnPuntoVenta.Ejecutar3(CodigoRespuesta3 texto, string telefono)
        {
                throw new NotImplementedException();
            }

            void IMensajesEnPuntoVenta.EjecutarCliente(ClienteJardines texto)
        {
                throw new NotImplementedException();
            }

            private void button1_Click(object sender, System.Drawing.Printing.PrintPageEventArgs e)
            {

                // PosicionesSelloRecibido posicion = new PosicionesSelloRecibido(idmovAlmacen);
                // posicion.StartPosition = FormStartPosition.CenterScreen;
                //posicion.ShowDialog();


                /*SelloRecibido sello = new SelloRecibido(idmovAlmacen);
                sello.StartPosition = FormStartPosition.CenterScreen;
                sello.ShowDialog();
                */

            }
            // System.Drawing.Printing.PrintPageEventArgs e
            private void btnImprimirSello_Click(object sender, EventArgs e)
            {

                if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra))) {

                    vieneDeGuardar = false;

                    Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, "REIMPRIMIR_SELLO");

                    if (res.isSuccess())
                    {

                        if (Convert.ToBoolean(res.getResult().valor))
                        {




                            if (chcompleto.Checked == false)
                            {
                                DialogResult dRes = MessageBox.Show("¿Seguro que esta INCOMPLETA la compra?", "SELLO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                if (dRes == DialogResult.Yes)
                                {

                                    string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "Clave de Autorizacion", "");

                                    nomRecibo = respuesta;

                                    printDocument1.PrinterSettings.PrinterName = "SELLO";
                                    printDocument1.Print();
                                    printDocument2.PrinterSettings.PrinterName = "SELLO";
                                    printDocument2.Print();

                                }

                            }
                            else
                            {
                                DialogResult dRes = MessageBox.Show("¿Seguro que esta COMPLETA la compra?", "SELLO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                if (dRes == DialogResult.Yes)
                                {

                                    string respuesta = Microsoft.VisualBasic.Interaction.InputBox("Quien Recibió", "", "");

                                    nomRecibo = respuesta;

                                    printDocument1.PrinterSettings.PrinterName = "SELLO";
                                    printDocument1.Print();
                                    //printDocument2.PrinterSettings.PrinterName = "SELLO";
                                    //printDocument2.Print();

                                }


                            }

                            // printDocument1.PrinterSettings.PrinterName = "SELLO";
                            // printDocument1.Print();
                            //printPreviewDialog1.ShowDialog(); 

                        }

                        else
                        {
                            MessageBox.Show("No puedes reimprimir la etiqueta de una compra, comunicate con REVISION DE COMPRAS ", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))) {
                //transferCompleta = false;
                //Sello();


                MessageBox.Show("Verifica que la impresora de ETIQUETAS este lista para imprimir, se imprimirá enseguida", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                string folio = tbConsulta.Text;
                folioImprimir = folio;

                AndroidID = "";

                Conexion.SqlServer bd = new Conexion.SqlServer();

                bd.Conectar();

                string sql = "select isnull(codigo_autorizacion,'') from movimiento_almacen where folio='" + folio + "'";
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    AndroidID = dr[0].ToString();
                }

                dr.Close();

                bd.Cerrar();


                //compraCompleta = false;
                Sello();

            }
            }

            /******************************************************/


            public static void ImpRec(ref System.Drawing.Printing.PrintPageEventArgs e, ref System.Drawing.Rectangle Rec, String Tx, System.Drawing.Font fnt, Int16 Alinea = 0, Boolean Marco = true, Int16 Fondo = 0, Int16 Ancho = 0, Int16 Inicio = 0, Int16 Alto = 0, Int16 LColor = 0, Int16 MColor = 0)
            {
                StringFormat Pos = new StringFormat();
                if (Ancho != 0) Rec.Width = Ancho;
                Int32 Wa = Rec.Width;
                switch (Fondo)
                {
                    case 1:
                        e.Graphics.FillRectangle(Brushes.Green, Rec);
                        break;
                    case 2:
                        e.Graphics.FillRectangle(Brushes.Red, Rec);
                        break;
                    case 3:
                        e.Graphics.FillRectangle(Brushes.Blue, Rec);
                        break;
                    case 4:
                        e.Graphics.FillRectangle(Brushes.Yellow, Rec);
                        break;
                    case 5:
                        e.Graphics.FillRectangle(Brushes.Gainsboro, Rec);
                        break;
                    case 6:
                        e.Graphics.FillRectangle(Brushes.RoyalBlue, Rec);
                        break;
                    case 7:
                        e.Graphics.FillRectangle(Brushes.Orange, Rec);
                        break;
                    case 8:
                        e.Graphics.FillRectangle(Brushes.PaleGreen, Rec);
                        break;
                    case 9:
                        e.Graphics.FillRectangle(Brushes.Black, Rec);
                        break;
                }
                if (MColor == 0)
                {
                    if (Marco) e.Graphics.DrawRectangle(Pens.Gray, Rec);
                }
                else
                {
                    if (Marco) e.Graphics.DrawRectangle(Pens.Black, Rec);
                }
                switch (Alinea)
                {
                    case 0:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 1:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 2:
                        Pos.LineAlignment = StringAlignment.Near;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    case 3:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 4:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 5:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    case 6:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Near;
                        break;
                    case 7:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Center;
                        break;
                    case 8:
                        Pos.LineAlignment = StringAlignment.Far;
                        Pos.Alignment = StringAlignment.Far;
                        break;
                    default:
                        Pos.LineAlignment = StringAlignment.Center;
                        Pos.Alignment = StringAlignment.Far;
                        Rec.Width -= Alinea;
                        break;
                }
                switch (LColor)
                {
                    case 0:
                        e.Graphics.DrawString(Tx, fnt, Brushes.Black, Rec, Pos);
                        break;
                    case 1:
                        e.Graphics.DrawString(Tx, fnt, Brushes.RoyalBlue, Rec, Pos);
                        break;
                    case 2:
                        e.Graphics.DrawString(Tx, fnt, Brushes.Red, Rec, Pos);
                        break;
                    case 3:
                        e.Graphics.DrawString(Tx, fnt, Brushes.White, Rec, Pos);
                        break;
                    case 4:
                        e.Graphics.DrawString(Tx, fnt, Brushes.DarkGray, Rec, Pos);
                        break;
                }
                Rec.Width = Wa;
                if (Inicio == 0)
                {
                    Rec.X += Rec.Width;
                }
                else
                {
                    Rec.X = Inicio;
                    Rec.Y += Rec.Height + Alto;
                }
            }

            private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
            {



                if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.Compra)))
                {

                    if ((chcompleto.Visible && chcompleto.Checked == false) || (vieneDeGuardar && !compraCompleta))
                    {







                        /*********************************************************************************************/

                        Rectangle Reca = new Rectangle(1, 2, 130, 10);//SUCURSAL

                        Rectangle Recw = new Rectangle(100, 2, 130, 10);//COMPLETO / INCOMPLETO

                        Rectangle Recb = new Rectangle(1, 15, 200, 10);// fecha

                        //Rectangle Recb = new Rectangle(1, 16, 130, 10);// fecha

                        Rectangle Recc = new Rectangle(1, 28, 200, 11);//nombre recivio

                        Rectangle Recd = new Rectangle(1, 42, 200, 11); ///numero de factura

                        Rectangle Rece = new Rectangle(1, 55, 200, 11);//FOLIO COMPRA
                        Rectangle Recew = new Rectangle(100, 55, 30, 11);//Clave Proveedor
                        Rectangle Recex = new Rectangle(130, 55, 100, 11);//Clave Proveedor

                        Rectangle Recg = new Rectangle(1, 68, 200, 24);//FOLIO COMPRA
                        Rectangle Recf = new Rectangle(1, 57, 90, 30);//observaciones


                        Font fntA = new Font("Arial", 7, FontStyle.Regular);
                        Font fntB = new Font("Arial", 7, FontStyle.Bold);
                        Font fntC = new Font("Arial", 7, FontStyle.Regular);



                        if (folioImprimir != "")
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + folioImprimir, fntC, 0, false); //folio
                        }
                        else
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + tbConsulta.Text, fntC, 0, false); //folio
                        }


                        Funciones.ImpRec(e, ref Recw, "INCOMPLETO", fntB, 0, false); //folio


                        //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora
                        Funciones.ImpRec(e, ref Recb, "Fecha:" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), fntC, 0, false);//fecha con hora


                        Funciones.ImpRec(e, ref Recc, "Folio Fiscal:" + tbFolioFiscal.Text, fntA, 0, true); //folio fiscal



                        //Funciones.ImpRec(e, ref Recd, "Numero Factura:" + tbCodigoAutorizacion.Text, fntA, 0, true);


                        Funciones.ImpRec(e, ref Recd, "Recibio:" + nomRecibo, fntA, 0, true); //recibodo por




                        Funciones.ImpRec(e, ref Reca, "Suc:" + Sesion.usuario.sucursal, fntA, 0, true);


                        Funciones.ImpRec(e, ref Recew, "Cve: ", fntA, 0, true);
                        Funciones.ImpRec(e, ref Recex, tbClave.Text, fntB, 0, true);

                        Funciones.ImpRec(e, ref Recg, "Prov:" + tbNombreProveedor.Text, fntA, 0, true);


                    }
                    else
                    {

                        // Reca FOLIO
                        //Rece suc

                        Rectangle Reca = new Rectangle(1, 2, 130, 10);//SUCURSAL

                        Rectangle Recw = new Rectangle(100, 2, 130, 10);//COMPLETO / INCOMPLETO

                        Rectangle Recb = new Rectangle(1, 15, 200, 10);// fecha

                        //Rectangle Recb = new Rectangle(1, 16, 130, 10);// fecha

                        Rectangle Recc = new Rectangle(1, 28, 200, 11);//nombre recivio

                        Rectangle Recd = new Rectangle(1, 42, 200, 11); ///numero de factura

                        Rectangle Rece = new Rectangle(1, 55, 200, 11);//FOLIO COMPRA
                        Rectangle Recew = new Rectangle(100, 55, 30, 11);//Clave Proveedor
                        Rectangle Recex = new Rectangle(130, 55, 100, 11);//Clave Proveedor

                        Rectangle Recg = new Rectangle(1, 68, 200, 24);//FOLIO COMPRA
                        Rectangle Recf = new Rectangle(1, 57, 90, 30);//observaciones




                        Font fntA = new Font("Arial", 7, FontStyle.Regular);
                        Font fntB = new Font("Arial", 7, FontStyle.Bold);
                        Font fntC = new Font("Arial", 7, FontStyle.Regular);


                        //Funciones.ImpRec(e, ref Reca,"Folio: "+ tbFolio.Text, fntA, 0, false); //folio
                        if (folioImprimir != "")
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + folioImprimir, fntC, 0, false); //folio
                        }
                        else
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + tbConsulta.Text, fntC, 0, false); //folio
                        }
                        //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text, fntC, 0, false);//fecha

                        Funciones.ImpRec(e, ref Recw, "COMPLETO", fntB, 0, false); //folio


                        //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora
                        Funciones.ImpRec(e, ref Recb, "Fecha:" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), fntC, 0, false);//fecha con hora

                        Funciones.ImpRec(e, ref Recc, "Folio Fiscal:" + tbFolioFiscal.Text, fntA, 0, true); //folio fiscal



                        //Funciones.ImpRec(e, ref Recd, "Numero Factura:" + tbCodigoAutorizacion.Text, fntA, 0, true);


                        Funciones.ImpRec(e, ref Recd, "Recibio:" + nomRecibo, fntA, 0, true); //recibodo por




                        Funciones.ImpRec(e, ref Reca, "Suc:" + Sesion.usuario.sucursal, fntA, 0, true);


                        Funciones.ImpRec(e, ref Recew, "Cve: ", fntA, 0, true);
                        Funciones.ImpRec(e, ref Recex, tbClave.Text, fntB, 0, true);

                        Funciones.ImpRec(e, ref Recg, "Prov:" + tbNombreProveedor.Text, fntA, 0, true);


                    }
                }
                else if ((orgMov.movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)))
                {
                    if (!transferCompleta)
                    {







                        /*********************************************************************************************/

                        Rectangle Reca = new Rectangle(1, 2, 130, 10);//SUCURSAL

                        Rectangle Recw = new Rectangle(100, 2, 130, 10);//COMPLETO / INCOMPLETO

                        Rectangle Recb = new Rectangle(1, 15, 200, 10);// fecha

                        //Rectangle Recb = new Rectangle(1, 16, 130, 10);// fecha

                        Rectangle Recc = new Rectangle(1, 28, 200, 11);//nombre recivio

                        Rectangle Recd = new Rectangle(1, 42, 200, 11); ///numero de factura

                        Rectangle Rece = new Rectangle(1, 55, 200, 11);//FOLIO COMPRA
                        Rectangle Recew = new Rectangle(100, 55, 30, 11);//Clave Proveedor
                        Rectangle Recex = new Rectangle(130, 55, 100, 11);//Clave Proveedor

                        Rectangle Recg = new Rectangle(1, 68, 200, 24);//FOLIO COMPRA
                        Rectangle Recf = new Rectangle(1, 57, 90, 30);//observaciones


                        Font fntA = new Font("Arial", 7, FontStyle.Regular);
                        Font fntB = new Font("Arial", 7, FontStyle.Bold);
                        Font fntC = new Font("Arial", 7, FontStyle.Regular);



                        if (folioImprimir != "")
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + folioImprimir, fntC, 0, false); //folio
                        }
                        else
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + tbConsulta.Text, fntC, 0, false); //folio
                        }


                        Funciones.ImpRec(e, ref Recw, "INCOMPLETO", fntB, 0, false); //folio


                        //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora
                        Funciones.ImpRec(e, ref Recc, "Fecha:" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), fntC, 0, false);//fecha con hora


                        Funciones.ImpRec(e, ref Recg, "Android_ID:" + AndroidID, fntA, 0, true); //folio fiscal



                        //Funciones.ImpRec(e, ref Recd, "Numero Factura:" + tbCodigoAutorizacion.Text, fntA, 0, true);


                        Funciones.ImpRec(e, ref Recd, "Recibio:" + nomRecibo, fntA, 0, true); //recibodo por




                        Funciones.ImpRec(e, ref Reca, "Suc:" + Sesion.usuario.sucursal, fntA, 0, true);


                    Funciones.ImpRec(e, ref Recew, "Ref: ", fntA, 0, true);
                    Funciones.ImpRec(e, ref Recex, tbReferencia.Text, fntA, 0, true);

                    Funciones.ImpRec(e, ref Recb, "Suc Origen:" + cmbSucursalOrigen.Text, fntA, 0, true);


                    }
                    else
                    {

                        // Reca FOLIO
                        //Rece suc

                        Rectangle Reca = new Rectangle(1, 2, 130, 10);//SUCURSAL

                        Rectangle Recw = new Rectangle(100, 2, 130, 10);//COMPLETO / INCOMPLETO

                        Rectangle Recb = new Rectangle(1, 15, 200, 10);// fecha

                        //Rectangle Recb = new Rectangle(1, 16, 130, 10);// fecha

                        Rectangle Recc = new Rectangle(1, 28, 200, 11);//nombre recivio

                        Rectangle Recd = new Rectangle(1, 42, 200, 11); ///numero de factura

                        Rectangle Rece = new Rectangle(1, 55, 200, 11);//FOLIO COMPRA
                        Rectangle Recew = new Rectangle(100, 55, 30, 11);//Clave Proveedor
                        Rectangle Recex = new Rectangle(130, 55, 100, 11);//Clave Proveedor

                        Rectangle Recg = new Rectangle(1, 68, 200, 24);//FOLIO COMPRA
                        Rectangle Recf = new Rectangle(1, 57, 90, 30);//observaciones




                        Font fntA = new Font("Arial", 7, FontStyle.Regular);
                        Font fntB = new Font("Arial", 7, FontStyle.Bold);
                        Font fntC = new Font("Arial", 7, FontStyle.Regular);


                        //Funciones.ImpRec(e, ref Reca,"Folio: "+ tbFolio.Text, fntA, 0, false); //folio
                        if (folioImprimir != "")
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + folioImprimir, fntC, 0, false); //folio
                        }
                        else
                        {
                            Funciones.ImpRec(e, ref Rece, "Folio:" + tbConsulta.Text, fntC, 0, false); //folio
                        }
                        //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text, fntC, 0, false);//fecha

                        Funciones.ImpRec(e, ref Recw, "COMPLETO", fntB, 0, false); //folio


                    //Funciones.ImpRec(e, ref Recb, "Fecha:" + tbFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora
                    Funciones.ImpRec(e, ref Recc, "Fecha:" + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), fntC, 0, false);//fecha con hora


                    Funciones.ImpRec(e, ref Recg, "Android_ID:" + AndroidID, fntA, 0, true); //folio fiscal



                    //Funciones.ImpRec(e, ref Recd, "Numero Factura:" + tbCodigoAutorizacion.Text, fntA, 0, true);


                    Funciones.ImpRec(e, ref Recd, "Recibio:" + nomRecibo, fntA, 0, true); //recibodo por




                    Funciones.ImpRec(e, ref Reca, "Suc:" + Sesion.usuario.sucursal, fntA, 0, true);


                    Funciones.ImpRec(e, ref Recew, "Ref: ", fntA, 0, true);
                    Funciones.ImpRec(e, ref Recex, tbReferencia.Text, fntA, 0, true);

                    Funciones.ImpRec(e, ref Recb, "Suc Origen:" + cmbSucursalOrigen.Text, fntA, 0, true);


                }
                }

            
        }

        private void printDocument2_PrintPage(object sender, PrintPageEventArgs e)
        {

            Rectangle Rece = new Rectangle(1, 1, 200, 80);//observaciones
            Rectangle Recb = new Rectangle(65, 1, 200, 20);// fecha

            Rectangle Recd = new Rectangle(1, 10, 200, 80);//observaciones

            //Rectangle Recb = new Rectangle(1, 16, 130, 10);// fecha

            Rectangle Recc = new Rectangle(1, 42, 200, 11);//nombre recivio

            Font fntAA = new Font("Arial", 6, FontStyle.Bold);
            Font fntB = new Font("Arial", 7, FontStyle.Bold);
            Font fntC = new Font("Arial", 6, FontStyle.Bold);

            if (folioImprimir != "")
            {
                Funciones.ImpRec(e, ref Rece, folioImprimir, fntC, 0, false); //folio
            }
            else
            {

                Funciones.ImpRec(e, ref Rece, tbConsulta.Text, fntC, 0, false); //folio
            }

            Funciones.ImpRec(e, ref Recb, tbFecha.Text + "  " + DateTime.Now.ToString("hh:mm:ss"), fntC, 0, false);//fecha con hora

            // Funciones.ImpRec(e, ref Recc, "Folio Fiscal:" + tbFolioFiscal.Text, fntAA, 0, true); //folio fiscal
            char Caracter = (char)13;

            Font fntA = new Font("Arial", 6, FontStyle.Bold);
            string obs = tbObservaciones.Text;

            string obs2 = obs.Replace("\rn", " ");

            obs2 = obs2.Replace(Environment.NewLine, " ");

            Funciones.ImpRec(e, ref Recd, "Observaciones: " + obs2, fntA, 0, true);

        }

        private void btnQR_Click(object sender, EventArgs e)
        {
            WFQR ventana=new WFQR(tbFolio.Text);
            ventana.StartPosition = FormStartPosition.CenterScreen;
            ventana.ShowDialog();
        }

  
    }

    [DataContract]
    public class RespuestaDevolucion
    {
        [DataMember]    
        public bool success { get; set; }
        [DataMember]
        public int valid { get; set; }
        [DataMember]
        public string message { get; set; }
    }
}