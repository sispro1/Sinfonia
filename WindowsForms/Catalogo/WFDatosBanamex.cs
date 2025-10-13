using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using Repositorio.Configuraciones;
using Repositorio.EnlaceBanco;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFDatosBanamex : Form
    {
        public bool editar;
        public ISucursal iSucursal;
        public ICatalogosEstaticos iCatalogosEstaticos;
        public bool errorCargar;
        IVariablesConfiguracion iVariables;
        List<TerminalConfiguracion> lstTerminal;
        ITransaccionBanco iTB;
        TerminalConfiguracionBanamex terminalBan = null;

        public WFDatosBanamex()
        {

            iTB = new DAOTransaccionBanco();
            InitializeComponent();

        }

        private void cargarAmbientes()
        {



            ITransaccionBanco iTB = new DAOTransaccionBanco();
            IVariablesConfiguracion iVC = new DAOVariableConfiguracion();
            Result<VariableConfiguracion> ambiente = iVC.obtenerVariableSN("AMBIENTE_TERMINAL");

            Result<VariableConfiguracion> conexionTerminal = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "CONEXION_TERMINAL");
            Result<VariableConfiguracion> TerminalConectada = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, "TERMINAL_CONECTADA");



            if (TerminalConectada.isSuccess())
            {
                if (ambiente.isSuccess())
                {

                    switch (TerminalConectada.getResult().valor)
                    {
                        //case "SANTANDER":
                        //    if (conexionTerminal.isSuccess())
                        //    {


                        //    }
                        //    else
                        //    {
                        //        //MessageBox.Show("No se encontró informacion del tipo de conexión que utilizará la terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        //    }

                        //    break;

                        case "BANAMEX":
                            Result<TerminalConfiguracionBanamex> terminal = iTB.consultaTerminalConfiguracionBanamex(Sesion.usuario.idCaja, ambiente.getResult().valor);

                            //if (terminal.isSuccess())
                            //{

                            string trama = "|dcs_form=SHOWCONF";



                            //trama = trama.Replace("@usu", textBox1.Text).Replace("@pass", textBox2.Text);



                            string response = StartClient(trama, "127.0.0.1", 11000);


                            response = response.Replace("|Respuesta=", "").Replace("|dcs_form=SHOWCONF|", "");

                            string[] lstRespuesta = response.Split('&');

                            TerminalConfiguracionBanamex terminalconf = null;
                            if (lstRespuesta.Length > 0)
                            {



                                terminalconf = obtenerObjetoConfiguracion(lstRespuesta);

                            }





                            //setDatosTerminal(terminal.getResult());
                            setDatosTerminal(terminalconf);

                            //await loginTerminalAsync(terminal.getResult().usuario, terminal.getResult().contrasena);

                            //}
                            break;

                        default:
                            MessageBox.Show("No se encontró informacion del tipo de terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                    }


                }
                else
                {
                    //MessageBox.Show("No se encontró informacion del AMBIENTE al que se conectará la terminal, Favor de reportar a Programación", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

            }

            //Result<List<TerminalConfiguracion>> result = iTB.consultaTerminalConfiguracionLista();

            //if (result.isSuccess())
            //{
            //    lstTerminal = result.getResult();
            //    if (lstTerminal.Count > 0)
            //    {
            //        //lstTerminal.Insert(0, new TerminalConfiguracion(0, "-- Seleccione --"));
            //        //cmbAmbiente.DataSource = lstTerminal;
            //        //cmbAmbiente.ValueMember = "idTerminalConfig";
            //        //cmbAmbiente.DisplayMember = "ambiente";
            //        //cmbAmbiente.SelectedValue = 0;
            //        //cmbAmbiente.SelectedIndexChanged += cmbZona_SelectedIndexChanged;
            //    }
            //    errorCargar = false;
            //}
            //else
            //{
            //    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Zonas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    errorCargar = true;
            //}


        }

        private TerminalConfiguracionBanamex obtenerObjetoConfiguracion(string[] lstRespuesta)
        {
            TerminalConfiguracionBanamex banamex = new TerminalConfiguracionBanamex();
            try
            {

                foreach (string item in lstRespuesta)
                {
                    string[] res = item.Split('=');
                    switch (res[0])
                    {
                        //                       case  "":
                        //banamex.idterminalBanamexConfig = res[1];
                        //                            break;
                        //                       case  "":
                        //banamex.idCaja = res[1];
                        //break;
                        //                       case  "":
                        //banamex.ambiente = res[1];
                        //break;
                        case "IP":
                            banamex.Ip = res[1];
                            break;
                        case "PUERTO":
                            banamex.puerto = Convert.ToInt32(res[1]);
                            break;
                        case "TIMEOUT":
                            banamex.timeoutTrans = Convert.ToInt32(res[1]);
                            break;
                        case "LLAVE":
                            banamex.llave = res[1];
                            break;
                        case "NEGOCIO1":
                            banamex.NegocioPesos = res[1];
                            break;
                        case "TERMINAL1":
                            banamex.terminalPesos = res[1];
                            break;
                        case "NEGOCIO2":
                            banamex.NegocioDolares = res[1];
                            break;
                        case "TERMINAL2":
                            banamex.terminalDolares = res[1];
                            break;
                        case "SOCKETIP":
                            banamex.socketIp = res[1];
                            break;
                        case "SOCKETPORT":
                            banamex.socketPort = Convert.ToInt32(res[1]);
                            break;
                        case "HTTP_ADDRESS":
                            banamex.HTTPAddress = res[1];
                            break;
                        case "HTTP_PORT":
                            banamex.HTTPPort = Convert.ToInt32(res[1]);
                            break;
                        case "PUERTOCOM":
                            banamex.PuertoCom = Convert.ToInt32(res[1].Replace("COM", ""));
                            break;
                        case "settingPinpad":
                            banamex.settingPinpad = res[1];
                            break;
                        case "SETTINGPRINTCOPY":
                            banamex.settingPrintCopy = Convert.ToInt32(res[1]);
                            break;

                    }

                }
            }
            catch (Exception ex)
            {
                string error = "";

                error = ex.Message;
            }

            return banamex;
        }

        private void setDatosTerminal(TerminalConfiguracionBanamex terminal)
        {
            terminalBan = terminal;

            //txtAmbiente.Text = terminal.ambiente;
            txtAmbiente.Text = "Produccion";
            //txtNumCaja.Text = terminal.idCaja.ToString();
            txtNumCaja.Text = Sesion.usuario.caja;
            txtPinpad.Text = terminal.settingPinpad;
            txtIPPinpad.Text = terminal.Ip;
            txtCopias.Text = terminal.settingPrintCopy.ToString();
            txtCom.Text = terminal.PuertoCom.ToString();
            txtHttpPort.Text = terminal.HTTPPort.ToString();
            txtHTTPAddress.Text = terminal.HTTPAddress;
            txtSocertPort.Text = terminal.socketPort.ToString();
            txtSocketIp.Text = terminal.socketIp;
            txtTerminalDolares.Text = terminal.terminalDolares==null?"": terminal.terminalDolares.ToString();
            txtNegocioDolares.Text = terminal.NegocioDolares;
            txtterminalPesos.Text = terminal.terminalPesos;
            txtNegocioPesos.Text = terminal.NegocioPesos;
            txtLlave.Text = terminal.llave;
            txtTimeout.Text = terminal.timeoutTrans.ToString();
            txtPuerto.Text = terminal.puerto.ToString();
            txtIp.Text = terminal.Ip;
        }

        private void noEspacio(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }





        void WFDatosBanamex_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                btnLimpiar_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }



        private void limpiar()
        {

            //txtUsuario.Text = "";
            //txtUrlPublicKey.Text = "";
            //cmbAmbiente.SelectedValue = 0;
            ////editar = false;
            //txtUrlCodi.Text = "";
            //btnGuardar.Text = "Guardar";

            ////Quitar los astericos(*) al escribir

            //txtUsuario.PasswordChar = '\0';
            //txtUrlPublicKey.PasswordChar = '\0';

            //txtUsuario.Enabled = true;
            //txtUrlPublicKey.Enabled = true;
            //cmbAmbiente.Enabled = true;
            //txtUrlCodi.Enabled = true;


        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();


            }
        }

        private void obtenerDatosTerminal(ref TerminalConfiguracion terminal)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            TerminalConfiguracionBanamex obj = obtenerDatos();


            string trama = "|dcs_form=UPDATECONF|HOST=@Ip|PORT=@port|TIMEOUT=@timeout|llave=@llave|mer_id=@negocioPesos|ter_id=@terminalPesos|merUSD_id=@negocioDolares|terUSD_id=@terminalDolares|puertoCom=COM@com|socketIp=@socketIp|socketPort=@socketPort|http_address=@httpAsdress|http_port=@httpPort|SETTINGIPPINPAD=@Ip|settingPinpad=@pinpad|SETTINGPRINTCOPY=@copias";



            trama = trama.Replace("@Ip", obj.Ip).Replace("@port", obj.puerto.ToString()).Replace("@timeout", obj.timeoutTrans.ToString()).Replace("@llave", obj.llave).Replace("@negocioPesos", obj.NegocioPesos).Replace("@terminalPesos", obj.terminalPesos).Replace("@negocioDolares", obj.NegocioDolares).Replace("@terminalDolares", obj.terminalDolares).Replace("@com", obj.PuertoCom.ToString()).Replace("@socketIp", obj.Ip).Replace("@socketPort", obj.socketPort.ToString()).Replace("@httpAsdress", obj.HTTPAddress).Replace("@httpPort", obj.HTTPPort.ToString()).Replace("@pinpad", obj.settingPinpad).Replace("@copias", obj.settingPrintCopy.ToString());

            txtTrama.Text = trama;


            string response = StartClient(trama, "127.0.0.1", 11000);

            textBox1.Text = response;


        }


        public static string StartClient(string data, string ipHost, int portHost)
        {
            byte[] bytes = new byte[1024];
            string response = string.Empty;
            data = (data.Length + 4).ToString("0000") + data;
            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(ipHost), portHost);
                Socket sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    sender.Connect(remoteEP);
                    byte[] msg = Encoding.ASCII.GetBytes(data);
                    int bytesSent = sender.Send(msg);
                    int bytesRec = sender.Receive(bytes);
                    response = Encoding.ASCII.GetString(bytes, 0, bytesRec);
                    sender.Shutdown(SocketShutdown.Both);
                    sender.Close();
                    return response;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Unexpected exception : {0}", e.ToString());
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return string.Empty;
            }
        }

        private TerminalConfiguracionBanamex obtenerDatos()
        {
            TerminalConfiguracionBanamex terminal = new TerminalConfiguracionBanamex();
            terminal.ambiente = txtAmbiente.Text;
            terminal.Ip = txtIp.Text;
            terminal.puerto = Convert.ToInt32(txtPuerto.Text);
            terminal.timeoutTrans = Convert.ToInt32(txtTimeout.Text);
            terminal.llave = txtLlave.Text;
            terminal.NegocioPesos = txtNegocioPesos.Text;
            terminal.terminalPesos = txtterminalPesos.Text;
            terminal.NegocioDolares = txtNegocioDolares.Text;
            terminal.terminalDolares = txtTerminalDolares.Text;
            terminal.socketIp = txtSocketIp.Text;
            terminal.socketPort = Convert.ToInt32(txtSocertPort.Text);
            terminal.HTTPAddress = txtHTTPAddress.Text;
            terminal.HTTPPort = Convert.ToInt32(txtHttpPort.Text);
            terminal.PuertoCom = Convert.ToInt32(txtCom.Text);
            terminal.settingPinpad = txtPinpad.Text;
            terminal.settingPrintCopy = Convert.ToInt32(txtCopias.Text);



            return terminal;
        }

        private void guardar()
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        //void cmbZona_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //int idAmbiente = Convert.ToInt32(cmbAmbiente.SelectedValue);
        //TerminalConfiguracion Terminal = (from term in lstTerminal
        //                                  where term.idTerminalConfig == idAmbiente
        //                                  select term).FirstOrDefault();

        //if (Terminal != null)
        //{
        //    txtUsuario.Text = Terminal.usuario;
        //    txtPassword.Text = Terminal.contrasena;
        //    txtURL.Text = Terminal.Url;
        //    txtUrlCodi.Text = Terminal.URL_CODI;
        //    txtUrlLigas.Text = Terminal.URL_Ligas;
        //    txtUrlPublicKey.Text = Terminal.URL_PublicKey;
        //    txtUrlPayback.Text = Terminal.URL_PayBack;

        //}

        //}

        private void WFDatosBanamex_Load(object sender, EventArgs e)
        {
            cargarAmbientes();
        }
    }
}