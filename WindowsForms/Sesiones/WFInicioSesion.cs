using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Negocio.Sesiones;
using Core.Interfaces.Logger;
using WindowsForms.Catalogo;
using System.Configuration;
using WindowsForms.PuntoDeVenta;
using Repositorio.Autorizaciones;
using Repositorio.Repositorio;
using Core.Auxiliares;
using Repositorio.Auxiliares;
using Core.Interfaces.Permisos;
using Core.Interfaces.Configuraciones;
using DPUruNet;

namespace WindowsForms.Sesiones
{
    public partial class WFInicioSesion : Form
    {
        IUsuario iUsuario;
        ISucursal iSucursal;
        IPerfilRepositorio iPerfil;
        ICajaRepositorio iCaja;
        IDetectorHuella detector;
        IVariablesConfiguracion iVConf;
        IUsuarioHuella iUHuella;
        private Usuario u;
        private UsuarioHuella uh;
        int idSucCaja = 0;
        int noCaja    = 0;
        bool usoHuella = true;

        public WFInicioSesion(IUsuario _iUsuario, ISucursal _iSucursal, IPerfilRepositorio _iPerfil, ICajaRepositorio _iCaja, IUsuarioHuella _iUHuella, IVariablesConfiguracion _iVConf)
        {
            InitializeComponent();

            iUsuario               = _iUsuario;
            iSucursal              = _iSucursal;
            iPerfil                = _iPerfil;
            iCaja                  = _iCaja;
            iVConf                 = _iVConf;
            iUHuella               = _iUHuella;
            Sesion.usuario.idCaja  = 0;
            //Sesion.usuario.caja  = nombreCaja;
            string rutaArchivoConf = ValidadorArchivoConf.obtenerRutaArchivoConf();

            if (System.IO.File.Exists(rutaArchivoConf))
            {
                string[] lines = System.IO.File.ReadAllLines(rutaArchivoConf);
                Int32.TryParse(lines[4], out noCaja);
            }

            lblContrasena.Visible = false;
            tbContrasena.Visible  = false;
            lblEscanear.Visible   = false;
            btnIniciar.Visible    = false;
        }

