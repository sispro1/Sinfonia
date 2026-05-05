using Core.Auxiliares;
using Core.Interfaces.Autorizaciones;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.ModelosWebServices;
using cpIntegracionEMV;
using FabricaEnlaceBanco.Controladores.Bancomer;
using Facturacion;
using Facturacion.CartaPorte;
using GenerarFacturaPDF;
using Newtonsoft.Json;
using Reportes;
using Reports;
using Repositorio.Articulo;
using Repositorio.Auditoria;
using Repositorio.Configuraciones;
using Repositorio.Consolidacion;
using Repositorio.EnlaceBanco;
using Repositorio.Monitoreo;
using Repositorio.MovimientosAlmacen;
using Repositorio.MovimientosCaja;
using Repositorio.Permisos;
using Repositorio.Promocion;
using Repositorio.PuntoDeVenta;
using Repositorio.Repositorio;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utileria;
using WindowsForms.Articulo;
using WindowsForms.Auditoria;
using WindowsForms.Auxiliares;
using WindowsForms.CierreBase;
using WindowsForms.Consolidacion;
using WindowsForms.Facturacion;
using WindowsForms.Monitoreo;
using WindowsForms.MovimientoCaja;
using WindowsForms.MovimientosAlmacen;
using WindowsForms.PagoServicios;
using WindowsForms.Preselector;
using WindowsForms.Promocion;
using WindowsForms.PuntoDeVenta;
using WindowsForms.Recargas;
using WindowsForms.UsuarioVistas;
using Cliente = Core.ModelosWebServices.Cliente;
using Conexion = Facturacion.Conexion;


namespace WindowsForms.Catalogo
{
    public partial class WFMenu : Form
    {
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        private static readonly HttpClient client = new HttpClient();

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        const int MOD_CONTROL = 0x0002;
        const int WM_HOTKEY = 0x0312;

        String cadenaUsuarioCajaSucursal;
        Caja c;
        ControlAutorizacionesIU ctlAutorizaciones;
        EsquemaTipoVenta tipoVenta = 0;
        IAutorizacion iAutorizacion;
        IUsuario iU;            //Interfaz que controla todo lo relacionado con los usuarios (consultas, altas, bajas)
        ICajaRepositorio iC;    //Lo mismo de arriba pero con las cajas
        IVariablesConfiguracion iVC;    //Interfaz que controla las variables definidas en la tabla variable_cofig
        RootCliente cr = null;          //Clase que almacena los datos de los clientes que consulta del un servico, tal vez era para el aniversario
        RootTicket rt = null;           //Clase que almacena los datos del ticket que consulta de un servico, tal vez era para el aniversario

        Result<Tuple<string, string>> res; //Esta clase engloba TODAS las respuestas a bases de datos en uno mismo para no estar creando diferentes tipos de variable para comprobar

        String Vers = "2.2.9";

        public WFMenu(Caja _caja, IAutorizacion _iAutorizacion, IUsuario _iU)
        {
            InitializeComponent();
            this.iU = _iU;
            this.c = _caja;
            this.iAutorizacion = _iAutorizacion;
            ocultarOpcionesPV(); //Delimita las funciones que se muestran dependiendo del tipo de caja
            ocultarMovimientosAlmacen();//Delimita si se pueden ver los movimientos de compra, venta, merma, etc. Depediendo del tipo de caja
            timer1.Enabled = true;
        }

