using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace WindowsForms.PuntoDeVenta
{

    [DataContract]
    public class RespuestaEnviarClip
    {
        public RespuestaEnviarClip(int _code, string _description, string _amount, string _message, string _payment_request_code, string _payment_request_status)
        {
            this.code = _code;
            this.description = _description;
            this.amount = _amount;
            this.message = _message;
            this.payment_request_code = _payment_request_code;
            this.payment_request_status = _payment_request_status;
        }
        [DataMember]
        public int code { get; private set; }
        [DataMember]
        public string description { get; private set; }
        [DataMember]
        public string amount { get; private set; }
        [DataMember]
        public string message { get; private set; }
        [DataMember]
        public string payment_request_code { get; private set; }
        [DataMember]
        public string payment_request_status { get; private set; }

    }


}