        private void btnCerrrarClick(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIniciarClick(object sender, EventArgs e)
        {
            usoHuella = false;
            checarSesion();
            //inicioSesion();
        }

        private void formKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                this.Close();
            }

            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                limpiar();
            }
        }

        private void limpiar()
        {
            tbUsuario.Text        = "";
            tbContrasena.Text     = "";
            lblEscanear.Visible   = false;
            btnIniciar.Visible    = false;
            lblContrasena.Visible = false;
            tbContrasena.Visible  = false;
            btnIniciar.Visible    = false;

            tbUsuario.Focus();
            detector.detenerEscuchar();
            detector.Dispose();
        }

        private void verificarTextoAlfanumerico(object sender, KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void campoKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (((TextBox)sender).Name == "tbUsuario")
                {
                    buscarUsuario();
                }
                else
                {
                    usoHuella = false;
                    checarSesion();
                }
            }
        }

        public static int obtenerIdSucursal()
        {
            int id_sucursal = 0;
            string file     = @"C:\Sinfonia\config_pv.snf";

            if (System.IO.File.Exists(file))
            {
                string[] lines = System.IO.File.ReadAllLines(file);
                id_sucursal    = Convert.ToInt32(lines[6]);
            }

            return id_sucursal;
        }

        private void buscarUsuario()
        {
	        if (!string.IsNullOrEmpty(tbUsuario.Text))
            {
                Result<Usuario> resU = iUsuario.consultarPorClave(tbUsuario.Text);

                if (resU.isSuccess())
                {
                    bool conHuella = false;
                    bool limpiar   = false;

                    u = resU.getResult();

                    Result<VariableConfiguracion> resVC = iVConf.obtenerVariableSN( "ESCANER_ACTIVO");

                    if (resVC.isSuccess())
                    {
                        if (resVC.getResult().valor == "true")
                        {
                            Result<UsuarioHuella> resUH = iUHuella.obtenerHuella(u.idUsuario);
                            if (resUH.isSuccess())
                            {
                                uh = resUH.getResult();

                                if (uh.activa)
                                {
                                    detector.detenerEscuchar();
                                    detector.Dispose();
                                    
                                    Result<EsquemaEstadoDetectorHuella> res = detector.intentarAbrir();

                                    if (res.isSuccess())
                                    {
                                        detector.empezarEscuchar(true);
                                        detector.enCapturaInfoDedo += new EventHandler<CapturaDedoArgsEvento>(huellaCapturada);
                                        CheckForIllegalCrossThreadCalls = false;
                                        conHuella = true;
                                    }
                                    else
                                    {
                                        MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(Errores.HUELLA_DESACTIVADA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                resVC = iVConf.obtenerVariableSN(Sesion.usuario.idSucursal, "HUELLA_OBLIGATORIA");

                                if (resVC.isSuccess())
                                {
                                    if (resVC.getResult().valor == "true")
                                    {
                                        limpiar = true;
                                        MessageBox.Show(Errores.HUELLA_OBLIGATORIA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }
                    }

                    if (limpiar)
                    {
                        this.limpiar();
                    }
                    else
                    {
                        camposHuella(conHuella);
                    }
                }
                else
                {
                    limpiar();
                }
            }
        }

        private void checarSesion()
        {
            Result<int> resIdUsuario = iUsuario.inicioSesion(tbUsuario.Text, tbContrasena.Text);

            if (resIdUsuario.isSuccess())
            {
                int idUsuario = resIdUsuario.getResult();

                if (idUsuario > 0 || idUsuario == -1)
                {
                    if (cajaValida(idUsuario))
                    {
                        if (checarCaja())
                        {

                            if (CambiarContrasena(idUsuario))
                            {

                                Result<Tuple<int, int>> resultInicioSesion;
                                resultInicioSesion = iUsuario.checarInicioSesionForm(tbUsuario.Text, tbContrasena.Text, Sesion.usuario.idCaja);

                                if (resultInicioSesion.getResult().Item2 == 0)
                                {
                                    inicioSesion();
                                }
                                else
                                {
                                    buscarUsuario(idUsuario);
                                    WFSesionNueva sn = new WFSesionNueva(tbUsuario.Text, tbContrasena.Text, Sesion.usuario.idCaja, iUsuario, iCaja, iSucursal, iPerfil);
                                    sn.StartPosition = FormStartPosition.CenterScreen;
                                    this.Hide();
                                    sn.ShowDialog();
                                    this.Close();
                                }
                            }
                            else
                            {
                                WFCambiarContrasena ccon = new WFCambiarContrasena(iUsuario, idUsuario);

                                ccon.StartPosition = FormStartPosition.CenterScreen;
                                this.Hide();
                                ccon.ShowDialog();
                                this.Close();
                                
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o Contraseña invalidos", "Error", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Error al Iniciar sesión.", "Error", MessageBoxButtons.OK);
            }
        }

        private bool CambiarContrasena(int idUsuario)
        {
            bool valida = true;

            Result<bool>  resultInicioSesion = iUsuario.validarCambioContrasena(idUsuario);

            if (resultInicioSesion.isSuccess())
            {

                valida = resultInicioSesion.getResult();
            }

            return valida;
        }

        private void inicioSesion()
        {
            Result<int> resultInicioSesion;
            resultInicioSesion = iUsuario.inicioSesionForm(tbUsuario.Text, tbContrasena.Text, Sesion.usuario.idCaja);
            int idUsuario;

            if (resultInicioSesion.isSuccess())
            {
                idUsuario = resultInicioSesion.getResult();

                if (idUsuario > 0 || idUsuario==-1)
                {
                    buscarUsuarioInicioSesion(idUsuario);
                }
                else
                {
                    MessageBox.Show("Usuario o Contraseña invalidos", "Error", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Error al Iniciar sesión.", "Error", MessageBoxButtons.OK);
            }
        }

        public void buscarUsuarioInicioSesion(int id)
        {
            Result<Usuario> resultUsuario;
            Result<Sucursal> resultSucursal;
            Result<Perfil> resultPerfil;
            Usuario usuario;
            Sucursal sucursal;
            Perfil perfil;

            resultUsuario = iUsuario.consultarPorId(id);

            if (resultUsuario.isSuccess())
            {
                usuario        = resultUsuario.getResult();
                resultSucursal = iSucursal.consultarPorId(usuario.idSucursal);

                if (resultSucursal.isSuccess())
                {
                    sucursal     = resultSucursal.getResult();
                    resultPerfil = iPerfil.consultarPerfilPorID(usuario.idPerfil);

                    if (resultPerfil.isSuccess())
                    {
                        perfil = resultPerfil.getResult();
                        RNSesion.iniciarSesion(usuario, sucursal, perfil);
                        int idUsuario = Sesion.usuario.idUsuario;
                        this.Visible  = false;
                        Caja c        = ControladorPuntoVenta.validacionesCaja(iCaja, Sesion.usuario.idCaja);
                        WFMenu menu   = new WFMenu(c, new DAOAutorizacion(), new DAOUsuario());
                        menu.ShowDialog();
                        this.Close();
                        //MessageBox.Show(Sesion.usuario.nombreUsuario + " " + Sesion.usuario.idPerfil);
                    }
                }
            }
            else
            {
                MessageBox.Show("Error al consultar usuario.", "Error", MessageBoxButtons.OK);
            }
        }

        public bool cajaValida(int idUsuario)
        {
            Result<Usuario> resultUsuario;
            resultUsuario = iUsuario.consultarPorId(idUsuario);

            if (resultUsuario.isSuccess())
            {
                Result<Caja> resCaja = iCaja.consultarPorNoCaja(noCaja, resultUsuario.getResult().idSucursal);

                if (resCaja.isSuccess())
                {
                    Caja c                = resCaja.getResult();
                    Sesion.usuario.idCaja = c.idCaja;
                    Sesion.usuario.caja   = c.nombre;
                    Sesion.usuario.noCaja = c.noCaja;
                    return true;
                }
                else
                {
                    if (resCaja.getError()._message == Errores.CAJA_REPETIDA)
                    {
                        MessageBox.Show(Errores.CAJA_REPETIDA.Replace(":noCaja", noCaja.ToString()), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.CAJA_INVALIDA_INICIO_SESION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public bool checarCaja()
        {
            Result<Caja> res = iCaja.consultarPorId(Sesion.usuario.idCaja);

            if (res.isSuccess())
            {
                Caja c = res.getResult();

                if (c.activo)
                {
                    Sesion.usuario.idTipoCaja = c.idTipoCaja;
                    return true;
                }
                else
                {
                    MessageBox.Show("Caja inactiva", "Error", MessageBoxButtons.OK);
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Caja inactiva", "Error", MessageBoxButtons.OK);
                return false;
            }
        }

        public void buscarUsuario(int id)
        {
            Result<Usuario> resultUsuario;
            Result<Sucursal> resultSucursal;
            Result<Perfil> resultPerfil;
            Usuario usuario;
            Sucursal sucursal;
            Perfil perfil;

            resultUsuario = iUsuario.consultarPorId(id);

            if (resultUsuario.isSuccess())
            {
                usuario        = resultUsuario.getResult();
                resultSucursal = iSucursal.consultarPorId(usuario.idSucursal);

                if (resultSucursal.isSuccess())
                {
                    sucursal     = resultSucursal.getResult();
                    resultPerfil = iPerfil.consultarPerfilPorID(usuario.idPerfil);

                    if (resultPerfil.isSuccess())
                    {
                        perfil = resultPerfil.getResult();
                        RNSesion.iniciarSesion(usuario, sucursal, perfil);
                        int idUsuario = Sesion.usuario.idUsuario;
                        //MessageBox.Show(Sesion.usuario.nombreUsuario + " " + Sesion.usuario.idPerfil);
                    }
                }
            }
            else
            {
                MessageBox.Show("Error al consultar usuario.", "Error", MessageBoxButtons.OK);
            }
        }

        public int obtenerNoCaja()
        {
            return noCaja;
        }

        private void huellaCapturada(object sender, EventArgs e)
        {
            CapturaDedoArgsEvento cde = e as CapturaDedoArgsEvento;

            if (cde.Resultado == EsquemaCapturaResultado.SUCCESS)
            {
                Fmd fmdIndice      = Fmd.DeserializeXml(uh.huella);
                List<Fmd> _listFMD = new List<Fmd>();

                _listFMD.Add(fmdIndice);

                int DPFJ_PROBABILITY_ONE = 0x7fffffff;

                // See the SDK documentation for an explanation on threshold scores.
                int thresholdScore = DPFJ_PROBABILITY_ONE * 1 / 100000;

                Fmd huella = detector.obtenerHuellaInscrita();

                IdentifyResult identifyResult = Comparison.Identify(huella, 0, _listFMD, thresholdScore, 1);

                bool isIdentify = identifyResult.Indexes.Length >= 1;

                if (isIdentify)
                {
                    detector.detenerEscuchar();
                    detector.Dispose();

                    tbContrasena.Text = u.contrasena;
                    usoHuella = true;
                    checarSesion();
                    
                }
                else
                {
                    MessageBox.Show(Errores.USUARIO_NO_REGISTRADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                limpiar();
                MessageBox.Show(Errores.DETECTOR_ERROR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void camposHuella(bool conHuella)
        {
            if (conHuella)
            {
                lblEscanear.Visible   = true;
                btnIniciar.Visible    = false;
                lblContrasena.Visible = false;
                tbContrasena.Visible  = false;
            }
            else
            {
                lblContrasena.Visible = true;
                tbContrasena.Visible  = true;
                btnIniciar.Visible    = true;
                lblEscanear.Visible   = false;
                tbContrasena.Focus();
            }
        }

        private void WFInicioSesion_Load(object sender, EventArgs e)
        {
            detector  = new DetectorHuella();
            var bmp   = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon = Icon.FromHandle(bmp.GetHicon());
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
    }
}