        private async void WFMenu_Load(object sender, EventArgs e)
        {


            bool VersionActual = verificarVersion();

            //VersionActual = true;

            if (VersionActual)
            {
                //Cambio 19/11/2025 El Nombre del encabezado de sinfonía
                menuStrip1.Enabled = false;
                string nom = "SUCURSAL " + Sesion.usuario.sucursal;
                lblSucursal.Text = nom.ToUpper();
                //this.Text = this.Text + "   " + lblSucursal.Text;
                this.Text = $"Sinfonia {Vers} ® - Abarrotes Casa Vargas S.A. de C.V. {nom}";

                //Solo muestra el menu de ajustes de inventario a los perfiles Administrador y Auditoria
                if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 10 || Sesion.usuario.idPerfil == 14 || Sesion.usuario.idPerfil == 15 || Sesion.usuario.idPerfil == 2)
                {
                    transferenciaAMenu.Visible = true;
                    consumoInternoMenu.Visible = true;
                    consumoInternoMenuI.Visible = true;
                    consumoInternoMermaMenu.Visible = true;
                }
                else
                {
                    transferenciaAMenu.Visible = false;
                    consumoInternoMenu.Visible = false;
                    consumoInternoMenuI.Visible = false;
                    consumoInternoMermaMenu.Visible = false;
                }

                //Solo muestra el menu de facturacion profact a los perfiles Administrador, Analista y Relevo Analista
                //La opcion de cambiar los datos de usuario
                if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                {
                    actualizarDatosToolStripMenuItem.Visible = true;
                    facturación2ToolStripMenuItem.Visible = true;
                    consumoInternoToolStripMenuItem.Visible = true;


                }
                else
                {
                    actualizarDatosToolStripMenuItem.Visible = false;
                    facturación2ToolStripMenuItem.Visible = false;
                    consumoInternoToolStripMenuItem.Visible = false;
                }




                //Solo muestra estas opciones del menu al usuario MS01
                if (Sesion.usuario.idPerfil == 1)
                {
                    Monitoreo.Visible = true;
                    utileríaToolStripMenuItem.Visible = true;
                    listaDeUsuariosToolStripMenuItem.Visible = true;
                    existenciasToolStripMenuItem.Visible = true;
                    diferenciasFacturaciónVentaToolStripMenuItem.Visible = true;
                    cargaLlavesBancomerToolStripMenuItem.Visible = true;
                    reporteComprasToolStripMenuItem.Visible = true;
                    kardexToolStripMenuItem.Visible = true;
                    mermaMenu.Visible = true;
                    facturarVentaToolStripMenuItem.Visible = true;
                    facturaGlobalToolStripMenuItem.Visible = true;
                    registrarEmisorToolStripMenuItem.Visible = true;
                    autorizacionesToolStripMenuItem.Visible = true;
                    //reimpresiónDeCorteToolStripMenuItem.Visible        = true;
                }
                else
                {
                    Monitoreo.Visible = false;
                    utileríaToolStripMenuItem.Visible = false;
                    listaDeUsuariosToolStripMenuItem.Visible = false;
                    existenciasToolStripMenuItem.Visible = false;
                    diferenciasFacturaciónVentaToolStripMenuItem.Visible = false;
                    cargaLlavesBancomerToolStripMenuItem.Visible = false;
                    reporteComprasToolStripMenuItem.Visible = false;
                    kardexToolStripMenuItem.Visible = false;
                    mermaMenu.Visible = false;
                    facturarVentaToolStripMenuItem.Visible = false;
                    facturaGlobalToolStripMenuItem.Visible = false;
                    registrarEmisorToolStripMenuItem.Visible = false;
                    autorizacionesToolStripMenuItem.Visible = false;
                    //reimpresiónDeCorteToolStripMenuItem.Visible        = false;
                }

                if (Sesion.usuario.idPerfil == 2)
                {
                    iVC.guardarN("FACTURAR_MES_ANTERIOR", "false");
                    utileríaToolStripMenuItem.Visible = true;
                    actualizarProductosDeRecargasToolStripMenuItem.Visible = false;
                    asignarIMEIDeUsuarioToolStripMenuItem.Visible = false;
                    autorizacionesToolStripMenuItem.Visible = false;
                    liberarBDToolStripMenuItem.Visible = false;
                    verificadorDeExistenciasToolStripMenuItem.Visible = false;
                }

                //Se oculta el menú Usuarios para Sistemas,
                //por peticion de los encargados de las recargas telefonicas para llevar ellos el control.
                if (Sesion.usuario.idPerfil == 2)
                {
                    usuariosToolStripMenuItem.Visible = false;
                }

                this.FormClosed += WFMenu_FormClosed;
                this.WindowState = FormWindowState.Maximized;
                RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.F);
                RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.R);
                RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.J);
                RegisterHotKey(this.Handle, 0, MOD_CONTROL, (int)Keys.U);
                cargarUsuario();


                int VisibleRotativo = 0;

                VisibleRotativo = iAutorizacion.permisosVerRotativo();

                if (VisibleRotativo != 1)
                {
                    rotativoToolStripMenuItem.Visible = false;
                }


                iC = new DAOCaja();

                iC.actualizarVersion(Sesion.usuario.idCaja, Vers);


                if (!(Sesion.usuario.idSucursal == 14))
                {
                    caducadoMenu.Visible = false;
                }
                if (validarCajaVenta(c.idTipoCaja))
                {
                    //cargar parametros santander
                    await cargarParametrosSantanderAsync();
                }
                menuStrip1.Enabled = true;

            }
            else
            {
                MessageBox.Show("Tienes una version diferente a la version actual de sinfonia,comunicate con programación.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private bool verificarVersion()
        {
            bool versionActual = false;
            string versionBD = "";
            iVC = new DAOVariableConfiguracion();
            Result<VariableConfiguracion> VersionSinfonia = iVC.obtenerVariableSN("ULTIMA_VERSION");


            if (VersionSinfonia.isSuccess())
            {
                versionBD = VersionSinfonia.getResult().valor;

            }

            if (Vers == versionBD)
            {
                versionActual = true;
            }


            return versionActual;
        }

        private async Task cargarParametrosSantanderAsync()
        {
            ITransaccionBanco iTB = new DAOTransaccionBanco();
            iVC = new DAOVariableConfiguracion();
            Result<VariableConfiguracion> ambiente = iVC.obtenerVariableSN("AMBIENTE_TERMINAL");

            Result<VariableConfiguracion> conexionTerminal = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "CONEXION_TERMINAL");
            Result<VariableConfiguracion> TerminalConectada = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "TERMINAL_CONECTADA");


            if (TerminalConectada.isSuccess())
            {
                if (ambiente.isSuccess())
                {

                    switch (TerminalConectada.getResult().valor)
                    {
                        case "SANTANDER":
                            if (conexionTerminal.isSuccess())
                            {

                                Result<TerminalConfiguracion> terminal = iTB.consultaTerminalConfiguracion(ambiente.getResult().valor);

                                if (terminal.isSuccess())
                                {
                                    setDatosTerminal(terminal.getResult(), conexionTerminal.getResult().valor, ambiente.getResult().valor);

                                    await loginTerminalAsync(terminal.getResult().usuario, terminal.getResult().contrasena);

                                }
                            }
                            else
                            {
                                MessageBox.Show("No se encontró informacion del tipo de conexión que utilizará la terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }

                            break;

                        case "BANAMEX":

                            break;

                        default:
                            MessageBox.Show("No se encontró informacion del tipo de terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                    }


                }
                else
                {
                    MessageBox.Show("No se encontró informacion del AMBIENTE al que se conectará la terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

            }
        }

        private async Task loginTerminalAsync(string usuario, string contrasena)
        {



            Terminal.cpIntegraEMV.dbgSetActivateMagtek(true);
            Terminal.cpIntegraEMV.dbgSetUrl(Terminal.Url);
            var resultLogin = await Terminal.cpIntegraEMV.dbgLoginUser(usuario, contrasena);

            if (resultLogin)
            {
                Terminal.cpIntegraEMV.dbgSetUrlIpKeyWeb(Terminal.URL_PublicKey);
                Terminal.cpIntegraEMV.ObtieneLlavePublicaRSA();
                if (Terminal.cpIntegraEMV.getRespPublicKeyRSA().ToUpper().Equals("FALSE"))
                {
                    MessageBox.Show(Terminal.cpIntegraEMV.getErrorPublicKeyRSA());

                    return;
                }
                Terminal.objPayback = new cpIntegracionEMV.clsPayback();
                Terminal.objPayback.dbgSetDatos(Terminal.cpIntegraEMV.dbgGetUser(), Terminal.cpIntegraEMV.dbgGetPass(), Terminal.cpIntegraEMV.dbgGetId_Company(), Terminal.cpIntegraEMV.dbgGetId_Branch(), Terminal.cpIntegraEMV.dbgGetCountry());
                await Terminal.objPayback.dbgSetReader();

                Terminal.User = Terminal.cpIntegraEMV.dbgGetUser();
                Terminal.Pass = Terminal.cpIntegraEMV.dbgGetPass();
                Terminal.UsrTrx = Sesion.usuario.nombreUsuario;
                Terminal.Company = Terminal.cpIntegraEMV.dbgGetId_Company();
                Terminal.Branch = Terminal.cpIntegraEMV.dbgGetId_Branch();
                Terminal.Country = Terminal.cpIntegraEMV.dbgGetCountry();

                MessageBox.Show("Se cargaron correctamente los datos de la terminal");
                //this.Close();
            }
            else
            {

                string LoginError = Terminal.cpIntegraEMV.dbgGetRspError();
                MessageBox.Show(LoginError);
            }


        }

        private void setDatosTerminal(TerminalConfiguracion terminalConfiguracion, string conexion, string ambiente)
        {

            Terminal.URL_PublicKey = terminalConfiguracion.URL_PublicKey;
            Terminal.Url = terminalConfiguracion.Url;
            Terminal.URL_CODI = terminalConfiguracion.URL_CODI;
            Terminal.URL_Ligas = terminalConfiguracion.URL_Ligas;
            Terminal.URL_PayBack = terminalConfiguracion.URL_PayBack;

            if (ambiente.Equals("sandbox"))
                Terminal.cpIntegraEMV.ActivateSandbox(true);
            else
                Terminal.cpIntegraEMV.ActivateSandbox(false);


            switch (conexion)
            {
                case "USB":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.USB);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.USB;
                    break;

                case "QPOS_BT":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.QPOS_BT);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.QPOS_BT;
                    break;
                case "QPOS_USB":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.QPOS_USB);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.QPOS_USB;
                    break;
                case "WPOS":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.WPOS_QT);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.WPOS_QT;
                    break;

            }







        }


        private void setDatosTerminalBanamex(TerminalConfiguracion terminalConfiguracion, string conexion, string ambiente)
        {

            Terminal.URL_PublicKey = terminalConfiguracion.URL_PublicKey;
            Terminal.Url = terminalConfiguracion.Url;
            Terminal.URL_CODI = terminalConfiguracion.URL_CODI;
            Terminal.URL_Ligas = terminalConfiguracion.URL_Ligas;
            Terminal.URL_PayBack = terminalConfiguracion.URL_PayBack;

            if (ambiente.Equals("sandbox"))
                Terminal.cpIntegraEMV.ActivateSandbox(true);
            else
                Terminal.cpIntegraEMV.ActivateSandbox(false);


            switch (conexion)
            {
                case "USB":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.USB);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.USB;
                    break;

                case "QPOS_BT":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.QPOS_BT);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.QPOS_BT;
                    break;
                case "QPOS_USB":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.QPOS_USB);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.QPOS_USB;
                    break;
                case "WPOS":
                    Terminal.cpIntegraEMV.dbgSetConnectionType(ConnectionType.WPOS_QT);
                    Terminal.validaConectividad = true;
                    Terminal.connectionType = ConnectionType.WPOS_QT;
                    break;

            }







        }



        private bool validarCajaVenta(int idTipoCaja)
        {
            return idTipoCaja == 3 ? true : idTipoCaja == 4 ? true : idTipoCaja == 6 ? true : idTipoCaja == 7 ? true : false;


            //return cajaVenta;
        }

        private void WFMenu_FormClosed(object sender, EventArgs e)
        {
            foreach (Process proceso in Process.GetProcesses())
            {
                if (proceso.ProcessName == "WindowsForms")
                {
                    proceso.Kill();
                    Application.Exit();
                }
            }
        }

        private void form_Close(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            cerrarOpciones(e);
            UnregisterHotKey(this.Handle, 0);
        }

        protected override void WndProc(ref Message m)
        {
            try
            {
                const Int32 WM_NCLBUTTONCLK = 162;
                const Int32 WM_NCLBUTTONDBLCLK = 163;

                if (m.Msg == WM_NCLBUTTONCLK)
                {
                    this.WindowState = FormWindowState.Maximized;
                    return;
                }

                if (m.Msg == WM_NCLBUTTONDBLCLK)
                {
                    this.WindowState = FormWindowState.Maximized;
                    return;
                }

                if (m.Msg == WM_HOTKEY && (int)m.WParam == 0)
                {
                    int a = (int)m.LParam;

                    //5570562
                    //CTRL+F Abre ventana para facturacion
                    //if ((int)m.LParam == 4587522)
                    //{
                    //    if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                    //    {
                    //        //Facturacion Antigua Factura Inteligente Actual
                    //        //WFFacturacion fac = Application.OpenForms.OfType<WFFacturacion>().SingleOrDefault();
                    //        FacturarVenta fac = Application.OpenForms.OfType<FacturarVenta>().SingleOrDefault();

                    //        if (fac == null)
                    //        {
                    //            // WFFacturacion facturacion = new WFFacturacion(new DAOCliente(), new DAODatosFacturacion(), new DAOCatalogosEstaticos(), new DAOFacturacion(), new DAOFormaDePago(), new DAOVariableConfiguracion());
                    //            FacturarVenta facturacion = new FacturarVenta();
                    //            facturacion.StartPosition = FormStartPosition.CenterScreen;
                    //            facturacion.ShowDialog();
                    //        }

                    //        //Facturacion Nueva ProFact Proximamente
                    //        /*FacturarVenta fac = Application.OpenForms.OfType<FacturarVenta>().SingleOrDefault();

                    //        if (fac == null)
                    //        {
                    //            FacturarVenta fv = new FacturarVenta();
                    //            fv.StartPosition = FormStartPosition.CenterScreen;
                    //            fv.ShowDialog();
                    //        }*/
                    //    }
                    //}


                    if ((int)m.LParam == 4587522)
                    {
                        if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                        {
                            //Facturacion Antigua Factura Inteligente Actual
                            //WFFacturacion fac = Application.OpenForms.OfType<WFFacturacion>().SingleOrDefault();
                            FacturarVenta4 fac = Application.OpenForms.OfType<FacturarVenta4>().SingleOrDefault();

                            if (fac == null)
                            {
                                // WFFacturacion facturacion = new WFFacturacion(new DAOCliente(), new DAODatosFacturacion(), new DAOCatalogosEstaticos(), new DAOFacturacion(), new DAOFormaDePago(), new DAOVariableConfiguracion());
                                FacturarVenta4 facturacion = new FacturarVenta4();
                                facturacion.StartPosition = FormStartPosition.CenterScreen;
                                facturacion.ShowDialog();
                            }

                            //Facturacion Nueva ProFact Proximamente
                            /*FacturarVenta fac = Application.OpenForms.OfType<FacturarVenta>().SingleOrDefault();

                            if (fac == null)
                            {
                                FacturarVenta fv = new FacturarVenta();
                                fv.StartPosition = FormStartPosition.CenterScreen;
                                fv.ShowDialog();
                            }*/
                        }
                    }


                    if ((int)m.LParam == 4849666)
                    {
                        if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                        {
                            //Facturacion Antigua Factura Inteligente Actual
                            LiberarExistencia lib = Application.OpenForms.OfType<LiberarExistencia>().SingleOrDefault();

                            if (lib == null)
                            {
                                LiberarExistencia le = new LiberarExistencia();
                                le.StartPosition = FormStartPosition.CenterScreen;
                                le.ShowDialog();
                            }
                        }
                    }

                    //CTRL+R Abre ventana para reporte de facturacion
                    if ((int)m.LParam == 5373954)
                    {
                        if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                        {
                            //Facturacion Antigua Factura Inteligente Actual
                            facturacionTimbrada rep = Application.OpenForms.OfType<facturacionTimbrada>().SingleOrDefault();

                            if (rep == null)
                            {
                                facturacionTimbrada ft = new facturacionTimbrada();
                                ft.StartPosition = FormStartPosition.CenterScreen;
                                ft.ShowDialog();
                            }

                        }
                    }


                    //CTRL+U Abre ventana para reporte de facturacion
                    if ((int)m.LParam == 5570562)
                    {
                        if (Sesion.usuario.idPerfil == 1 || Sesion.usuario.idPerfil == 2 || Sesion.usuario.idPerfil == 3)
                        {


                            WFCliente clientes = new WFCliente(new DAOCliente(), new DAODatosFacturacion(), new DAOCatalogosEstaticos(), new DAOFormaDePago());
                            clientes.StartPosition = FormStartPosition.CenterScreen;
                            clientes.ShowDialog();

                        }
                    }


                    switch (((int)m.WParam) | ((int)Control.ModifierKeys))
                    {
                        case (int)(Keys.Control | Keys.P):
                            MessageBox.Show("Presionaste Ctrl + p", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;
                    }

                }

                base.WndProc(ref m);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en WndProc y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mostrarReporteComprasNuevo(bool autorizado)
        {
            if (autorizado)
            {
                ReporteCompras rc = new ReporteCompras();
                rc.StartPosition = FormStartPosition.CenterScreen;
                rc.ShowDialog();
            }
        }

        private void mostrarReporteGerencialNuevo(bool autorizado)
        {
            if (autorizado)
            {
                ReportGerencial rg = new ReportGerencial();
                rg.StartPosition = FormStartPosition.CenterScreen;
                rg.ShowDialog();
            }
        }

        private void mostrarReporteKardexNuevo(bool autorizado)
        {
            if (autorizado)
            {
                Kardex kdx = new Kardex();
                kdx.StartPosition = FormStartPosition.CenterScreen;
                kdx.ShowDialog();
            }
        }

        private void mostrarReporteRotativoNuevo(bool autorizado)
        {
            if (autorizado)
            {
                if (Sesion.usuario.idSucursal == 3)
                {
                    RotativoCuautla rtv = new RotativoCuautla();
                    rtv.StartPosition = FormStartPosition.CenterScreen;
                    rtv.ShowDialog();
                }
                else
                {
                    Rotativo rtv = new Rotativo();
                    rtv.StartPosition = FormStartPosition.CenterScreen;
                    rtv.ShowDialog();
                }

            }
        }

        private void mostrarReporteListaUsuarios(bool autorizado)
        {
            if (autorizado)
            {
                ReporteUsuarios ru = new ReporteUsuarios();
                ru.StartPosition = FormStartPosition.CenterScreen;
                ru.ShowDialog();
            }
        }

        private void mostrarReporteVentaUtilidadNuevo(bool autorizado)
        {
            if (autorizado)
            {
                RepVentUtil rvu = new RepVentUtil();
                rvu.StartPosition = FormStartPosition.CenterScreen;
                rvu.ShowDialog();
            }
        }

        private void mostrarReporteDevolucionClienteNuevo(bool autorizado)
        {
            if (autorizado)
            {
                RepDevCliente rdc = new RepDevCliente();
                rdc.StartPosition = FormStartPosition.CenterScreen;
                rdc.ShowDialog();
            }
        }

        private void mostrarReporteMovInvetarioNuevo(bool autorizado)
        {
            if (autorizado)
            {
                MovAuditores ma = new MovAuditores();
                ma.StartPosition = FormStartPosition.CenterScreen;
                ma.ShowDialog();
            }
        }

        private void mostrarReporteMovInvetarioConsumoInterno(bool autorizado)
        {
            if (autorizado)
            {
                MovAuditores ma = new MovAuditores(true);
                ma.StartPosition = FormStartPosition.CenterScreen;
                ma.ShowDialog();
            }
        }

        private void cerrarOpciones(System.Windows.Forms.FormClosingEventArgs e)
        {
            Result<int> resultCerrarSesion;
            resultCerrarSesion = iU.cerrarSesion(Sesion.usuario.idCaja);

            if (!resultCerrarSesion.isSuccess())
            {
                e.Cancel = true;
            }
        }

        private void cargarUsuario()
        {
            try
            {
                Result<Tuple<string, string, string>> result;
                result = iU.datosSesion(Sesion.usuario.idUsuario, Sesion.usuario.idCaja);

                if (result.isSuccess())
                {
                    cadenaUsuarioCajaSucursal = "Sucursal: " + result.getResult().Item1 + "      -       Caja: " + result.getResult().Item3 + "       -       Usuario: " + result.getResult().Item2;
                    label1.Text = cadenaUsuarioCajaSucursal;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en cargarUsuario y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void autorizacionBuscadaPerfil(bool tienePermiso)
        {
            if (tienePermiso)
            {
                WFPerfil perfiles = new WFPerfil(new DAOCatalogosEstaticos(), new DAOPerfil(), new DAOPermisos());
                perfiles.StartPosition = FormStartPosition.CenterScreen;
                perfiles.ShowDialog();
            }
        }

        void autorizacionBuscada(bool tienePermiso)
        {
            if (tienePermiso)
            {
                int mFH = ControladorPuntoVenta.validacionesCajaHabilitada(new DAOCaja(), Sesion.usuario.idCaja);

                if (mFH == 1)
                {
                    //PV_CV.MainWindow NpuntoDeVenta = new PV_CV.MainWindow();
                    //NpuntoDeVenta.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                    //NpuntoDeVenta.ShowDialog();
                    ControladorPuntoVenta cPV = new ControladorPuntoVenta();
                    cPV.crearForm(tipoVenta);
                }
                else if (mFH == 0)
                {
                    if (EsquemaTipoVenta.Cotizacion.Equals(tipoVenta))
                    {
                        ControladorPuntoVenta cPV = new ControladorPuntoVenta();
                        cPV.crearForm(tipoVenta);
                    }
                    else
                    {
                        MessageBox.Show(Errores.CAJA_NO_HABILITADA, "Habilitar Caja", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ocultarOpcionesPV()
        {
            if (c.enUsoPV)
            {
                switch (c.idTipoCaja)
                {
                    case 1:
                        ventaSuper.Visible = true;
                        ventaMayoreo.Visible = true;
                        cotizacion.Visible = true;
                        Facturacion.Visible = true;
                        Reportes.Visible = true;
                        Catalogo.Visible = true;
                        auditoríaToolStripMenuItem.Visible = true;
                        facturación2ToolStripMenuItem.Visible = true;
                        reportesToolStripMenuItem.Visible = true;
                        break;

                    case 2:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = false;
                        Facturacion.Visible = true;
                        Reportes.Visible = true;
                        Catalogo.Visible = true;
                        auditoríaToolStripMenuItem.Visible = true;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = true;
                        reportesToolStripMenuItem.Visible = true;
                        break;

                    case 3:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = true;
                        cotizacion.Visible = false;
                        Facturacion.Visible = false;
                        Reportes.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;

                    case 4:
                        ventaSuper.Visible = true;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = false;
                        Reportes.Visible = false;
                        Facturacion.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;

                    case 5:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = true;
                        Facturacion.Visible = false;
                        Reportes.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;
                }
            }
            else
            {
                switch (c.idTipoCaja)
                {
                    case 1:
                        Catalogo.Visible = true;
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = false;
                        Reportes.Visible = true;
                        Facturacion.Visible = true;
                        habilitarCajaToolStripMenuItem1.Visible = false;
                        auditoríaToolStripMenuItem.Visible = true;
                        facturación2ToolStripMenuItem.Visible = true;
                        reportesToolStripMenuItem.Visible = true;
                        break;

                    case 2:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = false;
                        Facturacion.Visible = true;
                        Reportes.Visible = true;
                        Catalogo.Visible = true;
                        auditoríaToolStripMenuItem.Visible = true;
                        habilitarCajaToolStripMenuItem1.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = true;
                        reportesToolStripMenuItem.Visible = true;
                        break;

                    case 3:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = true;
                        cotizacion.Visible = false;
                        Facturacion.Visible = false;
                        Reportes.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = true;
                        habilitarCajaToolStripMenuItem1.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;

                    case 4:
                        ventaSuper.Visible = true;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = false;
                        Reportes.Visible = false;
                        Facturacion.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;

                    case 5:
                        ventaSuper.Visible = false;
                        ventaMayoreo.Visible = false;
                        cotizacion.Visible = true;
                        Facturacion.Visible = false;
                        Reportes.Visible = false;
                        Catalogo.Visible = false;
                        auditoríaToolStripMenuItem.Visible = false;
                        habilitarCajaToolStripMenuItem1.Visible = false;
                        Monitoreo.Visible = false;
                        facturación2ToolStripMenuItem.Visible = false;
                        reportesToolStripMenuItem.Visible = false;
                        break;
                }
            }
        }

        void autorizacionVarConf_autorizacionBuscada(bool tienePermiso)
        {
            if (tienePermiso)
            {
                WFVariablesConfiguracion variablesConfig = new WFVariablesConfiguracion(new DAOCaja(), new DAOVariableConfiguracion());
                variablesConfig.StartPosition = FormStartPosition.CenterScreen;
                variablesConfig.ShowDialog();
            }
        }

        private void mostrarReporteExistencia(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteExistencias RR = new WFReporteExistencias();
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteExistenciaCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteExistenciaCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteExistencias RR = new WFReporteExistencias(Sesion.usuario.idSucursal);
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
        }

        private void mostrarConfiguracionMonitoreo(bool autorizado)
        {
            if (autorizado)
            {
                WFConfiguracionMonitoreo wf = new WFConfiguracionMonitoreo(new DAOConfiguracionSeguridad(), new DAONivelSeguridad(), new DAOModuloNivelSeguridad());
                wf.ShowDialog();
            }
        }

        private void mostrarConsultaMonitoreo(bool autorizado)
        {
            if (autorizado)
            {
                WFConsultaMonitoreos wf = new WFConsultaMonitoreos(new DAOModuloNivelSeguridad(), new DAOCaja(), new DAOEvMon(), new DAOEvMoniDetalle());
                wf.ShowDialog();
            }
        }

        private void ocultarMovimientosAlmacen()
        {





            cierreDeBaseToolStripMenuItem.Visible = false;

            if (c.idTipoCaja == 1 || c.idTipoCaja == 2)
            {
                cierreDeBaseToolStripMenuItem.Visible = true;
            }

            if (c.idTipoCaja == 1 || c.idTipoCaja == 3)
            {
                comprasMenu.Visible = true;
                transferenciaSucursalEntradaMenu.Visible = true;
                transferenciaSucursalSalMenu.Visible = true;
                transferenciaAlmacenesMenu.Visible = true;
                //transferenciaAMenu.Visible             = true;
                devolucionClienteMenu.Visible = true;
                ajusteInventarioMenu.Visible = true;
                ventasMenu.Visible = true;
                devolucionProveedorMenu.Visible = true;
                //consumoInternoMenu.Visible             = true;
                //mermaMenu.Visible                      = true;
            }
            else
            {
                Result<List<PermisoVerMovAlmacen>> result = iAutorizacion.permisosVerMovimientosAlmacen(Sesion.usuario.idPerfil);

                if (result.isSuccess())
                {
                    List<PermisoVerMovAlmacen> permisos = result.getResult();
                    bool veAlguno = false;

                    foreach (PermisoVerMovAlmacen p in permisos)
                    {
                        if (p.tienePermiso)
                        {
                            veAlguno = true;
                        }

                        switch (p.idModulo)
                        {
                            case (int)EsquemaModulos.compras:
                                comprasMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.transfernciaSuccursalEntrada:
                                transferenciaSucursalEntradaMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.transferenciaSucursalSalida:
                                transferenciaSucursalSalMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.transferenciaAlmacen:
                                transferenciaAlmacenesMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.transferenciaA:
                                transferenciaAMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.devolucionCliente:
                                devolucionClienteMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.ajusteInventario:
                                ajusteInventarioMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.venta:
                                ventasMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.devolucionProveedor:
                                devolucionProveedorMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.consumoInterno:
                                consumoInternoMenu.Visible = p.tienePermiso;
                                break;

                            case (int)EsquemaModulos.merma:
                                mermaMenu.Visible = p.tienePermiso;
                                break;
                        }
                    }
                    if (!veAlguno)
                    {
                        almacénToolStripMenuItem1.Visible = false;
                    }
                }
            }
        }

        private void mostrarReporteGerencial(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteGerencial RG = new WFReporteGerencial();
                RG.StartPosition = FormStartPosition.CenterScreen;
                RG.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteGerencialCorporativo);
                control.verificaAutorizacionReporteC();
            }


        }

        private void mostrarReporteGerencialCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteGerencial RG = new WFReporteGerencial(Sesion.usuario.idSucursal);
                RG.StartPosition = FormStartPosition.CenterScreen;
                RG.ShowDialog();
            }

        }

        private void cargarReporte(WFReporteGerencial rg)
        {
            rg.StartPosition = FormStartPosition.CenterScreen;
            rg.ShowDialog();
        }

        private void mostrarConsolidar(bool autorizado)
        {
            if (autorizado)
            {
                WFConsolidacion consolidacion = new WFConsolidacion(new DAOConsolidacion(), new DAOVariableConfiguracion());
                consolidacion.StartPosition = FormStartPosition.CenterScreen;
                consolidacion.ShowDialog();
            }
            else
            {
                MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mostrarCierreBase(bool autorizado)
        {
            if (autorizado)
            {
                WFCierreBase cierre = new WFCierreBase();
                cierre.StartPosition = FormStartPosition.CenterScreen;
                cierre.ShowDialog();
            }
        }

        private void movimientoMenuClick(object sender, EventArgs e)
        {
            EsquemaMovimientosAlmacen movimientoAlmacen = 0;
            String nombreMenu = ((ToolStripMenuItem)sender).Name;
            bool esTransferSalida = false;
            switch (nombreMenu)
            {
                case "comprasMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.Compra;
                    break;

                case "transferenciaSucursalEntradaMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada;
                    break;

                case "devolucionClienteMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.DevolucionCliente;
                    break;

                case "devolucionProveedorMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.DevolucionProveedor;
                    break;

                case "transferenciaAlmacenesMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.TransferenciaAlmacenes;
                    break;

                case "transferenciaAMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.AuditoriaEntrada;
                    break;

                case "ajusteInventarioMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.AjusteInventario;
                    break;

                case "transferenciaSucursalSalMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.TransferenciaSucursalSalida;
                    esTransferSalida = true;
                    break;

                case "ventasMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.Venta;
                    break;
                //Movimiento tipo H
                case "consumoInternoMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.AuditoriaSalida;
                    break;

                case "mermaMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.Merma;
                    break;
                //Movimiento tipo I
                case "consumoInternoMenuI":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.ConsumoInterno;
                    break;

                case "caducadoMenu":
                    movimientoAlmacen = EsquemaMovimientosAlmacen.Caducado;
                    break;
            }

            if (!esTransferSalida)
            {

                WFPreselector preselector = new WFPreselector(movimientoAlmacen, new DAOProveedor(), new DAOPretransferencia(), new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOOrdenCompra(), new DAOFacturacion(), new DAOOrdenCompraDetalle(), new DAOPretrasnferenciaDetalle(), new DAOMovimientoAlmacenTipo());
                preselector.StartPosition = FormStartPosition.CenterScreen;
                preselector.ShowDialog();
            }
            else
            {
                WFPreselectorSalida preselector = new WFPreselectorSalida(movimientoAlmacen, new DAOProveedor(), new DAOPretransferencia(), new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOOrdenCompra(), new DAOFacturacion(), new DAOOrdenCompraDetalle(), new DAOPretrasnferenciaDetalle(), new DAOMovimientoAlmacenTipo());
                preselector.StartPosition = FormStartPosition.CenterScreen;
                preselector.ShowDialog();
            }
        }

        private void puntoDeVentaMenuClick(object sender, EventArgs e)
        {
            String nombreMenu = ((ToolStripMenuItem)sender).Name;

            switch (nombreMenu)
            {
                case "ventaSuper":
                    ctlAutorizaciones = new ControlAutorizacionesIU(EsquemaModulos.pvSuper, EsquemaPermisos.consultar, "Abrir Venta Super");
                    tipoVenta = EsquemaTipoVenta.VentaSuper;
                    break;

                case "ventaMayoreo":
                    ctlAutorizaciones = new ControlAutorizacionesIU(EsquemaModulos.pvMayoreo, EsquemaPermisos.consultar, "Abrir Venta Mayoreo");
                    tipoVenta = EsquemaTipoVenta.VentaMayoreo;
                    break;

                case "cotizacion":
                    ctlAutorizaciones = new ControlAutorizacionesIU(EsquemaModulos.pvCotizacion, EsquemaPermisos.consultar, "Abrir Cotización");
                    tipoVenta = EsquemaTipoVenta.Cotizacion;
                    break;
            }

            ctlAutorizaciones.autorizacionBuscada += autorizacionBuscada;
            ctlAutorizaciones.verificaAutorizacion();
        }

        private void auditoriaPendiente(bool autorizado)
        {
            if (autorizado)
            {
                WFAuditoriaPendiente auditoria = new WFAuditoriaPendiente(new DAOAuditoria(), new DAOUsuario(), new DAOVariableConfiguracion());
                auditoria.StartPosition = FormStartPosition.CenterScreen;
                auditoria.ShowDialog();
            }
            else
            {
                MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void auditoriaInicio(bool autorizado)
        {
            if (autorizado)
            {
                WFAuditoria auditoria = new WFAuditoria();
                auditoria.StartPosition = FormStartPosition.CenterScreen;
                auditoria.ShowDialog();
            }
            else
            {
                MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void auditoriaAutorizar(bool autorizado)
        {
            if (autorizado)
            {
                WFAutorizarAuditoria auditoria = new WFAutorizarAuditoria(new DAOAlmacen(), new DAOAuditoria(), new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOMovimientoAlmacen(), new DAOMovimientoAlmacenReglas(), new DAOArticulo());
                auditoria.StartPosition = FormStartPosition.CenterScreen;
                auditoria.ShowDialog();
            }
            else
            {
                MessageBox.Show(Errores.SIN_PERMISO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mostrarReporteListaPrecios(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteListaPrecios RLP = new WFReporteListaPrecios();
                RLP.StartPosition = FormStartPosition.CenterScreen;
                RLP.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteListaPreciosCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteFormaPago(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteFormasDePago RFP = new WFReporteFormasDePago();
                RFP.StartPosition = FormStartPosition.CenterScreen;
                RFP.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteFormaPagoCorpotativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteListaPreciosCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteListaPrecios RLP = new WFReporteListaPrecios(Sesion.usuario.idSucursal);
                RLP.StartPosition = FormStartPosition.CenterScreen;
                RLP.ShowDialog();
            }
        }

        private void mostrarReporteFormaPagoCorpotativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteFormasDePago RFP = new WFReporteFormasDePago(Sesion.usuario.idSucursal);
                RFP.StartPosition = FormStartPosition.CenterScreen;
                RFP.ShowDialog();
            }
        }

        private void mostrarReporteCompras(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteCompra RC = new WFReporteCompra();
                RC.StartPosition = FormStartPosition.CenterScreen;
                RC.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteComprasCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteComprasCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteCompra RC = new WFReporteCompra(Sesion.usuario.idSucursal);
                RC.StartPosition = FormStartPosition.CenterScreen;
                RC.ShowDialog();
            }
        }

        private void mostrarReportePromocionesCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReportePromociones RP = new WFReportePromociones(Sesion.usuario.idSucursal);
                RP.StartPosition = FormStartPosition.CenterScreen;
                RP.ShowDialog();
            }
        }

        private void mostrarReporteVentaUtilidad(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteVentaUtilidad RP = new WFReporteVentaUtilidad();
                RP.StartPosition = FormStartPosition.CenterScreen;
                RP.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteVentaUtilidadCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteVentaUtilidadCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteVentaUtilidad RP = new WFReporteVentaUtilidad(Sesion.usuario.idSucursal);
                RP.StartPosition = FormStartPosition.CenterScreen;
                RP.ShowDialog();
            }
        }

        private void mostrarReporteKardexCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteKardex1 RK = new WFReporteKardex1(Sesion.usuario.idSucursal);
                RK.StartPosition = FormStartPosition.CenterScreen;
                RK.ShowDialog();
            }
        }

        private void mostrarReporteKardex(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteKardex1 RK = new WFReporteKardex1();
                RK.StartPosition = FormStartPosition.CenterScreen;
                RK.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteKardexCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReportePromociones(bool autorizado)
        {
            if (autorizado)
            {
                WFReportePromociones RP = new WFReportePromociones();
                RP.StartPosition = FormStartPosition.CenterScreen;
                RP.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReportePromocionesCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteRecargas(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteRecarga RR = new WFReporteRecarga();
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteRecargasCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteRecargasCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteRecarga RR = new WFReporteRecarga(Sesion.usuario.idSucursal);
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
        }

        private void mostrarReporteRetiros(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteRetiro RR = new WFReporteRetiro();
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteRetirosCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void mostrarReporteRetirosCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteRetiro RR = new WFReporteRetiro(Sesion.usuario.idSucursal);
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = cadenaUsuarioCajaSucursal + "      -       " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
        }

        private void mostrarReporteVentaCorporativo(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteVenta RR = new WFReporteVenta(Sesion.usuario.idSucursal);
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
        }

        private void mostrarReporteVenta(bool autorizado)
        {
            if (autorizado)
            {
                WFReporteVenta RR = new WFReporteVenta();
                RR.StartPosition = FormStartPosition.CenterScreen;
                RR.ShowDialog();
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteVentaCorporativo);
                control.verificaAutorizacionReporteC();
            }
        }

        private void movimientosDeCajaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ControladorCaja c = new ControladorCaja(new DAOCaja(), Sesion.usuario.idCaja);

            if (c.mostrarHabilitar())
            {
                habilitarCajaToolStripMenuItem1.Visible = true;
            }
            else
            {
                habilitarCajaToolStripMenuItem1.Visible = false;
            }
        }

        private void corteDeCajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCorteCaja corteCaja = new WFCorteCaja(new DAOCaja(), ServiceLocator.ServiceLocator.GetLoggerInstance(), new DAOMovimientoCaja(), new DAOCorte(), new DAOMovimientoCaja());
            corteCaja.StartPosition = FormStartPosition.CenterScreen;

            if (!corteCaja.errorCargar)
            {
                corteCaja.ShowDialog();
            }
        }

        private void facturaGlobal_click(object sender, EventArgs e)
        {

            try
            {
                AtualizadorPrecioEtiquetas ap = new AtualizadorPrecioEtiquetas();
                ap.precioEtiqueta();
            }
            catch
            {

            }

            try
            {

                AtualizadorExistenciaCongelada aec = new AtualizadorExistenciaCongelada();
                aec.actualizarExistenciaCongelada();
            }
            catch
            {

            }

            FacturacionGlobal4 fg = new FacturacionGlobal4();
            fg.StartPosition = FormStartPosition.CenterScreen;
            fg.ShowDialog();
        }

        private void reporteGerencialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteGerencial);
            control.verificaAutorizacion();
        }

        private void agrupadoresDeArticulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFAgrupadorArticulo agrupador = new WFAgrupadorArticulo(new DAOAgrupadorArticulo(), new DAOFamilia());
            agrupador.StartPosition = FormStartPosition.CenterScreen;

            if (!agrupador.errorCarga)
            {
                agrupador.ShowDialog();
            }
        }

        private void lineasDeNegocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFLineaDeNegocio linea = new WFLineaDeNegocio(new DAOLineaNegocio());
            linea.StartPosition = FormStartPosition.CenterScreen;
            linea.ShowDialog();
        }

        private void familiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFFamilias familia = new WFFamilias(new DAOFamilia());
            familia.StartPosition = FormStartPosition.CenterScreen;
            familia.ShowDialog();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCategorias categoria = new WFCategorias(new DAOCategoria());
            categoria.StartPosition = FormStartPosition.CenterScreen;
            categoria.ShowDialog();
        }

        private void subcategoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFSubcategorias subcategorias = new WFSubcategorias(new DAOSubcategoria(), new DAOCategoria());
            subcategorias.StartPosition = FormStartPosition.CenterScreen;

            if (!subcategorias.errorCarga)
            {
                subcategorias.ShowDialog();
            }
        }

        private void sucursalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFSucursales sucursales = new WFSucursales(new DAOSucursal(), new DAOCatalogosEstaticos(), new DAOVariableConfiguracion());
            sucursales.StartPosition = FormStartPosition.CenterScreen;

            if (!sucursales.errorCargar)
            {
                sucursales.ShowDialog();
            }
        }

        private void marcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFMarcas marcas = new WFMarcas(new DAOMarca());
            marcas.StartPosition = FormStartPosition.CenterScreen;
            marcas.ShowDialog();
        }

        private void submarcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFSubmarcas submarcas = new WFSubmarcas(new DAOSubmarca(), new DAOMarca());
            submarcas.StartPosition = FormStartPosition.CenterScreen;

            if (!submarcas.errorCarga)
            {
                submarcas.ShowDialog();
            }
        }

        private void unidadesDeMedidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFUnidadDeMedida unidades = new WFUnidadDeMedida(new DAOUnidadDeMedida());
            unidades.StartPosition = FormStartPosition.CenterScreen;
            unidades.ShowDialog();
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFProveedor proveedores = new WFProveedor(new DAOProveedor(), new DAODatosFacturacion(), new DAOCatalogosEstaticos());
            proveedores.StartPosition = FormStartPosition.CenterScreen;

            if (!proveedores.errorCargar)
            {
                proveedores.ShowDialog();
            }
        }

        private void impuestosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCatalogoImpuestos impuestos = new WFCatalogoImpuestos(new DAOImpuesto());
            impuestos.StartPosition = FormStartPosition.CenterScreen;
            impuestos.ShowDialog();
        }

        private void preciosPorAgrupadorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFPreciosAgrupador precioAgrupador = new WFPreciosAgrupador(new DAOPrecioAgrupador(), new DAOAgrupadorArticulo(), new DAOArticulo(), new DAOArticuloPrecio());
            precioAgrupador.StartPosition = FormStartPosition.CenterScreen;
            precioAgrupador.ShowDialog();
        }

        private void almacenesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFAlmacenes almacenes = new WFAlmacenes(new DAOAlmacen(), new DAOSucursal());
            almacenes.StartPosition = FormStartPosition.CenterScreen;

            if (!almacenes.errorCargar)
            {
                almacenes.ShowDialog();
            }
        }

        private void cajasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCajas cajas = new WFCajas(new DAOCaja(), new DAOSucursal(), new DAOAlmacen(), new DAOCatalogosEstaticos(), new DAOVariableConfiguracion());
            cajas.StartPosition = FormStartPosition.CenterScreen;

            if (!cajas.errorCargar)
            {
                cajas.ShowDialog();
            }
        }

        private void formasDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFFormasPago formasPago = new WFFormasPago(new DAOFormaDePago());
            formasPago.StartPosition = FormStartPosition.CenterScreen;
            formasPago.ShowDialog();
        }

        private void bancosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFBanco bancos = new WFBanco(new DAOBanco());
            bancos.StartPosition = FormStartPosition.CenterScreen;
            bancos.ShowDialog();
        }

        private void denominacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFDenominacion denominaciones = new WFDenominacion(new DAODenominacion());
            denominaciones.StartPosition = FormStartPosition.CenterScreen;
            denominaciones.ShowDialog();
        }

        private void nuevoArtículoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFArticulos articulos = new WFArticulos(new DAOCodigo(), new DAOArticulo(), new DAOSubcategoria(), new DAOLineaNegocio(), new DAOMarca(), new DAOSubmarca(), new DAOAgrupadorArticulo(), new DAOUnidadDeMedida(), new DAOImpuesto(), new DAOArticuloPrecio(), new DAOFamilia());
            articulos.StartPosition = FormStartPosition.CenterScreen;

            if (!articulos.errorCarga.Equals(""))
            {
                MessageBox.Show(articulos.errorCarga, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                articulos.focusEnCampoClave();
                articulos.ShowDialog();
            }
        }

        private void nuevoUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFUsuario usuario = new WFUsuario(new DAOUsuario(), new DAOPerfil(), new DAOSucursal(), new DAOCaja(), new DAOUsuarioHuella());
            usuario.StartPosition = FormStartPosition.CenterScreen;
            usuario.ShowDialog();
        }

        private void perfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ctlAutorizaciones = new ControlAutorizacionesIU(EsquemaModulos.permiso, EsquemaPermisos.consultar, "Consultar Permisos");
            ctlAutorizaciones.autorizacionBuscada += autorizacionBuscadaPerfil;
            ctlAutorizaciones.verificaAutorizacion();
        }

        private void nuevoClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCliente clientes = new WFCliente(new DAOCliente(), new DAODatosFacturacion(), new DAOCatalogosEstaticos(), new DAOFormaDePago());
            clientes.StartPosition = FormStartPosition.CenterScreen;
            clientes.ShowDialog();
        }

        private void promocionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFMenuPromocion promocion = new WFMenuPromocion(new DAOPromocion(), new DAOCatalogosEstaticos());
            promocion.StartPosition = FormStartPosition.CenterScreen;
            promocion.ShowDialog();
        }

        private void cambiarContraseñaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCambiarContrasena cambiar = new WFCambiarContrasena(new DAOUsuario(), new DAOPerfil());
            cambiar.StartPosition = FormStartPosition.CenterScreen;
            cambiar.ShowDialog();
        }

        private void variablesDeConfiguraciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU autorizacionVarConf = new ControlAutorizacionesIU(EsquemaModulos.variableConfiguracion, EsquemaPermisos.consultar, "Abrir Variables de Configuración");
            autorizacionVarConf.autorizacionBuscada += autorizacionVarConf_autorizacionBuscada;
            autorizacionVarConf.verificaAutorizacion();
        }

        private void verificadorDePreciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControladorPrecios ctlPrecios = new ControladorPrecios(new DAOArticulo(), new DAOArticuloPrecio(), new DAOArticuloOferta(), new DAOPrecioAgrupador(), new List<int>(), new List<ArticulosGanaGana>(), new List<int>());
            ControladorEscaner ctlEscaner = new ControladorEscaner();
            WFVerificadorPrecios verificadorPrecios = new WFVerificadorPrecios(ctlPrecios, ctlEscaner, new DAOArticulo(), new DAOVariableConfiguracion(), new DAOUnidadDeMedida(), new DAOArticuloAdicionales());
            verificadorPrecios.StartPosition = FormStartPosition.CenterScreen;
            verificadorPrecios.ShowDialog();
        }

        private void habilitarCajaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ControladorCaja c = new ControladorCaja(new DAOCaja(), Sesion.usuario.idCaja);
            int mFH = c.mostrarFormHabilitar();

            if (mFH == 1)
            {
                //mostrarHabilitada
                MessageBox.Show("La caja ya se encuentra habilitada", "Habilitar Caja", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else if (mFH == 0)
            {
                //mostrarMensaje
                WFHabilitarCaja habilitarCaja = new WFHabilitarCaja(new DAOCaja(), Sesion.usuario.idCaja, new DAODenominacion(), new DAOMovimientoCaja(), new DAOUsuario());
                habilitarCaja.StartPosition = FormStartPosition.CenterScreen;
                habilitarCaja.ShowDialog();
            }
        }

        private void movimientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ocultarMovimientosAlmacen();
        }

        private void cierreDeBaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.cierre, EsquemaPermisos.consultar, "Cierre de Base");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarCierreBase);
            control.verificaAutorizacion();
        }

        private void reporteListaDePreciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteListaPrecios);
            control.verificaAutorizacion();
        }

        private void reporteFormaDePagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteFormaPago);
            control.verificaAutorizacion();
        }

        private void reporteComprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteCompras);
            control.verificaAutorizacion();
        }

        private void promocionesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReportePromociones);
            control.verificaAutorizacion();
        }

        private void ventaUtilidadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteVentaUtilidad);
            control.verificaAutorizacion();
        }

        private void kardexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteKardex);
            control.verificaAutorizacion();
        }

        private void facturarAClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FacturarVenta4 fv = new FacturarVenta4();
            fv.StartPosition = FormStartPosition.CenterScreen;
            fv.ShowDialog();
        }

        private void facturasPendientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFFacturacionPendiente facturacion = new WFFacturacionPendiente(new DAOFacturacion(), new DAOVariableConfiguracion(), new DAODatosFacturacion(), new DAOConsolidacion());
            facturacion.StartPosition = FormStartPosition.CenterScreen;
            facturacion.ShowDialog();
        }

        private void iniciarAuditoríaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.iniciar_auditoria, "Auditoría");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoriaInicio);
            control.verificaAutorizacion();
        }

        private void auditoríaPendienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.conteo_auditoria, "Auditoría");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoriaPendiente);
            control.verificaAutorizacion();
        }

        private void autorizarAuditoríaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.auditoria, EsquemaPermisos.aplicar_auditoria, "Auditoría");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(auditoriaAutorizar);
            control.verificaAutorizacion();
        }

        private void recargasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteRecargas);
            control.verificaAutorizacion();
        }

        private void retirosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteRetiros);
            control.verificaAutorizacion();
        }

        private void ventaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteVenta);
            control.verificaAutorizacion();
        }

        private void cargaLlavesBancomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargaLlavesBancomer llaves = new CargaLlavesBancomer(new ControladorBancomer(null));
            llaves.realizarCargaLlaves();
        }

        private void transaccionesBancoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFTransaccionesBanco wftb = new WFTransaccionesBanco(new DAOTransaccionBanco(), new DAOTicketBancomer());
            wftb.ShowDialog();
        }

        private void existenciasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteExistencia);
            control.verificaAutorizacion();
        }

        private void configuracionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.configuracion_monitoreo, EsquemaPermisos.consultar, "Autorizacion para visualizar Monitoreo");
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarConfiguracionMonitoreo);
            control.verificaAutorizacion();
        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.consulta_monitoreo, EsquemaPermisos.consultar, "Autorizacion para visualizar Monitoreo");
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarConsultaMonitoreo);
            control.verificaAutorizacion();
        }

        private void facturacionTimbradaToolStripMenuItem_Click(object sender, EventArgs e)
        {


            ReporteFacturas rf = new ReporteFacturas();
            rf.StartPosition = FormStartPosition.CenterScreen;
            rf.ShowDialog();
        }

        private void facturarVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FacturarVenta4 fv = new FacturarVenta4();
            fv.StartPosition = FormStartPosition.CenterScreen;
            fv.ShowDialog();
        }

        private void reporteFacturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReporteFacturas rf = new ReporteFacturas();
            rf.StartPosition = FormStartPosition.CenterScreen;
            rf.ShowDialog();
        }

        private void facturaGlobalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                AtualizadorPrecioEtiquetas ap = new AtualizadorPrecioEtiquetas();
                ap.precioEtiqueta();
            }
            catch
            {

            }

            try
            {

                AtualizadorExistenciaCongelada aec = new AtualizadorExistenciaCongelada();
                aec.actualizarExistenciaCongelada();
            }
            catch
            {
                 
            }
            FacturacionGlobal4 fg = new FacturacionGlobal4();
            fg.StartPosition = FormStartPosition.CenterScreen;
            fg.ShowDialog();
        }

        private void registrarEmisorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRegistrarEmisor re = new FrmRegistrarEmisor();
            re.StartPosition = FormStartPosition.CenterScreen;
            re.ShowDialog();
        }

        private void rotativoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteRotativoNuevo);
            control.verificaAutorizacion();
        }

        private void kardexToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteKardexNuevo);
            control.verificaAutorizacion();
        }

        private void movimientosAuditoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteMovInvetarioNuevo);
            control.verificaAutorizacion();
        }

        private void listaDeUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesCorporativo, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteListaUsuarios);
            control.verificaAutorizacion();
        }

        private void comprasToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteComprasNuevo);
            control.verificaAutorizacion();
        }

        private void gerencialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteGerencialNuevo);
            control.verificaAutorizacion();
        }

        private void ventaUtilidadToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteVentaUtilidadNuevo);
            control.verificaAutorizacion();
        }

        private void liberarBDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LiberarBD lbd = new LiberarBD();
            lbd.StartPosition = FormStartPosition.CenterScreen;
            lbd.ShowDialog();
        }

        private void devolucioDeClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteDevolucionClienteNuevo);
            control.verificaAutorizacion();
        }

        private void verificadorDeExistenciasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            verifExistencia ve = new verifExistencia();
            ve.StartPosition = FormStartPosition.CenterScreen;
            ve.ShowDialog();
        }

        private void reporteNotasDeCréditoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReporteNotas rn = new ReporteNotas();
            rn.StartPosition = FormStartPosition.CenterScreen;
            rn.ShowDialog();
        }

        private void diferenciasFacturaciónVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FacturacionVenta fv = new FacturacionVenta();
            fv.StartPosition = FormStartPosition.CenterScreen;
            fv.ShowDialog();
        }

        private void liberarExistenciasDeArtículosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LiberarExistencia le = new LiberarExistencia();
            le.StartPosition = FormStartPosition.CenterScreen;
            le.ShowDialog();
        }

        private void autorizacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAutorizaciones aut = new FrmAutorizaciones();
            aut.StartPosition = FormStartPosition.CenterScreen;
            aut.ShowDialog();
        }

        private void movimientosDeCajaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMovimientosCaja mc = new FrmMovimientosCaja();
            mc.StartPosition = FormStartPosition.CenterScreen;
            mc.ShowDialog();
        }

        private void recargasTelefónicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RecargasTelefonicas rt = new RecargasTelefonicas();
            rt.StartPosition = FormStartPosition.CenterScreen;
            rt.ShowDialog();
        }

        private void actualizarProductosDeRecargasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ServicioRecargas sr = new ServicioRecargas();
                sr.GetSkuList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reimpresiónDeCorteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFReimpresionCorte rc = new WFReimpresionCorte();
            rc.StartPosition = FormStartPosition.CenterScreen;
            rc.ShowDialog();
        }

        private void asignarIMEIDeUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UsuarioIMEI ui = new UsuarioIMEI();
            ui.StartPosition = FormStartPosition.CenterScreen;
            ui.ShowDialog();
        }

        private void actualizarDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFModUsr mu = new WFModUsr();
            mu.StartPosition = FormStartPosition.CenterScreen;
            mu.ShowDialog();
        }

        private void cambioDePreciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambioPrecios cp = new CambioPrecios();
            cp.StartPosition = FormStartPosition.CenterScreen;
            cp.ShowDialog();
        }

        private void promocionesToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Promociones pr = new Promociones();
            pr.StartPosition = FormStartPosition.CenterScreen;
            pr.ShowDialog();
        }

        private void existenciasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Existencias ex = new Existencias();
            ex.StartPosition = FormStartPosition.CenterScreen;
            ex.ShowDialog();
        }

        private void consumoInternoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.reportesSucursal, EsquemaPermisos.consultar, "Autorizacion para visualizar Reporte");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(mostrarReporteMovInvetarioConsumoInterno);
            control.verificaAutorizacion();

        }

        private void concursoTiempoAireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PremioConcurso rt = new PremioConcurso();
            rt.StartPosition = FormStartPosition.CenterScreen;
            rt.ShowDialog();
        }

        private void consumoInternoMermaENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EsquemaMovimientosAlmacen movimientoAlmacen = 0;

            movimientoAlmacen = EsquemaMovimientosAlmacen.ReversaConsumoMerma;

            WFPreselector preselector = new WFPreselector(movimientoAlmacen, new DAOProveedor(), new DAOPretransferencia(), new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOOrdenCompra(), new DAOFacturacion(), new DAOOrdenCompraDetalle(), new DAOPretrasnferenciaDetalle(), new DAOMovimientoAlmacenTipo());
            preselector.StartPosition = FormStartPosition.CenterScreen;
            preselector.ShowDialog();
        }

        private void bitacoraDeProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Bitacora_de_Proveedores rt = new Bitacora_de_Proveedores();
            rt.StartPosition = FormStartPosition.CenterScreen;
            rt.ShowDialog();
        }

        private void bitacoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BitacoraProveedores bt = new BitacoraProveedores();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void tESTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FacturarVenta4 bt = new FacturarVenta4();
            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();

            ServicioCartaPorte obj = new ServicioCartaPorte();
            obj.GenerarPDFs("C:\\Sinfonia\\Facturas\\f95a953a-17ea-49c7-8eac-eaed2a5d1e4c.pdf", "C:\\Sinfonia\\Facturas\\f95a953a-17ea-49c7-8eac-eaed2a5d1e4c.xml", "C:\\Sinfonia\\Facturas\\f95a953a-17ea-49c7-8eac-eaed2a5d1e4c.jpg", "C:\\Sinfonia\\Facturas\\CCC3C806-5130-4AF2-B0C2-84BB20DD42BF.jpg", "", "", "", "", "");
        }

        private void tESTGLOBALToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FacturacionGlobal4 bt = new FacturacionGlobal4();
            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();
        }

        private void globalAsyncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FacturacionGlobalAsync fac = new FacturacionGlobalAsync();
            //string a = "";
            //Thread hilo = new Thread(fac.facturarGlobal);
            //hilo.Start();
            //hilo.Join();
        }

        private void cANCELACIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FacturacionGlobalAsync obj = new FacturacionGlobalAsync(338);
            //obj.CancelarUUID("d2955674-d63c-4bfb-b74c-fca8fe0ef89d");
        }

        private void mantenimientoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento bt = new Mantenimiento();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void cONSUMOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FacturacionGlobal3 bt = new FacturacionGlobal3();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void cambioClaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCambioClave bt = new WFCambioClave();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void cambioDeClaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFCambioClave bt = new WFCambioClave();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void facturacionGlobalPendientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFFacturasPendientes bt = new WFFacturasPendientes();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();


            //WFFacturacionGlobalNueva bt = new WFFacturacionGlobalNueva();
            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();

        }

        private void actualizarDatosSantanderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //WFDatosBanamex bt = new WFDatosBanamex();
            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();

            WFDatosSantander bt = new WFDatosSantander();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void vouchersSantanderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFVouchersSantander bt = new WFVouchersSantander();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void probarConexionCRMToolStripMenuItem_ClickAsync(object sender, EventArgs e)
        {

            //int idCliente = 

            //RootCliente res = obtenerClientesCRM(0);

            //_ = guardarinfocliente(res);


            //var options = new RestClientOptions("4ex3wn.api.infobip.com/sms/2/text/advanced")
            //{
            //    MaxTimeout = -1,
            //};
            //var client = new RestClient(options);
            //var request = new RestRequest("", Method.Post);
            //request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Authorization", "b4cb9ef9a5de923387813be2e6bd72de-9b32d546-7f30-458f-bcb4-a92bc20352c0");
            //var body = @"{" + "\n" +
            //@"    ""messages"": [" + "\n" +
            //@"        {" + "\n" +
            //@"            ""from"": ""InfoSMS""," + "\n" +
            //@"            ""destinations"": [" + "\n" +
            //@"                {" + "\n" +
            //@"                    ""to"": ""5566204787""" + "\n" +
            //@"                }" + "\n" +
            //@"            ]," + "\n" +
            //@"            ""text"": ""This is a sample message 1""" + "\n" +
            //@"        }" + "\n" +
            //@"    ]" + "\n" +
            //@"}";
            //request.AddStringBody(body, DataFormat.Json);
            //RestResponse response = await client.ExecuteAsync(request);
            //Console.WriteLine(response.Content);

            //MessageBox.Show(response.Content, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



            //var options = new RestClientOptions("https://api.infobip.com")
            //{
            //    MaxTimeout = -1,
            //};
            //var client = new RestClient(options);
            //var request = new RestRequest("/sms/2/text/advanced", Method.Post);
            //request.AddHeader("Authorization", "App b4cb9ef9a5de923387813be2e6bd72de-9b32d546-7f30-458f-bcb4-a92bc20352c0");
            //request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Accept", "application/json");
            //var body = @"{""messages"":[{""destinations"":[{""to"":""525566204787""}],""from"":""444000"",""text"":""Congratulations on sending your first message. Go ahead and check the delivery report in the next step.""}]}";
            //request.AddStringBody(body, DataFormat.Json);
            //RestResponse response =  client.Execute(request);
            //Console.WriteLine(response.Content);

            //MessageBox.Show(response.Content, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            ////////////int numero = 1247;

            ////////////var options = new RestClientOptions("https://api.twilio.com")
            ////////////{
            ////////////    MaxTimeout = -1,
            ////////////};
            ////////////var client = new RestClient(options);
            ////////////var request = new RestRequest("/2010-04-01/Accounts/ACd09ad985adeb0b606b8a901af3ba38c3/Messages.json", Method.Post);
            ////////////request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            ////////////request.AddHeader("Authorization", "Basic QUNkMDlhZDk4NWFkZWIwYjYwNmI4YTkwMWFmM2JhMzhjMzoxOTZhMWI5M2UxN2Y2MmEwZGUxYjY4ZWY3MjU4NTA1Zg==");
            ////////////request.AddParameter("Body", "Tu número de verificación es:"+numero);
            ////////////request.AddParameter("To", "+52 56 1074 5204");
            ////////////request.AddParameter("From", "+15513653690");
            ////////////RestResponse response =  client.Execute(request);
            ////////////Console.WriteLine(response.Content);


            string myUsername = "sispro1@casavargas.com.mx";

            string mytoken = "btRu01yY6rCWfVR4ruFbW8psWxpF3RF5";


            //var client = new RestClient("https://api.labsmobile.com");
            //var request = new RestRequest("/json/send", Method.Post);
            //request.AddHeader("Cache-Control", "no-cache");
            //request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Authorization", "Basic " + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(myUsername + ":" + mytoken)));
            //request.AddParameter("application/json", "{\r\n  \"message\":\"Your verification code is 123\",\r\n  \"tpoa\":\"Sender\",\r\n  \"recipient\":\r\n    [\r\n      {\r\n        \"msisdn\":\"5566204787\"\r\n      }\r\n    ]\r\n}\r\n\r\n", ParameterType.RequestBody);
            //RestResponse response = client.Execute(request);
            //if (response.ErrorException != null)
            //{
            //    Console.WriteLine("Error: " + response.ErrorException.Message);
            //}
            //else
            //{
            //    Console.WriteLine("Response content: " + response.Content);
            //}



            /***///

            var options = new RestClientOptions("https://api.labsmobile.com")
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/json/send", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Basic cHJvZ3JhbWFkb3JAY2FzYXZhcmdhcy5jb20ubXg6S2lmWnVCbHliQnFlRVB5S1FIMzdPejM4TGlja3RxdzQ=");
            var body = @"{" + "\n" +
            @"  ""message"": ""Test SMS 3""," + "\n" +
            @"  ""tpoa"":""SENDER""," + "\n" +
            @"  ""recipient"": [" + "\n" +
            @"    {" + "\n" +
            @"      ""msisdn"": ""5215566204787""" + "\n" +
            @"    }" + "\n" +
            @"  ]" + "\n" +
            @"}" + "\n" +
            @"";
            request.AddStringBody(body, DataFormat.Json);
            RestResponse response =  client.Execute(request);
            Console.WriteLine(response.Content);

            /**/

        }

        private RootCliente obtenerClientesCRM(int minID)
        {

            //string strReques = "https://abarrotescasavargas.mx/authorizations/backend/clientes.php?minId=@minID";
            string strReques = "https://abarrotescasavargas.mx/authorizations/backend/clientes.php?minId=@minID";
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

            strReques = strReques.Replace("@minID", minID.ToString());

            var client = new RestClient(strReques);


            //var client = new RestClient("");
            //client = -1;
            var request = new RestRequest("", Method.Get);
            //var request = new RestRequest(Method.Post);
            request.AddHeader("user", "ACVprogrammer");
            request.AddHeader("pass", "V=.a{Xf}e0CR");

            var response = client.Execute(request);




            if (response.IsSuccessStatusCode)
            {

                cr = JsonConvert.DeserializeObject<RootCliente>(response.Content);
            }

            return cr;

        }


        private async Task guardarinfocliente(RootCliente res)
        {
            foreach (Cliente a in res.Clientes)
            {
                string s = "";


                //Conexion.SqlServer bd = new Conexion.SqlServer();


                try
                {
                    string fecha = Convert.ToDateTime(a.fechaNacimiento).ToString("dd-MM-yyyy");

                    string fechaConexion = Convert.ToDateTime(a.ultimaConexion).ToString("dd-MM-yyyy hh:mm:ss");
                    // bd.Conectar();

                    string sql = "INSERT INTO [clientesCRM] ([idCliente],[nombre],[aPaterno],[aMaterno],[correo],[telefono1],[telefono2],[fechaNacimiento],[calle],[colonia],[codigoPostal],[alcaldia],[estado],[genero],[idNegocio],[ultimaConexion]) " +
                           "VALUES(" + a.idCliente + ",'" + a.nombre + "','" + a.aPaterno + "','" + a.aMaterno + "','" + a.correo + "','" + a.telefono1 + "','" + a.telefono2 + "','" + fecha + "','" + a.calle + "','" + a.colonia + "','" + a.codigoPostal + "','" + a.alcaldia + "','" + a.estado + "','" + a.genero + "'," + a.idNegocio + ",'" + fechaConexion + "'); SELECT @@IDENTITY;";

                    // bd.Command(sql);


                    // //bd.Command(sql);
                    // //bd.Transaccion(sql);

                    // bd.Commit();


                    // bd.Cerrar();


                    Conexion.SqlServer bd = new Conexion.SqlServer();




                    //string sql = "Insert into FacturasPorCancelar values(" + id_cons + ",getdate(),NULL,0)";



                    bd.Conectar();


                    bd.Command(sql);
                    int id = bd.Transaccion(sql);

                    bd.Commit();

                    bd.Cerrar();


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }




            }
        }

        private void banamexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFDatosBanamex bt = new WFDatosBanamex();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void inicializarLlavesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            InicializarLlavesBanamex bt = new InicializarLlavesBanamex();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void vouchersBanamexToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //ReimprimirBanamex bt = new ReimprimirBanamex();

            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();


            WFVouchersBanamex bt = new WFVouchersBanamex();
            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();

        }

        private void recepcionProveedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFRecepcionProveedor bt = new WFRecepcionProveedor();

            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void clientesTicketsToolStripMenuItem_Click(object sender, EventArgs e)
        {




            string result = "";

            var randomNumber = new Random().Next(1000, 9999);





            result = Sesion.usuario.idSucursal.ToString() + Sesion.usuario.noCaja.ToString() + Sesion.usuario.idUsuario.ToString() + Convert.ToInt32(randomNumber) + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;




            string a = result;



            //Conexion.SqlServer bd = new Conexion.SqlServer();

            //string sql = "select idCliente from clientesCRM";

            //bd.Conectar();

            //SqlDataReader dr = bd.consulta_sql(sql);

            //List<int> listaID = new List<int>();

            //while (dr.Read())
            //{

            //    listaID.Add(Convert.ToInt32(dr[0].ToString()));

            //}
            //bd.Cerrar();


            //_ = LigarTicketsCliente(listaID);


        }


        private async Task LigarTicketsCliente(List<int> res)
        {
            foreach (int a in res)
            {

                //string strReques = "https://abarrotescasavargas.mx/authorizations/backend/clientes.php?minId=@minID";

                string strReques = "https://abarrotescasavargas.mx/authorizations/backend/ticketcliente.php?idCliente=@idCliente&minTicket=&cveSuc=@claveS";
                string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                strReques = strReques.Replace("@idCliente", a.ToString());
                strReques = strReques.Replace("@claveS", cveSucursal.ToString());

                var client = new RestClient(strReques);


                //var client = new RestClient("");
                //client = -1;
                var request = new RestRequest("", Method.Get);
                //var request = new RestRequest(Method.Post);
                request.AddHeader("user", "ACVprogrammer");
                request.AddHeader("pass", "V=.a{Xf}e0CR");

                var response = client.Execute(request);




                if (response.IsSuccessStatusCode)
                {

                    rt = JsonConvert.DeserializeObject<RootTicket>(response.Content);
                }




                try
                {

                    guardarTicketsCliente(rt.tickets);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }




            }
        }

        private void guardarTicketsCliente(List<Ticket> tickets)
        {
            foreach (Ticket ticket in tickets)
            {
                try
                {

                    // bd.Conectar();

                    string sql = "update movimiento_almacen set idClienteCRM = " + ticket.idCliente + " where folio = '" + ticket.numTicket + "'";
                    // bd.Command(sql);


                    // //bd.Command(sql);
                    // //bd.Transaccion(sql);

                    // bd.Commit();


                    // bd.Cerrar();


                    Conexion.SqlServer bd = new Conexion.SqlServer();




                    //string sql = "Insert into FacturasPorCancelar values(" + id_cons + ",getdate(),NULL,0)";



                    bd.Conectar();


                    bd.Command(sql);
                    int id = bd.Transaccion(sql);

                    bd.Commit();

                    bd.Cerrar();


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void enviarDetallesCRMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IVenta iVenta = new DAOVenta();


            Conexion.SqlServer bd = new Conexion.SqlServer();

            string sql = "select folio,idClienteCRM,fecha_registro from movimiento_almacen where enviadoCRM=0";

            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);
            List<VentaPendiente> vs = new List<VentaPendiente>();

            while (dr.Read())
            {
                VentaPendiente ven = new VentaPendiente();
                ven.folio = dr[0].ToString();
                ven.idCliente = Convert.ToInt32(dr[1].ToString());
                ven.fecha = Convert.ToDateTime(dr[2].ToString());

                vs.Add(ven);

            }
            bd.Cerrar();


            _ = enviarDatosCRMAsync(iVenta, vs);

        }




        private async Task enviarDatosCRMAsync(IVenta iVenta, List<VentaPendiente> listaFolio)
        {

            try
            {



                foreach (VentaPendiente item in listaFolio)
                {


                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("user", "ACVprogrammer");
                    client.DefaultRequestHeaders.Add("pass", "V=.a{Xf}e0CR");
                    var ListDetalleVenta = new List<DetalleVenta>();
                    Conexion.SqlServer bd = new Conexion.SqlServer();

                    string sql = "select clave,cantidad,um.descripcion from movimiento_almacen_detalle mad inner join movimiento_almacen ma on mad.id_movimiento_almacen=ma.id_movimiento_almacen inner join unidad_medida um on mad.id_unidad_medida=um.id_unidad_medida inner join articulo art on mad.id_articulo=art.id_articulo where mad.importe!=0 and ma.folio= '" + item.folio + "'";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {

                        ListDetalleVenta.Add(new DetalleVenta
                        {
                            CveArt = dr[0].ToString(),
                            Cantidad = Convert.ToDouble(dr[1].ToString()),
                            Unidad = dr[2].ToString()
                        });



                    }
                    bd.Cerrar();

                    var datosCliente = new DatosCliente
                    {
                        IdCliente = item.idCliente,
                        CveSuc = Convert.ToInt32(Sesion.usuario.cveSucursal),
                        Folio = item.folio,
                        FechaCompra = item.fecha,
                        DetalleVentas = ListDetalleVenta.ToArray()
                    };
                    //string rutaAPI = "https://abarrotescasavargas.mx/authorizations/backend/ventaspost.php";
                    string rutaAPI = "https://abarrotescasavargas.mx/authorizations/backend/ventaspost.php";
                    var content = new StringContent(JsonConvert.SerializeObject(datosCliente), Encoding.UTF8, "application/json");
                    try
                    {
                        var response = await client.PostAsync(rutaAPI, content);
                        response.EnsureSuccessStatusCode();
                        var responseText = await response.Content.ReadAsStringAsync();


                        RespAgregar re = Newtonsoft.Json.JsonConvert.DeserializeObject<RespAgregar>(responseText);


                        if (re != null && re.status)
                        {

                            iVenta.ActualizarEstatusVenta(item.folio);
                        }


                    }
                    catch (HttpRequestException ex)
                    {
                        Console.WriteLine($"Error al realizar la solicitud HTTP: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error inesperado: {ex.Message}");
                    }







                }

            }
            catch (Exception)
            {
                MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void aCTIVARNUEVOSPRECIOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

                // bd.Conectar();

                string sql = "delete from articulo_precio where no_orden not in(1,3)";
                // bd.Command(sql);


                // //bd.Command(sql);
                // //bd.Transaccion(sql);

                // bd.Commit();


                // bd.Cerrar();


                Conexion.SqlServer bd = new Conexion.SqlServer();




                //string sql = "Insert into FacturasPorCancelar values(" + id_cons + ",getdate(),NULL,0)";



                bd.Conectar();


                bd.Command(sql);
                int id = bd.Transaccion(sql);

                bd.Commit();

                bd.Cerrar();







                try
                {
                    string sqlL = "update articulo_precio set cantidad=3 where no_orden=3";


                    Conexion.SqlServer bdD = new Conexion.SqlServer();




                    bdD.Conectar();


                    bdD.Command(sqlL);
                    int idD = bdD.Transaccion(sqlL);

                    bdD.Commit();

                    bdD.Cerrar();


                    MessageBox.Show("PROCESO TERMINADO", "PROCESO TERMINADO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void pruebaCartaPorteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //WFListaTransfer bt = new WFListaTransfer();

            //bt.StartPosition = FormStartPosition.CenterScreen;
            //bt.ShowDialog();
            //CartaPorte cp= new CartaPorte();
            //cp.GenerarCartaPorte();
        }

        private void tIEMPOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //RecargasS objRec = new RecargasS(null);
            //// objRec.autenticateAPI();
            // objRec.ObtenerProductos();
            ////objRec.realizarRecarga();
            ///

            PagosServicio objPago = new PagosServicio(null);

            objPago.ObtenerProductos();
        }

        private void recargasTestToolStripMenuItem_Click(object sender, EventArgs e)
        {


            WFRecargasNuevo bt = new WFRecargasNuevo();

            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void reporteCartaPorteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReporteCartaPorte rf = new ReporteCartaPorte();
            rf.StartPosition = FormStartPosition.CenterScreen;
            rf.ShowDialog();
        }

        private void cartaPorteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WFListaTransfer bt = new WFListaTransfer();

            bt.StartPosition = FormStartPosition.CenterScreen;
            bt.ShowDialog();
        }

        private void promocionesClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //PromocionesClientes pc = new PromocionesClientes();

            //pc.StartPosition = FormStartPosition.CenterScreen;
            //pc.ShowDialog();
        }

        private void clientesCRMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DatosClientes pc = new DatosClientes();
            pc.StartPosition = FormStartPosition.CenterScreen;
            pc.ShowDialog();
        }
    }



    public class VentaPendiente
    {
        public string folio { get; set; }
        public int idCliente { get; set; }
        public DateTime fecha { get; set; }

    }


}