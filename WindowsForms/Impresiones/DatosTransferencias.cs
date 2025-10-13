namespace WindowsForms.Impresiones
{
    class DatosTransferencias
    {
        public Datos datos { get; set; }
        public Articulos articulos { get; set; }
        public Totales totales { get; set; }

        public class Datos
        {
            public string idma { get; set; }
            public string suc { get; set; }
            public string tipo { get; set; }
            public string fecha { get; set; }
            public string alm { get; set; }
            public string fol { get; set; }
            public string refe { get; set; }
            public string orig { get; set; }
            public string dest { get; set; }
            public string totLet { get; set; }
            public string totArt { get; set; }
            public string obs { get; set; }
        }

        public class Articulos
        {
            public string clave { get; set; }
            public string cantVen { get; set; }
            public string cantCom { get; set; }
            //public bool prior { get; set; }

            public string prioridad { get; set; }
            public string desc { get; set; }
            public decimal costo { get; set; }
            public decimal imp { get; set; }
        }

        public class ArticulosPre
        {
            public string clave { get; set; }
            public string cantVen { get; set; }
            public string cantCom { get; set; }
            //public bool prior { get; set; }
            public string desc { get; set; }
            public decimal costo { get; set; }
            public decimal imp { get; set; }
        }

        public class Totales
        {
            public string con { get; set; }
            public decimal imp { get; set; }
        }
    }
}