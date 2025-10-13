namespace Facturacion
{
    class DatosFacturacion
    {
        public Receptor receptor { get; set; }
        public Emisor emisor { get; set; }
        public Comprobante comprobante { get; set; }
        public Concepto concepto { get; set; }
        public Impuestos impuestos { get; set; }

        public InformacionGlobal informacionGlobal { get; set; }

        public class Receptor
        {
            public string IdCliente { get; set; }
            public string Nombre { get; set; }
            public string RazonSocial { get; set; }
            public string Rfc { get; set; }
            public string Correo { get; set; }
            public string Direccion { get; set; }

            public string DomicilioFiscalReceptor { get; set; }

            public string RegimenFiscalReceptor { get; set; }
        }



        public class Emisor
        {
            public string Rfc { get; set; }
            public string Nombre { get; set; }
            public string RegimenFiscal { get; set; }
            public string Credencial { get; set; }
            public string Contrasena { get; set; }
            public string RutaCer { get; set; }
            public string RutaKey { get; set; }
            public string RutaGuardado { get; set; }
            public string PwdKey { get; set; }
        }

        public class Comprobante
        {
            public string Serie { get; set; }
            public string Folio { get; set; }
            public string FormaPago { get; set; }
            public string FormaPagoNom { get; set; }
            public decimal Total { get; set; }
            public decimal SubTotal { get; set; }
            public decimal Descuento { get; set; }
            public string LugarExpedicion { get; set; }
            public string RelacionCFDI { get; set; }
            public string RelacionCFDINom { get; set; }
            public string UsoCFDI { get; set; }
            public string UsoCFDINom { get; set; }
            public string IDUsoCFDI { get; set; }
            public string IDRelacionCFDI { get; set; }

            public string Exportacion { get; set; }
        }

        public class Concepto
        {
            public decimal Cantidad { get; set; }
            public string Unidad { get; set; }
            public string ClaveUnidad { get; set; }
            public string NoIdentificacion { get; set; }
            public string Descripcion { get; set; }
            public decimal ValorUnitario { get; set; }
            public decimal Importe { get; set; }
            public string ClaveProdServ { get; set; }
            public decimal Descuento { get; set; }
            public decimal BaseIVA { get; set; }
            public int idma { get; set; }
            public decimal contiene { get; set; }

            public string ObjetoImp { get; set; }
            public Impuestos[] Impuestos { get; set; }
        }

        public class Impuestos
        {
            public string Impuesto { get; set; }
            public string TasaOCuota { get; set; }
            public decimal Importe { get; set; }
            public decimal Base { get; set; }

            public bool cuota {  get; set; }

        }


        public class InformacionGlobal
        {
            public string Perioricidad { get; set; }
            public string Meses { get; set; }
            public decimal Anio { get; set; }
        }
    }
}