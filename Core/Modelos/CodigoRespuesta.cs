using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace Core.Modelos
{
    [DataContract]
    public class CodigoRespuesta4
    {
        //Cambio 05/12/2025 Se genero otro código de respuesta porque el original ocupaba el 3 y ese no se podía modificar porque se utiliza en otros ambientes. 
        //También menciona algo de saldo pero lo inicializan en 0 y no vuelve a mencionar
        public CodigoRespuesta4(bool _status, string _nombre, int _id, bool _validado, string _namecliente)
        {
            this.status = _status;//No se para que lo usa 
            this.nombre = _nombre;//No se para que lo usa
            this.id = _id;          //idClienteCRM
            this.validado = _validado;//Validado
            this.namecliente = _namecliente;
        }

        [DataMember]
        public bool status { get; private set; }

        [DataMember]
        public decimal saldo { get; private set; }

        [DataMember]
        public string nombre { get; private set; }

        [DataMember]
        public int id { get; private set; }

        [DataMember]
        public bool validado { get; private set; }

        public string namecliente { get; private set; }
    }



    [DataContract]
    public class CodigoRespuesta
    {
        public CodigoRespuesta(bool _success, int _valid, string _message)
        {
            this.success = _success;
            this.valid = _valid;
            this.message = _message;
        }
        [DataMember]
        public bool success { get; private set; }
        [DataMember]
        public int valid { get; private set; }
        [DataMember]
        public string message { get; private set; }
    }

    [DataContract]
    public class CodigoRespuesta2
    {
        public CodigoRespuesta2(bool _status, string _message)
        {
            this.status = _status;
            //this.header = _headerstatus;
            this.message = _message;
        }
        [DataMember]
        public bool status { get; private set; }

        [DataMember]
        public string message { get; private set; }

        //[DataMember]
        //public string header { get; private set; }
    }


    [DataContract]
    public class RespuestaTransferencia
    {
        public RespuestaTransferencia(bool _status, int _valid, string _message)
        {
            this.status = _status;
            this.valid = _valid;
            this.message = _message;
        }
        [DataMember]
        public bool status { get; private set; }

        [DataMember]
        public int valid { get; private set; }

        [DataMember]
        public string message { get; private set; }

        //[DataMember]
        //public string header { get; private set; }
    }



    [DataContract]
    public class CodigoRespuesta3
    {
        public CodigoRespuesta3(bool _status, decimal _saldo,string _nombre,int _id, bool _validado)
        {
            this.status = _status;
            this.saldo = _saldo;
            this.nombre = _nombre;
            this.id = _id;
            this.validado = _validado;
        }

        [DataMember]
        public bool status { get; private set; }

        [DataMember]
        public decimal saldo { get; private set; }

        [DataMember]
        public string nombre { get; private set; }

        [DataMember]
        public int id { get; private set; }

        [DataMember]
        public bool validado { get; private set; }


        //[DataMember]
        //public string header { get; private set; }
    }


    [DataContract]
    public class CodigoRespuestaGasto
    {
        public CodigoRespuestaGasto(bool _success,int _valid, string _message, string _concept_id, string _concept, string _cvepro, string _corporativo, string _deducible,string _observaciones)
        {
           this.success = _success;
            this.valid = _valid;
            this.message = _message;
            this.concept_id= _concept_id; 
            this.concept = _concept;
            this.cvepro = _cvepro;
            this.observaciones = _observaciones;
        }

        [DataMember]
        public bool success { get; set; }
        
        [DataMember]
        public int valid { get; set; }
        
        [DataMember]
        public string message { get; set; }
        
        [DataMember]
        public string concept_id { get; set; }
        
        [DataMember]
        public string concept { get; set; }
        
        [DataMember]
        public string cvepro { get; set; }


        [DataMember]
        public string corporativo { get; set; }
        [DataMember]
        public string deducible { get; set; }
        [DataMember]
        public string observaciones { get; set; }
        //[DataMember]
        //public bool success { get; private set; }

        //[DataMember]
        //public decimal saldo { get; private set; }

        //[DataMember]
        //public string nombre { get; private set; }

        //[DataMember]
        //public int id { get; private set; }



        //[DataMember]
        //public string header { get; private set; }
    }
}
