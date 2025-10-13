using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Permisos;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using DPUruNet;
using Repositorio.Auxiliares;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Loader;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFConfirmarRetiroMorralla : Form
    {
        List<Caja> cajas;
        IUsuario iUser;
        IDetectorHuella detector;
        IVariablesConfiguracion iVConf;
        IUsuarioHuella iUHuella;
        public delegate void delegadoPermiso(Caja caja);
        public event delegadoPermiso respuestaPermiso;
        public ControlAutorizacionesIU control;
        private Usuario user;
        private UsuarioHuella uh;

        public WFConfirmarRetiroMorralla(List<Caja> cajas, IUsuario iUser, IUsuarioHuella _iUHuella, IVariablesConfiguracion _iVConf)
        {
            InitializeComponent();
            this.cajas = cajas;
            this.iUser = iUser;
            this.iVConf = _iVConf;
            this.iUHuella = _iUHuella;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if(validarCampos()){
                String mensaje = "";
                mensaje += validarUsuarioCaja();
                if (mensaje.Equals(""))
                {
                    mensaje += validarSupervisor();
                }               
                
                if (mensaje.Equals(""))
                {
                    Caja caja = cajas[cbCajas.SelectedIndex - 1];
                    respuestaPermiso(caja);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }           
            }            
        }
        /// <summary>
        /// Obtiene y llena el combo de objetos de la clase caja
        /// </summary>
        private void cargarCajas()
        {
            if (cajas.Count > 0)
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                foreach (var caja in cajas)
                {
                    combo.Add(caja.idCaja, caja.nombre);
                }

                cbCajas.DataSource = new BindingSource(combo, null);
                cbCajas.DisplayMember = "Value";
                cbCajas.ValueMember = "Key";
            }
            else
            {
                MessageBox.Show("Cajas no disponibles");
                respuestaPermiso(null);
                this.Close();
            }
            
        }

        private void WFConfirmarRetiroMorralla_Load(object sender, EventArgs e)
        {
            if (cargarUsuario())
            {
                cargarCajas();
                detector = new DetectorHuella();
                
                Result<VariableConfiguracion> resVC = iVConf.obtenerVariableSN(Sesion.usuario.idSucursal, "ESCANER_ACTIVO");
                if (resVC.isSuccess())
                {
                    if (resVC.getResult().valor == "true")
                    {
                        Result<UsuarioHuella> resUH = iUHuella.obtenerHuella(user.idUsuario);
                        if (resUH.isSuccess())
                        {
                            uh = resUH.getResult();
                            if (uh.activa)
                            {
                                Result<EsquemaEstadoDetectorHuella> res = detector.intentarAbrir();
                                if (res.isSuccess())
                                {
                                    tbCaja.Visible = false;
                                    lblEscanear.Visible = true;

                                    detector.empezarEscuchar(true);
                                    detector.enCapturaInfoDedo += new EventHandler<CapturaDedoArgsEvento>(huellaCapturada);
                                    CheckForIllegalCrossThreadCalls = false;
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
                                    MessageBox.Show(Errores.HUELLA_OBLIGATORIA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    this.Close();
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show(Errores.CARGAR_USUARIO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
        /// <summary>
        /// Valida la seleccion de caja y entrada de texto en el campo contraseña de la caja
        /// </summary>
        /// <returns></returns>
        private bool validarCampos()
        {
            bool valido = true;
            if (cbCajas.SelectedIndex == 0)
            {
                errorConfirmacion.SetError(cbCajas,Errores.ELEGIR_OPCION);
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(tbCaja.Text))
            {
                errorConfirmacion.SetError(tbCaja, Errores.NO_VACIO);
                valido = false;
            }

            return valido;
        }

        private void cbCajas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCajas.SelectedIndex != 0)
            {
                errorConfirmacion.SetError(cbCajas, "");
            }
        }
        /// <summary>
        /// Validacion alfanumerica de texto
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void validarAlfanumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorConfirmacion.SetError(tb, "");
            }
        }
        /// <summary>
        /// Validacion de la contraseña del cajero
        /// </summary>
        /// <returns></returns>
        private String validarUsuarioCaja()
        {
            String resultado = "Clave invalida del cajero.\n";
            
            Result<int> resConsulta = iUser.inicioSesion(user.clave,tbCaja.Text);
            if (resConsulta.isSuccess() && resConsulta.getResult() > 0)
            {
                resultado = "";
            }

            return resultado;
        }
        private bool cargarUsuario()
        {
            Result<Usuario> result = iUser.consultarPorId(Sesion.usuario.idUsuario);
            if (result.isSuccess())
                user = result.getResult();

            return result.isSuccess();
        }
        /// <summary>
        /// Validacion de credenciales del supervisor
        /// </summary>
        /// <returns></returns>
        private String validarSupervisor()
        {
            String mensaje = "Autorización de supervisor invalida.";
            control = new ControlAutorizacionesIU(EsquemaModulos.retiroMorralla, EsquemaPermisos.alta, "Autorización de Retiro de morralla");
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
            {
                if (autorizacion)
                {
                    mensaje = "";
                }
            });
            control.verificaAutorizacion();

            return mensaje;
        }
        private void WFConfirmarRetiroMorralla_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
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
                    detector.detenerEscuchar();
                    detector.Dispose();

                    tbCaja.Text = user.contrasena;

                    string mensaje = validarSupervisor();              
                
                    if (mensaje.Equals(""))
                    {
                        Caja caja = cajas[cbCajas.SelectedIndex - 1];
                        respuestaPermiso(caja);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Errores.USUARIO_NO_REGISTRADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(Errores.DETECTOR_ERROR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void WFConfirmarRetiroMorralla_FormClosing(object sender, FormClosingEventArgs e)
        {
            detector.detenerEscuchar();
            detector.Dispose();
        }
    }
}
