using Core.Modelos;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.PagoServicios
{
    class PagosServicio
    {

        public infoPagoServicios infoServicio;

        public PagosServicio(infoPagoServicios _infoServicio)
        {
            infoServicio = _infoServicio;
        }

        public UsuarioServicios obtenerDatosUsuario()
        {

            UsuarioServicios usuario = new UsuarioServicios();

            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT cadena, establecimiento, terminal, cajero, clave,url FROM usuarioServicio; ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    usuario = new UsuarioServicios();
                    usuario.cadena = Convert.ToInt32(dr["cadena"].ToString());
                    usuario.establecimiento = Convert.ToInt32(dr["establecimiento"].ToString());
                    usuario.terminal = Convert.ToInt32(dr["terminal"].ToString());
                    usuario.cajero = Convert.ToInt32(dr["cajero"].ToString());
                    usuario.clave = dr["clave"].ToString();
                    usuario.url = dr["url"].ToString();

                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se cargaron los datos de conexión con el proveedor de servicio de recargas");
            }

            return usuario;

        }

        public void autenticateAPI()
        {
            UsuarioServicios usuario = obtenerDatosUsuario();

            var options = new RestClientOptions(VariablesGlobales.urlServicios)
            {
                MaxTimeout = -1,
            };

           

            string json = JsonConvert.SerializeObject(usuario, Formatting.Indented);

            var client = new RestClient(options);
            var request = new RestRequest("/api/token/authenticate", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(json, DataFormat.Json);
            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                TokenResponse apiResponse = System.Text.Json.JsonSerializer.Deserialize<TokenResponse>(response.Content);
                if (apiResponse.codigoRespuesta == -6)
                {
                    Console.WriteLine("Se ha producido un error de comunicación: " + apiResponse.mensajeRespuesta);
                }
                else
                {
                    InsertarToken(apiResponse.token);
                }

            }
        }        



        

        //public bool realizarRecarga(infoPagoServicios infoServicio)
        //{
        //    bool pagoServicioRealizado = false;

        //    //infoServicio objRecarga = obtenerDatosRecarga(infoServicio);
        //    //string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

        //    //recargaRespuesta apiResponse = ValidarRexarga(json);

        //    //if(apiResponse!=null && apiResponse.CodigoRespuesta == 0)
        //    //{
        //    //    recargaRealizada = true;
        //    //}


        //    //return recargaRealizada;


        //    //bool recargaRealizada = false;

        //    //infoServicio objRecarga = obtenerDatosRecarga(infoServicio);
        //    //string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

        //    //recargaRespuesta apiResponse = ValidarRecarga(json);

        //    ////guardarPeticion(json,true, objRecarga.no_transaccion);

        //    //if (apiResponse != null && (apiResponse.codigo_respuesta == 0 && apiResponse.no_autorizacion>0))
        //    //{
        //    //    GuardarRespuesta(apiResponse,json,apiResponse.responseCompleta);

        //    //    recargaRealizada = true;
        //    //}
        //    //else if (apiResponse == null || apiResponse.codigo_respuesta == -600 || apiResponse.codigo_respuesta == 71)
        //    //{
        //    //    if(apiResponse != null)
        //    //    {
        //    //        GuardarRespuesta(apiResponse,json, apiResponse.responseCompleta);
        //    //        ActualizarRespuesta(apiResponse.no_transaccion,apiResponse.codigo_respuesta,apiResponse.descripcion_respuesta);
        //    //    }

        //    //    recargaRealizada = ConsultarRecargaConReintentos(objRecarga);
        //    //}
        //    //else
        //    //{
        //    //    GuardarRespuesta(apiResponse, json, apiResponse.responseCompleta);
        //    //}

        //    return pagoServicioRealizado;

        //}




        public bool realizarServicio()
        {
            //bool recargaRealizada = false;

            //infoServicio objRecarga = obtenerDatosRecarga(infoServicio);
            //string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

            //recargaRespuesta apiResponse = ValidarRexarga(json);

            //if(apiResponse!=null && apiResponse.CodigoRespuesta == 0)
            //{
            //    recargaRealizada = true;
            //}


            //return recargaRealizada;


            bool recargaRealizada = false;

            InfoServcio objRecarga = obtenerDatosServicio(infoServicio);
            string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

            servicioRespuesta apiResponse = ValidarServicio(json);


            //referencia1 = infoServicio.referencia,
            //    referencia2 = "",
            //    sku = infoServicio.sku,
            //    no_transaccion = numTransaccion,
            //    fecha_hora = formattedDate,
            //    monto = infoServicio.total

            apiResponse.referencia1=objRecarga.referencia1;
            apiResponse.referencia2 = objRecarga.referencia2;
            apiResponse.sku=objRecarga.sku;
            apiResponse.no_transaccion = objRecarga.no_transaccion;
            apiResponse.fecha_hora = objRecarga.fecha_hora;
            apiResponse.monto = objRecarga.monto;

            //guardarPeticion(json,true, objRecarga.no_transaccion);

            if (apiResponse != null && (apiResponse.codigo_respuesta == 0 && apiResponse.no_autorizacion > 0))
            {
                GuardarRespuestaServicio(apiResponse, json, apiResponse.responseCompleta);
                infoServicio.codigo_respuesta=apiResponse.codigo_respuesta;
                infoServicio.no_autorizacion = apiResponse.no_autorizacion;
                recargaRealizada = true;
            }
            else if (apiResponse == null || apiResponse.codigo_respuesta == -600 || apiResponse.codigo_respuesta == 71)
            {
                if (apiResponse != null)
                {
                    GuardarRespuestaServicio(apiResponse, json, apiResponse.responseCompleta);
                    ActualizarRespuesta(apiResponse.no_transaccion, apiResponse.codigo_respuesta, apiResponse.descripcion_respuesta);
                }

                recargaRealizada = ConsultarServicioConReintentos(objRecarga);
            }
            else
            {
                GuardarRespuestaServicio(apiResponse, json, apiResponse.responseCompleta);
            }

            return recargaRealizada;

        }

        private void ActualizarRespuesta(int no_transaccion, int codigo_respuesta, string descripcion_respuesta)
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {


                string sql = " update servicios_ventas set id_estado=4,  codigo_respuesta = " + codigo_respuesta+", descripcion = '"+ descripcion_respuesta + "' where transaccion_servicio ="+ no_transaccion;

                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                throw new Exception("Error al guardar la respuesta en la base de datos");
            }
            finally
            {
                bd.Cerrar();
            }

           
        }

        private void guardarPeticionRespuesta(string json, bool peticion, int no_transaccion)
        {
            throw new NotImplementedException();
        }

        public void GuardarRespuestaServicio(servicioRespuesta respuesta,string _peticion,string _respuesta)
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {
                infoServicio.codigo_respuesta = respuesta.codigo_respuesta;
                infoServicio.descripcion = respuesta.descripcion_respuesta;
                infoServicio.no_autorizacion=respuesta.no_autorizacion;
                //respuesta.referencia1=infoServicio.referencia

                respuesta.id_servicio = infoServicio.id_servicio_venta;

                //string sql = "INSERT INTO Respuesta (telefono, valor, no_transaccion, fecha_hora, codigo_respuesta, " +
                //             "descripcion_respuesta, no_autorizacion, fecha_hora_solicitud, fecha_hora_respuesta, sku, " +
                //             "cve_estado, instruccion1, instruccion2, country_code,peticion,respuesta, mobile_country_code,id_recarga) VALUES (" +
                //             "'" + respuesta.telefono + "', " +
                //             respuesta.valor + ", " +
                //             respuesta.no_transaccion + ", '" +
                //             respuesta.fecha_hora + "', " +
                //             respuesta.codigo_respuesta + ", '" +
                //             respuesta.descripcion_respuesta + "', " +
                //             respuesta.no_autorizacion + ", '" +
                //             respuesta.fecha_hora_solicitud + "', '" +
                //             respuesta.fecha_hora_respuesta + "', '" +
                //             respuesta.sku + "', '" +
                //             respuesta.cve_estado + "', '" +
                //             respuesta.instruccion1 + "', '" +
                //             respuesta.instruccion2 + "', '" +
                //             respuesta.country_code + "', '" +
                //             _peticion + "', '" +
                //             _respuesta + "', '" +
                //             respuesta.mobile_country_code + "'," +
                //             infoServicio.id_servicio_venta+");";



                string sql = $@"
INSERT INTO [dbo].[RespuestaServicio] 
(
    referencia1,
    referencia2,
    sku,
    no_transaccion,
    fecha_hora,
    monto,
    codigo_respuesta,
    descripcion_respuesta,
    no_autorizacion,
    instruccion1,
    instruccion2,
    fecha_hora_solicitud,
    fecha_hora_respuesta,
    id_servicio,
    reintento,
    peticion,
    respuesta
)
VALUES
(
    '{respuesta.referencia1}',
    '{respuesta.referencia2}',
    '{respuesta.sku}',
    {respuesta.no_transaccion},
    '{respuesta.fecha_hora}',
    {respuesta.monto},
    {respuesta.codigo_respuesta},
    '{respuesta.descripcion_respuesta}',
    {respuesta.no_autorizacion},
    '{respuesta.instruccion1}',
    '{respuesta.instruccion2}',
    '{respuesta.fecha_hora_solicitud}',
    '{respuesta.fecha_hora_respuesta}',
    {respuesta.id_servicio},
    {respuesta.reintento},
    '{respuesta.peticion}',
    '{_respuesta}'
);";


                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                throw new Exception("Error al guardar la respuesta en la base de datos");
            }
            finally
            {
                bd.Cerrar();
            }
        }

        public void GuardarRespuesta(consultaRespuestaServicio respuesta, int no_transaccion)
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {

                infoServicio.codigo_respuesta = respuesta.codigo_respuesta;
                infoServicio.descripcion = respuesta.descripcion_respuesta;
                infoServicio.no_autorizacion = respuesta.no_autorizacion;
                //string sql = "INSERT INTO Respuesta (telefono, valor, no_transaccion, fecha_hora, codigo_respuesta, " +
                //             "descripcion_respuesta, no_autorizacion, fecha_hora_solicitud, fecha_hora_respuesta, sku, " +
                //             "cve_estado, instruccion1, instruccion2, country_code,peticion,respuesta, mobile_country_code,id_recarga,reintento) VALUES (" +
                //             "'" + respuesta.telefono + "', " +
                //             0 + ", " +
                //             no_transaccion + ", '" +
                //             respuesta.fecha_hora + "', " +
                //             respuesta.codigo_respuesta + ", '" +
                //             respuesta.descripcion_respuesta + "', " +
                //             respuesta.no_autorizacion + ", '" +
                //             respuesta.fecha_hora_solicitud + "', '" +
                //             respuesta.fecha_hora_respuesta + "', '" +
                //             respuesta.sku + "', '" +
                //             "" + "', '" +
                //             respuesta.instruccion1 + "', '" +
                //             respuesta.instruccion2 + "', '" +
                //             "" + "', '" +
                //             respuesta.peticion + "', '" +
                //             respuesta.respuestaCompleta + "', '" +
                //             "" + "',"+
                //             infoServicio.id_servicio_venta+"," +
                //              respuesta.no_transaccion+");";


                string sql = $@"
INSERT INTO [dbo].[RespuestaServicio] 
(
    referencia1,
    referencia2,
    sku,
    no_transaccion,
    fecha_hora,
    monto,
    codigo_respuesta,
    descripcion_respuesta,
    no_autorizacion,
    instruccion1,
    instruccion2,
    fecha_hora_solicitud,
    fecha_hora_respuesta,
    id_servicio,
    reintento,
    peticion,
    respuesta
)
VALUES
(
    '{respuesta.referencia1}',
    '{respuesta.referencia2}',
    '{respuesta.sku}',
    {respuesta.no_transaccion},
    '{respuesta.fecha_hora}',
    {0},
    {respuesta.codigo_respuesta},
    '{respuesta.descripcion_respuesta}',
    {respuesta.no_autorizacion},
    '{respuesta.instruccion1}',
    '{respuesta.instruccion2}',
    '{respuesta.fecha_hora_solicitud}',
    '{respuesta.fecha_hora_respuesta}',
    {infoServicio.id_servicio_venta},
    {respuesta.no_transaccion},
    '{respuesta.peticion}',
    '{respuesta.respuestaCompleta}'
);";


                bd.Command(sql);
                bd.Transaccion(sql);

                bd.Commit();
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                throw new Exception("Error al guardar la respuesta en la base de datos");
            }
            finally
            {
                bd.Cerrar();
            }
        }












        private bool ConsultarServicioConReintentos(InfoServcio infoServicio)
        {
            bool recargaExitosa = false;
            int intentos = 7;
            int intervalo = 5000; // 5 segundos
            DateTime inicio = DateTime.Now;

            for (int i = 0; i < intentos; i++)
            {
                if (i > 0)
                    System.Threading.Thread.Sleep(intervalo);

                consultaRespuestaServicio apiResponse = ConsultaServicio(infoServicio, i);

                if (apiResponse != null && (apiResponse.codigo_respuesta == 0 && apiResponse.no_autorizacion > 0))
                {
                    GuardarRespuesta(apiResponse, infoServicio.no_transaccion);
                    recargaExitosa = true;
                    break;
                }
                else if (apiResponse == null || apiResponse.codigo_respuesta == -600 || apiResponse.codigo_respuesta == 71)
                {
                    // Continúa intentando
                    GuardarRespuesta(apiResponse, infoServicio.no_transaccion);
                    ActualizarRespuesta(infoServicio.no_transaccion, apiResponse.codigo_respuesta, apiResponse.descripcion_respuesta);
                }
                else if (apiResponse != null)
                {
                    GuardarRespuesta(apiResponse, infoServicio.no_transaccion);
                    ActualizarRespuesta(infoServicio.no_transaccion, apiResponse.codigo_respuesta, apiResponse.descripcion_respuesta);
                    // Cualquier otro código de respuesta se considera una transacción NO exitosa
                    break;
                }

               // Detener las peticiones si se excede el tiempo de 60 segundos
                //if ((DateTime.Now - inicio).TotalSeconds > 60)
                //{
                //    break;
                //}
            }

            return recargaExitosa;
        }





        public consultaRespuestaServicio ConsultaServicio(InfoServcio infoServicio, int i)
        {

            InfoServcio objRecarga = obtenerDatosRecargaConsulta(infoServicio, i);
            string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);


            consultaRespuestaServicio apiResponse = null;

            var options = new RestClientOptions(VariablesGlobales.urlServicios)
            {
                MaxTimeout = -1,
            };

            var client = new RestClient(options);
            var request = new RestRequest("/api/emisores/consulta", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + VariablesGlobales.tokenServicio);
            request.AddStringBody(json, DataFormat.Json);
            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                apiResponse = System.Text.Json.JsonSerializer.Deserialize<consultaRespuestaServicio>(response.Content);
            }
            else
            {
                apiResponse = new consultaRespuestaServicio();
            }

            apiResponse.peticion = json;
            apiResponse.respuestaCompleta = response.Content;
            return apiResponse;
        }





        private servicioRespuesta ValidarServicio(string json)
        {
            servicioRespuesta apiResponse = null;
            var options = new RestClientOptions(VariablesGlobales.urlServicios)
            {
                MaxTimeout = -1,
            };

            var client = new RestClient(options);
            var request = new RestRequest("/api/emisores/servicio", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + VariablesGlobales.tokenServicio);
            request.AddStringBody(json, DataFormat.Json);
            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                 apiResponse = System.Text.Json.JsonSerializer.Deserialize<servicioRespuesta>(response.Content);

                apiResponse.peticion = json;
                apiResponse.responseCompleta = response.Content;// response.Content;

            }
            else
            {
                apiResponse= new servicioRespuesta();
            }

            
            return apiResponse;
        }

        private InfoServcio obtenerDatosServicio(infoPagoServicios infoServicio)
        {

            DateTime now = DateTime.Now;
            string formattedDate = now.ToString("dd/MM/yyyy HH:mm:ss");

            int numTransaccion= obtenerTransaccionServicio(infoServicio.id_servicio_venta);

           // string claveEstado = obtenerClaveEstado(Sesion.usuario.idSucursal);

            InfoServcio obj = new InfoServcio
            {
                referencia1 = infoServicio.referencia,
                referencia2="",
                sku = infoServicio.sku,
                no_transaccion = numTransaccion,
                fecha_hora = formattedDate,
                monto = infoServicio.monto
            };

            return obj;
        }

     


        private string obtenerClaveEstado(int idSucursal)
        {
            switch (idSucursal)
            {
                case 8:
                case 15:
                case 16:
                case 29:
                case 37:
                case 14:
                    return "9";
                case 18:
                case 31:
                case 32:
                case 43:
                case 44:
                case 45:
                case 46:
                case 51:
                    return "13";
                case 1:
                case 2:
                case 5:
                case 6:
                case 7:
                case 9:
                case 11:
                case 12:
                case 13:
                case 19:
                case 22:
                case 34:
                case 36:
                case 38:
                case 41:
                case 42:
                case 50:
                    return "15";
                case 3:
                case 10:
                    return "17";
                case 21:
                case 23:
                case 26:
                case 40:
                    return "21";
                case 28:
                    return "22";
                case 27:
                case 35:
                case 48:
                case 49:
                    return "29";
                default:
                    return "Clave no encontrada";
            }
        }


        private int obtenerTransaccionServicio(int id_recarga)
        {

            int numeroTrans = 0;
            try
            {
                Conexion bd = new Conexion();
                string sql = "select transaccion_servicio from servicios_ventas where id_servicio_venta=" + id_recarga;
                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);
                while (dr.Read())
                {

                    numeroTrans = Convert.ToInt32(dr["transaccion_servicio"]);
                   
                    
                }
                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se pudieron obtener los tokens.");
            }
            return numeroTrans;
        }

        private InfoServcio obtenerDatosRecargaConsulta(InfoServcio infoServicio, int i)
        {
            DateTime now = DateTime.Now;
            string formattedDate = now.ToString("dd/MM/yyyy HH:mm:ss");

            InfoServcio obj = new InfoServcio
            {
                referencia1 = infoServicio.referencia1,
                sku = infoServicio.sku,
               // no_transaccion_servicio = infoServicio.no_transaccion,
                fecha_hora = infoServicio.fecha_hora,
                no_transaccion = (infoServicio.no_transaccion),
            };

           
            return obj;
        }

        public class InfoServcio
        {
            public string referencia1 { get; set; }
            public string referencia2 { get; set; }
            public string sku { get; set; }
            public int no_transaccion { get; set; }

            public string fecha_hora { get; set; }

            public decimal monto { get; set; }

        }




        public void ObtenerProductos()
        {
            //TIEMPO AIRE
            /*
            var options = new RestClientOptions("https://mtcpos1.com.mx/MTCenter.Rest.Clientes")
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/api/tae/productos", Method.Get);
            request.AddHeader("Authorization", "Bearer eyJhbGciOiJBMjU2S1ciLCJlbmMiOiJBMjU2Q0JDLUhTNTEyIiwidHlwIjoiSldUIn0.bO4B2sIMaLpyJ92Ky8T5BljGdhA47VyVE9KGleuRockKcjqFBW8J9fBEdCxzT9fCyhRb4S09_EQu5yWznpv8bGVZSiO2TTHJ.ZGo1Ph5bFEN1z8h0yXxg5g.LxOdHLJxuP9eRh1xYTG9DChZaxWi91OFg5AMwLzoEwYPPB61ShiitEr3JA5YAHvqLzO_wLzOkZn3R50mKmAONw9nBrPDKn7uVFUaFAj5GSd4S_nQhhTfl9EU8jY5afyH9hSf6KK5xYpGvufRBTDNViHU9YdN8a7FYZdDdY6-tUsDDdIebcZ8phkJ5dBFgE8yWajVP52AGwIcOR3a-IghnBrEkz4Wfq7xNIwJDVHKzCtBNeLHBWH3C0316HVrCtTmpnvcRZzWDx0m_KeHV5OTAaFl4mTQVVpsWgd2cvymcbfFHG309NVHux2oDusrPwFcQj7nDp5DvXUVRWfaoHhMi35shRBadvh-AC3hWhdDMWRoZVYSY8nblysnyn7QGj0uO8cgg9xhmuP1zM8C_qPDUKh1YLtiEyrIOgKuJztnSjN6BY6CzIGesN4EY5kB72PuVEVQw8lTF2cLGqiFoUagIqJt35L3ne88ArUrF7wY5O9PUsBo8x5bRanrzKL1ZABjbQYQeTlXP0hUIsVC2BOf4rm47SodCCOH5pKOX1BE19Zum4FaqftWeBRhJ3Kwf180.OqPJuT-SJ6n1ykXjPLw41njilTO_J9I3E1faREmNIjw");
            RestResponse response =  client.Execute(request);


            if (response.IsSuccessful)
            {

                ListaProducto apiResponse = System.Text.Json.JsonSerializer.Deserialize<ListaProducto>(response.Content);

                if (apiResponse.codigo_respuesta == 0)
                {

                    Conexion bd = new Conexion();

                    bd.Conectar();
                    bd.Begin();

                    try
                    {


                        foreach (ProductoResponse item in apiResponse.productos)
                        {


                            string sql = "INSERT INTO [articulosRecargas] ([Servicio],[ClaveProducto],[Producto],[importe],[MaxImporte],[Costo],[TipoReferencia],[Regex],[LongitudMaxima])  " +
                                   "VALUES('" + item.Servicio + "','" + item.ClaveProducto + "','" + item.Producto + "'," + item.Importe + "," + item.MaxImporte + "," + item.Costo + ",'" + item.TipoReferencia + "','" + item.Regex + "'," + item.LongitudMaxima + ");";


                            bd.Command(sql);
                            bd.Transaccion(sql);

                        }
                        bd.Commit();
                        bd.Cerrar();
                    }
                    catch (Exception ex)
                    {
                        bd.Rollback();
                        bd.Cerrar();
                    }
                }


            }

            */



            //Pago de servicios

            var options = new RestClientOptions("https://mtcdes.com.mx/clientes")
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/api/emisores/productos", Method.Get);
            request.AddHeader("Authorization", "Bearer eyJhbGciOiJBMjU2S1ciLCJlbmMiOiJBMjU2Q0JDLUhTNTEyIiwidHlwIjoiSldUIn0.s1eg72ZCF0BOm4lmtWilYoBZujRwrRRp4rb7VcXSoFLMCpXcN9ldEOXFMeVCns6qlJMwueWOWgxUXnplQWMJhsw22Oq65z2A.H0o04C6hP_yMkpGM_ZyMPw.MPnF-Z_sv1fu9vC6A53nCXy-Qoz8m43TVWXd393bgDT2lu6DiAnbut7LA2hBukFW_6i0PbavTHVinCp9BZPkNGKV8zcSgAgePyTEdFirrFCrhym7UA8diGlgzRxZ5zxJ_ZgP4l1fVo4ON_f9CnL5WNqKOPcCmYauWyBB7QNbBlNii4zvWxiJjgCWClWmKfzuEM1T0d98QbNeUhdYsxlkkR-We40BWSh4ech2P9FaI4NuFjpjGhvSBt2byrqb4ACJUrmglTEYWeVhJkTE2Zial746V-EBG8GCp4Jr0SV5aywDRwkoQbgOPWRypQHhZcKHK7ZU_Tj6cinSzBg0dyPkf0CU7m_cEygFMz3_EhuEs0cgj7GM0m79zOxiQ7Vk74jvvJ7unH7Zp6f0UgZnvrq3dcjXfkaUQvk5agU0DHj7BYUuHcgXjldK7ixST5ooR2sKmgtipBQqVT-mkU88vO6S92vfcS8MAixWi0IqdZ7QtWb4zZDckXAvKFjUv-yOJb-Q.17I9zD54M4HqdeiaSh8zI1RCHMPE1-ohsZi5EF9NUdA");
            RestResponse response = client.Execute(request);


            if (response.IsSuccessful)
            {

                ListaProducto apiResponse = System.Text.Json.JsonSerializer.Deserialize<ListaProducto>(response.Content);

                if (apiResponse.codigo_respuesta == 0)
                {

                    Conexion bd = new Conexion();

                    bd.Conectar();
                    bd.Begin();

                    try
                    {


                        foreach (ProductoResponse item in apiResponse.productos)
                        {


                            string sql = "INSERT INTO [articuloPagoServicio] ([Servicio],[ClaveProducto],[Producto],[importe],[MaxImporte],[Costo],[TipoReferencia],[Regex],[LongitudMaxima],[Descripcion],[Detalle],[RedesSociales],[Adicional])  " +
                                   "VALUES('" + item.Servicio + "','" + item.ClaveProducto + "','" + item.Producto + "'," + item.Importe + "," + item.MaxImporte + "," + item.Costo + ",'" + item.TipoReferencia + "','" + item.Regex + "'," + item.LongitudMaxima + ",'" + item.Descripcion + "','"+item.Detalle+"','"+item.RedesSociales + "','" + item.Adicional+"' ); ";


                            bd.Command(sql);
                            bd.Transaccion(sql);

                        }
                        bd.Commit();
                        bd.Cerrar();
                    }
                    catch (Exception ex)
                    {
                        bd.Rollback();
                        bd.Cerrar();
                    }
                }


            }

        }

        public void InsertarToken(string token)
        {

            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {
                    string sql = "INSERT INTO tokenServicio (Fecha,token) VALUES(getdate(),'" + token+ "');";

                    bd.Command(sql);
                    bd.Transaccion(sql);
                

                bd.Commit();
                bd.Cerrar();

               
            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                throw new Exception("Error al obtener GetSkuList");
            }


        }

        public TokenServicio ObtenerTokens()
        {
            TokenServicio objToken = null;
            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT Id, Fecha, token FROM tokenServicio where convert(date,Fecha)=convert(date,getdate()) ;";
                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);
                while (dr.Read())
                {
                    objToken = new TokenServicio();
                    objToken.Id = Convert.ToInt32(dr["Id"]);
                    objToken.Fecha = Convert.ToDateTime(dr["Fecha"]);
                    objToken.TokenBearer = dr["token"].ToString();
                    //listaTokens.Add(token);
                }
                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se pudieron obtener los tokens.");
            }
            return objToken;
        }

        public class TokenResponse
        {
            public string token { get; set; }
            public string token_type { get; set; }
            public string expires_in { get; set; }
            public int codigoRespuesta { get; set; }
            public string mensajeRespuesta { get; set; }
        }


        //public class ProductoResponse
        //{
        //    public string Servicio { get; set; }
        //    public string ClaveProducto { get; set; }
        //    public string Producto { get; set; }
        //    public double Importe { get; set; }
        //    public double MaxImporte { get; set; }
        //    public double Costo { get; set; }
        //    public string TipoReferencia { get; set; }
        //    public string Regex { get; set; }
        //    public int LongitudMaxima { get; set; }
        //    public string Oferta { get; set; }
        //}

        //public class ListaProducto
        //{
        //    public List<ProductoResponse> productos { get; set; }
        //    public int codigo_respuesta { get; set; }
        //    public string descripcion_respuesta { get; set; }
        //}

        public class UsuarioServicios
        {
            public int cadena { get; set; }
            public int establecimiento { get; set; }
            public int terminal { get; set; }
            public int cajero { get; set; }
            public string clave { get; set; }
            public string url { get; set; }
        }

        public class TokenServicio
        {
            public int Id { get; set; }
            public DateTime Fecha { get; set; }
            public string TokenBearer { get; set; }
        }


        //public class recargaRespuesta
        //{
        //   public string sku { get; set; }
        //public int no_transaccion { get; set; }
        //public string fecha_hora { get; set; }
        //public int codigo_respuesta { get; set; }
        //public string descripcion_respuesta { get; set; }
        //public int no_autorizacion { get; set; }
        //public string instruccion1 { get; set; }
        //public string instruccion2 { get; set; }
        //public string fecha_hora_solicitud { get; set; }
        //public string fecha_hora_respuesta { get; set; }
        //}


        public class servicioRespuesta
        {
            public string referencia1 { get; set; }
            public string referencia2 { get; set; }
            public decimal monto { get; set; }
            public string sku { get; set; }
            public int no_transaccion { get; set; }
            public string fecha_hora { get; set; }
            public int codigo_respuesta { get; set; }
            public string descripcion_respuesta { get; set; }
            public int no_autorizacion { get; set; }
            public string instruccion1 { get; set; }
            public string instruccion2 { get; set; }
            public string fecha_hora_solicitud { get; set; }
            public string fecha_hora_respuesta { get; set; }

            public string responseCompleta { get; set; }
            public int id_servicio { get; internal set; }
            public int reintento { get; internal set; }
            public string peticion { get; internal set; }
            public string respuesta { get; internal set; }
        }


        public class consultaRespuestaServicio
        {
            public string referencia1 { get; set; }
            public string referencia2 { get; set; }
            public string sku { get; set; }
            public int no_transaccion { get; set; }
            public string fecha_hora { get; set; }
            public int codigo_respuesta { get; set; }
            public string descripcion_respuesta { get; set; }
            public int no_autorizacion { get; set; }
            public string instruccion1 { get; set; }
            public string instruccion2 { get; set; }
            public string fecha_hora_solicitud { get; set; }
            public string fecha_hora_respuesta { get; set; }

            public string peticion { get; set; }
            public string respuestaCompleta { get; set; }
        }


        //public class RecargaInfo
        //{
        //    public string telefono { get; set; }
        //    public string sku { get; set; }
        //    public int no_transaccion_recarga { get; set; }
        //    public string fecha_hora_recarga { get; set; }
        //    public int no_transaccion { get; set; }
        //    public string fecha_hora { get; set; }
        //}




    }




}

