using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class VariableConfiguracion
    {
        public VariableConfiguracion(int _idVariableConfiguracion, int _idSucursal, int _idCaja, string _nombre, string _valor, string _tipo)
        {
            this.idVariableConfiguracion = _idVariableConfiguracion;
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.nombre = _nombre;
            this.valor = _valor;
            this.tipo = _tipo;
        }
        public VariableConfiguracion(int _idVariableConfiguracion, int _idSucursal, int _idCaja, string _nombre, string _valor, string _tipo, string _descripcion)
        {
            this.idVariableConfiguracion = _idVariableConfiguracion;
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.nombre = _nombre;
            this.valor = _valor;
            this.tipo = _tipo;
            this.descripcion = _descripcion;
        }
        public int idVariableConfiguracion { get; private set; }
        public int idSucursal { get; private set; }
        public int idCaja { get; private set; }
        public string nombre { get; private set; }
        public string valor { get; private set; }
        public string tipo { get; private set; }
        public string descripcion { get; private set; }
    }
}
