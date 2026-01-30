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
using System.Data.SqlClient;
using RestSharp;
using System.Text.Json;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFClienteCRM : Form,IMensajesEnPuntoVenta
    {
        bool yaenviado = false;
        string llavero = "";

        bool Guardar = true;
        
        public WFClienteCRM()
        {
            InitializeComponent();
        }

        public WFClienteCRM(bool esAgregarCliente)
        {
            InitializeComponent();
        }

        public WFClienteCRM(string _llavero)
        {
            llavero = _llavero;

            InitializeComponent();

            txtLlavero.Text = llavero;

        }


        public void setLlavero(string _llavero)
        {
            llavero =_llavero;
        }

       public bool validado = false;

        public IMensajesEnPuntoVenta contrato { get; set; }





        public bool verificar()
        {
            bool existe = false;
            bool valido = false;
            string telefono = "";

            string id_tarjeta = "";

            telefono = txtTelefono.Text;



            if (telefono.Length != 10)
            {
                //if (telefono.Length != 6)
                //{
                    MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                    txtTelefono.Focus();
                    valido = false;
                //}
                //else
                //{
                //    valido = true;
                //}
            }
            else
            {
                valido = true;
            }

            if(string.IsNullOrWhiteSpace(txtNombre.Text) || txtNombre.TextLength < 3)
            {
                MessageBox.Show("Debes llenar el campo nombre con sus datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                valido = false;
            }
            if(string.IsNullOrWhiteSpace(txtPaterno.Text) || txtPaterno.TextLength < 3)
            {
                MessageBox.Show("Debes llenar el campo Apellido Paterno con sus datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                valido = false;
            }
            if(string.IsNullOrWhiteSpace(txtMaterno.Text) || txtMaterno.TextLength < 3)            
            {
                MessageBox.Show("Debes llenar el campo Apellido Materno con sus datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                valido = false;
            }

            if (cmbGenero.Text == "")
            {
                MessageBox.Show("Debes llenar el campo Genero con M F", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                valido = false;
            }


            //if (valido)
            //{
            //    CodigoRespuesta3 cr = enviarTicketConcurso(telefono);
            //    if (cr != null && cr.status)
            //        //VariablesGlobales.idClienteCRM = cr.id;

            //        contrato.Ejecutar2(cr, telefono);
            //    this.Close();
            //}

            return valido;
        }



        /*EMPIEZA CLICK*/

        private void button1_Click(object sender, EventArgs e)
        {

            if (Guardar)
            {
                bool valido = verificar();//Sólo valida la longitud del número


                if (valido)
                    registrarCliente(txtTelefono.Text);
            }
            else
            {
                ValidarNumero();
            }



        }

        //private void button1_Click(object sender, EventArgs e)
        //{

        //    bool valido = verificar();


        //    if (valido)
        //        registrarCliente(txtTelefono.Text);




        //}


        /*TERMINA CLICK*/


        private void ValidarNumero()
        {

            string numero=txtVerificacion.Text;
            Conexion.SqlServer bd = new Conexion.SqlServer();



            int contador = 0;


            try
            {
                string sql = "select count(*) from clientesCRM where numeroValidacion="+ numero + " and idClienteCRM=" + VariablesGlobales.idClienteCRM;
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    contador = Convert.ToInt32(dr[0].ToString());
                    


                }

                bd.Cerrar();


                if (contador > 0)
                {


                    try
                    {


                         sql = "update clientesCRM set validado=1 where idClienteCRM="+VariablesGlobales.idClienteCRM;


                         bd = new Conexion.SqlServer();




                        bd.Conectar();


                        bd.Command(sql);
                        int id = bd.Transaccion(sql);

                        bd.Commit();

                        bd.Cerrar();

                        MessageBox.Show("¡Se verificó correctamente el número telefónico!", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        VariablesGlobales.ClienteValidado = true;

                        this.Close();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }

                else
                {
                    MessageBox.Show("El código ingresado es incorrecto, favor de verificarlo", "INCORRECTO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }



            }
            catch (Exception ex)
            {



            }



        }

        private void enviarNumeroVerificacion(int idClienteCRM)
        {
           

            Conexion.SqlServer bd = new Conexion.SqlServer();



            string numeroVerificacion = "";
            string telefono = "";


            try
            {
                string sql = "select numeroValidacion,telefono1 from clientesCRM where idClienteCRM=" + idClienteCRM;
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    numeroVerificacion = dr[0].ToString();
                    telefono += dr[1].ToString();  


                }

                bd.Cerrar();



               bool Seenvio= EnviarNumeroAPI(numeroVerificacion,telefono);
                if (Seenvio)
                {
                    MessageBox.Show("Pidele al cliente que te proporcione el número de verificación que le llego a su teléfono, El mensaje puede tardar  un poco en llegar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                    txtVerificacion.Focus();
                }



            }
            catch (Exception ex)
            {

               

            }

            
        }

        private bool EnviarNumeroAPI(string numeroVerificacion, string telefono)
        {
            //if(!yaenviado)
            //{
                bool seEnvio = false;
                // int numero = 1247;

                //string acount = "ACd09ad985adeb0b606b8a901af3ba38c3";
                //string auth = "QUNkMDlhZDk4NWFkZWIwYjYwNmI4YTkwMWFmM2JhMzhjMzoxOTZhMWI5M2UxN2Y2MmEwZGUxYjY4ZWY3MjU4NTA1Zg==";
                //string from = "+15513653690";

                //var options = new RestClientOptions("https://api.twilio.com")
                //{
                //    MaxTimeout = -1,
                //};
                //var client = new RestClient(options);
                //var request = new RestRequest("/2010-04-01/Accounts/"+acount+"/Messages.json", Method.Post);
                //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                //request.AddHeader("Authorization", "Basic "+auth+"");
                //request.AddParameter("Body", "Tu número de verificación Gana Gana es:" + numeroVerificacion);
                //request.AddParameter("To", "+52 "+telefono+"");
                //request.AddParameter("From", from);
                //RestResponse response = client.Execute(request);
                //Console.WriteLine(response.Content);

                string message = "Numero de verificacion Gana Gana:" + numeroVerificacion + " +info en https://goo.su/lrZQpi";

               // string message = "Tu numero de verificacion Gana Gana es: "+ numeroVerificacion + " revisa el Aviso de privacidad en (https://goo.su/lrZQpi)";
                string tpoa = "SENDER";
                string msisdn = "52"+telefono;

                var options = new RestClientOptions("https://api.labsmobile.com")
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/json/send", Method.Post);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Authorization", "Basic cHJvZ3JhbWFkb3JAY2FzYXZhcmdhcy5jb20ubXg6S2lmWnVCbHliQnFlRVB5S1FIMzdPejM4TGlja3RxdzQ=");
                //var body = @"{" + "\n" +
                //@"  ""message"": ""Test SMS""," + "\n" +
                //@"  ""tpoa"":""SENDER""," + "\n" +
                //@"  ""recipient"": [" + "\n" +
                //@"    {" + "\n" +
                //@"      ""msisdn"": ""5215566204787""" + "\n" +
                //@"    }" + "\n" +
                //@"  ]" + "\n" +
                //@"}" + "\n" +
                //@"";
            

                // Crear el objeto con la estructura del JSON
                var requestBody = new
                {
                    message = message,
                    tpoa = tpoa,
                    recipient = new[]
                    {
                        new { msisdn = msisdn }
                    }
                };

                // Serializar a JSON
                string body = JsonSerializer.Serialize(requestBody);


                request.AddStringBody(body, DataFormat.Json);
                RestResponse response = client.Execute(request);

                if(response != null && response.IsSuccessStatusCode)
                                                {
                    //MessageBox.Show("Pidele al cliente que te proporcione el número de verificación que le llego a su teléfono, El mensaje puede tardar  un poco en llegar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                     seEnvio = true;
                    yaenviado = seEnvio;
                }
                return seEnvio;
            //}
            //return yaenviado;

        }



        /*EMPIEZA REGISTRAR*/
        private void registrarCliente(string telefono)
        {
            CodigoRespuesta3 cr = enviarRegistroLocal(); // enviarRegistro();
            if (cr != null && cr.status)
            {
                VariablesGlobales.idClienteCRM = cr.id;
                VariablesGlobales.numeroCliente = cr.nombre;
                VariablesGlobales.namecliente = txtNombre.Text;
                VariablesGlobales.esEmpleado = verificarEmpleado(telefono);

                bloquearCampos();//comentar

                //Cambio ir a preguntar cada vez esto en vez de que pregunte cuando abre el punto de venta.
                VariablesGlobales.mensajeTexto = ObtenerValidacionMensaje(); 
                if (VariablesGlobales.mensajeTexto)
                {

                    enviarNumeroVerificacion(VariablesGlobales.idClienteCRM);//comentar

                }
                else
                {

                    //contrato.Ejecutar2(null, telefono);
                    this.Close();
                }

                // contrato.Ejecutar2(null, telefono);
                //this.Close();
            }
            else
            {
                MessageBox.Show("No pudimos registrar al cliente en este momento, aun así puede disfrutar de los beneficios, intentaremos registrarlo mas adelante", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                contrato.Ejecutar3(cr, telefono);
            }
        }

        //private void registrarCliente(string telefono)
        //{
        //    CodigoRespuesta3 cr = enviarRegistroLocal(); // enviarRegistro();
        //    if (cr != null && cr.status)
        //    {
        //        VariablesGlobales.idClienteCRM = cr.id;
        //        VariablesGlobales.numeroCliente = cr.nombre;

        //        VariablesGlobales.esEmpleado = verificarEmpleado(telefono);

        //        // contrato.Ejecutar2(null, telefono);
        //        this.Close();
        //    }
        //    else
        //    {
        //        MessageBox.Show("No pudimos registrar al cliente en este momento, aun así puede disfrutar de los beneficios, intentaremos registrarlo mas adelante", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

        //        contrato.Ejecutar3(cr, telefono);
        //    }
        //}


        /*TERMINA REGISTRAR*/

        private void bloquearCampos()
        {
            lblNombre.Enabled = false;
            txtNombre.Enabled = false;
            lblpaterno.Enabled = false;
            txtPaterno.Enabled = false;
            lblMaterno.Enabled = false;
            txtMaterno.Enabled = false;
            lblGenero.Enabled = false;
            cmbGenero.Enabled = false;
            lblCP.Enabled = false;
            txtCP.Enabled = false;
            

            lblVerificacion.Visible = true;
            txtVerificacion.Visible = true;
            lblVerificacion.Enabled = true;
            txtVerificacion.Enabled = true;
            btnAceptar.Enabled = true;
            btnAceptar.Text = "Verificar Numero";
            txtVerificacion.Focus();
            Guardar = false;


        }

        private void enviarNumeroVerificacion(int idClienteCRM, string telefono)
        {
            throw new NotImplementedException();
        }

        //private bool verificarEmpleado(string telefono)
        //{
        //    b = b;
        //}

        //Verificar Empleado Telefono
        private bool verificarEmpleado(string telefono)
        {
            bool empleado = false;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select case when count(*)>0 then Convert(bit,1) else Convert(bit,0) end from clientesCRM where (telefono1='" + telefono + "' and numeroEmpleado is not null)";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    empleado = Convert.ToBoolean(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {                

                return false;

            }

            return empleado;
        }



        private bool verificarEmpleadoLavero(string llavero)
        {
            bool empleado = false;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select case when count(*)>0 then Convert(bit,1) else Convert(bit,0) end from clientesCRM where (codigoLLavero='" + llavero + "' and numeroEmpleado is not null)";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    empleado = Convert.ToBoolean(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return false;

            }

            return empleado;
        }

        private CodigoRespuesta3 enviarRegistro()
        {
            CodigoRespuesta3 cr = null;
            try
            {
                string nombre=txtNombre.Text;
                string apPaterno=txtPaterno.Text;
                string materno=txtMaterno.Text;
                string genero = cmbGenero.Text;
                string telefono=txtTelefono.Text;
                string cp=txtCP.Text;
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                string region = obtenerRegion(cveSucursal);
                //int saldo = iNoIntentos > 0 ? 0 : 1;

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                //string pass = "V=.a{Xf}e0CR";
                //string type = "gasto";
                string codigo = "nombre=" + nombre + "&aPaterno=" + apPaterno + "&aMaterno=" + materno + "&genero=" + genero + "&telefono=" + telefono +"&codigoPostal=" + cp ;
                byte[] postBytes = Encoding.ASCII.GetBytes(codigo);


                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/registro.php");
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
                DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
                cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

                readerResponseDataStream.Close();
                webResponse.Close();

                return cr;
            }
            catch (Exception ex)
            {


            }
            return cr;
        }

        private CodigoRespuesta3 enviarRegistroLocal()
        {
            CodigoRespuesta3 cr = null;
            Conexion.SqlServer bd = new Conexion.SqlServer();

            // string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 6),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 6), costo_unitario, 6) END),6) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 2), mad.iva, 2) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 2), ieps, 2) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 2), mad.importe, 2) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 2), cantidad * 1.00, 2) ELSE CONVERT(NUMERIC(20, 2), mad.descuento, 2) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fecha + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";
            string sql = "exec spGuardarClienteCRMllavero '" + txtNombre.Text.Trim() + "','" + txtPaterno.Text.Trim() + "','" + txtMaterno.Text.Trim() + "','"  + cmbGenero.Text + "','" + txtTelefono.Text + "','" + txtCP.Text + "','" + txtLlavero.Text + "'";

            // solo lel ticket deseado  //string sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4), mad.cantidad * (CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  'TRANSFERENCIAS ELECTRONICA DE FONDOS' AS 'Forma Pago',  '03' AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen   WHERE ma.folio = 'v23200010858' group by ma.fecha_registro,ma.folio,mad.consecutivo,art.clave,art.desc_mayoreo,mad.cantidad,um.descripcion,um.clave_sat,mad.costo_unitario,mad.tasa_iva,mad.tasa_ieps,mad.iva,mad.ieps,mad.id_movimiento_almacen_detalle,mad.importe,art.clave_sat,mad.descuento,ma.id_facturacion,ma.id_consolidacion,ma.id_sucursal,ma.id_movimiento_almacen ORDER BY ma.folio ASC;";
            bd.Conectar();

            SqlDataReader dr = bd.consulta_sql(sql);



            if (dr.HasRows)
            {



                while (dr.Read())
                {


                    cr = new CodigoRespuesta3(true, 0, dr[1].ToString(), Convert.ToInt32(dr[0].ToString()),false);



                }

                bd.Cerrar();


            }
            else
            {

            }







            return cr;
        }

        private CodigoRespuesta3 enviarTicketConcurso(string sTelefono)
        {
            CodigoRespuesta3 cr = null;
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                string region = obtenerRegion(cveSucursal);
                //int saldo = iNoIntentos > 0 ? 0 : 1;

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string pass = "V=.a{Xf}e0CR";
                string type = "gasto";
                string codigo = "opcion=1" + "&region=" + region + "&telefono=" + sTelefono;
                byte[] postBytes = Encoding.ASCII.GetBytes(codigo);


                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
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
                DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
                 cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

                readerResponseDataStream.Close();
                webResponse.Close();

                return cr;
            }
            catch (Exception ex)
            {

                
            }
            return cr;
        }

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


        private void WFClienteCRM_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {

                DialogResult dRes = MessageBox.Show("¿Desea Cerrar el registro?, Recuerda que los clientes registrados tienen precios preferenciales en algunos artículos", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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


                if (telefono.Length == 6)
                {
                    verificarCliente(telefono);
                }


                if (telefono.Length == 10 )
                {
                    verificarCliente(telefono);
                }
                else
                {
                    MessageBox.Show("El telefono debe tener 10 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                
            }
        }


        /*EMPIEZA*/
        private void verificarCliente(string sTelefono)

        {

            CodigoRespuesta4 cr2 = null;

            CodigoRespuesta3 cr = verificarClienteRegistrado(sTelefono);
            if (cr != null && cr.status)
            {
                //VariablesGlobales.idClienteCRM = cr.id;

                if (llavero == "")
                    contrato.Ejecutar2(cr, sTelefono);
                //this.Close();
            }

            cr2 = verificarClienteRegistradoLocal(sTelefono);

            if (cr2 != null)
            {
                if (llavero != "")
                    ActualizarClienteLlavero(sTelefono);



                int contador = validarClienteMovimientos(sTelefono);
                int limiteCompra = ObtenerLimiteCompra();
                //if(limiteCompra >= 0)
                //{
                if (contador < 3/*limiteCompra*/)
                {
                    VariablesGlobales.idClienteCRM = cr2.id;
                    VariablesGlobales.numeroCliente = cr2.nombre;
                    VariablesGlobales.ClienteValidado = cr2.validado;
                    VariablesGlobales.namecliente = cr2.namecliente;
                    VariablesGlobales.esEmpleado = verificarEmpleado(sTelefono);
                    MessageBox.Show("BIENVENIDO '"+VariablesGlobales.namecliente+"'");
                }
                else
                {
                    MessageBox.Show($"Este cliente ya ha sido registrado {contador} veces este mismo día, NO SE REGISTRARÁ EN ESTA VENTA", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //}
                //else
                //{
                //    MessageBox.Show("No se pudo determinar limite de compra. Contactar con programacion con el numero telefonico del cliente");
                //}


                VariablesGlobales.mensajeTexto = ObtenerValidacionMensaje();
                if (VariablesGlobales.mensajeTexto)
                {

                    if (cr2.validado)
                    {
                        this.Close();
                    }
                    else
                    {
                        bloquearCampos();//comentar

                        enviarNumeroVerificacion(cr2.id);
                    }
                }
                else
                {
                    this.Close();
                }




            }

            else
            {
                MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                desbloquearCampos();
            }




        }




        //private void verificarCliente(string sTelefono)

        //{

        //    CodigoRespuesta3 cr2 = null;

        //    CodigoRespuesta3 cr = verificarClienteRegistrado(sTelefono);
        //    if (cr != null && cr.status)
        //    {
        //        //VariablesGlobales.idClienteCRM = cr.id;

        //        if (llavero == "")
        //            contrato.Ejecutar2(cr, sTelefono);
        //        //this.Close();
        //    }

        //    cr2 = verificarClienteRegistradoLocal(sTelefono);

        //    if (cr2 != null)
        //    {
        //        if (llavero != "")
        //            ActualizarClienteLlavero(sTelefono);



        //        int contador = validarClienteMovimientos(sTelefono);

        //        if (contador < 3)
        //        {
        //            VariablesGlobales.idClienteCRM = cr2.id;
        //            VariablesGlobales.numeroCliente = cr2.nombre;
        //            VariablesGlobales.esEmpleado = verificarEmpleado(sTelefono);
        //        }
        //        else
        //        {
        //            MessageBox.Show("Este cliente ya ha sido registrado 3 veces este mismo día, NO SE REGISTRARÁ EN ESTA VENTA", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }



        //        this.Close();






        //    }

        //    else
        //    {
        //        MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        //        desbloquearCampos();
        //    }




        //}

        /*TERMINA*/

        private bool ObtenerValidacionMensaje()
        {
            Conexion.SqlServer BD = new Conexion.SqlServer();
            try
            {
                string qry = "SELECT valor FROM variable_config WHERE nombre = 'MENSAJE_ACTIVO'";
                BD.Conectar();
                SqlDataReader TB = BD.consulta_sql(qry);
                if(TB.Read())
                {
                    bool res = Convert.ToBoolean(TB.GetValue(0));
                    BD.Cerrar();
                    return res;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex) 
            {
                return false;
            }
        }

        private int ObtenerLimiteCompra()
        {
            Conexion.SqlServer BD = new Conexion.SqlServer();
            try
            {
                string qry = "SELECT valor FROM variable_config WHERE nombre = 'LIMITE_GANAGANA'";
                BD.Conectar();
                SqlDataReader TB = BD.consulta_sql(qry);
                if(TB.Read())
                {
                    int res = Convert.ToInt32(TB.GetValue(0));
                    BD.Cerrar();
                    return res;

                }
                else
                {
                    BD.Cerrar();
                    return -1;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                BD.Cerrar();
                return -1;
            }
        }

        private int validarClienteMovimientos(string telefono)
        {
            int contador = 0;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select count(id_movimiento_almacen) from movimiento_almacen where convert(date,fecha_registro)=convert(date,GETDATE()) and idClienteCRM =( select idClienteCRM from clientesCRM where telefono1='" + telefono + "')"; ;
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    contador = Convert.ToInt32(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return 0;

            }

            return contador;
        }

        private void ActualizarClienteLlavero(string telefono)
        {



            try
            {


                string sql = "update clientesCRM set codigoLLavero='" + llavero + "'" + "  where telefono1='" + telefono + "'";


                Conexion.SqlServer bd = new Conexion.SqlServer();




                bd.Conectar();


                bd.Command(sql);
                int id = bd.Transaccion(sql);

                bd.Commit();

                bd.Cerrar();

                MessageBox.Show("¡Llavero aignado correctamente al cliente!", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }




           

        }

        public void verificarClientePorLlavero()
        {

            CodigoRespuesta4 cr2 = null;

            

            cr2 = verificarClienteRegistradoLocalLlavero(llavero);

            if (cr2 != null)
            {

                int contador = validarClienteMovimientosLlavero(llavero);
                if (contador < 3)
                {
                    VariablesGlobales.idClienteCRM = cr2.id;
                    VariablesGlobales.numeroCliente = cr2.nombre;
                    VariablesGlobales.esEmpleado = verificarEmpleadoLavero(llavero);
                    MessageBox.Show("¡Cliente Gana Gana Identificado Correctamente!", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Este cliente ya ha sido registrado 3 veces este mismo día, NO SE REGISTRARÁ EN ESTA VENTA", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    VariablesGlobales.validoVeces = true;
                }

                //VariablesGlobales.idClienteCRM = cr2.id;
                //VariablesGlobales.numeroCliente = cr2.nombre;
                //VariablesGlobales.esEmpleado = verificarEmpleadoPorLlavero(llavero);

                if (cr2.validado)
                {
                    validado = true;
                    this.Close();
                }
                else
                {
                    if (VariablesGlobales.mensajeTexto)
                    {
                        validado = false;
                    }
                    else
                    {
                        validado = true;
                        this.Close();
                    }

                }

            }
            else
            {
                //MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                desbloquearCampos();
            }



        }

        private int validarClienteMovimientosLlavero(string llavero)
        {
            int contador = 0;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select count(id_movimiento_almacen) from movimiento_almacen where convert(date,fecha_registro)=convert(date,GETDATE()) and idClienteCRM =( select idClienteCRM from clientesCRM where codigoLLavero='" + llavero + "')"; ;
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    contador = Convert.ToInt32(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return 0;

            }

            return contador;
        }

        public void verificarClientePorTelefono()
        {

            CodigoRespuesta4 cr2 = null;



            cr2 = verificarClienteRegistradoLocal(llavero);

            if (cr2 != null)
            {
                VariablesGlobales.idClienteCRM = cr2.id;
                VariablesGlobales.numeroCliente = cr2.nombre;
                //VariablesGlobales.namecliente = cr2.namecliente;
               // VariablesGlobales.esEmpleado = verificarEmpleadoPorLlavero(llavero);
                MessageBox.Show("¡Cliente Gana Gana Identificado Correctamente!", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }


            else
            {
                MessageBox.Show("El cliente no está registrado, llena los datos que se piden a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                desbloquearCampos();
            }



        }

        private bool verificarEmpleadoPorLlavero(string llavero)
        {

            //select case when count(*)>0 then Convert(bit,1) else Convert(bit,0) end from clientesCRM where (codigoLLavero='5566204787' and numeroEmpleado is not null)


            bool empleado = false;

            Conexion.SqlServer bd = new Conexion.SqlServer();




            try
            {
                string sql = "select case when count(*)>0 then Convert(bit,1) else Convert(bit,0) end from clientesCRM where (codigoLLavero='" + llavero + "' and numeroEmpleado is not null)";
                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    ComboLISTA c = new ComboLISTA();

                    empleado = Convert.ToBoolean(dr[0].ToString());


                }

                bd.Cerrar();



            }
            catch (Exception ex)
            {

                return false;

            }

            return empleado;


        }

        private void desbloquearCampos()
        {
            lblNombre.Enabled = true;
            txtNombre.Enabled = true;
            lblpaterno.Enabled = true;
            txtPaterno.Enabled = true;
            lblMaterno.Enabled = true;
            txtMaterno.Enabled = true;
            lblGenero.Enabled = true;
            cmbGenero.Enabled = true;
            lblCP.Enabled = true;
            txtCP.Enabled = true;
            btnAceptar.Enabled = true;

        }

        private CodigoRespuesta3 verificarClienteRegistrado(string sTelefono)
        {
            CodigoRespuesta3 cr = null;
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;
                string region = obtenerRegion(cveSucursal);
                //int saldo = iNoIntentos > 0 ? 0 : 1;

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string pass = "V=.a{Xf}e0CR";
                string type = "gasto";
                string codigo = "opcion=1" + "&region=" + region + "&telefono=" + sTelefono;
                byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

                //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
                //webRequest.Method = "POST";
                //webRequest.ContentType = "application/x-www-form-urlencoded";
                //webRequest.ContentLength = postBytes.Length;
                //Stream requestStream = webRequest.GetRequestStream();



                //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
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
                DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(CodigoRespuesta3));
                cr = (CodigoRespuesta3)js.ReadObject(responseDataStream);

                readerResponseDataStream.Close();
                webResponse.Close();

                return cr;
            }
            catch (Exception ex)
            {


            }
            return cr;
        }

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



        
        private CodigoRespuesta4 verificarClienteRegistradoLocal(string sTelefono)
        {
            CodigoRespuesta4 cr = null;
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    //05-12-2025 cambio para que salude al cliente
                    //string sql = "select idClienteCRM,isnull(codigoCliente,''),isnull(validado,0),nombre from clientesCRM where telefono1='" + sTelefono+"'";
                    string sql = "select idClienteCRM,isnull(codigoCliente,''),isnull(validado,0),nombre from clientesCRM where telefono1='"+sTelefono+"'";
                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {

                        cr = new CodigoRespuesta4(true, dr[1].ToString(), Convert.ToInt32(dr[0].ToString()), Convert.ToBoolean(dr[2].ToString()), dr[3].ToString());

                      

                    }

                    bd.Cerrar();



                }
                catch (Exception ex)
                {



                }





            }
            catch (Exception ex)
            {


            }
            return cr;
        }



        private CodigoRespuesta4 verificarClienteRegistradoLocalLlavero(string llavero)
        {
            CodigoRespuesta4 cr = null;
            try
            {
                //string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

                //DateTime fecha = Convert.ToDateTime(fechaTicket);

                Conexion.SqlServer bd = new Conexion.SqlServer();

                try
                {
                    string sql = "select idClienteCRM,isnull(codigoCliente,''),isnull(validado,0),nombre from clientesCRM where codigoLLavero='" + llavero + "'";

                    bd.Conectar();

                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {

                        cr = new CodigoRespuesta4(true, dr[1].ToString(), Convert.ToInt32(dr[0].ToString()), Convert.ToBoolean(dr[2].ToString()), dr[3].ToString());



                    }

                    bd.Cerrar();



                }
                catch (Exception ex)
                {



                }





            }
            catch (Exception ex)
            {


            }
            return cr;
        }




        private string obtenerRegion(string cveSucursal)
        {
            string region = "";
            switch (cveSucursal)
            {


                case "07":
                case "05":
                case "08":
                case "37":
                case "16":
                case "42":
                case "38":
                case "09":
                case "29":
                case "01":
                case "41":
                case "02":
                case "50":
                case "22":
                case "13":
                case "11":
                case "34":
                case "36":
                case "06":
                case "19":
                case "12":

                    region = "JARDINES";
                    break;

                case "10":
                case "03":
                case "31":
                case "18":
                case "46":
                case "44":
                case "45":
                case "43":
                case "51":
                case "28":
                case "32":
                case "27":
                case "21":
                case "26":
                case "48":
                case "23":
                case "40":
                case "35":
                case "49":

                    region = "APIZACO";

                    break;

                default:
                    region = "";

                    break;




            }


            return region;
        }


        /*EMPIEZA*/
        private void WFClienteCRM_Load(object sender, EventArgs e)
        {
            lblVerificacion.Visible = false;
            txtVerificacion.Visible = false;



            if (llavero != "")
            {
                bloquearCampos();
                txtTelefono.Enabled = false;
                txtVerificacion.Focus();

                enviarNumeroVerificacion(VariablesGlobales.idClienteCRM);
            }
        }

        private void txtVerificacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {

                DialogResult dRes = MessageBox.Show("¿Desea Cerrar el registro?, Por el momento puede disfrutar de los beneficios de ser Gana Gana pero tiene que verificar su número lo mas pronto posible", "Cancelar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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
                string codigo = String.Empty;
                codigo = txtVerificacion.Text;


                if (codigo.Length == 4)
                {
                    //verificarCliente(telefono);

                    ValidarNumero();
                }
                else
                {
                    MessageBox.Show("El codigo debe tener 4 digitos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }

            }
        }


        //private void WFClienteCRM_Load(object sender, EventArgs e)
        //{
        //    lblVerificacion.Visible = false;
        //    txtVerificacion.Visible = false;



        //}



        /*TERMINA*/
    }


}
