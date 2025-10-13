using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class CodigoPostal
    {
        public CodigoPostal(int _idCP, int _idEstado, int _idMunicipio, string _nombre, string _claveSAT)
        {
            this.idCP = _idCP;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
        }

        public CodigoPostal(int _idEstado, int _idMunicipio, string _nombre, string _claveSAT)
        {
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
        }

        public CodigoPostal(int _idCP, int _idEstado, int _idMunicipio, string _nombre, string _claveSAT, string _estado, string _municipio)
        {
            this.idCP = _idCP;
            this.idEstado = _idEstado;
            this.idMunicipio = _idMunicipio;
            this.nombre = _nombre;
            this.claveSAT = _claveSAT;
            this.Estado = _estado;
            this.Municipio = _municipio;
        }

        public int idCP { get; private set; }
        public int idEstado { get; private set; }
        public int idMunicipio { get; private set; }
        public string Estado { get; private set; }
        public string CP { get; private set; }
        public string Municipio { get; private set; }
        public string nombre { get; private set; }
        public string claveSAT { get; private set; }

    }
}