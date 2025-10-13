using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Core.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFDatosClienteConcurso : Form,IMensajesEnPuntoVenta
    {
        public WFDatosClienteConcurso()
        {
            InitializeComponent();
        }

        public WFDatosClienteConcurso(bool esAgregarCliente)
        {
            InitializeComponent();
        }

        public IMensajesEnPuntoVenta contrato { get; set; }

        //private void WFDatosClienteConcurso_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Escape)
        //    {
        //        this.Close();
        //    }
        //    else if (e.Control && e.KeyCode == Keys.G)
        //    {
        //        //Aceptar
        //    }
        //}


        //public void verificar()
        //{
        //    bool existe = false;
        //    bool valido = false;
        //    string telefono = "";

        //    string id_tarjeta = "";

        //    telefono = txtTelefono.Text;



        //    if (telefono.Length != 10)
        //    {
        //        MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

        //        txtTelefono.Focus();
        //        valido = false;
        //    }
        //    else
        //    {
        //        valido = true;
        //    }

        //    if (valido)
        //    {
        //        CodigoRespuesta3 cr = enviarTicketConcurso(telefono);
        //        if (cr != null && cr.status)
        //            //VariablesGlobales.idClienteCRM = cr.id;

        //            contrato.Ejecutar2(cr, telefono);
        //        this.Close();
        //    }
        //}


        private void button1_Click(object sender, EventArgs e)
        {

            //verificar();


            registrarCliente(txtTelefono.Text);


            
            //else
            //{
            //    contrato.Ejecutar("");
            //    this.Close();
            //}

            //if (!existe && valido)
            //{
            //    CodigoRespuesta cr = enviarTicketConcurso(telefono);

            //    if (cr.success)
            //    {
            //        MessageBox.Show("Se registro correctamente al cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        this.Close();
            //    }
            //    else
            //    {
            //        MessageBox.Show("No se registro al cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        this.Close();
            //    }
            //}
        }

        private void registrarCliente(string telefono)
        {

            ClienteJardines cli = new ClienteJardines();

            cli.nombreCliente = txtTelefono.Text;
            cli.telefono = txtNombre.Text;
           
                contrato.EjecutarCliente(cli);
            
        }

        //private CodigoRespuesta3 enviarRegistro()
        //{
        //    CodigoRespuesta3 cr = null;
        //    try
        //    {
        //        string nombre=txtNombre.Text;
        //        string apPaterno=txtPaterno.Text;
        //        string materno=txtMaterno.Text;
        //        string genero = cmbGenero.Text;
        //        string telefono=txtTelefono.Text;
        //        string cp=txtCP.Text;
        //        //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

        //        //DateTime fecha = Convert.ToDateTime(fechaTicket);

        //        string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
        //        string region = obtenerRegion(cveSucursal);
        //        //int saldo = iNoIntentos > 0 ? 0 : 1;

        //        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        //string pass = "V=.a{Xf}e0CR";
        //        //string type = "gasto";
        //        string codigo = "nombre=" + nombre + "&aPaterno=" + apPaterno + "&aMaterno=" + materno + "&genero=" + genero + "&telefono=" + telefono +"&codigoPostal=" + cp ;
        //        byte[] postBytes = Encoding.ASCII.GetBytes(codigo);


        //        HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/registro.php");
        //        webRequest.Headers.Add("user", "ACVprogrammer");
        //        webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
        //        webRequest.Method = "POST";
        //        webRequest.ContentType = "application/x-www-form-urlencoded";
        //        webRequest.ContentLength = postBytes.Length;
        //        Stream requestStream = webRequest.GetRequestStream();

        //        requestStream.Write(postBytes, 0, postBytes.Length);
        //        requestStream.Close();

        //        HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
        //        Stream responseDataStream = webResponse.GetResponseStream();
        //        StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
        //        DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
        //        cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

        //        readerResponseDataStream.Close();
        //        webResponse.Close();

        //        return cr;
        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //    return cr;
        //}

        //private CodigoRespuesta3 enviarTicketConcurso(string sTelefono)
        //{
        //    CodigoRespuesta3 cr = null;
        //    try
        //    {
        //        //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

        //        //DateTime fecha = Convert.ToDateTime(fechaTicket);

        //        string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
        //        string region = obtenerRegion(cveSucursal);
        //        //int saldo = iNoIntentos > 0 ? 0 : 1;

        //        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        string pass = "V=.a{Xf}e0CR";
        //        string type = "gasto";
        //        string codigo = "opcion=1" + "&region=" + region + "&telefono=" + sTelefono;
        //        byte[] postBytes = Encoding.ASCII.GetBytes(codigo);


        //        HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
        //        webRequest.Headers.Add("user", "ACVprogrammer");
        //        webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
        //        webRequest.Method = "POST";
        //        webRequest.ContentType = "application/x-www-form-urlencoded";
        //        webRequest.ContentLength = postBytes.Length;
        //        Stream requestStream = webRequest.GetRequestStream();

        //        requestStream.Write(postBytes, 0, postBytes.Length);
        //        requestStream.Close();

        //        HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
        //        Stream responseDataStream = webResponse.GetResponseStream();
        //        StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
        //        DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
        //         cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

        //        readerResponseDataStream.Close();
        //        webResponse.Close();

        //        return cr;
        //    }
        //    catch (Exception ex)
        //    {

                
        //    }
        //    return cr;
        //}

        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajeMB(string mensaje)
        {
            throw new NotImplementedException();
        }

        public void mostrarMensajeError(Error error)
        {
            throw new NotImplementedException();
        }

        public bool mostrarMensajeRespuesta(string titulo, string mensaje)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar(CodigoRespuesta3 texto,string telefono)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar2(CodigoRespuesta3 texto, string telefono)
        {
            throw new NotImplementedException();
        }

        public void Ejecutar3(CodigoRespuesta3 texto, string telefono)
        {
            throw new NotImplementedException();
        }

        public void EjecutarCliente(ClienteJardines texto)
        {
            throw new NotImplementedException();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void WFDatosClienteConcurso_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {

                DialogResult dRes = MessageBox.Show("¿Desea Cerrar el registro?, El cliente tendrá que colocar sus datos en el boleto", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }

                
            }
            //else if (e.Control && e.KeyCode == Keys.G)
            //{
            //    //Aceptar
            //}

            if (e.KeyCode == Keys.Enter)
            {
                string telefono = String.Empty;
                telefono=txtTelefono.Text;

                if (telefono.Length == 10)
                {
                    registrarCliente(telefono);
                }
                else
                {
                    MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                
            }
        }

        //private void verificarCliente(string sTelefono)
        //{
        //    CodigoRespuesta3 cr = verificarClienteRegistrado(sTelefono);
        //    if (cr != null && cr.status)
        //    {
        //        //VariablesGlobales.idClienteCRM = cr.id;

        //        contrato.Ejecutar2(cr, sTelefono);
        //        this.Close();
        //    }

        //    else
        //    {
        //        MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //        desbloquearCampos();
        //    }
        //}

        //private void desbloquearCampos()
        //{
        //    lblNombre.Enabled = true;
        //    txtNombre.Enabled = true;
        //    lblpaterno.Enabled = true;
        //    txtPaterno.Enabled = true;
        //    lblMaterno.Enabled = true;
        //    txtMaterno.Enabled = true;
        //    lblGenero.Enabled = true;
        //    cmbGenero.Enabled = true;
        //    lblCP.Enabled = true;
        //    txtCP.Enabled = true;
        //    btnAceptar.Enabled = true;
        //}

        //private CodigoRespuesta3 verificarClienteRegistrado(string sTelefono)
        //{
        //    CodigoRespuesta3 cr = null;
        //    try
        //    {
        //        //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

        //        //DateTime fecha = Convert.ToDateTime(fechaTicket);

        //        string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
        //        string region = obtenerRegion(cveSucursal);
        //        //int saldo = iNoIntentos > 0 ? 0 : 1;

        //        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        string pass = "V=.a{Xf}e0CR";
        //        string type = "gasto";
        //        string codigo = "telefono=" + sTelefono;
        //        byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

        //        //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
        //        //webRequest.Method = "POST";
        //        //webRequest.ContentType = "application/x-www-form-urlencoded";
        //        //webRequest.ContentLength = postBytes.Length;
        //        //Stream requestStream = webRequest.GetRequestStream();



        //        HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/preregistro.php");
        //        webRequest.Headers.Add("user", "ACVprogrammer");
        //        webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
        //        webRequest.Method = "POST";
        //        webRequest.ContentType = "application/x-www-form-urlencoded";
        //        webRequest.ContentLength = postBytes.Length;
        //        Stream requestStream = webRequest.GetRequestStream();

        //        requestStream.Write(postBytes, 0, postBytes.Length);
        //        requestStream.Close();

        //        HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
        //        Stream responseDataStream = webResponse.GetResponseStream();
        //        StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
        //        DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
        //        cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

        //        readerResponseDataStream.Close();
        //        webResponse.Close();

        //        return cr;
        //    }
        //    catch (Exception ex)
        //    {


        //    }
        //    return cr;
        //}

        //private string obtenerRegion(string cveSucursal)
        //{
        //    string region = "";
        //    switch (cveSucursal)
        //    {

        //        case "41":
        //        case "02":
        //        case "50":
        //        case "22":
        //        case "13":
        //        case "11":
        //        case "34":
        //        case "36":
        //        case "06":
        //        case "19":
        //        case "12":
        //        case "07":
        //        case "05":
        //        case "08":
        //        case "37":
        //        case "16":
        //        case "42":
        //        case "03":
        //        case "38":
        //        case "09":
        //        case "29":
        //        case "01":
        //        case "10":
        //            region = "Norte-Oriente";
        //            break;

        //        case "31":
        //        case "18":
        //        case "46":
        //        case "44":
        //        case "45":
        //        case "43":
        //        case "32":
        //        case "17":
        //        case "24":
        //        case "47":
        //        case "51":
        //        case "28":
        //            region = "Hidalgo";

        //            break;

        //        case "27":
        //        case "21":
        //        case "26":
        //        case "48":
        //        case "23":
        //        case "40":
        //        case "35":
        //        case "52":
        //        case "49":

        //            region = "Puebla-Tlaxcala";

        //            break;




        //    }


        //    return region;
        //}


    }


}
