using Core.Interfaces.GeneradorFormatos;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Conexion = Facturacion.Conexion;

namespace WindowsForms.Catalogo
{
    public partial class ReimprimirBanamex : Form
    {
        public ReimprimirBanamex()
        {
            InitializeComponent();
        }

        private string usuario, pass;
        ParametrosBanamex transBanamex;
        IGeneradorFormatos generador;

        private void ReimprimirBanamex_Load(object sender, EventArgs e)
        {

           
                try
                {

                    Conexion.SqlServer bd = new Conexion.SqlServer();

                    string sql = "select usuario,contrasenia,timeoutPOS from banamexConfig";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        usuario = dr[0].ToString();
                        pass = dr[1].ToString();
                        //Banamex.Timeout = Convert.ToInt32(dr[2].ToString());

                        //emisor.Rfc = dr[0].ToString();
                        //emisor.Nombre = dr[1].ToString();
                        //emisor.RegimenFiscal = dr[2].ToString();
                        //emisor.Credencial = dr[3].ToString();
                        //emisor.Contrasena = dr[4].ToString();
                        //emisor.RutaCer = dr[5].ToString();
                        //emisor.RutaKey = dr[6].ToString();
                        //emisor.RutaGuardado = dr[7].ToString();
                        //emisor.PwdKey = dr[8].ToString();
                    }
                    generador = new GenerarPDF();
                    bd.Cerrar();
                }
                catch (Exception)
                {

                    //        throw;
                    //    }



                    //    usuario = "CVARGAS39-01";
                    //    pass = "rojo2012";

                    //    generador =  new GenerarPDF();

                    //    //////bd.Cerrar();
                    //}
                    //catch (Exception)
                    //{
                    MessageBox.Show("No se cargo los datos del emisor", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            

        private void button1_Click(object sender, EventArgs e)
        {
            string trama = "|dcs_form=PRINT|trn_cur_id1=484|trn_orig_id=@seguimiento|trn_usr_id=@usu|trn_password=@pass";



            trama = trama.Replace("@usu", usuario).Replace("@pass", pass).Replace("@seguimiento",textBox1.Text);
           


            string response = StartClient(trama, "127.0.0.1", 11000);

            textBox2.Text = response;

            DialogResult eliminadosRes = MessageBox.Show("¿Quieres reimprimir el Voucher?","Reimprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (eliminadosRes == DialogResult.Yes)
            {

                reimprimirvoucher(response);
            }

            //MessageBox.Show("Revise el mensaje en terminal", "informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void reimprimirvoucher(string response)
        {
            response = response.Replace("|Respuesta=", "").Replace("|dcs_form=T060S000|", "");

            string[] lstRespuesta = response.Split('&');

            if (lstRespuesta.Length > 0)
            {
                if (lstRespuesta[0].Contains("trn_internal_respcode"))
                {
                    string[] res = lstRespuesta[0].Split('=');

                    if (res[1] == "-1")
                    {

                        transBanamex = ObtenerDatosBanamexResponse(lstRespuesta);

                       
                        try
                        {
                            ParametrosBanamex ticket = transBanamex;
                            String domicilio = "";

                            //Result<VariableConfiguracion> res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                            //if (res1.isSuccess())
                            //{
                            //    domicilio = res1.getResult().valor;
                            //}
                            //else
                            //{
                            //    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                            //if (res1.isSuccess())
                            //{
                            //    domicilio = domicilio + " CP " + res1.getResult().valor;
                            //}
                            //else
                            //{
                            //    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //}

                            //ticket.domicilioComercio = domicilio;
                            //ticket.tipoCopia = "COMERCIO";
                            //ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                            ControlImpresion control = new ControlImpresion(ticket, generador);
                            control.ReimprimirTicketBanamex();
                            //ticket.tipoCopia = "CLIENTE";
                            control = new ControlImpresion(ticket, generador);
                            control.ReimprimirTicketBanamex();
                            //List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                            //int idTransaccion = 0;
                            //foreach (ListaIDs id in lst)
                            //{
                            //    idTransaccion = id.id;
                            //}
                            //ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                            //ticket.fechaVencimiento = "";
                            //ticket.ticket = "";
                            //ticket.tienda = "";
                            //iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                        }
                        catch (Exception)
                        {

                            throw;
                        }


                    }

                    else
                    {
                        MessageBox.Show("No se pudo cargar la información de ese Voucher, revise el Numero de seguimiento", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                   


                }

            }
        }

        private ParametrosBanamex ObtenerDatosBanamexResponse(string[] lstRespuesta)
        {
            ParametrosBanamex banamex = new ParametrosBanamex();
            try
            {

                foreach (string item in lstRespuesta)
                {
                    string[] res = item.Split('=');
                    switch (res[0])
                    {
                        case "trn_id":
                            banamex.IdMultipay = res[1];
                            break;
                        case "trn_internal_ter_id":
                            banamex.idTermInter = res[1];
                            break;
                        case "trn_external_mer_id":
                            banamex.numAfiliacion = res[1];
                            break;
                        case "trn_external_ter_id":
                            banamex.idTerminal = res[1];
                            break;
                        case "trn_amount":
                            banamex.Monto = Convert.ToDecimal(res[1]);
                            break;
                        case "trn_qty_pay":
                            banamex.meses = Convert.ToInt32(res[1]);
                            break;
                        case "trn_cashback_amount":
                            banamex.CashbackMonto = res[1] == "" ? 0 : Convert.ToDecimal(res[1]);
                            break;
                        case "trn_auth_code":
                            banamex.NAutorizacion = res[1];
                            break;
                        case "trn_aco_id":
                            banamex.NumTdc = res[1];
                            break;
                        case "trn_pro_name":
                            banamex.IdTarjetaNombre = res[1];
                            break;
                        case "trn_cardholder_name":
                            banamex.NomTdc = res[1];
                            break;
                        case "trn_host_date":
                            banamex.Fecha = res[1];
                            break;
                        case "trn_host_hour":
                            banamex.Hora = res[1];
                            break;
                        case "trn_fechaTrans":
                            banamex.FechaHora = res[1];
                            break;
                        case "trn_input_mode":
                            banamex.modoCobro = Convert.ToInt32(res[1]);
                            break;
                        case "trn_pre_type":
                            banamex.tipoTarjeta = Convert.ToInt32(res[1]);
                            break;
                        case "trn_label":
                            banamex.nombreTipoTarjeta = res[1];
                            break;
                        case "trn_emv_cryptogram":
                            banamex.arqc = res[1];
                            break;
                        case "trn_aprnam":
                            banamex.NombreChipTarjeta = res[1];
                            break;
                        case "trn_fe":
                            banamex.UsoNip = res[1] == "1" ? true : false;
                            break;
                        case "trn_AID":
                            banamex.Aid = res[1];
                            break;
                        case "trn_fii":
                            string a = "";
                            banamex.FII = res[1];
                            break;
                        case "mer_legend1":
                            //string a = "";
                            banamex.dir1 = res[1];
                            break;
                        case "mer_legend2":
                            //string a = "";
                            banamex.dir2 = res[1];
                            break;
                        case "mer_legend3":
                            //string a = "";
                            banamex.dir3 = res[1];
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
    }
}
