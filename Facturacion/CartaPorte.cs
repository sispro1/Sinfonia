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


namespace Facturacion
{
    public class CartaPorte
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
        private GenerarFacturaPDF.GenerarFacturaPDF genPDF = new GenerarFacturaPDF.GenerarFacturaPDF();
        private DatosFacturacion.Concepto[] concepto;
        List<Registros> lstRegistro = new List<Registros>();







        public CartaPorte()
        {
            
        }
        public CartaPorte(int idConsolidacion)
        {
            
        }











        public void GenerarCartaPorte()
        {
            //Ejemplo de timbrado de CFDI v4.0 haciendo uso de las clases serializables para el llenado de la información

            //Inicializamos el conector, el parámetro indica el ambiente que deseamos utilizar
            Conector conector = new Conector(ambienteProductivo);

            //Establecemos las credenciales para el permiso de conexión
            conector.EstableceCredenciales(usuarioIntegrador);

            //Creamos un objeto comprobante por medio de la entidad Comprobante 
            Profact.TimbraCFDI40.Comprobante comprobante = new  Profact.TimbraCFDI40.Comprobante();

            //A continuación se muestran diferentes escenarios de timbrado de CFDI v4.0, puedes comentar/descomentar el código según el escenario que deseas probar

            //Por lo anterior se generaria el primer ejemplo que no esta comentado "Comprobante Ingreso 4.0"









            #region Comprobante Complemento Carta Porte 3.1 - Autotransporte - Traslado CFDI 4.0

            comprobante.Serie = "CCP3";
            comprobante.Folio = "2";
            comprobante.Version = "4.0";
            comprobante.Fecha = DateTime.Now;
            comprobante.TipoDeComprobante = "T";
            comprobante.Total = 0;
            comprobante.SubTotal = 0;
            comprobante.LugarExpedicion = "06300";
            comprobante.Moneda = "XXX";
            comprobante.Exportacion = "01";

            //Llenamos datos del emisor
            comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
            comprobante.Emisor.Rfc = "IIA040805DZ4";
            comprobante.Emisor.Nombre = "INDISTRIA ILUMINADORA DE ALMACENES";
            comprobante.Emisor.RegimenFiscal = "601";

            //Llena datos del receptor
            comprobante.Receptor = new Profact.TimbraCFDI40.ComprobanteReceptor();
            comprobante.Receptor.Rfc = "IIA040805DZ4";
            comprobante.Receptor.Nombre = "INDISTRIA ILUMINADORA DE ALMACENES";
            comprobante.Receptor.RegimenFiscalReceptor = "626";
            comprobante.Receptor.UsoCFDI = "S01";
            comprobante.Receptor.DomicilioFiscalReceptor = "62661";

            //Llenamos los conceptos
            comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[1];

            //Concepto 1
            comprobante.Conceptos[0] = new Profact.TimbraCFDI40.ComprobanteConcepto();
            comprobante.Conceptos[0].Cantidad = 1;
            comprobante.Conceptos[0].Unidad = "SERVICIO";
            comprobante.Conceptos[0].ClaveUnidad = "E48";
            comprobante.Conceptos[0].Descripcion = "FLETE";
            comprobante.Conceptos[0].ValorUnitario = 25000.00m;
            comprobante.Conceptos[0].Importe = 25000.00m;
            comprobante.Conceptos[0].NoIdentificacion = "01";
            comprobante.Conceptos[0].ClaveProdServ = "78101802";
            comprobante.Conceptos[0].ObjetoImp = "01";


            //Llenamos clase carta porte 3.0
            Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte cartaPorte31 = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorte();
            cartaPorte31.Version = "3.1";
            cartaPorte31.IdCCP = "CCCBCD94-870A-4332-A52A-A52AA52AA52A";
            cartaPorte31.TranspInternac = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTranspInternac.No;
            cartaPorte31.TotalDistRec = 1;
            cartaPorte31.TotalDistRecSpecified = true;
            cartaPorte31.RegistroISTMO = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteRegistroISTMO.Sí;
            cartaPorte31.UbicacionPoloOrigen = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_RegistroISTMO.Item01;
            cartaPorte31.UbicacionPoloDestino = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_RegistroISTMO.Item01;


            ////Nodo Ubicaciones
            cartaPorte31.Ubicaciones = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion[2];
            cartaPorte31.Ubicaciones[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion();
            cartaPorte31.Ubicaciones[0].IDUbicacion = "OR101010";
            cartaPorte31.Ubicaciones[0].TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Origen;
            cartaPorte31.Ubicaciones[0].RFCRemitenteDestinatario = "IIA040805DZ4";
            cartaPorte31.Ubicaciones[0].FechaHoraSalidaLlegada = Convert.ToDateTime("2021-11-01T00:00:00");

            cartaPorte31.Ubicaciones[0].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio();
            cartaPorte31.Ubicaciones[0].Domicilio.Calle = "Prueba Calle";
            cartaPorte31.Ubicaciones[0].Domicilio.NumeroExterior = "211";
            cartaPorte31.Ubicaciones[0].Domicilio.Colonia = "2290";
            cartaPorte31.Ubicaciones[0].Domicilio.Localidad = "09";
            cartaPorte31.Ubicaciones[0].Domicilio.Referencia = "Casa blanca 1";
            cartaPorte31.Ubicaciones[0].Domicilio.Municipio = "057";
            cartaPorte31.Ubicaciones[0].Domicilio.Estado = "MEX";
            cartaPorte31.Ubicaciones[0].Domicilio.Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX;
            cartaPorte31.Ubicaciones[0].Domicilio.CodigoPostal = "53100";

            cartaPorte31.Ubicaciones[1] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacion();
            cartaPorte31.Ubicaciones[1].IDUbicacion = "DE202020";
            cartaPorte31.Ubicaciones[1].TipoUbicacion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionTipoUbicacion.Destino;
            cartaPorte31.Ubicaciones[1].RFCRemitenteDestinatario = "IIA040805DZ4";
            cartaPorte31.Ubicaciones[1].FechaHoraSalidaLlegada = Convert.ToDateTime("2021-11-01T00:00:00");
            cartaPorte31.Ubicaciones[1].DistanciaRecorrida = 1;
            cartaPorte31.Ubicaciones[1].DistanciaRecorridaSpecified = true;

            cartaPorte31.Ubicaciones[1].Domicilio = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteUbicacionDomicilio();
            cartaPorte31.Ubicaciones[1].Domicilio.Calle = "Prueba Calle";
            cartaPorte31.Ubicaciones[1].Domicilio.NumeroExterior = "214";
            cartaPorte31.Ubicaciones[1].Domicilio.Colonia = "2290";
            cartaPorte31.Ubicaciones[1].Domicilio.Localidad = "09";
            cartaPorte31.Ubicaciones[1].Domicilio.Referencia = "Casa blanca 2";
            cartaPorte31.Ubicaciones[1].Domicilio.Municipio = "057";
            cartaPorte31.Ubicaciones[1].Domicilio.Estado = "MEX";
            cartaPorte31.Ubicaciones[1].Domicilio.Pais = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_Pais.MEX;
            cartaPorte31.Ubicaciones[1].Domicilio.CodigoPostal = "53100";

            //nodo mercancias

            cartaPorte31.Mercancias = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercancias();
            cartaPorte31.Mercancias.PesoBrutoTotal = 1.0m;
            cartaPorte31.Mercancias.UnidadPeso = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ClaveUnidadPeso.XBX;
            cartaPorte31.Mercancias.PesoNetoTotal = 1;
            cartaPorte31.Mercancias.NumTotalMercancias = 1;
            cartaPorte31.Mercancias.LogisticaInversaRecoleccionDevolucion = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasLogisticaInversaRecoleccionDevolucion.Sí;

            cartaPorte31.Mercancias.Mercancia = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia[1];
            cartaPorte31.Mercancias.Mercancia[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercancia();

            cartaPorte31.Mercancias.Mercancia[0].BienesTransp = "11121900";
            cartaPorte31.Mercancias.Mercancia[0].Descripcion = "Accesorios de equipo de telefonia";
            cartaPorte31.Mercancias.Mercancia[0].SectorCOFEPRIS = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_SectorCOFEPRIS.Item01;
            cartaPorte31.Mercancias.Mercancia[0].Cantidad = 1.0m;
            cartaPorte31.Mercancias.Mercancia[0].ClaveUnidad = "XBX";
            cartaPorte31.Mercancias.Mercancia[0].MaterialPeligroso = Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaMaterialPeligroso.No;
            cartaPorte31.Mercancias.Mercancia[0].MaterialPeligrosoSpecified = true;
            cartaPorte31.Mercancias.Mercancia[0].PesoEnKg = 1;
            cartaPorte31.Mercancias.Mercancia[0].DenominacionGenericaProd = "DenominacionGenericaProd1";
            cartaPorte31.Mercancias.Mercancia[0].DenominacionDistintivaProd = "DenominacionDistintivaProd1";
            cartaPorte31.Mercancias.Mercancia[0].Fabricante = "fabricante1";
            cartaPorte31.Mercancias.Mercancia[0].FechaCaducidad = Convert.ToDateTime("2028-01-01");
            cartaPorte31.Mercancias.Mercancia[0].LoteMedicamento = "LoteMedic1";
            cartaPorte31.Mercancias.Mercancia[0].FormaFarmaceutica = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_FormaFarmaceutica.Item01;
            cartaPorte31.Mercancias.Mercancia[0].CondicionesEspTransp = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_CondicionesEspeciales.Item01;
            cartaPorte31.Mercancias.Mercancia[0].RegistroSanitarioFolioAutorizacion = "RegistroSanita1";

            cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta[1];
            cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta();

            cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].Cantidad = 1;
            cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].IDOrigen = "OR101010";
            cartaPorte31.Mercancias.Mercancia[0].CantidadTransporta[0].IDDestino = "DE202020";

            cartaPorte31.Mercancias.Autotransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporte();
            cartaPorte31.Mercancias.Autotransporte.PermSCT = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_TipoPermiso.TPAF01;
            cartaPorte31.Mercancias.Autotransporte.NumPermisoSCT = "NumPermisoSCT1";

            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular();
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.ConfigVehicular = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_ConfigAutotransporte.VL;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PesoBrutoVehicular = 1;
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.PlacaVM = "plac892";
            cartaPorte31.Mercancias.Autotransporte.IdentificacionVehicular.AnioModeloVM = 2020;

            cartaPorte31.Mercancias.Autotransporte.Seguros = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteSeguros();
            cartaPorte31.Mercancias.Autotransporte.Seguros.AseguraRespCivil = "asegurarespcivil";
            cartaPorte31.Mercancias.Autotransporte.Seguros.PolizaRespCivil = "123456789";

            cartaPorte31.Mercancias.Autotransporte.Remolques = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteRemolque[1];
            cartaPorte31.Mercancias.Autotransporte.Remolques[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteMercanciasAutotransporteRemolque();
            cartaPorte31.Mercancias.Autotransporte.Remolques[0].SubTipoRem = Profact.TimbraCFDI33.Complementos.CartaPorte31.c_SubTipoRem.CTR004;
            cartaPorte31.Mercancias.Autotransporte.Remolques[0].Placa = "VL45K98";

            cartaPorte31.FiguraTransporte = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFigura[1];
            cartaPorte31.FiguraTransporte[0] = new Profact.TimbraCFDI33.Complementos.CartaPorte31.CartaPorteTiposFigura();
            cartaPorte31.FiguraTransporte[0].TipoFigura = "01";
            cartaPorte31.FiguraTransporte[0].NombreFigura = "nombrefigura";
            cartaPorte31.FiguraTransporte[0].RFCFigura = "VAAM130719H60";
            cartaPorte31.FiguraTransporte[0].NumLicencia = "a234567890";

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
            string xmlEncode;
            using (StringWriter sw = new Profact.TimbraCFDI.Utf8StringWriter())
            {
                var xs = new XmlSerializer(typeof(Profact.TimbraCFDI40.Comprobante));
                xs.Serialize(sw, comprobante);
                xmlEncode = sw.ToString();
            }

            #endregion


            //Se crea objeto de la clase ResultadoTimbre.
            Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;
            resultadoTimbre = conector.TimbraCFDI(comprobante);

            //Verificamos el resultado
            if (resultadoTimbre.Exitoso)
            {
                //El comprobante fue timbrado exitosamente

                //Guardamos xml cfdi, deberá definir dirección
                if (resultadoTimbre.GuardaXml(@"C:/Datos/", "Ejemplo_Factura_nombre"))
                {
                    MessageBox.Show("El xml fue guardado correctamente");
                }
                else
                {
                    //Verificar permisos en la carpeta
                    MessageBox.Show("Ocurrió un error al guardar el comprobante, por favor verifica los permisos de la carpeta");
                }

                //Los siguientes datos deberán ir en la respresentación impresa ó PDF

                //1.- Código bidimensional
                //Guardamos codigo bidimensional, deberá definir dirección
                if (resultadoTimbre.GuardaCodigoBidimensional("C:/Datos/", "codigo_bidi_Ejemplo_nombre"))
                {
                    MessageBox.Show("El código bidimensional fue guardado correctamente");
                }
                else
                {
                    //Verificar permisos en la carpeta
                    MessageBox.Show("Ocurrió un error al guardar el código bidimensional, por favor verifica los permisos de la carpeta");
                }

                //2.- Folio fiscal
                string folioFiscal = resultadoTimbre.FolioUUID;

                //3.- No. Certificado del Emisor
                string noCertificado = resultadoTimbre.No_Certificado;

                //4.- No. Certificado del SAT
                string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;

                //5.- Fecha y Hora de certificación
                string fechaCert = resultadoTimbre.FechaCertificacion;

                //6.- Sello del cfdi
                string selloCFDI = resultadoTimbre.SelloCFDI;

                //7.- Sello del SAT
                string selloSAT = resultadoTimbre.SelloSAT;

                //8.- Cadena original de complemento de certificación
                string cadena = resultadoTimbre.CadenaTimbre;

                //9.- Código QR (bytes)
                byte[] codigoQR = resultadoTimbre.CodigoBidimensional;

                MessageBox.Show("Timbrado Exitoso");
            }
            else
            {
                //No se pudo timbrar, mostramos respuesta
                MessageBox.Show(resultadoTimbre.Descripcion);

                //Obtenemos el detalle del error
                string detalle = resultadoTimbre.Detalle;
            }
        }















       

        private void ConsolidarVentas()
        {
            try
            {

                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "";

                if (id_cons == 0)
                    sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC)   AND id_movimiento_almacen_tipo = 12  AND CONVERT(DATE, ma.fecha_registro) <= '" + fec + "'  AND fecha_devuelto IS NULL  AND id_facturacion IS NULL  AND id_consolidacion IS NULL  ORDER BY ma.folio ASC; ";
                else
                    sql = "SELECT FORMAT(ma.fecha_registro, 'dd/MM/yyyy') AS 'Fecha',ma.folio AS 'Folio',dbo.fnConsecutivoVenta(ma.folio, art.clave) AS 'Consecutivo',art.clave AS 'Clave',art.desc_mayoreo AS 'Descripcion',mad.cantidad AS 'Cantidad',um.descripcion AS 'Unidad',um.clave_sat AS 'Unidad SAT',CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END AS 'Costo Unitario',CONVERT(NUMERIC(20, 4),mad.cantidad*(CASE WHEN costo_unitario = 0 THEN '1.00' ELSE CONVERT(NUMERIC(20, 4), costo_unitario, 4) END),4) AS 'Subtotal',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_iva END AS 'Tasa IVA',CONVERT(NUMERIC(20, 4), mad.iva, 4) AS 'IVA',CASE WHEN costo_unitario = 0 THEN '0.00' ELSE tasa_ieps END AS 'Tasa IEPS',CONVERT(NUMERIC(20, 4), ieps, 4) - ISNULL((SELECT SUM(temp.ieps) FROM movimiento_almacen_detalle AS temp WHERE temp.id_referencia_detalle = mad.id_movimiento_almacen_detalle),0) AS 'IEPS',CONVERT(NUMERIC(20, 4), mad.importe, 4) AS 'Importe',art.clave_sat AS 'Clave Articulo SAT', CASE WHEN costo_unitario = 0 THEN CONVERT(NUMERIC(20, 4), cantidad * 1.00, 4) ELSE CONVERT(NUMERIC(20, 4), mad.descuento, 4) END AS 'Descuento', ISNULL(id_facturacion, '0') AS 'ID Facturacion', ISNULL(id_consolidacion, '0') AS 'ID Consolidacion',  fp.descripcion AS 'Forma Pago',  fp.clave_sat AS 'Forma Pago SAT',  dbo.fnObtenerVariable(ma.id_sucursal, 'SERIE_FACTURACION') AS 'Serie Facturacion',  dbo.fnObtenerVariable(ma.id_sucursal, 'CP_SUCURSAL') AS 'Lugar Expedicion',  ma.id_movimiento_almacen AS 'IDMA',  dbo.fnConsecutivoConsolidacion(ma.id_sucursal) AS 'ID Consolidacion'  FROM movimiento_almacen ma  INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen  INNER JOIN unidad_medida um ON mad.id_unidad_medida = um.id_unidad_medida  INNER JOIN articulo art ON mad.id_articulo = art.id_articulo  INNER JOIN movimiento_caja mc ON mc.id_venta = ma.id_movimiento_almacen  INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago  WHERE mc.id_movimiento_caja = (SELECT TOP 1 id_movimiento_caja FROM movimiento_caja mc INNER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago WHERE folio_venta = ma.folio ORDER BY importe_total DESC) and id_consolidacion =" + id_cons + "  ORDER BY ma.folio ASC;";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                if (dr.HasRows)
                {


                    Registros registro = new Registros();
                    lstRegistro = new List<Registros>();

                    int cont = 0;
                    while (dr.Read())
                    {
                        registro = new Registros();

                        if (cont == 0)
                        {
                            comprobante.Folio = dr[24].ToString();
                            comprobante.Serie = dr[21].ToString();
                            comprobante.FormaPago = dr[20].ToString();
                            comprobante.FormaPagoNom = dr[19].ToString();
                            comprobante.LugarExpedicion = dr[22].ToString();

                        }
                        cont++;

                        registro.Ticket = dr[1].ToString();
                        registro.Cons = dr[2].ToString();
                        registro.Clave = dr[3].ToString();
                        registro.ClaveSAT = dr[15].ToString();
                        registro.Nombre = dr[4].ToString();
                        registro.Cant = Convert.ToDecimal(dr[5].ToString());
                        registro.Unid = dr[6].ToString();
                        registro.UnidSAT = dr[7].ToString();
                        registro.Costo = Convert.ToDecimal(dr[8].ToString());
                        registro.Sub = Convert.ToDecimal(dr[9].ToString());
                        registro.Des = Convert.ToDecimal(dr[16].ToString());
                        registro.TIVA = Convert.ToDecimal(dr[10].ToString());
                        registro.CIVA = Convert.ToDecimal(dr[11].ToString());
                        registro.TIEPS = Convert.ToDecimal(dr[12].ToString());
                        registro.CIEPS = Convert.ToDecimal(dr[13].ToString());
                        registro.Total = Convert.ToDecimal(dr[14].ToString());
                        registro.FP = dr[19].ToString();
                        registro.FPSAT = dr[20].ToString();
                        registro.id_mov_al = Convert.ToInt32(dr[23].ToString());


                        lstRegistro.Add(registro);

                        ta = ta + 1;
                        tu = tu + decimal.Parse(dr[5].ToString());
                        de = de + decimal.Parse(dr[16].ToString());
                        st = st + decimal.Parse(dr[9].ToString());
                        iva = iva + decimal.Parse(dr[11].ToString());
                        ieps = ieps + decimal.Parse(dr[13].ToString());
                        tl = tl + decimal.Parse(dr[14].ToString());
                    }

                    bd.Cerrar();
                    //Total_Movimientos(fecha);



                }
                else
                {


                    MessageBox.Show("No se encontró ventas para consolidar", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception)
            {


                MessageBox.Show("Error al consolidar ventas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar_Todo()
        {
            lstRegistro.Clear();
            limpiar_totales();

            comprobante = new DatosFacturacion.Comprobante();
            concepto = new DatosFacturacion.Concepto[1];
        }

        private void limpiar_totales()
        {
            ta = 0;
            tu = 0;
            de = 0;
            st = 0;
            iva = 0;
            ieps = 0;
            tl = 0;
            tm = 0;


        }

        public decimal Redondeo(decimal val)
        {
            decimal x = Math.Truncate(val * 100) / 100;
            return Convert.ToDecimal(x.ToString("F", new System.Globalization.CultureInfo("en-US", false)));
        }

        private string CerosDecimal(decimal val)
        {
            try
            {
                string s = "0.000000";

                if (val > 0)
                {
                    decimal x = Convert.ToDecimal(val) / 100;
                    decimal p = Convert.ToDecimal(Math.Pow(10, 6));

                    x = Math.Floor(x * p) / p;
                    s = x.ToString().PadRight(8, '0');

                    int leng = x.ToString().Length;

                    if (leng > 8)
                    {
                        s = x.ToString().Remove(8 - (leng - 8));
                    }  
                }

                return s;
            }
            catch (Exception)
            {
                return "0.000000";
            }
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



        public string GenerarFacturaGlobal()
        {
            string NuevoUUID = "";
            if (receptor.IdCliente == null)
            {
                MessageBox.Show("No se cargaron los datos de facturación", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (lstRegistro.Count > 0)
                {
                    comprobante.Total = (st + iva + ieps) - de;
                    comprobante.SubTotal = st;
                    comprobante.Descuento = de;
                    comprobante.UsoCFDI = "S01";
                    comprobante.IDUsoCFDI = "22";
                    comprobante.UsoCFDINom = "Sin efectos fiscales";
                    GetDatosFacturarVenta();
                    timbrar_factura();
                }
                else
                {
                    MessageBox.Show("No se tienen ventas consolidadas", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return NuevoUUID;
        }


        private void GetDatosFacturarVenta()
        {
            try
            {
                int x = 0;

                concepto = new DatosFacturacion.Concepto[ta];

                foreach (Registros row in lstRegistro)
                {
                    //Datos del concepto
                    concepto[x] = new DatosFacturacion.Concepto();
                    concepto[x].Cantidad = 1;
                    //concepto[x].Unidad           = "ACT";
                    concepto[x].ClaveUnidad = "ACT";
                    //Aqui clave unidad deseada  concepto[x].ClaveUnidad = "XPK";
                    concepto[x].NoIdentificacion = row.Ticket;
                    concepto[x].Descripcion = "Venta";
                    // aqui descripcion del articulo deseadaconcepto[x].Descripcion      = "276 Despensas";
                    concepto[x].ValorUnitario = row.Costo;
                    concepto[x].Importe = row.Cant * row.Costo;
                    // concepto[x].Importe          = decimal.Parse(row.Cells["Sub"].Value.ToString().Remove(0, 1));
                    concepto[x].ClaveProdServ = "01010101";
                    // aqui claveprodserv  deseadaconcepto[x].ClaveProdServ = "50193100";
                    concepto[x].Descuento = row.Des;
                    concepto[x].idma = row.id_mov_al;
                    //Impuestos del concepto
                    concepto[x].BaseIVA = concepto[x].Importe * (1 + (row.TIEPS / 100));
                    concepto[x].ObjetoImp = "02";

                    concepto[x].Impuestos = new DatosFacturacion.Impuestos[2];
                    concepto[x].Impuestos[0] = new DatosFacturacion.Impuestos();
                    concepto[x].Impuestos[1] = new DatosFacturacion.Impuestos();

                    concepto[x].Impuestos[0].Impuesto = "002";
                    concepto[x].Impuestos[0].TasaOCuota = CerosDecimal(row.TIVA);
                    concepto[x].Impuestos[0].Importe = concepto[x].BaseIVA * decimal.Parse(concepto[x].Impuestos[0].TasaOCuota); //decimal.Parse(row.Cells["CIVA"].Value.ToString().Remove(0, 1));
                    concepto[x].Impuestos[0].Base = concepto[x].BaseIVA;
                    concepto[x].Impuestos[1].Impuesto = "003";
                    concepto[x].Impuestos[1].TasaOCuota = CerosDecimal(row.TIEPS);
                    concepto[x].Impuestos[1].Importe = concepto[x].Importe * decimal.Parse(concepto[x].Impuestos[1].TasaOCuota);//decimal.Parse(row.Cells["CIEPS"].Value.ToString().Remove(0, 1));
                    concepto[x].Impuestos[1].Base = concepto[x].Importe;

                    //Obtenermos la lista de id_movimiento_almacen para actulizar su id de facturacion
                    if (!idma.Contains(row.id_mov_al))
                    {
                        idma.Push(row.id_mov_al);
                    }

                    x++;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se obtuvieron los datos de venta", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void timbrar_factura()
        {

            decimal SumIVA = decimal.Parse("0.00");
            decimal SumIEPS = decimal.Parse("0.00");
            decimal ti = decimal.Parse("0.00");
            Stack iva = new Stack();
            Stack ieps = new Stack();
            Loader loader = new Loader();
            Thread lda = new Thread(loader.Abrir);
            Thread ldc = new Thread(loader.Cerrar);

            try
            {
                if (lda.ThreadState == ThreadState.Unstarted)
                {
                    lda.Start();
                }

                //Obtenemos la configuracion de la facturacion
                Configuracion config = new Configuracion();

                // Inicializamos el conector el parámetro indica el ambiente en el que se utilizará
                //False = Ambiente de pruebas
                //True  = Ambiente de producción
                Conector conector = new Conector(config.Conector());

                //Establecemos las credenciales para el permiso de conexión
                //Ambiente de pruebas    = mvpNUXmQfK8=
                //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
                conector.EstableceCredenciales(config.Credencial());

                //Creamos un comprobante por medio de la entidad Comprobante
                Profact.TimbraCFDI40.Comprobante Comprobante = new Profact.TimbraCFDI40.Comprobante();

                //Llenamos datos del comprobante
                //TIPO DE COMPROBANTE 
                //Ingreso: Factura 1, Rec honorarios 4, rec de arrendamiento 5, Rec donativos 7, Nota de cargo 3
                //Egreso: Nota de credito 2
                //Traslado: Carta porte  6
                Comprobante.Serie = comprobante.Serie;
                Comprobante.Folio = comprobante.Folio;
                Comprobante.Version = "4.0";
                Comprobante.Fecha = DateTime.Now;
                Comprobante.FormaPago = comprobante.FormaPago;
                Comprobante.FormaPagoSpecified = true;
                Comprobante.MetodoPago = "PUE";
                Comprobante.MetodoPagoSpecified = true;
                Comprobante.TipoDeComprobante = "1";
                Comprobante.Total = 0;// comprobante.Total;
                Comprobante.SubTotal = 0;// comprobante.SubTotal;
                Comprobante.Descuento = Redondeo(comprobante.Descuento);
                Comprobante.DescuentoSpecified = true;
                Comprobante.LugarExpedicion = comprobante.LugarExpedicion;
                //Comprobante.LugarExpedicion     = "74325"; //comprobante.LugarExpedicion;
                //Comprobante.CondicionesDePago   = "Condiciones de Pago";
                Comprobante.Moneda = "MXN";
                Comprobante.TipoDeComprobante = "I";
                Comprobante.TipoCambio = 1;
                Comprobante.TipoCambioSpecified = true;
                Comprobante.Exportacion = "01";
                Comprobante.InformacionGlobal = new Profact.TimbraCFDI40.ComprobanteInformacionGlobal();
                Comprobante.InformacionGlobal.Periodicidad = "01";
                Comprobante.InformacionGlobal.Meses = ConvertirMes(DateTime.Now.Month);
                Comprobante.InformacionGlobal.Año = Convert.ToInt16(DateTime.Now.Year);

                //Llenamos datos del emisor
                //if (config.Conector())
                //{
                    //Datos del emisor productivo
                    Comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
                    Comprobante.Emisor.Rfc = emisor.Rfc;
                    Comprobante.Emisor.Nombre = emisor.Nombre;
                    Comprobante.Emisor.RegimenFiscal = emisor.RegimenFiscal;
                //}
                //else
                //{
                //    //Datos del emisor de prueba
                //    Comprobante.Emisor = new Profact.TimbraCFDI40.ComprobanteEmisor();
                //    Comprobante.Emisor.Rfc = "IVD920810GU2";
                //    Comprobante.Emisor.Nombre = "INNOVACION VALOR Y DESARROLLO";
                //    Comprobante.Emisor.RegimenFiscal = "601";
                //}

                //Llena datos del receptor
                Comprobante.Receptor = new Profact.TimbraCFDI40.ComprobanteReceptor();
                Comprobante.Receptor.Rfc = receptor.Rfc;
                Comprobante.Receptor.Nombre = receptor.RazonSocial;
                Comprobante.Receptor.UsoCFDI = "S01";
                Comprobante.Receptor.DomicilioFiscalReceptor = Comprobante.LugarExpedicion;
                Comprobante.Receptor.RegimenFiscalReceptor = "616";



                // aqui receptor deseado Comprobante.Receptor.Rfc = "CFE090511JX0";
                //Comprobante.Receptor.Nombre = "COMERCIALIZADORA FERRAZZI SA DE CV";
                //Comprobante.Receptor.UsoCFDI = "G03";


                //Llenamos los conceptos

                List<int> listaMovimientosAlmacen = new List<int>();

                List<impuestoTotal> listIpuestos = new List<impuestoTotal>();

                //listaMovimientosAlmacen = (List<int>)concepto.Select(con => con.idma).Distinct();

                listaMovimientosAlmacen = (from con in concepto
                                           select con.idma).Distinct().ToList();

                Comprobante.Conceptos = new Profact.TimbraCFDI40.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                // Comprobante.Conceptos = new Profact.TimbraCFDI33.ComprobanteConcepto[listaMovimientosAlmacen.Count];

                List<string> listaTasaIvaGlobal = new List<string>();
                List<string> listaTasaIEPSGlobal = new List<string>();

                /*Modif*/


                int cont = 0;
                int totImpuestos = 0;
                int totIVAS = 0;
                int totIEPS = 0;

                List<string> listaTasaIva = new List<string>();
                List<string> listaTasaIEPS = new List<string>();
                foreach (int idma in listaMovimientosAlmacen)
                {

                    string numeroTicket = "";

                    decimal subtotal = 0;
                    decimal descuento = 0;

                    List<Concepto> listaConceptosVenta = new List<Concepto>();

                    listaConceptosVenta = (from comp in concepto
                                           where comp.idma == idma
                                           select comp).ToList();



                    Concepto conceptoGeneral = new Concepto();
                    conceptoGeneral = (from con in listaConceptosVenta
                                       select con).FirstOrDefault();
                    decimal ValorUnitario = (from con in listaConceptosVenta
                                             select con.Importe).Sum();
                    decimal descuentoPorVenta = (from con in listaConceptosVenta

                                                 select con.Descuento).Sum();



                    Comprobante.Conceptos[cont] = new Profact.TimbraCFDI40.ComprobanteConcepto();
                    Comprobante.Conceptos[cont].NoIdentificacion = conceptoGeneral.NoIdentificacion;
                    Comprobante.Conceptos[cont].Cantidad = Math.Truncate(conceptoGeneral.Cantidad * 100) / 100;
                    Comprobante.Conceptos[cont].Unidad = conceptoGeneral.Unidad;
                    Comprobante.Conceptos[cont].ClaveUnidad = conceptoGeneral.ClaveUnidad;
                    Comprobante.Conceptos[cont].Descripcion = conceptoGeneral.Descripcion;
                    Comprobante.Conceptos[cont].ValorUnitario = Math.Truncate(ValorUnitario * 10000) / 10000;
                    Comprobante.Conceptos[cont].Importe = Math.Truncate((conceptoGeneral.Cantidad * Comprobante.Conceptos[cont].ValorUnitario) * 10000) / 10000;//  Math.Truncate(concepto[i].Importe * 100) /100  ;
                    Comprobante.SubTotal += Comprobante.Conceptos[cont].Importe;
                    Comprobante.Conceptos[cont].ClaveProdServ = conceptoGeneral.ClaveProdServ;
                    Comprobante.Conceptos[cont].Descuento = Math.Truncate(descuentoPorVenta * 10000) / 10000;
                    Comprobante.Conceptos[cont].DescuentoSpecified = true;
                    Comprobante.Conceptos[cont].ObjetoImp = "02";






                    //listaTasaIva = (List<decimal>)concepto[cont].Impuestos.Select(con => con.TasaOCuota).Distinct();

                    listaTasaIva = (from con in listaConceptosVenta
                                    where con.Impuestos[0].Impuesto == "002"
                                    select con.Impuestos[0].TasaOCuota).Distinct().ToList();
                    foreach (string obj in listaTasaIva)
                    {
                        if (!listaTasaIvaGlobal.Contains(obj))
                        {
                            listaTasaIvaGlobal.Add(obj);
                        }
                    }

                    listaTasaIEPS = (from con in listaConceptosVenta
                                     where con.Impuestos[1].Impuesto == "003"
                                     select con.Impuestos[1].TasaOCuota).Distinct().ToList();

                    foreach (string obj in listaTasaIEPS)
                    {
                        if (!listaTasaIEPSGlobal.Contains(obj))
                        {
                            listaTasaIEPSGlobal.Add(obj);
                        }
                    }

                    totImpuestos = (listaTasaIva.Count + listaTasaIEPS.Count);
                    totIVAS = listaTasaIva.Count;
                    Comprobante.Conceptos[cont].Impuestos = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestos();
                    Comprobante.Conceptos[cont].Impuestos.Traslados = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado[totImpuestos];



                    for (int j = 0; j < totImpuestos; j++)
                    {


                        foreach (string tasa in listaTasaIva)
                        {
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "002";
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;



                            decimal importeImpuesto = (from con in listaConceptosVenta
                                                       where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                                       select con.Impuestos[0].Importe).Sum();

                            decimal sumabaseIva = 0;

                            if (tasa != "0.000000")
                            {
                                sumabaseIva = (from con in listaConceptosVenta
                                               where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                               select con.BaseIVA).Sum();
                            }
                            else
                            {
                                sumabaseIva = (from con in listaConceptosVenta
                                               where con.Impuestos[0].Impuesto == "002" && con.Impuestos[0].TasaOCuota == tasa
                                               select con.Importe).Sum();
                            }

                            if (sumabaseIva != 0)
                            {
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(sumabaseIva * 10000) / 10000;
                            }
                            else
                            {
                                Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(importeImpuesto * 10000) / 10000;
                            }
                            SumIVA = SumIVA + Math.Truncate(concepto[cont].Impuestos[j].Importe * 10000) / 10000;

                            if (!iva.Contains(concepto[cont].Impuestos[0].TasaOCuota))
                            {
                                iva.Push(concepto[cont].Impuestos[0].TasaOCuota);
                            }

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Importe = Math.Truncate(importeImpuesto * 10000) / 10000;
                            j++;
                        }


                        foreach (string tasa in listaTasaIEPS)
                        {




                            Comprobante.Conceptos[cont].Impuestos.Traslados[j] = new Profact.TimbraCFDI40.ComprobanteConceptoImpuestosTraslado();
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Impuesto = "003";
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TipoFactor = "Tasa";

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].ImporteSpecified = true;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuota = tasa;
                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].TasaOCuotaSpecified = true;






                            decimal importeImpuesto = (from con in listaConceptosVenta
                                                       where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                                       select con.Impuestos[1].Importe).Sum();

                            decimal sumabaseIva = (from con in listaConceptosVenta
                                                   where con.Impuestos[1].Impuesto == "003" && con.Impuestos[1].TasaOCuota == tasa
                                                   select con.Importe).Sum();


                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Base = Math.Truncate(sumabaseIva * 10000) / 10000;
                            SumIEPS = SumIEPS + Math.Truncate(importeImpuesto * 10000) / 10000;

                            if (!ieps.Contains(concepto[cont].Impuestos[1].TasaOCuota))
                            {
                                ieps.Push(concepto[cont].Impuestos[1].TasaOCuota);
                            }

                            Comprobante.Conceptos[cont].Impuestos.Traslados[j].Importe = Math.Truncate(importeImpuesto * 10000) / 10000;
                            j++;


                        }







                    }
                    cont++;
                }



                int TotIVA = iva.Count;
                int TotIEPS = listaTasaIEPS.Count;
                int TotImp = TotIVA + TotIEPS;
                int band = 0;

                //Llenamos el total de impuestos por tipo
                Comprobante.Impuestos = new Profact.TimbraCFDI40.ComprobanteImpuestos();
                Comprobante.Impuestos.Traslados = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado[listaTasaIvaGlobal.Count + listaTasaIEPSGlobal.Count];

                for (int x = 0; x < listaTasaIvaGlobal.Count; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "002";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIvaGlobal[x];
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");


                    band++;
                }


                for (int x = 0; x < listaTasaIEPSGlobal.Count; x++)
                {
                    Comprobante.Impuestos.Traslados[band] = new Profact.TimbraCFDI40.ComprobanteImpuestosTraslado();
                    Comprobante.Impuestos.Traslados[band].Impuesto = "003";
                    Comprobante.Impuestos.Traslados[band].TipoFactor = "Tasa";
                    Comprobante.Impuestos.Traslados[band].TasaOCuota = listaTasaIEPSGlobal[x];
                    Comprobante.Impuestos.Traslados[band].Importe = decimal.Parse("0.00");
                    Comprobante.Impuestos.Traslados[band].Base = decimal.Parse("0.00");

                    band++;
                }

                for (int i = 0; i < (listaTasaIvaGlobal.Count + listaTasaIEPSGlobal.Count); i++)
                {
                    for (int j = 0; j < Comprobante.Conceptos.Length; j++)
                    {

                        try
                        {

                            for (int k = 0; k < Comprobante.Conceptos[j].Impuestos.Traslados.Length; k++)
                            {
                                if (Comprobante.Impuestos.Traslados[i].Impuesto == Comprobante.Conceptos[j].Impuestos.Traslados[k].Impuesto &&
                                    Comprobante.Impuestos.Traslados[i].TasaOCuota == Comprobante.Conceptos[j].Impuestos.Traslados[k].TasaOCuota)
                                {

                                    if (Comprobante.Conceptos[j].Impuestos.Traslados[k].Impuesto == "003" && Comprobante.Conceptos[j].Impuestos.Traslados[k].TasaOCuota == "0.080000")
                                    {
                                        decimal a = Comprobante.Conceptos[j].Impuestos.Traslados[k].Base;
                                    }
                                    Comprobante.Impuestos.Traslados[i].Importe += Math.Truncate(Comprobante.Conceptos[j].Impuestos.Traslados[k].Importe * 10000) / 10000;
                                    Comprobante.Impuestos.Traslados[i].Base = Comprobante.Impuestos.Traslados[i].Base + (Math.Truncate(Comprobante.Conceptos[j].Impuestos.Traslados[k].Base * 10000) / 10000);
                                    //Comprobante.Impuestos.Traslados[i].Importe += concepto[j].Impuestos[k].Importe;
                                    // Comprobante.Impuestos.Traslados[i].Importe= Math.Round(Comprobante.Impuestos.Traslados[i].Importe,2);
                                    //  ti = ti + Comprobante.Impuestos.Traslados[i].Importe;// Math.Truncate(concepto[j].Impuestos[k].Importe *10000)/10000;
                                }
                            }
                        }

                        catch (Exception ex)
                        {

                        }

                    }
                }

                ti = 0;
                foreach (var a in Comprobante.Impuestos.Traslados)
                {

                    a.Importe = Math.Round(a.Importe, 2, MidpointRounding.AwayFromZero);
                    ti = ti + a.Importe;
                }

                band = 0;
                for (int x = 0; x < TotIVA; x++)
                {

                    Comprobante.Impuestos.Traslados[band].Base = Comprobante.Impuestos.Traslados[band].Base;

                    band++;
                }

                for (int x = 0; x < TotIEPS; x++)
                {

                    Comprobante.Impuestos.Traslados[band].Base = Comprobante.Impuestos.Traslados[band].Base;

                    band++;
                }


                foreach (var item in Comprobante.Impuestos.Traslados)
                {
                    item.Base = Math.Round(item.Base, 2, MidpointRounding.AwayFromZero);
                }


                //Llenamos la suma del total de impuestos
                Comprobante.Impuestos.TotalImpuestosTrasladados = Math.Round(ti, 2);
                Comprobante.Impuestos.TotalImpuestosTrasladadosSpecified = true;
                Comprobante.SubTotal = Math.Round(Comprobante.SubTotal, 2, MidpointRounding.AwayFromZero);

                Comprobante.Total = Comprobante.SubTotal + Comprobante.Impuestos.TotalImpuestosTrasladados - Comprobante.Descuento;

                //StreamWriter MyFile = new StreamWriter(@"D:\XML" + DateTime.Now.Day + ".xml");

                //XmlSerializer Serializer = new XmlSerializer(typeof(Profact.TimbraCFDI33.Comprobante));
                //Serializer.Serialize(MyFile, Comprobante);

                //MyFile.Close();


                //string aaaa = "";
                //Timbramos el CFDI por medio del conector y guardamos resultado
                Profact.TimbraCFDI.ResultadoTimbre resultadoTimbre;
                resultadoTimbre = conector.TimbraCFDI(Comprobante);

                // Verificamos el resultado
                if (resultadoTimbre.Exitoso)
                {
                    //Obtenemos los datos del timbrado
                    string folioFiscal = resultadoTimbre.FolioUUID;
                    string noCertificado = resultadoTimbre.No_Certificado;
                    string noCertificadoSAT = resultadoTimbre.No_Certificado_SAT;
                    string fechaCert = resultadoTimbre.FechaCertificacion;
                    string selloCFDI = resultadoTimbre.SelloCFDI;
                    string selloSAT = resultadoTimbre.SelloSAT;
                    string cadena = resultadoTimbre.CadenaTimbre;

                    //Variables para guardado
                    string error = "";
                    string ruta = "C:\\Sinfonia\\Facturas\\";
                    string xml = ruta + resultadoTimbre.FolioUUID + ".xml";
                    string pdf = ruta + resultadoTimbre.FolioUUID + ".pdf";
                    string qr = "..\\Facturas\\" + resultadoTimbre.FolioUUID + ".jpg";
                    string cor = config.Correo(receptor.Correo);
                    int longCor = cor.Length;

                    //Guardamos xml cfdi
                    if (!resultadoTimbre.GuardaXml(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el xml";
                    }

                    //Guardamos el código bidimensional
                    if (!resultadoTimbre.GuardaCodigoBidimensional(ruta, resultadoTimbre.FolioUUID))
                    {
                        error = ", ocurrio un error al guardar el código bidimensional";
                    }

                    //Generamos el archivo pdf
                    try
                    {
                        if (!genPDF.GenerarPDF(pdf, xml, qr, comprobante.UsoCFDINom, comprobante.FormaPagoNom, "factura", ""))
                        {
                            error = ", ocurrio un error al generar el pdf";
                            pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                        }
                    }
                    catch (Exception)
                    {
                        error = ", ocurrio un error al generar el pdf";
                        pdf = ruta + resultadoTimbre.FolioUUID + ".jpg";
                    }

                    //Guardamos los datos de facturacion
                    if (!guardar_factura(folioFiscal, Comprobante.SubTotal, SumIVA, SumIEPS, Comprobante.Descuento, Comprobante.Total))
                    {
                        error = ", no se guardaron los datos de facturación";


                    }
                    else
                    {
                        NuevoUUID = folioFiscal;
                    }

                    //Enviamos el correo con los resultados
                    if (longCor > 0)
                    {
                        Correo correo = new Correo(pdf, xml, cor);
                        Thread envio = new Thread(correo.enviar);

                        envio.Start();
                        envio.Join();

                        if (correo.Error() != null)
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            //MessageBox.Show("Timbrado Exitoso, " + correo.Error().Message + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                        else
                        {
                            if (ldc.ThreadState == ThreadState.Unstarted)
                            {
                                ldc.Start();
                            }

                            Limpiar_Todo();

                            if (error == "")
                            {
                                //MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                //MessageBox.Show("Timbrado Exitoso y envío de correo" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                        }
                    }
                    else
                    {

                        Limpiar_Todo();

                        //MessageBox.Show("Timbrado Exitoso, el cliente no tiene un correo registrado" + error, "Timbrado Exitoso Con Detalle", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                else
                {

                    //MessageBox.Show(resultadoTimbre.Descripcion, "Error De Timbrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {

                //MessageBox.Show("Error de comunicación con el proveedor de servicio de facturación, por favor intente más tarde", "Error Con El PAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private string ConvertirMes(int month)
        {
            if(month.ToString().Length == 1)
            {
                return "0"+month.ToString();
            }
            else
            {
                return month.ToString();
            }
        }

        public partial class impuestoTotal
        {

            public string tipoImpuesto { get; set; }
            public string tasaocuota { get; set; }
        }

        private Boolean guardar_factura(string ff, decimal sub, decimal niva, decimal nieps, decimal descu, decimal tot)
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

        public void facturarGlobal()
        {
            Datos_FacturacionPrueba();
            ConsolidarVentas();
            string a =GenerarFacturaGlobal();

            string b = a;
            if (id_cons != 0 && NuevoUUID != "")
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string folio = "";


                string sql = "select  folio_fiscal from facturacion where id_facturacion =( select id_facturacion from consolidacion where id_consolidacion=" + id_cons + ");";



                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {

                    folio = dr[0].ToString();


                }

                bd.Cerrar();


                bool resultado= CancelarUUID(folio);

                if (resultado)
                {
                    actualizarUUIDPendienteCancelacion(id_cons);
                }
               

             
            }


        }

        private void actualizarUUIDPendienteCancelacion(int idConsolidacion)
        {
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();




                string sql = "update FacturasPorCancelar set estatus=1 ,fecha_actualizacion=getdate() where id_consolidacion=" + idConsolidacion+" ";



                bd.Conectar();


                bd.Command(sql);
                int id = bd.Transaccion(sql);
                
                bd.Commit();

                bd.Cerrar();
            }
            catch (Exception ex)
            {
                try
                {
                    Correo correo = new Correo("sispro1@casavargas.com.mx", Sesion.usuario.cveSucursal, idConsolidacion.ToString(), ex.Message);
                    Thread envio = new Thread(correo.enviarError);

                    envio.Start();
                    envio.Join();
                }
                catch(Exception ex2)
                {

                }
               


            }
        }

        public bool CancelarUUID(string anteriorfolioFiscal)
        {

            bool resultado = false;
            //Obtenemos la configuracion de la facturacion
            Configuracion config = new Configuracion();

            // Inicializamos el conector el parámetro indica el ambiente en el que se utilizará
            //False = Ambiente de pruebas
            //True  = Ambiente de producción
            Conector conector = new Conector(config.Conector());

            //Establecemos las credenciales para el permiso de conexión
            //Ambiente de pruebas    = mvpNUXmQfK8=
            //Ambiente de producción = /ysgiRYdb+0frpFenNSbVw==
            conector.EstableceCredenciales(config.Credencial());

            //Rfc Emisor
            string rfcEmisor = "ACV850817FR6";
            //Folio Fiscal - UUID

            //Motivo
            string motivoCancelacion = "04";
            //Folio Fiscal - UUID a sustituir
            // string uuidSustitucion = anteriorfolioFiscal;
            //if (motivoCancelacion == "01")
            //{
            //    //Si el valor de Motivo es 01, el UUID para sustituir es requerido
            //    if (uuidSustitucion == "")
            //    {
            //        MessageBox.Show("Cuando el Motivo de cancelación es 01, se debe registrar el folio fiscal a sustituir");
            //    }
            //}


            //Se crea objeto, para poder utilizar el metodo
            Profact.TimbraCFDI.ResultadoCancelacion resultadoCancelacion;
            resultadoCancelacion = conector.CancelaCFDI40(rfcEmisor, anteriorfolioFiscal, "04","");




            //Verificamos el resultado
            if (resultadoCancelacion.Exitoso)
            {
                //El comprobante esta en proceso de cancelacion.
                //MessageBox.Show("Cancelación exitosa " + resultadoCancelacion.Descripcion);
                resultado = true;

            }
            else
            {
                //No se pudo cancelar, mostramos respuesta    
                //MessageBox.Show(resultadoCancelacion.Descripcion);
                string a = resultadoCancelacion.Descripcion;
                string b;

            }
            //txtRfcEmisorCancelacion40.Clear();
            //txtFolioFiscalCancelacion40.Clear();
            //cmbMotivo.SelectedIndex = -1;
            //txtUUIDSustitucion.Clear();

            return resultado;
        }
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
