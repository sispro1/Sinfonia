using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class UnidadDeMedida
    {
        public UnidadDeMedida(int _idUnidadDeMedida, string _descripcion, bool _pesable, string _claveSAT, DateTime _fechaAlta, bool _activo)
        {
            this.idUnidadDeMedida = _idUnidadDeMedida;
            this.descripcion = _descripcion;
            this.pesable = _pesable;
            this.claveSAT = _claveSAT;
            //this.esUnidadCompra = _esUnidadCompra;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }

        public UnidadDeMedida(string _descripcion, bool _pesable, string _claveSAT, bool _activo)
        {
            this.descripcion = _descripcion;
            this.pesable = _pesable;
            this.claveSAT = _claveSAT;
            //this.esUnidadCompra = _esUnidadCompra;
            this.activo = _activo;
        }
        public UnidadDeMedida(int _idUnidadDeMedida, string _descripcion) : this(_idUnidadDeMedida, _descripcion, false, "", DateTime.Now, false) { }
        public int idUnidadDeMedida { get; private set; }
        public string descripcion { get; private set; }
        public bool pesable { get; private set; }
        public string claveSAT { get; private set; }
        //public bool esUnidadCompra { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
    }
}
