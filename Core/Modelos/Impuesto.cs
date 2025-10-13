using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Impuesto
    {
        public int IdImpuesto { get; private set; }
        public String Descripcion { get; private set; }
        public Decimal Tasa { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public Boolean Activo { get; private set; }
        public string ClaveSAT { get; private set; }

        public Impuesto(int idImpuesto, String descripcion, Decimal tasa, DateTime fechaAlta, bool activo, string claveSAT) {
            this.Activo = activo;
            this.IdImpuesto = idImpuesto;
            this.Descripcion = descripcion;
            this.Tasa = tasa;
            this.FechaAlta = fechaAlta;
            this.ClaveSAT = claveSAT;
        }
        public Impuesto( String descripcion, Decimal tasa, bool activo, string claveSAT)
        {
            this.Activo = activo;
            this.Descripcion = descripcion;
            this.Tasa = tasa;
            this.ClaveSAT = claveSAT;
        }
        public Impuesto(int _idImpuesto, string _descripcion) : this(_idImpuesto, _descripcion, 0, DateTime.Now, false, "") { }
    }
}
