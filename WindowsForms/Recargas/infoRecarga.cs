using System;

namespace WindowsForms.Recargas
{
    public class infoRecarga
    {
        public int id_recarga { get; set; }
        public int id_prod { get; set; }
        public int id_ma { get; set; }
        public int id_estado { get; set; }
        public string tel { get; set; }
        public string trequest_id { get; set; }
        public string op_account { get; set; }
        public string op_authorization { get; set; }
        public int rcode { get; set; }
        public string rcode_description { get; set; }
        public string rcode_detail { get; set; }
        public long transaction_id { get; set; }
        public string sku { get; set; }
        public float monto { get; set; }
        public string referencia { get;  set; }
    }
}