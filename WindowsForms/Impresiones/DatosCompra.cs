namespace WindowsForms.Impresiones
{
    public class DatosCompra
    {
        public Datos datos { get; set; }
        public Articulos articulos { get; set; }
        public Totales totales { get; set; }

        public class Datos
        {
            public string suc { get; set; }
            public string rec { get; set; }
            public string prov { get; set; }
            public string rfc { get; set; }
            public string alm { get; set; }
            public string fol { get; set; }
            public string fac { get; set; }
            public string fecha { get; set; }
            public string totLet { get; set; }
            public string totArt { get; set; }
            public string obs { get; set; }
            public decimal cant { get; set; }
        }

        public class Articulos
        {
            public string clave { get; set; }
            public decimal cant { get; set; }
            public string unid { get; set; }
            public string desc { get; set; }
            public decimal fv { get; set; }
            public decimal unit { get; set; }
            public decimal imp { get; set; }
            public decimal ieps { get; set; }
            public decimal iva { get; set; }
            public decimal neto { get; set; }
            public decimal pmay { get; set; }
            public decimal psup { get; set; }
            public string dif { get; set; }
        }

        public class Totales
        {
            public string con { get; set; }
            public decimal imp { get; set; }
        }
    }
}