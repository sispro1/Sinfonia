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

namespace WindowsForms.Recargas
{
    class RecargasS
    {

        public infoRecarga infoRecarga;

        public RecargasS(infoRecarga _infoRecarga)
        {
            infoRecarga = _infoRecarga;
        }

        public UsuarioRecargas obtenerDatosUsuario()
        {

            UsuarioRecargas usuario = new UsuarioRecargas();

            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT cadena, establecimiento, terminal, cajero, clave,url FROM usuarioRecargas; ";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    usuario = new UsuarioRecargas();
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
            UsuarioRecargas usuario = obtenerDatosUsuario();

            var options = new RestClientOptions(VariablesGlobales.urlRecargas)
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



        

        public bool realizarRecarga(infoRecarga infoRecarga)
        {
            //bool recargaRealizada = false;

            //InfoRecarga objRecarga = obtenerDatosRecarga(infoRecarga);
            //string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

            //recargaRespuesta apiResponse = ValidarRexarga(json);

            //if(apiResponse!=null && apiResponse.CodigoRespuesta == 0)
            //{
            //    recargaRealizada = true;
            //}


            //return recargaRealizada;


            bool recargaRealizada = false;

            InfoRecarga objRecarga = obtenerDatosRecarga(infoRecarga);
            string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);

            recargaRespuesta apiResponse = ValidarRecarga(json);

            //guardarPeticion(json,true, objRecarga.no_transaccion);

            if (apiResponse != null && (apiResponse.codigo_respuesta == 0 && apiResponse.no_autorizacion>0))
            {
                GuardarRespuesta(apiResponse,json,apiResponse.responseCompleta);

                recargaRealizada = true;
            }
            else if (apiResponse == null || apiResponse.codigo_respuesta == -600 || apiResponse.codigo_respuesta == 71)
            {
                if(apiResponse != null)
                {
                    GuardarRespuesta(apiResponse,json, apiResponse.responseCompleta);
                    ActualizarRespuesta(apiResponse.no_transaccion,apiResponse.codigo_respuesta,apiResponse.descripcion_respuesta);
                }

                recargaRealizada = ConsultarRecargaConReintentos(objRecarga);
            }
            else
            {
                GuardarRespuesta(apiResponse, json, apiResponse.responseCompleta);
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


                string sql = " update recargas_ventas set id_estado=4,  rcode = "+codigo_respuesta+", rcode_description = '"+descripcion_respuesta+"' where transaccion_recarga ="+ no_transaccion;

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

        public void GuardarRespuesta(recargaRespuesta respuesta,string _peticion,string _respuesta)
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {
                infoRecarga.rcode = respuesta.codigo_respuesta;
                infoRecarga.rcode_description = respuesta.descripcion_respuesta;

                string sql = "INSERT INTO Respuesta (telefono, valor, no_transaccion, fecha_hora, codigo_respuesta, " +
                             "descripcion_respuesta, no_autorizacion, fecha_hora_solicitud, fecha_hora_respuesta, sku, " +
                             "cve_estado, instruccion1, instruccion2, country_code,peticion,respuesta, mobile_country_code,id_recarga) VALUES (" +
                             "'" + respuesta.telefono + "', " +
                             respuesta.valor + ", " +
                             respuesta.no_transaccion + ", '" +
                             respuesta.fecha_hora + "', " +
                             respuesta.codigo_respuesta + ", '" +
                             respuesta.descripcion_respuesta + "', " +
                             respuesta.no_autorizacion + ", '" +
                             respuesta.fecha_hora_solicitud + "', '" +
                             respuesta.fecha_hora_respuesta + "', '" +
                             respuesta.sku + "', '" +
                             respuesta.cve_estado + "', '" +
                             respuesta.instruccion1 + "', '" +
                             respuesta.instruccion2 + "', '" +
                             respuesta.country_code + "', '" +
                             _peticion + "', '" +
                             _respuesta + "', '" +
                             respuesta.mobile_country_code + "'," +
                             infoRecarga.id_recarga+");";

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

        public void GuardarRespuesta(consultaRespuesta respuesta, int no_transaccion)
        {
            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {

                infoRecarga.rcode = respuesta.codigo_respuesta;
                infoRecarga.rcode_description = respuesta.descripcion_respuesta;
                string sql = "INSERT INTO Respuesta (telefono, valor, no_transaccion, fecha_hora, codigo_respuesta, " +
                             "descripcion_respuesta, no_autorizacion, fecha_hora_solicitud, fecha_hora_respuesta, sku, " +
                             "cve_estado, instruccion1, instruccion2, country_code,peticion,respuesta, mobile_country_code,id_recarga,reintento) VALUES (" +
                             "'" + respuesta.telefono + "', " +
                             0 + ", " +
                             no_transaccion + ", '" +
                             respuesta.fecha_hora + "', " +
                             respuesta.codigo_respuesta + ", '" +
                             respuesta.descripcion_respuesta + "', " +
                             respuesta.no_autorizacion + ", '" +
                             respuesta.fecha_hora_solicitud + "', '" +
                             respuesta.fecha_hora_respuesta + "', '" +
                             respuesta.sku + "', '" +
                             "" + "', '" +
                             respuesta.instruccion1 + "', '" +
                             respuesta.instruccion2 + "', '" +
                             "" + "', '" +
                             respuesta.peticion + "', '" +
                             respuesta.respuestaCompleta + "', '" +
                             "" + "',"+
                             infoRecarga.id_recarga+"," +
                              respuesta.no_transaccion+");";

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












        private bool ConsultarRecargaConReintentos(InfoRecarga infoRecarga)
        {
            bool recargaExitosa = false;
            int intentos = 7;
            int intervalo = 5000; // 5 segundos
            DateTime inicio = DateTime.Now;

            for (int i = 0; i < intentos; i++)
            {
                if (i>0)
                System.Threading.Thread.Sleep(intervalo);

                consultaRespuesta apiResponse = ConsultaRecarga(infoRecarga,i);

                if (apiResponse != null && (apiResponse.codigo_respuesta == 0 && apiResponse.no_autorizacion>0 ))
                {
                    GuardarRespuesta(apiResponse,infoRecarga.no_transaccion);
                    recargaExitosa = true;
                    break;
                }
                else if (apiResponse == null || apiResponse.codigo_respuesta == -600 || apiResponse.codigo_respuesta == 71)
                {
                    // Continúa intentando
                    GuardarRespuesta(apiResponse, infoRecarga.no_transaccion);
                    ActualizarRespuesta(infoRecarga.no_transaccion, apiResponse.codigo_respuesta, apiResponse.descripcion_respuesta);
                }
                else if(apiResponse != null)
                {
                    GuardarRespuesta(apiResponse, infoRecarga.no_transaccion);
                    ActualizarRespuesta(infoRecarga.no_transaccion, apiResponse.codigo_respuesta, apiResponse.descripcion_respuesta);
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





        public consultaRespuesta ConsultaRecarga(InfoRecarga infoRecarga, int i)
        {

            RecargaInfo objRecarga = obtenerDatosRecargaConsulta(infoRecarga,i);
            string json = JsonConvert.SerializeObject(objRecarga, Formatting.Indented);


            consultaRespuesta apiResponse = null;

            var options = new RestClientOptions(VariablesGlobales.urlRecargas)
            {
                MaxTimeout = -1,
            };

            var client = new RestClient(options);
            var request = new RestRequest("/api/tae/consulta", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + VariablesGlobales.token);
            request.AddStringBody(json, DataFormat.Json);
            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                apiResponse = System.Text.Json.JsonSerializer.Deserialize<consultaRespuesta>(response.Content);
            }
            else
            {
                apiResponse =new consultaRespuesta();
            }

            apiResponse.peticion = json;
            apiResponse.respuestaCompleta = response.Content;
            return apiResponse;
        }





        private recargaRespuesta ValidarRecarga(string json)
        {
            recargaRespuesta apiResponse = null;
            var options = new RestClientOptions(VariablesGlobales.urlRecargas)
            {
                MaxTimeout = -1,
            };

            var client = new RestClient(options);
            var request = new RestRequest("/api/tae/recarga", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", "Bearer " + VariablesGlobales.token);
            request.AddStringBody(json, DataFormat.Json);
            RestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                 apiResponse = System.Text.Json.JsonSerializer.Deserialize<recargaRespuesta>(response.Content);
                
            }
            else
            {
                apiResponse= new recargaRespuesta();
            }
            apiResponse.responseCompleta = "";// response.Content;
            return apiResponse;
        }

        private InfoRecarga obtenerDatosRecarga(infoRecarga infoRecarga)
        {

            DateTime now = DateTime.Now;
            string formattedDate = now.ToString("dd/MM/yyyy HH:mm:ss");

            int numTransaccion= obtenerTransaccion(infoRecarga.id_recarga);

            string claveEstado = obtenerClaveEstado(Sesion.usuario.idSucursal);

            InfoRecarga obj = new InfoRecarga
            {
                telefono = infoRecarga.tel,
                sku = infoRecarga.sku,
                no_transaccion = numTransaccion,
                fecha_hora = formattedDate,
                cve_estado = claveEstado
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
                case 55:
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


        private int obtenerTransaccion(int id_recarga)
        {

            int numeroTrans = 0;
            try
            {
                Conexion bd = new Conexion();
                string sql = "select transaccion_recarga from recargas_ventas where id_recarga="+id_recarga;
                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);
                while (dr.Read())
                {

                    numeroTrans = Convert.ToInt32(dr["transaccion_recarga"]);
                   
                    
                }
                bd.Cerrar();
            }
            catch (Exception)
            {
                throw new Exception("No se pudieron obtener los tokens.");
            }
            return numeroTrans;
        }

        private RecargaInfo obtenerDatosRecargaConsulta(InfoRecarga infoRecarga, int i)
        {
            DateTime now = DateTime.Now;
            string formattedDate = now.ToString("dd/MM/yyyy HH:mm:ss");

            RecargaInfo obj = new RecargaInfo
            {
                telefono = infoRecarga.telefono,
                sku = infoRecarga.sku,
                no_transaccion_recarga = infoRecarga.no_transaccion,
                fecha_hora = infoRecarga.fecha_hora,
                no_transaccion =(i+1),
                fecha_hora_recarga= formattedDate
            };


            return obj;
        }

        public class InfoRecarga
        {
            public string telefono { get; set; }
            public string sku { get; set; }
            public int no_transaccion { get; set; }
            public string fecha_hora { get; set; }
            public string cve_estado { get; set; }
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

            var options = new RestClientOptions("https://mtcpos1.com.mx/MTCenter.Rest.Clientes")
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/api/tae/productos", Method.Get);
            request.AddHeader("Authorization", "Bearer eyJhbGciOiJBMjU2S1ciLCJlbmMiOiJBMjU2Q0JDLUhTNTEyIiwidHlwIjoiSldUIn0.bO4B2sIMaLpyJ92Ky8T5BljGdhA47VyVE9KGleuRockKcjqFBW8J9fBEdCxzT9fCyhRb4S09_EQu5yWznpv8bGVZSiO2TTHJ.ZGo1Ph5bFEN1z8h0yXxg5g.LxOdHLJxuP9eRh1xYTG9DChZaxWi91OFg5AMwLzoEwYPPB61ShiitEr3JA5YAHvqLzO_wLzOkZn3R50mKmAONw9nBrPDKn7uVFUaFAj5GSd4S_nQhhTfl9EU8jY5afyH9hSf6KK5xYpGvufRBTDNViHU9YdN8a7FYZdDdY6-tUsDDdIebcZ8phkJ5dBFgE8yWajVP52AGwIcOR3a-IghnBrEkz4Wfq7xNIwJDVHKzCtBNeLHBWH3C0316HVrCtTmpnvcRZzWDx0m_KeHV5OTAaFl4mTQVVpsWgd2cvymcbfFHG309NVHux2oDusrPwFcQj7nDp5DvXUVRWfaoHhMi35shRBadvh-AC3hWhdDMWRoZVYSY8nblysnyn7QGj0uO8cgg9xhmuP1zM8C_qPDUKh1YLtiEyrIOgKuJztnSjN6BY6CzIGesN4EY5kB72PuVEVQw8lTF2cLGqiFoUagIqJt35L3ne88ArUrF7wY5O9PUsBo8x5bRanrzKL1ZABjbQYQeTlXP0hUIsVC2BOf4rm47SodCCOH5pKOX1BE19Zum4FaqftWeBRhJ3Kwf180.OqPJuT-SJ6n1ykXjPLw41njilTO_J9I3E1faREmNIjw");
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

        }

        public void InsertarToken(string token)
        {

            Conexion bd = new Conexion();

            bd.Conectar();
            bd.Begin();

            try
            {
                    string sql = "INSERT INTO tokenRecarga (Fecha,token) VALUES(getdate(),'" + token+ "');";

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

        public Token ObtenerTokens()
        {
            Token objToken = null;
            try
            {
                Conexion bd = new Conexion();
                string sql = "SELECT Id, Fecha, token FROM tokenRecarga where convert(date,Fecha)=convert(date,getdate()) ;";
                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);
                while (dr.Read())
                {
                    objToken = new Token();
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


        public class ProductoResponse
        {
            public string Servicio { get; set; }
            public string ClaveProducto { get; set; }
            public string Producto { get; set; }
            public double Importe { get; set; }
            public double MaxImporte { get; set; }
            public double Costo { get; set; }
            public string TipoReferencia { get; set; }
            public string Regex { get; set; }
            public int LongitudMaxima { get; set; }
            public string Oferta { get; set; }
        }

        public class ListaProducto
        {
            public List<ProductoResponse> productos { get; set; }
            public int codigo_respuesta { get; set; }
            public string descripcion_respuesta { get; set; }
        }

        public class UsuarioRecargas
        {
            public int cadena { get; set; }
            public int establecimiento { get; set; }
            public int terminal { get; set; }
            public int cajero { get; set; }
            public string clave { get; set; }
            public string url { get; set; }
        }

        public class Token
        {
            public int Id { get; set; }
            public DateTime Fecha { get; set; }
            public string TokenBearer { get; set; }
        }


        public class recargaRespuesta
        {
            public string telefono { get; set; }
            public decimal valor { get; set; }
            public int no_transaccion { get; set; }
            public string fecha_hora { get; set; }
            public int codigo_respuesta { get; set; }
            public string descripcion_respuesta { get; set; }
            public int no_autorizacion { get; set; }
            public string fecha_hora_solicitud { get; set; }
            public string fecha_hora_respuesta { get; set; }
            public string sku { get; set; }
            public string cve_estado { get; set; }
            public string instruccion1 { get; set; }
            public string instruccion2 { get; set; }
            public string country_code { get; set; }
            public string mobile_country_code { get; set; }

            public string responseCompleta { get; set; }
        }


        public class consultaRespuesta
        {
            public string telefono { get; set; }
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


        public class RecargaInfo
        {
            public string telefono { get; set; }
            public string sku { get; set; }
            public int no_transaccion_recarga { get; set; }
            public string fecha_hora_recarga { get; set; }
            public int no_transaccion { get; set; }
            public string fecha_hora { get; set; }
        }




    }




}

