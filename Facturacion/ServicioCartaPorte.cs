using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Threading;
using Core.Modelos;
using Profact.TimbraCFDI40;
using System.Xml.Serialization;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using System.Linq;
using static Facturacion.DatosFacturacion;
using Profact.TimbraCFDI;
using Facturacion.CartaPorte;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Font = iTextSharp.text.Font;
using Rectangle = iTextSharp.text.Rectangle;

namespace Facturacion
{


    public class ServicioCartaPorte
    {
        private int ta = 0;
        private decimal tu = 0;
        private decimal de = 0;
        private decimal st = 0;
        private decimal iva = 0;
        private decimal ieps = 0;
        private decimal tl = 0;
        private int tm = 0;
        private int id_sesion = Sesion.usuario.idUsuario;
        private int id_sucursal = Sesion.usuario.idSucursal;
        int id_cons = 0;
        int id_consNuevo = 0;

        DateTime val = DateTime.Now;

        string fec = "";

        private bool ambienteProductivo = false;

        //Deberá escoger un RFC de la lista ...\ArchivosPrueba\Lista RFCs pruebas.xlsx, según su necesidad de timbrado.
        private string rfcEmisor = "IIA040805DZ4";

        //Se deberá especificar el token de usuario integrador
        //Ambiente de pruebas = mvpNUXmQfK8=
        //Ambiente de producción = Esta será asignado por el proveedor al pasar el ambiente productivo
        private string usuarioIntegrador = "mvpNUXmQfK8=";


        public string NuevoUUID { get; set; }

        private Stack idma = new Stack();
        private DatosFacturacion.Receptor receptor = new DatosFacturacion.Receptor();
        private DatosFacturacion.Emisor emisor = new DatosFacturacion.Emisor();
        private DatosFacturacion.Comprobante comprobante = new DatosFacturacion.Comprobante();
        //private GenerarFacturaPDF.GenerarPDFCarta genPDF = new GenerarFacturaPDF.GenerarPDFCarta();
        private DatosFacturacion.Concepto[] concepto;
        List<Registros> lstRegistro = new List<Registros>();
        private List<DetalleMovimiento> detalles;
        private List<ResumenDestino> resumenes;
        private List<Destino> destinos;
        private List<string> materialPeligroso;
        private Destino origen;
        Conductor conductorSeleccionado;
        Camion camionSeleccionado;
        DateTime fechaSalida;
        private string ruta;

        public ServicioCartaPorte()
        {

        }
        public ServicioCartaPorte(int idConsolidacion)
        {

        }

        public ServicioCartaPorte(List<DetalleMovimiento> detalles, List<ResumenDestino> resumenes, Conductor _conductorSeleccionado, Camion _camionSeleccionado, DateTime _horaSalida, string _ruta)
        {
            this.detalles = detalles;
            this.resumenes = resumenes;
            this.camionSeleccionado = _camionSeleccionado;
            this.conductorSeleccionado = _conductorSeleccionado;
            this.ruta = _ruta;



            string formatoDeseado = _horaSalida.ToString("yyyy-MM-ddTHH:mm:ss");

            this.fechaSalida = Convert.ToDateTime(formatoDeseado);

            destinos = llenarDestinos();

            origen = llenarOrigen();

            this.materialPeligroso = llenarMaterialesPeligrosos();
        }

        private List<string> llenarMaterialesPeligrosos()
        {

            List<string> materiales = new List<string>();
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                // Obtener la lista de IdSucursal únicos



                string sql = "select * from materialPeligroso";

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {


                    string material = dr.GetString(0);

                    materiales.Add(material);
                }

                bd.Cerrar();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar los Materiales Peligrosos: {ex.Message}");
            }

            return materiales;
        }

        private Destino llenarOrigen()
        {
            Destino origen = null;
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                // Obtener la lista de IdSucursal únicos



                string sql = "SELECT idUbicacionOrigen, '' AS RFC, '' AS nombreRemitente, '' AS fechaHoraLlegada, 0 AS distancia, calle, numeroExterior, colonia, localidad, '' AS referencia, municipio, estado, codigopostal " +
                             "FROM sucursal WHERE id_sucursal = " + Sesion.usuario.idSucursal;

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    origen = new Destino
                    {
                        Index = 0,
                        IDUbicacion = dr.GetString(0),
                        RFCRemitenteDestinatario = "",
                        NombreRemitenteDestinatario = "AbarrotesCasaVargas",
                        FechaHoraSalidaLlegada = "",
                        DistanciaRecorrida = 0,
                        Calle = dr.GetString(5),
                        NumeroExterior = dr.GetString(6),
                        Colonia = dr.GetString(7),
                        Localidad = dr.GetString(8),
                        Referencia = dr.GetString(9),
                        Municipio = dr.GetString(10),
                        Estado = dr.GetString(11),
                        CodigoPostal = dr.GetString(12)
                    };

                }

