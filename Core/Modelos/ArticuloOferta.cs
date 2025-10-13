using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloOferta
    {
        public ArticuloOferta(int _noOrden, Decimal _margenUtilidad, Decimal _precioVenta, Decimal _cantidadMinima, Decimal _cantidadMaxima, Decimal _porcentajeUtilidad, DateTime _fechaIni, DateTime _fechaFin)
        {
            this.noOrden = _noOrden;
            this.margenUtilidad = _margenUtilidad;
            this.precioVenta = _precioVenta;
            this.cantidadMinima = _cantidadMinima;
            this.cantidadMaxima = _cantidadMaxima;
            this.utilidad = _porcentajeUtilidad;
            this.fechaInicio = _fechaIni;
            this.fechaTermino = _fechaFin;
        }
        public ArticuloOferta(int _noOrden, Decimal _margenUtilidad, Decimal _precioVenta, Decimal _cantidadMinima, Decimal _cantidadMaxima, Decimal _porcentajeUtilidad, DateTime _fechaIni, DateTime _fechaFin, int _tipo)
        {
            this.noOrden = _noOrden;
            this.margenUtilidad = _margenUtilidad;
            this.precioVenta = _precioVenta;
            this.cantidadMinima = _cantidadMinima;
            this.cantidadMaxima = _cantidadMaxima;
            this.utilidad = _porcentajeUtilidad;
            this.fechaInicio = _fechaIni;
            this.fechaTermino = _fechaFin;
            this.tipo = _tipo;
        }
        public ArticuloOferta(int _noOrden, int _tipo)
        {
            this.noOrden = _noOrden;
            this.tipo = _tipo;
        }
        public ArticuloOferta(int _idArticuloOferta, int _idArticulo, int _noOrden, Decimal _margenUtilidad, Decimal _precioVenta, Decimal _cantidadMinima, Decimal _cantidadMaxima, Decimal _porcentajeUtilidad, DateTime _fechaIni, DateTime _fechaFin, DateTime _fechaModificacion, DateTime _fechaAlta, bool _activo)
        {
            this.idArticuloOferta = _idArticuloOferta;
            this.idArticulo = _idArticulo;
            this.noOrden = _noOrden;
            this.margenUtilidad = _margenUtilidad;
            this.precioVenta = _precioVenta;
            this.cantidadMinima = _cantidadMinima;
            this.cantidadMaxima = _cantidadMaxima;
            this.utilidad = _porcentajeUtilidad;
            this.fechaInicio = _fechaIni;
            this.fechaTermino = _fechaFin;
            this.fechaModificacion = _fechaModificacion;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
        }
        public ArticuloOferta(int _idArticuloOferta, int _idArticulo, int _noOrden, Decimal _margenUtilidad, Decimal _precioVenta, Decimal _cantidadMinima, Decimal _cantidadMaxima, Decimal _porcentajeUtilidad, DateTime _fechaIni, DateTime _fechaFin, DateTime _fechaModificacion, DateTime _fechaAlta, bool _activo, int _tipo, string _telefono)
        {
            this.idArticuloOferta = _idArticuloOferta;
            this.idArticulo = _idArticulo;
            this.noOrden = _noOrden;
            this.margenUtilidad = _margenUtilidad;
            this.precioVenta = _precioVenta;
            this.cantidadMinima = _cantidadMinima;
            this.cantidadMaxima = _cantidadMaxima;
            this.utilidad = _porcentajeUtilidad;
            this.fechaInicio = _fechaIni;
            this.fechaTermino = _fechaFin;
            this.fechaModificacion = _fechaModificacion;
            this.fechaAlta = _fechaAlta;
            this.activo = _activo;
            this.tipo = _tipo;
            this.telefono = _telefono;
        }


        public int idArticuloOferta { get; private set; }
        public int idArticulo { get; private set; }
        public int noOrden { get; private set; }
        public string telefono { get; private set; }
        public Decimal margenUtilidad { get; private set; }
        public Decimal precioVenta { get; private set; }
        public Decimal cantidadMinima { get; private set; }
        public Decimal cantidadMaxima { get; private set; }
        public Decimal utilidad { get; private set; }
        public DateTime fechaInicio { get; private set; }
        public DateTime fechaTermino { get; private set; }
        public DateTime fechaModificacion { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public bool activo { get; private set; }
        public int tipo { get; private set; }
    }
}
