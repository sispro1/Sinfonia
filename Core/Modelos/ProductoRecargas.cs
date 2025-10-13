using System;
using System.Xml.Serialization;

namespace Core.Modelos
{
    [XmlRoot("product")]
    public class ProductoRecargas
    {
        public int idProductoRecargas { get; set; }
        [XmlElement("name")]
        public String name { get; set; }
        [XmlElement("sku")]
        public String sku { get; set; }
        [XmlElement("monto")]
        public decimal monto { get; set; }
        [XmlElement("info")]
        public String info { get; set; }
        [XmlElement("regex")]
        public String regex { get; set; }
        [XmlElement("costo")]
        public decimal costo { get; set; }
        [XmlElement("stype")]
        public int stype { get; set; }
        [XmlElement("opid")]
        public int opid { get; set; }
        public DateTime fechaRegistro { get; set; }
        public String clave { get; set; }
        public String compania { get; set; }
        public String telefono { get; set; }
        public String aut { get; set; }
        public String obs { get; set; }
        public int id_recarga { get; set; }
        public int id_prod { get; set; }
        public int id_MA { get; set; }
        public float precio { get; set; }

        public ProductoRecargas() { }

        //Tiene 10 Parametros
        public ProductoRecargas(int idProductoRecargas, String clave, String sku, String name, decimal monto, String telefono, int id_recarga, int id_prod, int id_MA, float precio)
        {
            this.idProductoRecargas = idProductoRecargas;
            this.clave              = clave;
            this.sku                = sku;
            this.name               = name;
            this.monto              = monto;
            this.telefono           = telefono;
            this.id_recarga         = id_recarga;
            this.id_prod            = id_prod;
            this.id_MA              = id_MA;
            this.aut                = "0";
            this.obs                = "";
            this.precio             = precio;
        }

        //Tiene 12 Parametros
        public ProductoRecargas(int idProductoRecargas, String name, String info, decimal costo, int monto, int opid, String regex, String sku, int stype, DateTime fechaRegistro, String clave, String compania )
        {
            this.idProductoRecargas = idProductoRecargas;
            this.name               = name;
            this.info               = info;
            this.costo              = costo;
            this.monto              = monto;
            this.opid               = opid;
            this.regex              = regex;
            this.sku                = sku;
            this.stype              = stype;
            this.fechaRegistro      = fechaRegistro;
            this.clave              = clave;
            this.compania           = compania;
        }

        //Tiene 8 Parametros
        public ProductoRecargas(String name, String info, decimal costo, int monto, int opid, String regex, String sku, int stype)
        {
            this.name  = name;
            this.info  = info;
            this.costo = costo;
            this.monto = monto;
            this.opid  = opid;
            this.regex = regex;
            this.sku   = sku;
            this.stype = stype;
        }
    }
}