using Core.Auxiliares;
using Core.Interfaces.Autorizaciones;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Permisos;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using DPUruNet;
using Repositorio.Auxiliares;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Autorizaciones
{
    public partial class WFSolicitarAutorizacion : Form
    {

        public delegate void delegadoDarAutorizacion(Result<Autorizacion> autorizacion);
        public event delegadoDarAutorizacion autorizacionDada;

        IUsuario iUsuario;
        IAutorizacion iAutorizacion;
        IUsuarioHuella iUHuella;
        EsquemaModulos modulo;
        EsquemaPermisos permiso;
        IDetectorHuella detector;
        IVariablesConfiguracion iVConf;

        private Usuario u;
        private UsuarioHuella uh;

        public WFSolicitarAutorizacion(IUsuario _iUsuario, IAutorizacion _iAutorizacion, EsquemaModulos _modulo, EsquemaPermisos _permiso, IUsuarioHuella _iUHuella, IVariablesConfiguracion _iVConf)
        {
            InitializeComponent();

            iUsuario = _iUsuario;
            iAutorizacion = _iAutorizacion;
            iUHuella = _iUHuella;
            modulo = _modulo;
            permiso = _permiso;
            iVConf = _iVConf;

            lblContrasena.Visible = false;
            tbContrasena.Visible = false;
            lblEscanear.Visible = false;
            btnAutorizar.Visible = false;
        }

        private void buscar()
        {
            int idUsuario;

            Usuario usuario;
            Result<Usuario> resultUsuario;

            Result<int> resultIniSesion = iUsuario.inicioSesion(tbClave.Text, tbContrasena.Text);


            if (resultIniSesion.isSuccess())
            {
                idUsuario = resultIniSesion.getResult();
                if (idUsuario > 0)
                {
                    resultUsuario = iUsuario.consultarPorId(idUsuario);
                    if (resultUsuario.isSuccess())
                    {
                        usuario = resultUsuario.getResult();
                        autorizacionDada(new Result<Autorizacion>(new Autorizacion(false, false, "", usuario.idUsuario, usuario.idPerfil, false), null));
                        this.Close();
                    }
                }
                else
                {
                    autorizacionDada(new Result<Autorizacion>(new Autorizacion(false, false, "", 0, 0, false), null));
                }
            }
            else
            {
                autorizacionDada(new Result<Autorizacion>(null, resultIniSesion.getError()));
                this.Close();
            }
        }

        private void buscarUsuario()
        {
            if (!string.IsNullOrEmpty(tbClave.Text))
            {
                Result<Usuario> resU = iUsuario.consultarPorClave(tbClave.Text);
                if (resU.isSuccess())
                {
                    bool conHuella = false;
                    bool limpiar = false;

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
                                resVC = iVConf.obtenerVariableSN("HUELLA_OBLIGATORIA");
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

                    if (limpiar) { this.limpiar(); }
                    else { camposHuella(conHuella); }
                }
                else
                {
                    limpiar();
                }
            }
        }

        private void limpiar()
        {
            detector.detenerEscuchar();
            detector.Dispose();

            lblEscanear.Visible = false;
            btnAutorizar.Visible = false;
            lblContrasena.Visible = false;
            tbContrasena.Visible = false;
            btnAutorizar.Visible = false;

            tbClave.Text = "";
            tbClave.Select();
        }

        private void camposHuella(bool conHuella)
        {
            if (conHuella)
            {
                lblEscanear.Visible = true;
                btnCancelar.Focus();
                btnAutorizar.Visible = false;
                lblContrasena.Visible = false;
                tbContrasena.Visible = false;
            }
            else
            {
                lblContrasena.Visible = true;
                tbContrasena.Visible = true;
                btnAutorizar.Visible = true;
                tbContrasena.Focus();
                lblEscanear.Visible = false;
            }
        }

        private void huellaCapturada(object sender, EventArgs e)
        {
            Result<Autorizacion> res = new Result<Autorizacion>(new Autorizacion(false, false, "", 0, 0, true), null);

            CapturaDedoArgsEvento cde = e as CapturaDedoArgsEvento;
            if (cde.Resultado == EsquemaCapturaResultado.SUCCESS)
            {
                Fmd fmdIndice = Fmd.DeserializeXml(uh.huella);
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
                    this.Enabled = false;
                    res = new Result<Autorizacion>(new Autorizacion(false, false, "", u.idUsuario, u.idPerfil, true), null);
                }

                detector.detenerEscuchar();
                detector.Dispose();
                autorizacionDada(res);
                this.Close();
            }
            else
            {
                limpiar();
                MessageBox.Show(Errores.DETECTOR_ERROR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            buscar();
        }

        private void btnCancelarClick(object sender, EventArgs e)
        {
            cancelar();
        }

        private void accionAtajos(object sender, KeyEventArgs e) {
            if (e.KeyValue == 27) {
                cancelar();
            }
        }
        private void busquedaEnter(object sender, KeyEventArgs e) {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                if (((TextBox)sender).Name == "tbClave")
                    buscarUsuario();
                else
                    buscar();
            }
        }

        private void cancelar()
        {
            detector.detenerEscuchar();
            detector.Dispose();
            autorizacionDada(new Result<Autorizacion>(new Autorizacion(false, false, "", -1, -1, false), null));
            this.Close();
        }

        private void WFSolicitarAutorizacion_Load(object sender, EventArgs e)
        {
            detector = new DetectorHuella();
        }

        private void WFSolicitarAutorizacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            detector.detenerEscuchar();
            detector.Dispose();
        }
    }
}
