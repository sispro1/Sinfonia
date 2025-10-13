using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Recargas.Modelos
{
    [XmlRoot("root")]
    public class ProductList
    {
        [XmlElement("product")]
        public List<Product> list { get; set; }

        public List<ProductoRecargas> getProductoRecargasList()
        {
            List<ProductoRecargas> res = new List<ProductoRecargas>();
            foreach (var item in list)
            {
                res.Add(item.getProductoRecargas());
            }

            return res;
        }
        
    }

    public class Product
    {
        [XmlElement("name")]
        public String name { get; set; }
        [XmlElement("sku")]
        public String sku { get; set; }
        [XmlElement("monto")]
        public int monto { get; set; }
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

        public ProductoRecargas getProductoRecargas()
        {
            return new ProductoRecargas(name,info,costo,monto,opid,regex,sku,stype);
        }
    }
}
