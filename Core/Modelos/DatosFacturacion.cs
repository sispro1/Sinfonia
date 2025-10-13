using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class DatosFacturacion
    {
        public DatosFacturacion(int _idDatosFacturacion, string _rfc, string _razonSocial, String _numExt, String _numInt, int _idEstado, int _idMunicipio, int _idColonia, string _email, int _idCp, int _idCFDI, string _calle) {
            this.idDatosFacturacion = _idDatosFacturacion;
            this.idCP = _idCp;
            this.rfc = _rfc;
            this.razonSocial = _razonSocial;
            this.numExt = _numExt;
            this.numInt = _numInt;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.idColonia = _idColonia;
            this.email = _email;
            this.idUsoCfdi = _idCFDI;
            this.calle = _calle;
           
        }

        public DatosFacturacion(int _idDatosFacturacion, string _rfc, string _razonSocial, String _numExt, String _numInt, int _idEstado, int _idMunicipio, int _idColonia, string _email, int _idCp, int _idCFDI, string _calle, int _idRegimen)
        {
            this.idDatosFacturacion = _idDatosFacturacion;
            this.idCP = _idCp;
            this.rfc = _rfc;
            this.razonSocial = _razonSocial;
            this.numExt = _numExt;
            this.numInt = _numInt;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.idColonia = _idColonia;
            this.email = _email;
            this.idUsoCfdi = _idCFDI;
            this.calle = _calle;
            this.idRegimen = _idRegimen;

        }

        public DatosFacturacion(int _idDatosFacturacion, string _rfc, string _razonSocial, String _numExt, String _numInt, int _idEstado, int _idMunicipio, int _idColonia, string _email, int _idCp, int _idCFDI, string _calle, String usoCFDI,int _idRegimen)
        {
            this.idDatosFacturacion = _idDatosFacturacion;
            this.idCP = _idCp;
            this.rfc = _rfc;
            this.razonSocial = _razonSocial;
            this.numExt = _numExt;
            this.numInt = _numInt;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.idColonia = _idColonia;
            this.email = _email;
            this.idUsoCfdi = _idCFDI;
            this.calle = _calle;
            this.usoCFDI = usoCFDI;
            this.idRegimen = _idRegimen;
        }

        public DatosFacturacion(string _rfc, string _razonSocial, String _numExt, String _numInt, int _idEstado, int _idMunicipio, int _idColonia, string _email, int _idCp, int _idCFDI, string _calle, int _id_regimen)
        {
            this.idCP = _idCp;
            this.rfc = _rfc;
            this.razonSocial = _razonSocial;
            this.numExt = _numExt;
            this.numInt = _numInt;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.idColonia = _idColonia;
            this.email = _email;
            this.idUsoCfdi = _idCFDI;
            this.calle = _calle;
            this.idRegimen = _id_regimen;
        }


        public int idDatosFacturacion { get; private set; }
        public string rfc { get; private set; }
        public string razonSocial { get; private set; }
        public int idUsoCfdi { get; private set; }
        public string calle { get; private set; }
        public String numExt { get; private set; }
        public String numInt { get; private set; }
        public int idCP { get; private set; }
        public int idEstado { get; private set; }
        public int idMunicipio { get; private set; }
        public int idColonia { get; private set; }
        public string email { get; private set; }

        public String usoCFDI { get; private set; }

        public int idRegimen { get; private set; }
        public string NoExt { get; }
        public string NoInt { get; }
        public int Estado { get; }
        public int Municipio { get; }
        public int Colonia { get; }
        public int UsoCFDI { get; }
    }
}
