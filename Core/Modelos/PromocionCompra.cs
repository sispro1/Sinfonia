using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class PromocionCompra
    {
        public int idPromocion { get; private set; }
        public int referencia { get; private set; }
        public String clave { get; private set; }
        public String descSuper { get; private set; }
        public decimal cantidad { get; set; }
        public int unidad { get; private set; }
        public String sUnidad { get; private set; }
        public int idArticulo { get; private set; }
        public bool esMayoreo { get; private set; }
        public bool activo { get; private set; }
        public decimal relacionVenta { get; private set; }

        public PromocionCompra(int _idPromocion, int _idArticulo, String _clave, String _descSuper, decimal _cantidad, int _unidad)
        {
            this.idPromocion = _idPromocion;
            this.idArticulo = _idArticulo;
            this.clave = _clave;
            this.descSuper = _descSuper;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
        }
        //public PromocionCompra(int _idPromocion, String _clave, String _descSuper, decimal _cantidad, int _unidad, int _idArticulo)
        //{
        //    this.idPromocion = _idPromocion;
        //    this.idArticulo = _idArticulo;
        //    this.clave = _clave;
        //    this.descSuper = _descSuper;
        //    this.cantidad = _cantidad;
        //    this.unidad = _unidad;
        //}
        public PromocionCompra(int _idReferencia, String _clave, String _descSuper, decimal _cantidad, int _unidad)
        {
            this.referencia = _idReferencia;
            this.clave = _clave;
            this.descSuper = _descSuper;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
        }
        //public PromocionCompra(int _idReferencia, String _clave, String _descSuper, int _unidad)
        //{
        //    this.referencia = _idReferencia;
        //    this.clave = _clave;
        //    this.descSuper = _descSuper;
        //    this.unidad = _unidad;
        //}
        public PromocionCompra(int _idReferencia, String _clave, String _descSuper, decimal _cantidad, int _unidad, String _sUnidad)
        {
            this.sUnidad = _sUnidad;
            this.referencia = _idReferencia;
            this.clave = _clave;
            this.descSuper = _descSuper;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
        }
        public PromocionCompra(int _idReferencia, String _clave, int _idArticulo, String _descSuper, decimal _cantidad, int _unidad, String _sUnidad)
        {
            this.sUnidad = _sUnidad;
            this.referencia = _idReferencia;
            this.clave = _clave;
            this.idArticulo = _idArticulo;
            this.descSuper = _descSuper;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
        }
        public PromocionCompra(int _idReferencia, String _clave, String _descSuper, int _unidad, String _sUnidad)
        {
            this.sUnidad = _sUnidad;
            this.referencia = _idReferencia;
            this.clave = _clave;
            this.descSuper = _descSuper;
            this.unidad = _unidad;
        }
        public PromocionCompra(String _clave, int _idArticulo, String _descSuper, decimal _cantidad, int _unidad, String _sUnidad, bool _esMayoreo, decimal _relacionVenta)
        {
            this.clave = _clave;
            this.idArticulo = _idArticulo;
            this.descSuper = _descSuper;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.sUnidad = _sUnidad;
            this.esMayoreo = _esMayoreo;
            this.relacionVenta = _relacionVenta;
        }
        //public PromocionCompra(int _idPromocion, int _idArticulo, String _clave, String _descSuper, int _cantidad, int _unidad, String _sUnidad)
        //{
        //    this.idPromocion = _idPromocion;
        //    this.idArticulo = _idArticulo;
        //    this.clave = _clave;
        //    this.descSuper = _descSuper;
        //    this.cantidad = _cantidad;
        //    this.unidad = _unidad;
        //    this.sUnidad = _sUnidad;
        //}
        public PromocionCompra(int _idPromocion, String _clave, decimal _cantidad, int _unidad, bool _esMayoreo)
        {
            this.idPromocion = _idPromocion;
            this.clave = _clave;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.esMayoreo = _esMayoreo;
        }
        public PromocionCompra(int _idPromocion, String _clave, decimal _cantidad, int _unidad, String _sUnidad, int _idArticulo, String _descSuper, bool _activo)
        {
            this.idPromocion = _idPromocion;
            this.clave = _clave;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.sUnidad = _sUnidad;
            this.idArticulo = _idArticulo;
            this.descSuper = _descSuper;
            this.activo = _activo;
        }
    }
}
