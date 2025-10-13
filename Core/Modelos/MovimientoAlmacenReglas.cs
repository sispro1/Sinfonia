using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenReglas
    {
        public MovimientoAlmacenReglas(
            int _idMovimientoAlmacenRelgas,
            int _idMovimientoAlmacenTipo, 
            int _entradaArticulo, 
            int _salidaArticulo, 
            int _entradaArticuloExistencia,
            int _salidaArticuloExistencia,
            bool _afectaCostoUltimo,
            bool _afectaCostoPromedio,
            int _factor,
            string _clave,
            bool _esEntrada) {
                idMovimientoAlmacenReglas = _idMovimientoAlmacenRelgas;
                idMovimientoAlmacenTipo = _idMovimientoAlmacenTipo;
                entradaArticulo = _entradaArticulo;
                salidaArticulo = _salidaArticulo;
                entradaArticuloExistencia = _entradaArticuloExistencia;
                salidaArticuloExistencia = _salidaArticuloExistencia;
                afectaCostoUltimo = _afectaCostoUltimo;
                afectaCostoPromedio = _afectaCostoPromedio;
                factor = _factor;
                clave = _clave;
                esEntrada = _esEntrada;
        }
        public int idMovimientoAlmacenReglas { get; private set; }
        public int idMovimientoAlmacenTipo { get; private set; }
        public int entradaArticulo { get; private set; }
        public int salidaArticulo { get; private set; }
        public int entradaArticuloExistencia { get; private set; }
        public int salidaArticuloExistencia { get; private set; }
        public bool afectaCostoUltimo { get; private set; }
        public bool afectaCostoPromedio { get; private set; }
        public int factor{get; private set;}
        public string clave { get; private set; }
        public bool esEntrada { get; private set; }

    }
}
