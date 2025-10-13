using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Modelos
{


    public class Card
    {
        public string brand { get; set; }
        public string issuer { get; set; }
        public string last4 { get; set; }
    }

    public class Item
    {
        public string receipt_no { get; set; }
        public DateTime created_at { get; set; }
        public Location location { get; set; }
        public string user_email { get; set; }
        public string status { get; set; }
        public string payment_method { get; set; }
        public string sub_type { get; set; }
        public Card card { get; set; }
        public string currency { get; set; }
        public object terms { get; set; }
        public string amount { get; set; }
        public string tip { get; set; }
        public string total { get; set; }
        public string merchant_invoice { get; set; }
    }

    public class Location
    {
        public string longitude { get; set; }
        public string latitude { get; set; }
    }

    public class Meta
    {
        public string limit { get; set; }
        public DateTime from { get; set; }
        public string pagination_token { get; set; }
        public DateTime to { get; set; }
        public string item_type { get; set; }
    }

    public class Query
    {
        public string limit { get; set; }
        public DateTime from { get; set; }
        public DateTime to { get; set; }
    }

    public class TransaccionesClip
    {
        public List<Item> items { get; set; }
        public Query query { get; set; }
        public List<object> response_messages { get; set; }
        public Meta meta { get; set; }
    }



    public class Anticipo
    {
        public int idCliente { get; set; }
        public decimal monto { get; set; }
        public int idUsuario { get; set; }

        public string NombreCliente { get; set; }
        public string Folio { get; set; }
        public string RFC { get; set; }
    }

}