                bd.Cerrar();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar los destinos: {ex.Message}");
            }

            return origen;
        }

        private List<Destino> llenarDestinos()
        {
            List<Destino> destinos = new List<Destino>();
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                // Obtener la lista de IdSucursal únicos
                var idsSucursales = resumenes.Select(r => r.IdSucursal).Distinct().ToList();

                foreach (var resumen in resumenes)
                {
                    string sql = "SELECT idUbicaciondestino, '' AS RFC, '' AS nombreRemitente, '' AS fechaHoraLlegada, 0 AS distancia, calle, numeroExterior, colonia, localidad, '' AS referencia, municipio, estado, codigopostal " +
                                 "FROM sucursal WHERE id_sucursal = " + resumen.IdSucursal;

                    bd.Conectar();
                    SqlDataReader dr = bd.consulta_sql(sql);

                    while (dr.Read())
                    {
                        Destino destino = new Destino
                        {
                            Index = resumen.Index,
                            idSucursal = resumen.IdSucursal,
                            IDUbicacion = dr.GetString(0),
                            RFCRemitenteDestinatario = "ACV850817FR6",
                            NombreRemitenteDestinatario = "Abarrotes Casa Vargas",
                            FechaHoraSalidaLlegada = resumen.HoraLlegada,
                            DistanciaRecorrida = resumen.Distancia,
                            tiempoLlegada = resumen.tiempo,
                            Calle = dr.GetString(5),
                            NumeroExterior = dr.GetString(6),
                            Colonia = dr.GetString(7),
                            Localidad = dr.GetString(8),
                            Referencia = dr.GetString(9),
                            Municipio = dr.GetString(10),
                            Estado = dr.GetString(11),
                            CodigoPostal = dr.GetString(12)
                        };
                        destinos.Add(destino);
                    }

                    bd.Cerrar();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar los destinos: {ex.Message}");
            }

            return destinos;
        }



        public void GenerarCartaPorte()
        {
            //Ejemplo de timbrado de CFDI v4.0 haciendo uso de las clases serializables para el llenado de la información

            //Inicializamos el conector, el parámetro indica el ambiente que deseamos utilizar
            //Profact.TimbraCFDI40.Conector conector = new Profact.TimbraCFDI40.Conector(ambienteProductivo);
            Configuracion config = new Configuracion();
            Profact.TimbraCFDI40.Conector conector = new Profact.TimbraCFDI40.Conector(config.Conector());


            //Establecemos las credenciales para el permiso de conexión
            conector.EstableceCredenciales(config.Credencial());
            //conector.EstableceCredenciales(usuarioIntegrador);

            //Creamos un objeto comprobante por medio de la entidad Comprobante 
            Profact.TimbraCFDI40.Comprobante comprobante = new Profact.TimbraCFDI40.Comprobante();

            //A continuación se muestran diferentes escenarios de timbrado de CFDI v4.0, puedes comentar/descomentar el código según el escenario que deseas probar

            //Por lo anterior se generaria el primer ejemplo que no esta comentado "Comprobante Ingreso 4.0"



            string idCCP = GenerarIdCCP();


            string nuevo = idCCP.Substring(3, idCCP.Length - 3);

            nuevo = "CCC" + nuevo;


            #region Comprobante Complemento Carta Porte 3.1 - Autotransporte - Traslado CFDI 4.0

            comprobante.Serie = "CCP" + Sesion.usuario.cveSucursal;
            comprobante.Folio = obtenerFolio();
            comprobante.Version = "4.0";
            comprobante.Fecha = DateTime.Now;
            comprobante.TipoDeComprobante = "T";
            comprobante.Total = 0;
            comprobante.SubTotal = 0;
            comprobante.LugarExpedicion = "06300";
            comprobante.Moneda = "XXX";
            comprobante.Exportacion = "01";

            ////Llenamos datos del emisor
            //comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
            //comprobante.Emisor.Rfc = "IIA040805DZ4";
            //comprobante.Emisor.Nombre = "INDISTRIA ILUMINADORA DE ALMACENES";
            //comprobante.Emisor.RegimenFiscal = "601";


            //PRODUCCION
            comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
            comprobante.Emisor.Rfc = "ACV850817FR6";
            comprobante.Emisor.Nombre = "ABARROTES CASA VARGAS";
            comprobante.Emisor.RegimenFiscal = "601";



            ////Llena datos del receptor
            //comprobante.Receptor = new Profact.TimbraCFDI40.ComprobanteReceptor();
            //comprobante.Receptor.Rfc = "IIA040805DZ4";
            //comprobante.Receptor.Nombre = "INDISTRIA ILUMINADORA DE ALMACENES";
            //comprobante.Receptor.RegimenFiscalReceptor = "626";
            //comprobante.Receptor.UsoCFDI = "S01";
            //comprobante.Receptor.DomicilioFiscalReceptor = "62661";



            //Produccion
            comprobante.Receptor = new Profact.TimbraCFDI40.ComprobanteReceptor();
            comprobante.Receptor.Rfc = "ACV850817FR6";
            comprobante.Receptor.Nombre = "ABARROTES CASA VARGAS";
            comprobante.Receptor.RegimenFiscalReceptor = "601";
            comprobante.Receptor.UsoCFDI = "S01";
            comprobante.Receptor.DomicilioFiscalReceptor = "07300";






            //Llenamos los conceptos
            //comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[detalles.Count];

            //Concepto 1
            //comprobante.Conceptos[0] = new Profact.TimbraCFDI40.ComprobanteConcepto();
            //comprobante.Conceptos[0].Cantidad = 1;
            //comprobante.Conceptos[0].Unidad = "SERVICIO";
            //comprobante.Conceptos[0].ClaveUnidad = "E48";
            //comprobante.Conceptos[0].Descripcion = "FLETE";
            //comprobante.Conceptos[0].ValorUnitario = 25000.00m;
            //comprobante.Conceptos[0].Importe = 25000.00m;
            //comprobante.Conceptos[0].NoIdentificacion = "01";
            //comprobante.Conceptos[0].ClaveProdServ = "78101802";
            //comprobante.Conceptos[0].ObjetoImp = "01";


            //// Inicializa el array de conceptos con el tamaño de la lista de detalles
            //comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[detalles.Count];

            //// Llena cada concepto usando un bucle for
            //for (int i = 0; i < detalles.Count; i++)
            //{
            //    var detalle = detalles[i];

            //    comprobante.Conceptos[i] = new Profact.TimbraCFDI40.ComprobanteConcepto
            //    {
            //        Cantidad = detalle.Cantidad,
            //        Unidad = detalle.DescripcionUnidad,
            //        ClaveUnidad = detalle.ClaveSatUnidad,
            //        Descripcion = detalle.DescSuper,
            //        ValorUnitario = 0,
            //        Importe = 0,
            //        NoIdentificacion = detalle.Clave,
            //        ClaveProdServ = detalle.ClaveSat,
            //        ObjetoImp = "01"
            //    };
            //}


            var agrupadosPorClave = detalles
    .GroupBy(d => d.Clave)
    .Select(grupo => new
    {
        Clave = grupo.Key,
        Detalles = grupo.ToList(),
        CantidadTotal = grupo.Sum(d => d.Cantidad), // Suma de las cantidades
        ImporteTotal = grupo.Sum(d => d.CostoUnitario * d.Cantidad), // Ejemplo de cálculo
    })
    .ToList();

            // Inicializa el array de conceptos con el tamaño de los grupos
            comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[agrupadosPorClave.Count];

            // Llena cada concepto usando un bucle for, después del agrupamiento
            for (int i = 0; i < agrupadosPorClave.Count; i++)
            {
                var grupo = agrupadosPorClave[i];

                comprobante.Conceptos[i] = new Profact.TimbraCFDI40.ComprobanteConcepto
                {
                    Cantidad = grupo.CantidadTotal, // Usa la cantidad total del grupo
                    Unidad = grupo.Detalles.First().DescripcionUnidad, // Usa la unidad del primer detalle
                    ClaveUnidad = grupo.Detalles.First().ClaveSatUnidad, // Usa la clave unidad del primer detalle
                    Descripcion = grupo.Detalles.First().DescSuper, // Usa la descripción del primer detalle
                    ValorUnitario = 0, // Puedes calcularlo si es necesario
                    Importe = 0, // Usa el importe total del grupo
                    NoIdentificacion = grupo.Clave, // Usa la clave agrupada
                    ClaveProdServ = grupo.Detalles.First().ClaveSat, // Usa la clave prod/serv del primer detalle
                    ObjetoImp = "01"
                };
            }



            decimal totalDistancia = (from a in resumenes
                                      select a.Distancia).Sum();

            //Llenamos clase carta porte 3.0
            Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte cartaPorte31 = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte();
            cartaPorte31.Version = "3.1";
            cartaPorte31.IdCCP = nuevo.ToUpper(); //"CCCBCD94-870A-4332-A52A-A52AA52AA52A";
            cartaPorte31.TranspInternac = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTranspInternac.No;

            cartaPorte31.TotalDistRec = totalDistancia; //Suma de la distancias recorridas entre el origen y el destino de la seccion UBICACION
            cartaPorte31.TotalDistRecSpecified = true;


            //cartaPorte31.RegistroISTMO = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteRegistroISTMO.Sí;
            //cartaPorte31.UbicacionPoloOrigen = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_RegistroISTMO.Item01;
            //cartaPorte31.UbicacionPoloDestino = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_RegistroISTMO.Item01;



            ////Nodo Ubicaciones
            cartaPorte31.Ubicaciones = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion[resumenes.Count + 1];



            //cartaPorte31.Ubicaciones[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion();
            //cartaPorte31.Ubicaciones[0].IDUbicacion = "OR101010";
            //cartaPorte31.Ubicaciones[0].TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Origen;
            //cartaPorte31.Ubicaciones[0].RFCRemitenteDestinatario = "ACV850817FR6";
            //cartaPorte31.Ubicaciones[0].NombreRemitenteDestinatario = "Abarrotes Casa Vargas";
            //cartaPorte31.Ubicaciones[0].FechaHoraSalidaLlegada = Convert.ToDateTime("2021-11-01T00:00:00");

            //cartaPorte31.Ubicaciones[0].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio();
            //cartaPorte31.Ubicaciones[0].Domicilio.Calle = "Prueba Calle";
            //cartaPorte31.Ubicaciones[0].Domicilio.NumeroExterior = "211";
            //cartaPorte31.Ubicaciones[0].Domicilio.Colonia = "2290";
            //cartaPorte31.Ubicaciones[0].Domicilio.Localidad = "09";
            //cartaPorte31.Ubicaciones[0].Domicilio.Municipio = "057";
            //cartaPorte31.Ubicaciones[0].Domicilio.Estado = "MEX";
            //cartaPorte31.Ubicaciones[0].Domicilio.Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX;
            //cartaPorte31.Ubicaciones[0].Domicilio.CodigoPostal = "53100";


            cartaPorte31.Ubicaciones[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion();
            cartaPorte31.Ubicaciones[0].IDUbicacion = origen.IDUbicacion;
            cartaPorte31.Ubicaciones[0].TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Origen;
            cartaPorte31.Ubicaciones[0].RFCRemitenteDestinatario = "ACV850817FR6";
            cartaPorte31.Ubicaciones[0].NombreRemitenteDestinatario = "Abarrotes Casa Vargas";
            cartaPorte31.Ubicaciones[0].FechaHoraSalidaLlegada = fechaSalida;

            cartaPorte31.Ubicaciones[0].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio();
            cartaPorte31.Ubicaciones[0].Domicilio.Calle = origen.Calle;
            cartaPorte31.Ubicaciones[0].Domicilio.NumeroExterior = origen.NumeroExterior;

            if (!string.IsNullOrEmpty(origen.Colonia))
            {
                cartaPorte31.Ubicaciones[0].Domicilio.Colonia = origen.Colonia;
            }

            // Solo asignar Localidad si no está vacía
            if (!string.IsNullOrEmpty(origen.Localidad))
            {
                cartaPorte31.Ubicaciones[0].Domicilio.Localidad = origen.Localidad;
            }

            // Solo asignar Municipio si no está vacío
            if (!string.IsNullOrEmpty(origen.Municipio))
            {
                cartaPorte31.Ubicaciones[0].Domicilio.Municipio = origen.Municipio;
            }

            if (!string.IsNullOrEmpty(origen.Estado))
            {
                cartaPorte31.Ubicaciones[0].Domicilio.Estado = origen.Estado;
            }



            cartaPorte31.Ubicaciones[0].Domicilio.Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX;
            cartaPorte31.Ubicaciones[0].Domicilio.CodigoPostal = origen.CodigoPostal;



            ////cartaPorte31.Ubicaciones[1] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion();
            ////cartaPorte31.Ubicaciones[1].IDUbicacion = "DE202020";
            ////cartaPorte31.Ubicaciones[1].TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Destino;
            ////cartaPorte31.Ubicaciones[1].RFCRemitenteDestinatario = "ACV850817FR6";
            ////cartaPorte31.Ubicaciones[1].NombreRemitenteDestinatario = "Abarrotes Casa Vargas";
            ////cartaPorte31.Ubicaciones[1].FechaHoraSalidaLlegada = Convert.ToDateTime("2021-11-01T00:00:00");
            ////cartaPorte31.Ubicaciones[1].DistanciaRecorrida = 1;
            ////cartaPorte31.Ubicaciones[1].DistanciaRecorridaSpecified = true;

            ////cartaPorte31.Ubicaciones[1].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio();
            ////cartaPorte31.Ubicaciones[1].Domicilio.Calle = "Prueba Calle";
            ////cartaPorte31.Ubicaciones[1].Domicilio.NumeroExterior = "214";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Colonia = "2290";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Localidad = "09";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Referencia = "Casa blanca 2";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Municipio = "057";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Estado = "MEX";
            ////cartaPorte31.Ubicaciones[1].Domicilio.Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX;
            ////cartaPorte31.Ubicaciones[1].Domicilio.CodigoPostal = "53100";
            ///

            // Inicializa el array de ubicaciones con el tamaño de la lista de destinos más 1, porque empezamos desde el índice 1
            //cartaPorte31.Ubicaciones = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion[destinos.Count + 1];

            // Llena cada ubicación usando un bucle for, comenzando desde el índice 1
            DateTime horaLLEgadaDestino;
            horaLLEgadaDestino = DateTime.Now;
            for (int i = 0; i < destinos.Count; i++)
            {
                var destino = destinos[i];
                int ubicacionIndex = destino.Index;



                if (i == 0)
                {
                    horaLLEgadaDestino = fechaSalida.AddHours(Convert.ToDouble(destino.tiempoLlegada));
                }
                else
                {
                    horaLLEgadaDestino = horaLLEgadaDestino.AddHours(Convert.ToDouble(destino.tiempoLlegada + Convert.ToDecimal(1.5)));
                }

                cartaPorte31.Ubicaciones[ubicacionIndex] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion
                {
                    IDUbicacion = destino.IDUbicacion,
                    TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Destino,
                    RFCRemitenteDestinatario = destino.RFCRemitenteDestinatario,
                    NombreRemitenteDestinatario = destino.NombreRemitenteDestinatario,
                    FechaHoraSalidaLlegada = Convert.ToDateTime(horaLLEgadaDestino.ToString("yyyy-MM-ddTHH:mm:ss")),  //Convert.ToDateTime(destino.FechaHoraSalidaLlegada),
                    DistanciaRecorrida = destino.DistanciaRecorrida,
                    DistanciaRecorridaSpecified = true,
                    Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio
                    {
                        Calle = destino.Calle,
                        NumeroExterior = destino.NumeroExterior,
                        //Colonia = destino.Colonia,
                        //Localidad = destino.Localidad,
                        //Referencia = destino.Referencia,
                        //Municipio = destino.Municipio,
                        Estado = destino.Estado,
                        Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX, // Ajustar si se requiere un valor dinámico
                        CodigoPostal = destino.CodigoPostal
                    }


                };

                // Solo asignar Colonia si no está vacía
                if (!string.IsNullOrEmpty(destino.Colonia))
                {
                    cartaPorte31.Ubicaciones[ubicacionIndex].Domicilio.Colonia = destino.Colonia;
                }

                // Solo asignar Localidad si no está vacía
                if (!string.IsNullOrEmpty(destino.Localidad))
                {
                    cartaPorte31.Ubicaciones[ubicacionIndex].Domicilio.Localidad = destino.Localidad;
                }

                // Solo asignar Municipio si no está vacío
                if (!string.IsNullOrEmpty(destino.Municipio))
                {
                    cartaPorte31.Ubicaciones[ubicacionIndex].Domicilio.Municipio = destino.Municipio;
                }
            }















            //nodo mercancias

            cartaPorte31.Mercancias = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercancias();
            //cartaPorte31.Mercancias.PesoBrutoTotal = 1.0m;
            cartaPorte31.Mercancias.UnidadPeso = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ClaveUnidadPeso.XBX;

            //cartaPorte31.Mercancias.LogisticaInversaRecoleccionDevolucion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasLogisticaInversaRecoleccionDevolucion.Sí;



            var mercanciaDetalles = detalles.GroupBy(d => new { d.IdArticulo, d.ClaveSat, d.DescSuper, d.ClaveSatUnidad })
                .Select(g => new MercanciaDetalle
                {
                    ClaveProdServ = g.Key.ClaveSat,
                    Descripcion = g.Key.DescSuper,
                    ClaveUnidad = g.Key.ClaveSatUnidad,
                    CantidadTotal = g.Sum(x => x.Cantidad),
                    PesoTotal = g.Sum(x => x.Peso),
                    Destinos = g.GroupBy(x => x.IdSucursalDestino).Select(d => new MercanciaDestino
                    {
                        IDDestino = destinos.First(dest => dest.idSucursal == d.Key).IDUbicacion,
                        Cantidad = d.Sum(x => x.Cantidad)
                    }).ToList()
                }).ToList();



            cartaPorte31.Mercancias.NumTotalMercancias = mercanciaDetalles.Count;//c


            cartaPorte31.Mercancias.Mercancia = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia[mercanciaDetalles.Count];
            decimal pesot = 0;

            for (int i = 0; i < mercanciaDetalles.Count; i++)
            {
                var mercancia = mercanciaDetalles[i];
                pesot += mercancia.PesoTotal;
                cartaPorte31.Mercancias.Mercancia[i] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia
                {
                    BienesTransp = mercancia.ClaveProdServ,
                    Descripcion = mercancia.Descripcion,
                    Cantidad = mercancia.CantidadTotal,
                    ClaveUnidad = mercancia.ClaveUnidad,
                    //MaterialPeligroso = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaMaterialPeligroso.No,
                    //MaterialPeligrosoSpecified = true,
                    PesoEnKg = mercancia.PesoTotal,
                    CantidadTransporta = mercancia.Destinos.Select(d => new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta
                    {
                        Cantidad = d.Cantidad,
                        IDOrigen = origen.IDUbicacion, // Usar IDUbicacion del primer destino como origen
                        IDDestino = d.IDDestino
                    }).ToArray()
                };

                if (materialPeligroso.Contains(mercancia.ClaveProdServ))
                {
                    cartaPorte31.Mercancias.Mercancia[i].MaterialPeligroso = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaMaterialPeligroso.No;
                    cartaPorte31.Mercancias.Mercancia[i].MaterialPeligrosoSpecified = true;
                }

            }











            cartaPorte31.Mercancias.PesoBrutoTotal = pesot;
            cartaPorte31.Mercancias.PesoNetoTotal = pesot;
            cartaPorte31.Mercancias.PesoNetoTotalSpecified = true;

            //= 1;


            //cartaPorte31.Mercancias.Mercancia = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia[1];
            //cartaPorte31.Mercancias.Mercancia[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia();

            //cartaPorte31.Mercancias.Mercancia[0].BienesTransp = "11121900";
            //cartaPorte31.Mercancias.Mercancia[0].Descripcion = "Accesorios de equipo de telefonia";
            //cartaPorte31.Mercancias.Mercancia[0].Cantidad = 1.0m;
            //cartaPorte31.Mercancias.Mercancia[0].ClaveUnidad = "XBX";
            //cartaPorte31.Mercancias.Mercancia[0].MaterialPeligroso = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaMaterialPeligroso.No;
            //cartaPorte31.Mercancias.Mercancia[0].MaterialPeligrosoSpecified = true;
            //cartaPorte31.Mercancias.Mercancia[0].PesoEnKg = 1;

            //cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta[1];// aqui va a cuantos destinos diferentes va esa mercancia
            //cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta();

            //cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].Cantidad = 1;
            //cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].IDOrigen = "OR101010";
            //cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].IDDestino = "DE202020";





            //cartaPorte31.Mercancias.Autotransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporte();
            //cartaPorte31.Mercancias.Autotransporte.PermSCT = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_TipoPermiso.TPAF01;
            //cartaPorte31.Mercancias.Autotransporte.NumPermisoSCT = "NumPermisoSCT1";

            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular();
            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.ConfigVehicular = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte.VL;
            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PesoBrutoVehicular = 1;
            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PlacaVM = "plac892";
            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.AnioModeloVM = 2020;

            //cartaPorte31.Mercancias.Autotransporte.Seguros = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteSeguros();
            //cartaPorte31.Mercancias.Autotransporte.Seguros.AseguraRespCivil = "asegurarespcivil";
            //cartaPorte31.Mercancias.Autotransporte.Seguros.PolizaRespCivil = "123456789";


            cartaPorte31.Mercancias.Autotransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporte();
            cartaPorte31.Mercancias.Autotransporte.PermSCT = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_TipoPermiso.TPAF01;
            cartaPorte31.Mercancias.Autotransporte.NumPermisoSCT = "NumPermisoSCT1";



            //var configVehicular = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte.VL;

            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular();
            // Suponiendo que ya tienes el string con el valor "VL"
            string configVehicularString = camionSeleccionado.ConfigVehicular;

            // Convertir el string al enum correspondiente
            Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte configVehicularEnum = (Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte)Enum.Parse(typeof(Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte), configVehicularString);

            // Asignar el valor convertido a la propiedad ConfigVehicular


            //cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.ConfigVehicular = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte.C2;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.ConfigVehicular = configVehicularEnum;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PesoBrutoVehicular = camionSeleccionado.pesobruto;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PlacaVM = camionSeleccionado.placa;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.AnioModeloVM = camionSeleccionado.anioModelo;

            cartaPorte31.Mercancias.Autotransporte.Seguros = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteSeguros();
            cartaPorte31.Mercancias.Autotransporte.Seguros.AseguraRespCivil = camionSeleccionado.Aseguradora;
            cartaPorte31.Mercancias.Autotransporte.Seguros.PolizaRespCivil = camionSeleccionado.Poliza;


            //cartaPorte31.Mercancias.Autotransporte.Remolques = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteRemolque[1];
            //cartaPorte31.Mercancias.Autotransporte.Remolques[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteRemolque();
            //cartaPorte31.Mercancias.Autotransporte.Remolques[0].SubTipoRem = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_SubTipoRem.CTR004;
            //cartaPorte31.Mercancias.Autotransporte.Remolques[0].Placa = "VL45K98";

            cartaPorte31.FiguraTransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFigura[2];
            cartaPorte31.FiguraTransporte[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFigura();
            cartaPorte31.FiguraTransporte[0].TipoFigura = "01";
            cartaPorte31.FiguraTransporte[0].NombreFigura = conductorSeleccionado.nombreCompleto;
            cartaPorte31.FiguraTransporte[0].RFCFigura = conductorSeleccionado.rfc;
            cartaPorte31.FiguraTransporte[0].NumLicencia = conductorSeleccionado.licencia;
            //cartaPorte31.FiguraTransporte[0].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFiguraDomicilio();

            cartaPorte31.FiguraTransporte[1] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFigura();
            cartaPorte31.FiguraTransporte[1].TipoFigura = "02";
            cartaPorte31.FiguraTransporte[1].NombreFigura = "ABARROTES CASA VARGAS";
            cartaPorte31.FiguraTransporte[1].RFCFigura = "ACV850817FR6";

            cartaPorte31.FiguraTransporte[1].PartesTransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFiguraPartesTransporte[1];
            cartaPorte31.FiguraTransporte[1].PartesTransporte[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFiguraPartesTransporte();
            cartaPorte31.FiguraTransporte[1].PartesTransporte[0].ParteTransporte = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ParteTransporte.PT02;

            //cartaPorte31.FiguraTransporte[1].PartesTransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFiguraPartesTransporte();


            List<XmlElement> LXmlComplementos = new List<XmlElement>();
            System.Xml.Serialization.XmlSerializerNamespaces nombre = new System.Xml.Serialization.XmlSerializerNamespaces();

            nombre.Add("cartaporte31", "http://www.sat.gob.mx/CartaPorte31");
            string xmlcartaporte31 = Profact.TimbraCFDI.XMLUtilerias.SerializaObjeto(cartaPorte31, typeof(Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte), nombre);
            XmlDocument docCartaPorte31 = new XmlDocument();
            docCartaPorte31.LoadXml(xmlcartaporte31);
            comprobante.CartaPorte31Specified = true;
            LXmlComplementos.Add(docCartaPorte31.DocumentElement);

            comprobante.Complemento = new Profact.TimbraCFDI40.ComprobanteComplemento();
            comprobante.Complemento.Any = LXmlComplementos.ToArray<XmlElement>();
            #endregion



            #region Obtener XML 
            //Si deseas obtener el XML generado por las clases para efectos de revisión puedes utilizar la variable xmlEncode
            //string xmlEncode;
            //using (StringWriter sw = new Profact.TimbraCFDI.Utf8StringWriter())
            //{
            //    var xs = new XmlSerializer(typeof(Profact.TimbraCFDI40.Comprobante));
            //    xs.Serialize(sw, comprobante);
            //    xmlEncode = sw.ToString();
            //}

            #endregion


            //Se crea objeto de la clase ResultadoTimbre.
            Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;

            resultadoTimbre = conector.TimbraCFDI(comprobante);

            //Verificamos el resultado
            if (resultadoTimbre.Exitoso)
            {
                //El comprobante fue timbrado exitosamente


                string folioFiscal = resultadoTimbre.FolioUUID;
                string noCertificado = resultadoTimbre.No_Certificado;
                string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;
                string fechaCert = resultadoTimbre.FechaCertificacion;
                string selloCFDI = resultadoTimbre.SelloCFDI;
                string selloSAT = resultadoTimbre.SelloSAT;
                string cadena = resultadoTimbre.CadenaTimbre;





                string error = "";
                string ruta = "C:\\Sinfonia\\CartaPorte\\";




                string xml = ruta + resultadoTimbre.FolioUUID + ".xml";
                string pdf = ruta + resultadoTimbre.FolioUUID + ".pdf";
                string qr = ruta + resultadoTimbre.FolioUUID + ".jpg";
                string qrCCP = ruta + cartaPorte31.IdCCP + ".jpg";
                //string cor = config.Correo(receptor.Correo);
                //int longCor = cor.Length;


                verificarCarpeta(ruta);


                string qrCarta = resultadoTimbre.DiccionarioDetalle["QRCartaPorte"];
                byte[] imageBytes = Convert.FromBase64String(qrCarta);

                GuardarImagen(imageBytes, qrCCP);

                if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                {
                    error = ", ocurrio un error al guardar el xml";

                    MessageBox.Show("Timbrado Exitoso " + error, "Timbrado Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                //Guardamos el código bidimensional
                if (!resultadoTimbre.GuardaCodigoBidimensional(ruta, resultadoTimbre.FolioUUID))
                {
                    error = ", ocurrio un error al guardar el código bidimensional";

                    MessageBox.Show("Timbrado Exitoso " + error, "Timbrado Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                //try
                //{
                //    if (!genPDF.GenerarPDF(pdf, xml, qr))
                //    {
                //        error = ", ocurrio un error al generar el pdf";
                //        pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                //    }
                //}
                //catch (Exception)
                //{
                //    error = ", ocurrio un error al generar el pdf";
                //    pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                //}


                try
                {
                    if (!GenerarPDFs(pdf, xml, qr, qrCCP, noCertificado, noCertificadoSAT, selloCFDI, selloSAT, cadena))
                    {
                        //string pdf, string xml, string qr, string qrCCP, string noCertificado, string noCertificadoSAT, string selloCFDI, string selloSAT, string cadena
                        error = ", ocurrio un error al generar el pdf";
                        pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                    }
                }
                catch (Exception)
                {
                    error = ", ocurrio un error al generar el pdf";
                    pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                }


                List<int> idMovimientosDiferentes = detalles.Select(r => r.IdMovimientoAlmacen).Distinct().ToList();

                if (!guardar_factura(folioFiscal, cartaPorte31.IdCCP, comprobante.Serie, comprobante.Folio, cartaPorte31.TotalDistRec, conductorSeleccionado.idConductor, camionSeleccionado.idCamion, noCertificado, noCertificadoSAT, selloCFDI, selloSAT, cadena, idMovimientosDiferentes))
                {
                    error = ", no se guardaron los datos de facturación";
                }

                //Guardamos xml cfdi
                //if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                //{
                //    error = ", ocurrio un error al guardar el xml";
                //}

                ////Guardamos xml cfdi, deberá definir dirección
                //if (resultadoTimbre.GuardaXml(@"C:/Datos/", "Ejemplo_Factura_nombre"))
                //{
                //    MessageBox.Show("El xml fue guardado correctamente");
                //}
                //else
                //{
                //    //Verificar permisos en la carpeta
                //    MessageBox.Show("Ocurrió un error al guardar el comprobante, por favor verifica los permisos de la carpeta");
                //}

                ////Los siguientes datos deberán ir en la respresentación impresa ó PDF

                ////1.- Código bidimensional
                ////Guardamos codigo bidimensional, deberá definir dirección
                //if (resultadoTimbre.GuardaCodigoBidimensional("C:/Datos/", "codigo_bidi_Ejemplo_nombre"))
                //{
                //    MessageBox.Show("El código bidimensional fue guardado correctamente");
                //}
                //else
                //{
                //    //Verificar permisos en la carpeta
                //    MessageBox.Show("Ocurrió un error al guardar el código bidimensional, por favor verifica los permisos de la carpeta");
                //}

                //2.- Folio fiscal
                //string folioFiscal = resultadoTimbre.FolioUUID;

                ////3.- No. Certificado del Emisor
                //string noCertificado = resultadoTimbre.No_Certificado;

                ////4.- No. Certificado del SAT
                //string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;

                ////5.- Fecha y Hora de certificación
                //string fechaCert = resultadoTimbre.FechaCertificacion;

                ////6.- Sello del cfdi
                //string selloCFDI = resultadoTimbre.SelloCFDI;

                ////7.- Sello del SAT
                //string selloSAT = resultadoTimbre.SelloSAT;

                ////8.- Cadena original de complemento de certificación
                //string cadena = resultadoTimbre.CadenaTimbre;

                //9.- Código QR (bytes)
                // byte[] codigoQR = resultadoTimbre.DiccionarioDetalle["QR"];



                //byte[] codigoQR =(resultadoTimbre.DiccionarioDetalle).Items[0]).Value;

                MessageBox.Show("Timbrado Exitoso");
            }
            else
            {
                //No se pudo timbrar, mostramos respuesta
                MessageBox.Show(resultadoTimbre.Descripcion+ ": "+resultadoTimbre.Detalle);

                //Obtenemos el detalle del error
                string detalle = resultadoTimbre.Detalle;
            }
        }

        private void verificarCarpeta(string ruta)
        {

            // Ruta del directorio
            string directoryPath = @ruta;

            // Verificar si el directorio existe
            if (!Directory.Exists(directoryPath))
            {
                // Crear el directorio si no existe
                Directory.CreateDirectory(directoryPath);
                //Console.WriteLine("Directorio creado: " + directoryPath);
            }
            else
            {
                //Console.WriteLine("El directorio ya existe: " + directoryPath);
            }



        }



        //public static void Main()
        //{
        //    string base64Image = "tu_cadena_base64_aqui";


        //    string folderPath = @"C:/Datos";
        //    string fileName = "imagen.jpg";
        //    string filePath = Path.Combine(folderPath, fileName);

        //    GuardarImagen(imageBytes, filePath);

        //    Console.WriteLine("Imagen guardada exitosamente en " + filePath);
        //}

        public static void GuardarImagen(byte[] imageBytes, string filePath)
        {
            string folderPath = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            File.WriteAllBytes(filePath, imageBytes);
        }





        public Boolean GenerarPDFs(string pdf, string xml, string qr, string qrCCP, string noCertificado, string noCertificadoSAT, string selloCFDI, string selloSAT, string cadena)
        {
            try
            {
                //Paso 1 - xml timbrado lo pasamos a clase
                Profact.TimbraCFDI40.Comprobante oComprobante;
                Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte oCartaPorte;

                string pathXML = @xml;

                XmlSerializer oSerializer = new XmlSerializer(typeof(Profact.TimbraCFDI40.Comprobante));

                TimbreFiscalDigital timbre;

                using (StreamReader reader = new StreamReader(pathXML))
                {
                    //aqui deserializamos
                    oComprobante = (Profact.TimbraCFDI40.Comprobante)oSerializer.Deserialize(reader);

                    oCartaPorte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte();

                    timbre = new TimbreFiscalDigital();
                    // complementos
                    //foreach (var oComplemento in oComprobante.Complemento)
                    //{
                    foreach (var oComplementoInterior in oComprobante.Complemento.Any)
                    {
                        if (oComplementoInterior.Name.Contains("tfd:TimbreFiscalDigital"))
                        {

                            XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                            using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                            {
                                timbre = (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                            }

                        }

                        if (oComplementoInterior.Name.Contains("cartaporte31:CartaPorte"))
                        {

                            XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte));
                            using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                            {
                                oCartaPorte = (Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte)oSerializerComplemento.Deserialize(readerComplemento);
                            }

                        }



                    }





                    //}
                }





















                #region Factura Traslado

                //Document document = new Document();
                //PdfWriter.GetInstance(document, new FileStream(pdf, FileMode.Create));
                //document.Open();

                float margenIzquierdo2 = 36;
                float margenDerecho2 = 36;
                float margenSuperior2 = 36; // Aumentar margen superior
                float margenInferior2 = 46;

                Document document = new Document(PageSize.LETTER, margenIzquierdo2, margenDerecho2, margenSuperior2, margenInferior2);
                PdfWriter writer2 = PdfWriter.GetInstance(document, new FileStream(pdf, FileMode.Create));
                HeaderFooter pageEventHelper2 = new HeaderFooter();
                writer2.PageEvent = pageEventHelper2;
                document.Open();
                pageEventHelper2.SetEncabezado(3);




                // Fuente personalizada
                Font titleFontEncabezado = FontFactory.GetFont("Helvetica", 8, Font.BOLD);
                Font regularFontEncabezado = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);


                Font titleFontQR = FontFactory.GetFont("Helvetica", 7, Font.BOLD);
                Font regularFontQR = FontFactory.GetFont("Helvetica", 6, Font.NORMAL);



                // Crear tabla para la información principal
                PdfPTable mainTable = new PdfPTable(4);
                mainTable.WidthPercentage = 100;
                mainTable.SetWidths(new float[] { 1.5F, 2, 2.3F, 2.6F });
                mainTable.DefaultCell.Border = Rectangle.NO_BORDER;


                mainTable.AddCell(new Phrase("RFC emisor:", titleFontEncabezado));
                mainTable.AddCell(new Phrase(oComprobante.Emisor.Rfc, regularFontEncabezado));
                mainTable.AddCell(new Phrase("Folio fiscal: ", titleFontEncabezado));
                mainTable.AddCell(new Phrase(timbre.UUID, regularFontEncabezado));
                mainTable.AddCell(new Phrase("Nombre emisor: ", titleFontEncabezado));
                mainTable.AddCell(new Phrase("ABARROTES CASA VARGAS", regularFontEncabezado));
                mainTable.AddCell(new Phrase("No. de serie del CSD: ", titleFontEncabezado));
                mainTable.AddCell(new Phrase(oComprobante.NoCertificado, regularFontEncabezado));
                mainTable.AddCell(new Phrase("Folio:", titleFontEncabezado));
                mainTable.AddCell(new Phrase(oComprobante.Folio, regularFontEncabezado));
                mainTable.AddCell(new Phrase("Serie:", titleFontEncabezado));
                mainTable.AddCell(new Phrase(oComprobante.Serie, regularFontEncabezado));
                mainTable.AddCell(new Phrase("RFC receptor:", titleFontEncabezado));
                mainTable.AddCell(new Phrase(oComprobante.Receptor.Rfc, regularFontEncabezado));
                mainTable.AddCell(new Phrase("Fecha y hora emision:", titleFontEncabezado));
                mainTable.AddCell(new Phrase(timbre.FechaTimbrado.ToString("dd/MM/yyyy HH:mm:ss"), regularFontEncabezado));
                mainTable.AddCell(new Phrase("Codigo Postal:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("07300", regularFontEncabezado));
                mainTable.AddCell(new Phrase("Efecto del comprobante:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("Traslado", regularFontEncabezado));
                mainTable.AddCell(new Phrase("Regimen Fiscal receptor:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("General de Ley Personas Morales", regularFontEncabezado));
                mainTable.AddCell(new Phrase("Regimen Fiscal:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("General de Ley Personas Morales", regularFontEncabezado));
                mainTable.AddCell(new Phrase("Uso CFDI:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("Sin efectos fiscales", regularFontEncabezado));
                mainTable.AddCell(new Phrase("Exportación:", titleFontEncabezado));
                mainTable.AddCell(new Phrase("No Aplica", regularFontEncabezado));




                document.Add(mainTable);
                document.Add(new Paragraph("\n"));

                PdfPTable tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                PdfPCell celltit = new PdfPCell(new Phrase("Conceptos", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                document.Add(tableTitulo);
                document.Add(new Paragraph("\n"));

                // Crear tabla para los conceptos
                PdfPTable conceptosTable = new PdfPTable(8);
                conceptosTable.WidthPercentage = 100;
                conceptosTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                conceptosTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                Font titleFontArticulos = FontFactory.GetFont("Helvetica", 7, Font.BOLD);
                Font regularFontArticulos = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);


                // Encabezados
                string[] headers = {
            "Clave del producto y/o servicio", "No. identificación", "Cantidad",
            "Clave de unidad", "Unidad", "Valor unitario", "Importe", "Objeto impuesto"
        };



                foreach (var concepto in oComprobante.Conceptos)
                {

                    foreach (var header in headers)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulos))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        conceptosTable.AddCell(cell);
                    }
                    conceptosTable.AddCell(new Phrase(concepto.ClaveProdServ, regularFontArticulos));
                    conceptosTable.AddCell(new Phrase(concepto.NoIdentificacion, regularFontArticulos));
                    conceptosTable.AddCell(new Phrase(concepto.Cantidad.ToString(), regularFontArticulos));
                    conceptosTable.AddCell(new Phrase(concepto.ClaveUnidad, regularFontArticulos));
                    conceptosTable.AddCell(new Phrase(obtenerDescripcionUnidad(concepto.ClaveUnidad), regularFontArticulos));
                    conceptosTable.AddCell(new Phrase("0.00", regularFontArticulos));
                    conceptosTable.AddCell(new Phrase("0.00", regularFontArticulos));
                    conceptosTable.AddCell(new Phrase("No objeto de impuesto", regularFontArticulos));

                    PdfPCell descripcionCell = new PdfPCell(new Phrase("Descripción: ", titleFontArticulos))
                    {
                        Colspan = 2,
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT

                    };
                    conceptosTable.AddCell(descripcionCell);
                    descripcionCell = new PdfPCell(new Phrase(concepto.Descripcion, regularFontArticulos))
                    {
                        Colspan = 6,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    };
                    conceptosTable.AddCell(descripcionCell);

                    descripcionCell = new PdfPCell(new Phrase(" ", titleFontArticulos))
                    {
                        Colspan = 8,
                        Border = Rectangle.NO_BORDER

                    };
                    conceptosTable.AddCell(descripcionCell);
                }

                document.Add(conceptosTable);

                document.Add(new Paragraph("\n"));

                PdfPTable totalTable = new PdfPTable(3);
                totalTable.WidthPercentage = 100;
                totalTable.HorizontalAlignment = Element.ALIGN_LEFT;
                totalTable.SetWidths(new float[] { 4, 3, 1 });
                totalTable.DefaultCell.Border = Rectangle.NO_BORDER;

                PdfPCell celltot = new PdfPCell(new Phrase("Moneda: MXN", titleFontArticulos))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                totalTable.AddCell(celltot);
                celltot = new PdfPCell(new Phrase("Subtotal \n Total", titleFontArticulos))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                totalTable.AddCell(celltot);

                celltot = new PdfPCell(new Phrase("$0 \n $0", titleFontArticulos))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Border = Rectangle.NO_BORDER
                };
                totalTable.AddCell(celltot);


                document.Add(totalTable);
                document.Add(new Paragraph("\n"));

                // Tabla para el complemento Carta Porte
                PdfPTable cartaPorteTable = new PdfPTable(1);
                cartaPorteTable.WidthPercentage = 35;
                cartaPorteTable.HorizontalAlignment = Element.ALIGN_LEFT;




                PdfPCell cartaPorteHeader = new PdfPCell(new Phrase("CARTA PORTE", titleFontEncabezado))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Border = Rectangle.NO_BORDER

                };
                cartaPorteTable.AddCell(cartaPorteHeader);
                cartaPorteHeader = new PdfPCell(new Phrase("Identificador del Complemento Carta Porte", titleFontArticulos))
                {
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                cartaPorteTable.AddCell(cartaPorteHeader);

                cartaPorteTable.AddCell(new Phrase(oCartaPorte.IdCCP, regularFontArticulos));

                document.Add(cartaPorteTable);
                document.Add(new Paragraph("\n"));






                // Ruta de la imagen del código QR




                PdfPTable selloTable = new PdfPTable(1);
                selloTable.WidthPercentage = 100;
                selloTable.HorizontalAlignment = Element.ALIGN_LEFT;
                selloTable.DefaultCell.Border = Rectangle.NO_BORDER;

                PdfPCell cellsello = new PdfPCell(new Phrase("Sello digital del CFDI:", titleFontArticulos))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                selloTable.AddCell(cellsello);
                cellsello = new PdfPCell(new Phrase(selloCFDI, regularFontQR))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                selloTable.AddCell(cellsello);

                cellsello = new PdfPCell(new Phrase("Sello digital del SAT:", titleFontArticulos))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                selloTable.AddCell(cellsello);
                cellsello = new PdfPCell(new Phrase(selloSAT, regularFontQR))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER
                };
                selloTable.AddCell(cellsello);


                document.Add(selloTable);



                // Crear tabla
                PdfPTable table = new PdfPTable(5); // 4 columnas
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 3, 3, 2, 3, 2 }); // Proporciones de ancho


                PdfPCell headerCell = new PdfPCell(new Phrase(" ", titleFontArticulos));
                headerCell.Colspan = 1;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);
                // Encabezado
                headerCell = new PdfPCell(new Phrase("Cadena Original del complemento de certificación del SAT:", titleFontArticulos));
                headerCell.Colspan = 4;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                // Agregar datos (Filas principales)
                iTextSharp.text.Image qrImage = iTextSharp.text.Image.GetInstance(qr);
                qrImage.ScaleToFit(90, 90);
                PdfPCell imageCell = new PdfPCell(qrImage);
                imageCell.Rowspan = 4;
                imageCell.HorizontalAlignment = Element.ALIGN_CENTER;
                imageCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                imageCell.Border = Rectangle.NO_BORDER;
                table.AddCell(imageCell);

                headerCell = new PdfPCell(new Phrase(cadena, regularFontQR));
                headerCell.Colspan = 4;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                headerCell = new PdfPCell(new Phrase("RFC del proveedor de certificación", titleFontQR));
                headerCell.Colspan = 1;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                headerCell = new PdfPCell(new Phrase(timbre.RfcProvCertif, regularFontQR));
                headerCell.Colspan = 1;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);


                headerCell = new PdfPCell(new Phrase("Fecha y Hora de certificacion", titleFontQR));
                headerCell.Colspan = 1;
                headerCell.Rowspan = 2;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                headerCell = new PdfPCell(new Phrase(timbre.FechaTimbrado.ToString("dd/MM/yyyy HH:mm:ss"), regularFontQR));
                headerCell.Colspan = 1;
                headerCell.Rowspan = 2;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                headerCell = new PdfPCell(new Phrase("No de Serie del certificado SAT", titleFontQR));
                headerCell.Colspan = 1;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                headerCell = new PdfPCell(new Phrase(noCertificadoSAT, regularFontQR));
                headerCell.Colspan = 1;
                headerCell.HorizontalAlignment = Element.ALIGN_LEFT;
                headerCell.Border = Rectangle.NO_BORDER;
                table.AddCell(headerCell);

                document.Add(table);









                document.Close();
                writer2.Close();

                #endregion



                #region CartaPorte

                EncabezadoData objEncabezado = new EncabezadoData();

                objEncabezado.idCCP = oCartaPorte.IdCCP;
                objEncabezado.UUID=timbre.UUID;
                objEncabezado.FechaHoraOrigen = oComprobante.Fecha.ToString("dd/MM/yyyy HH:mm:ss");
                objEncabezado.fechaHoraCertificacion = timbre.FechaTimbrado.ToString("dd/MM/yyyy HH:mm:ss");

                // Ajustar los márgenes del documento: izquierda, derecha, arriba, abajo
                float margenIzquierdo = 36;
                float margenDerecho = 36;
                float margenSuperior = 62; // Aumentar margen superior
                float margenInferior = 46;

                Document documentCartaPorte = new Document(PageSize.LETTER, margenIzquierdo, margenDerecho, margenSuperior, margenInferior);
                PdfWriter writer = PdfWriter.GetInstance(documentCartaPorte, new FileStream(qrCCP.Replace(".jpg", ".pdf"), FileMode.Create));
                HeaderFooter pageEventHelper = new HeaderFooter(objEncabezado);
                writer.PageEvent = pageEventHelper;
                documentCartaPorte.Open();

                pageEventHelper.SetEncabezado(1);



                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Carta Porte", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));



                // Fuente personalizada
                Font titleFontEncabezadoCP = FontFactory.GetFont("Helvetica", 8, Font.BOLD);
                Font regularfontEncabezadoCP = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);




                PdfPTable tituloCPTable = new PdfPTable(6);
                tituloCPTable.WidthPercentage = 100;
                //tituloCPTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                tituloCPTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                // Encabezados
                string[] headers2 = {
            "Transporte Internacional", "Entrada o salida de Mercancia", "Pais de Origen o Destino",
            "Via de Entrada o Salida", "Total de la distancia recorrida", "Registro ISTMO"
        };





                foreach (var header2 in headers2)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    tituloCPTable.AddCell(cell);
                }
                tituloCPTable.AddCell(new Phrase("NO", regularFontArticulos));
                tituloCPTable.AddCell(new Phrase("", regularFontArticulos));
                tituloCPTable.AddCell(new Phrase("", regularFontArticulos));
                tituloCPTable.AddCell(new Phrase("", regularFontArticulos));
                tituloCPTable.AddCell(new Phrase(oCartaPorte.TotalDistRec.ToString(), regularFontArticulos));
                tituloCPTable.AddCell(new Phrase("", regularFontArticulos));


                documentCartaPorte.Add(tituloCPTable);

                documentCartaPorte.Add(new Paragraph("\n"));


                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Ubicaciones", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));


                // Crear tabla para las Mercancias


                Font titleFontArticulosCP = FontFactory.GetFont("Helvetica", 7, Font.BOLD);
                Font regularFontArticulosCP = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);


                // Encabezados
                string[] headersubic = {
            "Tipo de Ubicación", "Identificación de la Ubicación", "Rfc del Remitente o Destinatario",
            "Nombre del Remitente o Destinatario", "Número de Registro de Identidad Tributaria", "ResidenciaFiscal"
        };
                string[] headersubic2 = {
            "Numero de Estacion", "Nombre de Estación", "Navegación Tráfico",
            "Fecha Hora de salida o llegada", "TipoEstacion", "Distancia Recorrida"
        };

                string[] headerDomicilio = {
            "País", "Código Postal", "Estado",
            "Municipio", "Localidad"
        };
                string[] headerDomicilio2 = {
            "Colonia", "Calle", "Numero Exterior",
            "Numero Interior", "Referencia"
        };

                Font regularTitulo = FontFactory.GetFont("Helvetica", 5, Font.BOLD);

                foreach (var ubicacion in oCartaPorte.Ubicaciones)
                {

                    PdfPTable ubicacionesTable = new PdfPTable(6);
                    ubicacionesTable.WidthPercentage = 100;
                    //ubicacionesTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                    ubicacionesTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;



                    Sucursal domicilio = obtenerDireccionSucursal(ubicacion.IDUbicacion);

                    //uBICACION

                    tableTitulo = new PdfPTable(1);
                    tableTitulo.WidthPercentage = 100;
                    tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                    tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                    celltit = new PdfPCell(new Phrase("Ubicación", regularTitulo))
                    {
                        //BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        Border = Rectangle.NO_BORDER

                    };
                    tableTitulo.AddCell(celltit);
                    documentCartaPorte.Add(tableTitulo);
                    foreach (var header in headersubic)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulosCP))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        ubicacionesTable.AddCell(cell);
                    }
                    ubicacionesTable.AddCell(new Phrase(ubicacion.TipoUbicacion.ToString(), regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase(ubicacion.IDUbicacion, regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase(ubicacion.RFCRemitenteDestinatario, regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase(ubicacion.NombreRemitenteDestinatario, regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));




                    foreach (var header in headersubic2)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulosCP))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        ubicacionesTable.AddCell(cell);
                    }
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase(ubicacion.FechaHoraSalidaLlegada.ToString("dd/MM/yyyy HH:mm:ss"), regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase("", regularFontArticulosCP));
                    ubicacionesTable.AddCell(new Phrase(ubicacion.DistanciaRecorrida.ToString(), regularFontArticulosCP));

                    documentCartaPorte.Add(ubicacionesTable);


                    //DOMICILIO

                    tableTitulo = new PdfPTable(1);
                    tableTitulo.WidthPercentage = 100;
                    tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                    tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                    celltit = new PdfPCell(new Phrase("Domicilio", regularTitulo))
                    {
                        //BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        Border = Rectangle.NO_BORDER

                    };
                    tableTitulo.AddCell(celltit);
                    documentCartaPorte.Add(tableTitulo);

                    PdfPTable domiciliosTable = new PdfPTable(5);
                    domiciliosTable.WidthPercentage = 95;
                    //ubicacionesTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                    domiciliosTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;


                    foreach (var header in headerDomicilio)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulosCP))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        domiciliosTable.AddCell(cell);
                    }
                    domiciliosTable.AddCell(new Phrase(domicilio.Pais, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.CodigoPostal.ToString(), regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.EstadoDescripcion, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.MunicipioDescripcion, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.LocalidadDescripcion, regularFontArticulosCP));




                    foreach (var header in headerDomicilio2)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulosCP))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        domiciliosTable.AddCell(cell);
                    }
                    domiciliosTable.AddCell(new Phrase(domicilio.ColoniaDescripcion, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.Calle, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.NumeroExterior, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase(domicilio.NumeroInterior, regularFontArticulosCP));
                    domiciliosTable.AddCell(new Phrase("", regularFontArticulosCP));


                    documentCartaPorte.Add(domiciliosTable);
                    documentCartaPorte.Add(new Paragraph("\n"));





                }


                documentCartaPorte.Add(new Paragraph("\n"));




                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Mercancías", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));


                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Mercancías", regularTitulo))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);

                string[] headerMercancias = {
            "Peso Bruto Total", "Unidad Peso", "Peso Total Neto",
            "Numero Total Mercancias"
        };


                PdfPTable mercanciasTable = new PdfPTable(4);
                mercanciasTable.WidthPercentage = 100;
                mercanciasTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;


                foreach (var header in headerMercancias)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulosCP))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    mercanciasTable.AddCell(cell);
                }
                mercanciasTable.AddCell(new Phrase(oCartaPorte.Mercancias.PesoBrutoTotal.ToString(), regularFontArticulosCP));
                mercanciasTable.AddCell(new Phrase("Kilogramo", regularFontArticulosCP));
                mercanciasTable.AddCell(new Phrase(oCartaPorte.Mercancias.PesoNetoTotal.ToString(), regularFontArticulosCP));
                mercanciasTable.AddCell(new Phrase(oCartaPorte.Mercancias.NumTotalMercancias.ToString(), regularFontArticulosCP));
                documentCartaPorte.Add(mercanciasTable);
                documentCartaPorte.Add(new Paragraph("\n"));





                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Autotransporte", titleFontEncabezado))
                {
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));


                PdfPTable autotransporteTable = new PdfPTable(2);
                autotransporteTable.WidthPercentage = 100;

                autotransporteTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;


                string[] headersAuto = {
            "Tipo de Permiso SCT", "Numero de Permiso de SCT"
        };



                foreach (var header2 in headersAuto)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    autotransporteTable.AddCell(cell);
                }
                autotransporteTable.AddCell(new Phrase("Transporte Privado de carga", regularFontArticulos));
                autotransporteTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.IdentificacionVehicular.PlacaVM, regularFontArticulos));


                documentCartaPorte.Add(autotransporteTable);



                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Identificador Vehicular", titleFontEncabezado))
                {

                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));


                PdfPTable identificadorTable = new PdfPTable(4);
                identificadorTable.WidthPercentage = 95;

                identificadorTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                string[] headersIdent = {
            "Configuración Vehicular", "Peso Bruto Vehicular","Placa VM","Año Modelo VM"
        };





                foreach (var header2 in headersIdent)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    identificadorTable.AddCell(cell);
                }
                identificadorTable.AddCell(new Phrase(obtenerTipoVehiculo(oCartaPorte.Mercancias.Autotransporte.IdentificacionVehicular.ConfigVehicular.ToString()), regularFontArticulos));
                identificadorTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.IdentificacionVehicular.PesoBrutoVehicular.ToString(), regularFontArticulos));
                identificadorTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.IdentificacionVehicular.PlacaVM, regularFontArticulos));
                identificadorTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.IdentificacionVehicular.AnioModeloVM.ToString(), regularFontArticulos));


                documentCartaPorte.Add(identificadorTable);





                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Seguros", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));



                PdfPTable segurosTable = new PdfPTable(4);
                segurosTable.WidthPercentage = 95;
                //segurosTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                segurosTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;


                string[] headersSeg = {
            "Aseguradora de Responsabilidad Civil", "Poliza de Responsabilidad Civi","Aseguradora Medio Ambiente","Poliza Medio Ambiente"
        };





                foreach (var header2 in headersSeg)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER
                    };
                    segurosTable.AddCell(cell);
                }
                segurosTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.Seguros.AseguraRespCivil, regularFontArticulos));
                segurosTable.AddCell(new Phrase(oCartaPorte.Mercancias.Autotransporte.Seguros.PolizaRespCivil, regularFontArticulos));
                segurosTable.AddCell(new Phrase("", regularFontArticulos));
                segurosTable.AddCell(new Phrase("", regularFontArticulos));


                documentCartaPorte.Add(segurosTable);


                documentCartaPorte.Add(new Paragraph("\n"));


                tableTitulo = new PdfPTable(1);
                tableTitulo.WidthPercentage = 100;
                tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                celltit = new PdfPCell(new Phrase("Figura de Transporte", titleFontEncabezado))
                {
                    //BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    Border = Rectangle.NO_BORDER

                };
                tableTitulo.AddCell(celltit);
                documentCartaPorte.Add(tableTitulo);
                documentCartaPorte.Add(new Paragraph("\n"));


                string[] headersFigura = {
            "Tipo de Figura", "Numero de Licencia","Nombre Figura","Rfc Figura"
        };


                foreach (var fig in oCartaPorte.FiguraTransporte)
                {


                    PdfPTable figuraTable = new PdfPTable(4);
                    figuraTable.WidthPercentage = 100;
                    //figuraTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });
                    figuraTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;

                    tableTitulo = new PdfPTable(1);
                    tableTitulo.WidthPercentage = 100;
                    tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                    tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                    celltit = new PdfPCell(new Phrase("Tipos de Figura", regularFontArticulos))
                    {
                        //BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        Border = Rectangle.NO_BORDER

                    };
                    tableTitulo.AddCell(celltit);
                    documentCartaPorte.Add(tableTitulo);

                    foreach (var header2 in headersFigura)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                        {
                            BackgroundColor = BaseColor.LIGHT_GRAY,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                        figuraTable.AddCell(cell);
                    }
                    figuraTable.AddCell(new Phrase(otenerTipoFigura(fig.TipoFigura), regularFontArticulos));
                    figuraTable.AddCell(new Phrase(fig.NumLicencia == null ? "" : fig.NumLicencia, regularFontArticulos));
                    figuraTable.AddCell(new Phrase(fig.NombreFigura, regularFontArticulos));
                    figuraTable.AddCell(new Phrase(fig.RFCFigura, regularFontArticulos));

                    documentCartaPorte.Add(figuraTable);

                    if (fig.PartesTransporte != null)
                    {
                        foreach (var parte in fig.PartesTransporte)
                        {


                            tableTitulo = new PdfPTable(1);
                            tableTitulo.WidthPercentage = 100;
                            tableTitulo.HorizontalAlignment = Element.ALIGN_LEFT;
                            tableTitulo.DefaultCell.Border = Rectangle.NO_BORDER;

                            celltit = new PdfPCell(new Phrase("Partes Transporte", titleFontEncabezado))
                            {
                                //BackgroundColor = BaseColor.LIGHT_GRAY,
                                HorizontalAlignment = Element.ALIGN_LEFT,
                                Border = Rectangle.NO_BORDER

                            };
                            tableTitulo.AddCell(celltit);
                            documentCartaPorte.Add(tableTitulo);

                            PdfPTable PartesTransportr = new PdfPTable(1);
                            PartesTransportr.WidthPercentage = 30;
                            PartesTransportr.HorizontalAlignment = Element.ALIGN_LEFT;
                            PartesTransportr.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

                            string[] headersParte = {
            "Partes transporte"
        };


                            foreach (var header2 in headersParte)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(header2, titleFontArticulos))
                                {
                                    BackgroundColor = BaseColor.LIGHT_GRAY,
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                };
                                PartesTransportr.AddCell(cell);
                            }
                            PartesTransportr.AddCell(new Phrase(obtenerParteTransporte(parte.ParteTransporte.ToString()), regularFontArticulos));

                            documentCartaPorte.Add(PartesTransportr);
                        }

                    }

                }


                documentCartaPorte.Add(new Paragraph("\n"));


                PdfPTable qrTable = new PdfPTable(5); // 4 columnas
                qrTable.WidthPercentage = 100;
                qrTable.SetWidths(new float[] { 3, 3, 2, 3, 2 }); // Proporciones de ancho


                PdfPCell headercell2 = new PdfPCell(new Phrase(" ", titleFontArticulos));
                headercell2.Colspan = 1;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);
                // Encabezado
                headercell2 = new PdfPCell(new Phrase("", titleFontArticulos));
                headercell2.Colspan = 4;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                // Agregar datos (Filas principales)
                iTextSharp.text.Image qrimage2 = iTextSharp.text.Image.GetInstance(qrCCP);
                qrimage2.ScaleToFit(90, 90);
                PdfPCell imagecell2 = new PdfPCell(qrimage2);
                imagecell2.Rowspan = 4;
                imagecell2.HorizontalAlignment = Element.ALIGN_CENTER;
                imagecell2.VerticalAlignment = Element.ALIGN_MIDDLE;
                imagecell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(imagecell2);

                headercell2 = new PdfPCell(new Phrase("", regularFontQR));
                headercell2.Colspan = 4;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                headercell2 = new PdfPCell(new Phrase("", titleFontQR));
                headercell2.Colspan = 1;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                headercell2 = new PdfPCell(new Phrase("", regularFontQR));
                headercell2.Colspan = 1;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);


                headercell2 = new PdfPCell(new Phrase("", titleFontQR));
                headercell2.Colspan = 1;
                headercell2.Rowspan = 2;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                headercell2 = new PdfPCell(new Phrase("", regularFontQR));
                headercell2.Colspan = 1;
                headercell2.Rowspan = 2;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                headercell2 = new PdfPCell(new Phrase("", titleFontQR));
                headercell2.Colspan = 1;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                headercell2 = new PdfPCell(new Phrase("", regularFontQR));
                headercell2.Colspan = 1;
                headercell2.HorizontalAlignment = Element.ALIGN_LEFT;
                headercell2.Border = Rectangle.NO_BORDER;
                qrTable.AddCell(headercell2);

                documentCartaPorte.Add(qrTable);
                documentCartaPorte.Add(new Paragraph("\n"));

                documentCartaPorte.NewPage();

                pageEventHelper.ResetPageNumber();
                pageEventHelper.SetEncabezado(2);




                ///////////////////////
                //Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                //Font regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);


                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                Font regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                // Título principal
                //Paragraph header = new Paragraph("CONDICIONES DE PRESTACIÓN DE SERVICIOS QUE AMPARA EL COMPLEMENTO CARTA PORTE", titleFont);
                //header.Alignment = Element.ALIGN_CENTER;
                //header.SpacingAfter = 20;
                //document.Add(header);

                // Texto de condiciones (párrafos de la imagen)
                string[] conditions = {
                    "PRIMERA.- Para los efectos del presente contrato de transporte se denomina \"Transportista\" al que realiza el servicio de transportación y \"Expedidor\", \"Remitente\" o \"Usuario\" al usuario que contrate el servicio o remite la mercancía.",
                    "SEGUNDA.- El \"Expedidor\", \"Remitente\" o \"Usuario\" es responsable de que la información proporcionada al \"Transportista\" sea veraz y que la documentación que entregue para efectos del transporte sea la correcta.",
                    "TERCERA.- El \"Expedidor\", \"Remitente\" o \"Usuario\" debe declarar al \"Transportista\" el tipo de mercancía o efectos de que se trate, peso, medidas y/o número de la carga que entrega para su transporte.",
                    "CUARTA.- Para efectos del transporte, el \"Expedidor\", \"Remitente\" o \"Usuario\" deberá entregar al \"Transportista\" los documentos que las leyes y reglamentos exijan para llevar a cabo el servicio.",
                    "QUINTA.- Si por sospecha de falsedad en la declaración del contenido de un bulto el \"Transportista\" deseare proceder a su reconocimiento, podrá hacerlo ante testigos y con asistencia del \"Expedidor\", \"Remitente\" o \"Usuario\".",
                    "SEXTA.- El \"Transportista\" deberá recoger y entregar la carga precisamente en los domicilios que señale el \"Expedidor\", \"Remitente\" o \"Usuario\", ajustándose a los términos y condiciones convenidos.",
                    "SÉPTIMA.- Si la carga no fuere retirada dentro de los 30 días hábiles siguientes a aquél en que hubiese sido puesta a disposición del consignatario, el \"Transportista\" podrá solicitar la venta.",
                    "OCTAVA.- El \"Transportista\" y el \"Expedidor\", \"Remitente\" o \"Usuario\" negociarán libremente el precio del servicio, tomando en cuenta su tipo, características de la carga, etc.",
                    "NOVENA.- Si el \"Expedidor\", \"Remitente\" o \"Usuario\" deseare que el \"Transportista\" asuma la responsabilidad por el valor de las mercancías o efectos transportados, deberá declararlo y pagar la prima.",
                    "DÉCIMA.- Cuando el importe del flete no incluya la responsabilidad del \"Transportista\" quedará expresamente limitada a 15 UMAS por tonelada o a UMAS específicas para embarques.",
                    "DÉCIMA PRIMERA.- El precio del transporte deberá pagarse al contado, salvo convenio expreso.",
                    "DÉCIMA SEGUNDA.- Si al momento de la entrega resultare algún faltante o avería, el consignatario podrá formular su reclamación al \"Transportista\" dentro de 24 horas.",
                    "DÉCIMA TERCERA.- El \"Transportista\" queda eximido de la obligación de recibir mercancías o efectos para su transporte bajo circunstancias específicas como naturaleza peligrosa, condiciones de embalaje insuficientes o falta de documentación adecuada.",
                    "a) Cuando se trate de carga que por su naturaleza, peso, volumen, embalaje defectuoso o cualquier otra circunstancia no pueda transportarse sin destruirse o sin causar daño a los demás artículos o al material rodante, salvo que la empresa de que se trate tenga el equipo adecuado.",
                    "b) Las mercancías cuyo transporte haya sido prohibido por disposiciones legales o reglamentarias. Cuando tales disposiciones no prohíban precisamente el transporte de determinadas mercancías, pero sí ordenen la presentación de ciertos documentos para que puedan ser transportadas, el \"Expedidor\", \"Remitente\" o \"Usuario\" estará obligado a entregar al \"Transportista\" los documentos correspondientes.",
                    "DÉCIMA CUARTA.- Los casos no previstos en las presentes condiciones y las quejas derivadas de su aplicación se someterán por la vía administrativa a la Secretaría de Comunicaciones y Transportes.",
                    "DÉCIMA QUINTA.- Para el caso de que el \"Expedidor\", \"Remitente\" o \"Usuario\" contrate carro por entero, éste aceptará la responsabilidad solidaria para con el \"Transportista\" mediante la figura de la corresponsabilidad que contempla el artículo 10 del Reglamento Sobre el Peso, Dimensiones y Capacidad de los Vehículos de Autotransporte que Transitan en los Caminos y Puentes de Jurisdicción Federal, por lo que el \"Expedidor\", \"Remitente\" o \"Usuario\" queda obligado a verificar que la carga y el vehículo que la transporta, cumplan con el peso y dimensiones máximas establecidos en la NOM-012-SCT-2-2017, o la que la sustituya",
                    "Para el caso de incumplimiento e inobservancia a las disposiciones que regulan el peso y dimensiones, por parte del \"Expedidor\", \"Remitente\" o \"Usuario\", éste será corresponsable de las infracciones y multas que la Secretaría de Infraestructura, Comunicaciones y Transportes o la Guardia Nacional impongan al \"Transportista\", por cargar las unidades con exceso de peso."
                };

                // Agregar cada párrafo al PDF
                //foreach (string condition in conditions)
                //{
                //    Paragraph paragraph = new Paragraph(condition, regularFont)
                //    {
                //        SpacingAfter = 10
                //    };
                //    documentCartaPorte.Add(paragraph);
                //}


                foreach (string condition in conditions)
                {
                    string[] parts = condition.Split(new string[] { ".-" }, 2, StringSplitOptions.None);
                    if (parts.Length == 2)
                    {
                        Chunk boldChunk = new Chunk(parts[0] + ".-", boldFont);
                        Chunk regularChunk = new Chunk(parts[1], regularFont);

                        Paragraph paragraph = new Paragraph();
                        paragraph.Add(boldChunk);
                        paragraph.Add(regularChunk);
                        paragraph.SpacingAfter = 10;

                        documentCartaPorte.Add(paragraph);
                    }
                    else
                    {
                        Paragraph paragraph = new Paragraph(condition, regularFont)
                        {
                            SpacingAfter = 10
                        };
                        documentCartaPorte.Add(paragraph);
                    }
                }

                //////////////////






                documentCartaPorte.Close();
                writer.Close();

                #endregion





                return true;






            }
            catch (Exception)
            {
                return false;
            }
        }

        private string obtenerDescripcionUnidad(string claveUnidad)
        {
            string descripcion = "";
            switch (claveUnidad)
            {
                case "15":
                    descripcion = "Bulto";
                    break;
                case "XBX":
                    descripcion = "Caja";
                    break;
                case "XPK":
                    descripcion = "Exhibidor";
                    break;
                case "H87":
                    descripcion = "Pieza";
                    break;
                case "KGM":
                    descripcion = "Kilogramos";
                    break;
               
            }
            return descripcion;
        }

        private string obtenerParteTransporte(string parteTransporte)
        {
            string descripcion = "";
            switch (parteTransporte)
            {
                case "PT01":
                    descripcion = "Camión unitario";
                    break;
                case "PT02":
                    descripcion = "Camión";
                    break;
                case "PT03":
                    descripcion = "Tractocamión";
                    break;
                case "PT04":
                    descripcion = "Remolque";
                    break;
                case "PT05":
                    descripcion = "Semirremolque";
                    break;
                case "PT06":
                    descripcion = "Vehículo ligero de carga";
                    break;
                case "PT07":
                    descripcion = "Grúa";
                    break;
                case "PT08":
                    descripcion = "Aeronave";
                    break;
                case "PT09":
                    descripcion = "Barco o buque";
                    break;
                case "PT10":
                    descripcion = "Carro o vagón";
                    break;
                case "PT11":
                    descripcion = "Contenedor";
                    break;
                case "PT12":
                    descripcion = "Locomotora";
                    break;
                default:
                    descripcion = "Clave desconocida";
                    break;
            }

            return descripcion;
        }




        private string otenerTipoFigura(string tipoFigura)
        {
            string descripcion = "";
            switch (tipoFigura)
            {
                case "01":
                    descripcion = "Operador";
                    break;
                case "02":
                    descripcion = "Propietario";
                    break;
                case "03":
                    descripcion = "Arrendador";
                    break;
                case "04":
                    descripcion = "Notificado";
                    break;
                case "05":
                    descripcion = "Integrante de Coordinados";
                    break;
            }

            return descripcion;
        }

        private string obtenerTipoVehiculo(string v)
        {
            return v == "VL" ? "Vehículo ligero de carga (2 llantas en el eje delantero y 2 llantas en el eje trasero)" : "Camión Unitario (2 llantas en el eje delantero y 4 llantas en el eje trasero)";
        }

        private bool GenerarPDF(Profact.TimbraCFDI40.Comprobante comprobante, string pdf, string xml, string qr, Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte cartaPorte31)
        {
            Document document = new Document();
            PdfWriter.GetInstance(document, new FileStream(pdf, FileMode.Create));
            document.Open();




            //Document document = new Document(PageSize.A4);
            //PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            //document.Open();

            // Fuente personalizada
            Font titleFontEncabezado = FontFactory.GetFont("Helvetica", 9, Font.BOLD);
            Font regularFontEncabezado = FontFactory.GetFont("Helvetica", 9, Font.NORMAL);

            // Agregar título
            //document.Add(new Paragraph("Factura con Complemento Carta Porte", titleFont));
            //document.Add(new Paragraph("\n"));

            // Crear tabla para la información principal
            PdfPTable mainTable = new PdfPTable(4);
            mainTable.WidthPercentage = 100;
            mainTable.SetWidths(new float[] { 1, 2, 1, 2 });
            mainTable.DefaultCell.Border = Rectangle.NO_BORDER;


            mainTable.AddCell(new Phrase("RFC emisor:", titleFontEncabezado));
            mainTable.AddCell(new Phrase(comprobante.Emisor.Rfc, regularFontEncabezado));
            mainTable.AddCell(new Phrase("Folio fiscal: ", titleFontEncabezado));
            mainTable.AddCell(new Phrase("Aqui va Folio fiscal", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Nombre emisor: ", titleFontEncabezado));
            mainTable.AddCell(new Phrase("ABARROTES CASA VARGAS", regularFontEncabezado));
            mainTable.AddCell(new Phrase("No. de serie del CSD: ", titleFontEncabezado));
            mainTable.AddCell(new Phrase("Aqui va el No. de CSD ", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Folio:", titleFontEncabezado));
            mainTable.AddCell(new Phrase(comprobante.Folio, regularFontEncabezado));
            mainTable.AddCell(new Phrase("Serie:", titleFontEncabezado));
            mainTable.AddCell(new Phrase(comprobante.Serie, regularFontEncabezado));
            mainTable.AddCell(new Phrase("RFC receptor:", titleFontEncabezado));
            mainTable.AddCell(new Phrase(comprobante.Receptor.Rfc, regularFontEncabezado));
            mainTable.AddCell(new Phrase("Fecha y hora emision:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("aqui va la fecha", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Codigo Postal:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("07300", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Efecto del comprobante:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("Traslado", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Regimen Fiscal receptor:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("General de Ley Personas Morales", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Regimen Fiscal:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("General de Ley Personas Morales", regularFontEncabezado));
            mainTable.AddCell(new Phrase("Uso CFDI:", titleFontEncabezado));
            mainTable.AddCell(new Phrase("Sin efectos fiscales", regularFontEncabezado));




            document.Add(mainTable);
            document.Add(new Paragraph("\n"));

            // Crear tabla para los conceptos
            PdfPTable conceptosTable = new PdfPTable(8);
            conceptosTable.WidthPercentage = 100;
            conceptosTable.SetWidths(new float[] { 2, 2, 1, 1, 1, 1, 1, 2 });

            Font titleFontArticulos = FontFactory.GetFont("Helvetica", 7, Font.BOLD);
            Font regularFontArticulos = FontFactory.GetFont("Helvetica", 7, Font.NORMAL);


            // Encabezados
            string[] headers = {
            "Clave del producto y/o servicio", "No. identificación", "Cantidad",
            "Clave de unidad", "Unidad", "Valor unitario", "Importe", "Objeto impuesto"
        };
            foreach (var header in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(header, titleFontArticulos))
                {
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                conceptosTable.AddCell(cell);
            }

            // Fila de datos


            foreach (var concepto in comprobante.Conceptos)
            {
                conceptosTable.AddCell(new Phrase(concepto.ClaveProdServ, regularFontArticulos));
                conceptosTable.AddCell(new Phrase(concepto.NoIdentificacion, regularFontArticulos));
                conceptosTable.AddCell(new Phrase(concepto.Cantidad.ToString(), regularFontArticulos));
                conceptosTable.AddCell(new Phrase(concepto.ClaveUnidad, regularFontArticulos));
                conceptosTable.AddCell(new Phrase("Caja", regularFontArticulos));
                conceptosTable.AddCell(new Phrase("0.00", regularFontArticulos));
                conceptosTable.AddCell(new Phrase("0.00", regularFontArticulos));
                conceptosTable.AddCell(new Phrase("No objeto de impuesto", regularFontArticulos));

                PdfPCell descripcionCell = new PdfPCell(new Phrase("Descripción: ", titleFontArticulos))
                {
                    Colspan = 2,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };
                conceptosTable.AddCell(descripcionCell);
                descripcionCell = new PdfPCell(new Phrase(concepto.Descripcion, regularFontArticulos))
                {
                    Colspan = 6,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };
                conceptosTable.AddCell(descripcionCell);
            }


            foreach (var mercancia in cartaPorte31.Mercancias.Mercancia)
            {
                //tableMercancias.AddCell(mercancia.BienesTransp);
                //tableMercancias.AddCell(mercancia.Descripcion);
                //tableMercancias.AddCell(mercancia.Cantidad.ToString());
                //tableMercancias.AddCell(mercancia.ClaveUnidad);
                //tableMercancias.AddCell(mercancia.PesoEnKg.ToString());

                //conceptosTable.AddCell(mercancia.BienesTransp);
                //conceptosTable.AddCell(mercancia.);
                //conceptosTable.AddCell(mercancia.Cantidad.ToString());
                //conceptosTable.AddCell(mercancia.ClaveUnidad);
                //conceptosTable.AddCell("Caja");
                //conceptosTable.AddCell("0.00");
                //conceptosTable.AddCell("0.00");
                //conceptosTable.AddCell("No objeto de impuesto");

                //PdfPCell descripcionCell = new PdfPCell(new Phrase("Descripción: "+mercancia.Descripcion, regularFont))
                //{
                //    Colspan = 8,
                //    HorizontalAlignment = Element.ALIGN_LEFT
                //};
                //conceptosTable.AddCell(descripcionCell);
            }

            //conceptosTable.AddCell("47131805");
            //conceptosTable.AddCell("Des_Pinol_2lts");
            //conceptosTable.AddCell("1.00");
            //conceptosTable.AddCell("XBX");
            //conceptosTable.AddCell("Caja");
            //conceptosTable.AddCell("0.00");
            //conceptosTable.AddCell("0.00");
            //conceptosTable.AddCell("No objeto de impuesto");

            // Fila de descripción
            //PdfPCell descripcionCell = new PdfPCell(new Phrase("Descripción: Des. Pinol 2 lts", regularFont))
            //{
            //    Colspan = 8,
            //    HorizontalAlignment = Element.ALIGN_LEFT
            //};
            //conceptosTable.AddCell(descripcionCell);

            document.Add(conceptosTable);
            document.Add(new Paragraph("\n"));

            // Tabla para el complemento Carta Porte
            PdfPTable cartaPorteTable = new PdfPTable(1);
            cartaPorteTable.WidthPercentage = 25;
            cartaPorteTable.HorizontalAlignment = Element.ALIGN_LEFT;




            PdfPCell cartaPorteHeader = new PdfPCell(new Phrase("CARTA PORTE", titleFontEncabezado))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                Border = Rectangle.NO_BORDER

            };
            cartaPorteTable.AddCell(cartaPorteHeader);
            cartaPorteHeader = new PdfPCell(new Phrase("Identificador del Complemento Carta Porte", titleFontArticulos))
            {
                BackgroundColor = BaseColor.LIGHT_GRAY,
                HorizontalAlignment = Element.ALIGN_CENTER
            };
            cartaPorteTable.AddCell(cartaPorteHeader);

            cartaPorteTable.AddCell(new Phrase("CCCD8054-0304-4196-BC5D-F742DC3F7ABA", regularFontArticulos));

            document.Add(cartaPorteTable);












            //// Agregar título
            //document.Add(new Paragraph("CFDI de Traslado con Carta Porte"));

            //// Agregar detalles de la Carta Porte
            //document.Add(new Paragraph("Mercancias:"));
            //PdfPTable tableMercancias = new PdfPTable(5); // 5 columnas de ejemplo
            //tableMercancias.AddCell("Clave");
            //tableMercancias.AddCell("Descripción");
            //tableMercancias.AddCell("Cantidad");
            //tableMercancias.AddCell("Unidad");
            //tableMercancias.AddCell("Peso");

            //foreach (var mercancia in cartaPorte31.Mercancias.Mercancia)
            //{
            //    tableMercancias.AddCell(mercancia.BienesTransp);
            //    tableMercancias.AddCell(mercancia.Descripcion);
            //    tableMercancias.AddCell(mercancia.Cantidad.ToString());
            //    tableMercancias.AddCell(mercancia.ClaveUnidad);
            //    tableMercancias.AddCell(mercancia.PesoEnKg.ToString());
            //}

            //document.Add(tableMercancias);

            //// Agregar detalles de las Ubicaciones
            //document.Add(new Paragraph("Ubicaciones:"));
            //PdfPTable tableUbicaciones = new PdfPTable(5); // 5 columnas de ejemplo
            //tableUbicaciones.AddCell("IDUbicacion");
            //tableUbicaciones.AddCell("Tipo");
            //tableUbicaciones.AddCell("RFC");
            //tableUbicaciones.AddCell("Nombre");
            //tableUbicaciones.AddCell("Domicilio");

            //foreach (var ubicacion in cartaPorte31.Ubicaciones)
            //{
            //    tableUbicaciones.AddCell(ubicacion.IDUbicacion);
            //    tableUbicaciones.AddCell(ubicacion.TipoUbicacion.ToString());
            //    tableUbicaciones.AddCell(ubicacion.RFCRemitenteDestinatario);
            //    tableUbicaciones.AddCell(ubicacion.NombreRemitenteDestinatario);
            //    tableUbicaciones.AddCell($"{ubicacion.Domicilio.Calle} {ubicacion.Domicilio.NumeroExterior}, {ubicacion.Domicilio.Colonia}, {ubicacion.Domicilio.Localidad}, {ubicacion.Domicilio.Municipio}, {ubicacion.Domicilio.Estado}, {ubicacion.Domicilio.Pais}, {ubicacion.Domicilio.CodigoPostal}");
            //}

            //document.Add(tableUbicaciones);

            document.Close();

            return true;
        }


        private bool guardar_factura(string folioFiscal, string idCCP, string serie, string folio, decimal totalDistRec, int idConductor, int idCamion, string noCertificado, string noCertificadoSAT, string selloCFDI, string selloSAT, string cadena, List<int> idMovimientosDiferentes)
        {


            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {

                string sql = $@"
INSERT INTO cartaPorte 
(folioFiscalTraslado, fechaGenerado, folioCartaPorte, serie, folio, consecutivo, distanciaRecorrida, noCertificado, noCertificadoSAT, selloCFDI, selloSaAT, cadena, idConductor, idCamion,ruta) 
VALUES 
('{folioFiscal}', getdate(), '{idCCP}', '{serie}', '{folio}', {folio}, {totalDistRec}, '{noCertificado}', '{noCertificadoSAT}', '{selloCFDI}', '{selloSAT}', '{cadena}', {idConductor}, {idCamion}, '{ruta}'); SELECT @@IDENTITY;
";


                bd.Conectar();
                bd.Begin();
                bd.Command(sql);

                int result = bd.Transaccion(sql);

                bd.Commit();
                bd.Cerrar();

                if (result > 0)
                {

                    foreach (int item in idMovimientosDiferentes)
                    {
                        sql = "UPDATE movimiento_almacen SET id_facturacion = " + result + " WHERE id_movimiento_almacen = " + item + "; SELECT @@ROWCOUNT;";


                        bd.Conectar();
                        bd.Begin();
                        bd.Command(sql);

                        bd.Transaccion(sql);

                        bd.Commit();
                        bd.Cerrar();
                    }




                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                bd.Rollback();
                bd.Cerrar();

                return false;
            }
        }



        private string obtenerFolio()
        {
            string folio = "";
            Conexion.SqlServer bd = new Conexion.SqlServer();

            try
            {
                // Obtener la lista de IdSucursal únicos



                string sql = "select isnull(max(consecutivo),0)+1 from cartaPorte";

                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {

                    folio = dr.GetInt32(0).ToString();

                }

                bd.Cerrar();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar los destinos: {ex.Message}");
            }

            return folio;
        }

        public static string GenerarIdCCP()
        {
            // Prefijo fijo para el IdCCP
            Guid nuevoGuid = Guid.NewGuid();

            // Convertir el GUID a string en formato estándar
            string idCCP = nuevoGuid.ToString();

            return idCCP;
        }




        private void Datos_FacturacionPrueba()
        {

            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT configuracion_facturacion.rfc,configuracion_facturacion.razon_social,regimen,usuario," +
                             "contrasena,ruta_file_cer,ruta_file_key,ruta_guardado,password_key,id_cliente,cliente.nombre," +
                             "datos_facturacion.razon_social,datos_facturacion.rfc,email,CONCAT(calle, ' ', no_exterior, ' '," +
                             "no_interior, ' ', colonia.nombre, ', ', estado.nombre, ', ', municipio.nombre, ' CP ', cp.nombre) AS 'direccion' " +
                             "FROM configuracion_facturacion, cliente, datos_facturacion, cp, estado, municipio, colonia " +
                             "WHERE configuracion_facturacion.id_cliente_global = cliente.id_cliente AND " +
                             "cliente.id_datos_facturacion = datos_facturacion.id_datos_facturacion AND " +
                             "datos_facturacion.id_cp = cp.id_cp AND datos_facturacion.id_estado = estado.id_estado AND " +
                             "datos_facturacion.id_municipio = municipio.id_municipio AND datos_facturacion.id_colonia = colonia.id_colonia AND " +
                             "id_configuracion_facturacion = 1;";



                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    emisor.Rfc = dr[0].ToString();
                    emisor.Nombre = dr[1].ToString();
                    emisor.RegimenFiscal = dr[2].ToString();
                    emisor.Credencial = dr[3].ToString();
                    emisor.Contrasena = dr[4].ToString();
                    emisor.RutaCer = dr[5].ToString();
                    emisor.RutaKey = dr[6].ToString();
                    emisor.RutaGuardado = dr[7].ToString();
                    emisor.PwdKey = dr[8].ToString();
                    receptor.IdCliente = dr[9].ToString();
                    receptor.Nombre = dr[10].ToString();
                    receptor.RazonSocial = dr[11].ToString();
                    receptor.Rfc = dr[12].ToString();
                    receptor.Correo = dr[13].ToString();
                    receptor.Direccion = dr[14].ToString();
                }

                bd.Cerrar();
            }
            catch (Exception)
            {
                MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private Boolean guardar_factura(string ff, string idCCP, decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();
            DateTime val = Convert.ToDateTime(fec);
            string id_consolidacion = "";
            string folio = "";
            string sql = "";
            string id = "";
            int id_facturacion = 0;
            int TotIDMA = idma.Count;

            try
            {
                bd.Conectar();

                sql = "INSERT INTO facturacion(folio_fiscal,fecha_generado,subtotal,iva,ieps,descuento,total,id_cliente,id_usuario,id_uso_cfdi) " +
                      "VALUES('" + ff + "',GETDATE()," + sub + "," + niva + "," + nieps + "," + descu + "," + tot + "," + receptor.IdCliente + "," +
                      id_sesion + "," + comprobante.IDUsoCFDI + "); SELECT @@IDENTITY;";

                bd.Command(sql);

                id_facturacion = bd.Transaccion(sql);

                SqlParameter[] param =
                {
                    new SqlParameter("@idSucursal", id_sucursal),
                    new SqlParameter("@idAutorizo", id_sesion),
                    new SqlParameter("@idFacturacion", id_facturacion),
                    new SqlParameter("@fecha", val),
                    new SqlParameter("@numMov", tm)
                };

                SqlDataReader dr = bd.consulta_sp("spGuardarConsolidacion", param);

                while (dr.Read())
                {
                    id_consolidacion = dr[0].ToString();
                    folio = dr[1].ToString();
                }

                dr.Close();

                if (id_cons == 0)
                {

                    for (int x = 0; x < TotIDMA; x++)
                    {
                        id = idma.Pop().ToString();
                        sql = "UPDATE movimiento_almacen SET id_consolidacion = " + id_consolidacion + " WHERE id_movimiento_almacen = " + id + "; SELECT @@ROWCOUNT;";

                        bd.Command(sql);
                        bd.Transaccion(sql);
                    }
                }


                else
                {
                    bd.Conectar();

                    SqlParameter[] parametros =
               {
                    new SqlParameter("@idAnterior", id_cons),
                    new SqlParameter("@idNuevo", id_consolidacion),

                };
                    SqlDataReader dr2 = bd.consulta_sp("spSustituirConsolidacion", parametros);

                    while (dr2.Read())
                    {
                        id_consolidacion = dr2[0].ToString();
                        NuevoUUID = dr2[1].ToString();
                    }

                    dr2.Close();
                }

                bd.Cerrar();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }




        private Sucursal obtenerDireccionSucursal(string id)
        {
            Sucursal sucursal = null;
            Conexion.SqlServer bd = new Conexion.SqlServer();



            try
            {
                string sql = "SELECT ISNULL(calle, '') AS calle,ISNULL(NumeroExterior, '') AS NumeroExterior,     ISNULL(NumeroInterior, '') AS NumeroInterior,     ISNULL(ColoniaDescripcion, '') AS ColoniaDescripcion,     ISNULL(LocalidadDescripcion, '') AS LocalidadDescripcion,     ISNULL(MunicipioDescripcion, '') AS MunicipioDescripcion,     ISNULL(EstadoDescripcion, '') AS EstadoDescripcion,     'México' AS Pais,     ISNULL(CodigoPostal, '') AS CodigoPostal FROM sucursal suc WHERE suc.IDUbicacionOrigen='" + id + "'  OR suc.IDUbicacionDestino='" + id + "'";
                bd.Conectar();
                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    sucursal = new Sucursal
                    {
                        Calle = dr["calle"].ToString(),
                        NumeroExterior = dr["NumeroExterior"].ToString(),
                        NumeroInterior = dr["NumeroInterior"].ToString(),
                        ColoniaDescripcion = dr["ColoniaDescripcion"].ToString(),
                        LocalidadDescripcion = dr["LocalidadDescripcion"].ToString(),
                        MunicipioDescripcion = dr["MunicipioDescripcion"].ToString(),
                        EstadoDescripcion = dr["EstadoDescripcion"].ToString(),
                        CodigoPostal = dr["CodigoPostal"].ToString()
                    };

                }

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los conductores: {ex.Message}", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return sucursal;
        }







    }


    public class Destino
    {
        public int Index { get; set; }
        public int idSucursal { get; set; }
        public string IDUbicacion { get; set; }
        public string RFCRemitenteDestinatario { get; set; }
        public string NombreRemitenteDestinatario { get; set; }
        public string FechaHoraSalidaLlegada { get; set; }
        public decimal DistanciaRecorrida { get; set; }
        public decimal tiempoLlegada { get; set; }
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string Colonia { get; set; }
        public string Localidad { get; set; }
        public string Referencia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string CodigoPostal { get; set; }
    }


    public class MercanciaDetalle
    {
        public string ClaveProdServ { get; set; }
        public string Descripcion { get; set; }
        public string ClaveUnidad { get; set; }
        public decimal CantidadTotal { get; set; }
        public decimal PesoTotal { get; set; }
        public List<MercanciaDestino> Destinos { get; set; }
    }

    public class MercanciaDestino
    {
        public string IDDestino { get; set; }
        public decimal Cantidad { get; set; }
    }


    public class EncabezadoData
    {
        public string idCCP { get; set; }
        public string UUID { get; set; }
        public string FechaHoraOrigen { get; set; }
        public string fechaHoraCertificacion { get; set; }


    }


    public class Sucursal
    {
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public string ColoniaDescripcion { get; set; }
        public string LocalidadDescripcion { get; set; }
        public string MunicipioDescripcion { get; set; }
        public string EstadoDescripcion { get; set; }
        public string Pais { get; set; } = "México"; // Valor predeterminado
        public string CodigoPostal { get; set; }
    }



    //public partial class Registros
    //{
    //    public string Ticket { get; set; }
    //    public string Cons { get; set; }
    //    public string Clave { get; set; }
    //    public string ClaveSAT { get; set; }
    //    public string Nombre { get; set; }
    //    public decimal Cant { get; set; }
    //    public string Unid { get; set; }
    //    public string UnidSAT { get; set; }
    //    public decimal Costo { get; set; }
    //    public decimal Sub { get; set; }
    //    public decimal Des { get; set; }
    //    public decimal TIVA { get; set; }
    //    public decimal CIVA { get; set; }
    //    public decimal TIEPS { get; set; }
    //    public decimal CIEPS { get; set; }
    //    public decimal Total { get; set; }
    //    public string FP { get; set; }
    //    public string FPSAT { get; set; }
    //    public int id_mov_al { get; set; }


    //}
}
