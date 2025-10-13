using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class AgrupadorArticulo
    {
        public AgrupadorArticulo(int _idAgrupadorArticulo, int _idFamilia, string _clave, string _descripcion, DateTime _fechAlta, bool _alta)
        {
            this.IdAgrupadorArticulo = _idAgrupadorArticulo;
            this.IdFamilia = _idFamilia;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.FechaAlta = _fechAlta;
            this.Alta = _alta;
        }

        public AgrupadorArticulo(int _idFamilia, string _clave, string _descripcion, bool _alta)
        {
            this.IdFamilia = _idFamilia;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
            this.Alta = _alta;
        }

        public AgrupadorArticulo(int _idFamilia, string _clave, string _descripcion)
        {
            this.IdFamilia = _idFamilia;
            this.Clave = _clave;
            this.Descripcion = _descripcion;
        }

        public AgrupadorArticulo(int _idAgrupadorArticulo)
        {
            this.IdAgrupadorArticulo = _idAgrupadorArticulo;
        }

        public int IdAgrupadorArticulo{ get; private set; }
        public int IdFamilia { get; private set; }
        public string Clave { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public bool Alta { get; private set; }
    }
}
