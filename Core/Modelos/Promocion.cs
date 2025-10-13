using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Promocion
    {
        public int idPromocion { get; private set; }
        public int idSucursal { get; private set; }
        public string clave { get; private set; }
        public string nombre { get; private set; }
        public int idPromocionTipo { get; private set; }
        public int idPromocionCondicion { get; private set; }
        public int idPromocionAplicacion { get; private set; }
        public DateTime vigenciaInicio { get; private set; }
        public DateTime vigenciaFin { get; private set; }
        public int promosPorVenta { get; private set; }
        public bool visibleEnPV { get; private set; }
        public bool acumulable { get; private set; }
        public int limiteSucursal { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public DateTime fechaModificacion { get; private set; }
        public bool activo { get; private set; }
        public byte[] img { get; private set; }
        public string nombreImagen { get; private set; }
        public int idProveedor { get; private set; }
        public int promosVendidas { get; set; }
        public decimal cantidad { get; private set; }

        public int limiteTicket { get; private set; }
        public Promocion(int _idPromocion, int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, DateTime _fechaAlta, DateTime _fechaModificacion, bool _activo, int _idProveedor)
        {
            this.idPromocion = _idPromocion;
            this.idSucursal = _idSucursal;
            this.clave = _nombre;
            this.nombre = _nombre;
            this.idPromocionTipo = _idPromocionTipo;
            this.idPromocionCondicion = _idPromocionCondicion;
            this.idPromocionAplicacion = _idPromocionAplicacion;
            this.vigenciaInicio = _vigenciaInicio;
            this.vigenciaFin = _vigenciaFin;
            this.promosPorVenta = _promosPorVenta;
            this.visibleEnPV = _visibleEnPV;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.fechaAlta = _fechaAlta;
            this.fechaModificacion = _fechaModificacion;
            this.activo = _activo;
            this.idProveedor= _idProveedor;
        }
        public Promocion(int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo, byte[] _img, string _nombreImagen, int _idProveedor, decimal _cantidad)
        {
            this.idSucursal = _idSucursal;
            this.clave = _clave;
            this.nombre = _nombre;
            this.idPromocionTipo = _idPromocionTipo;
            this.idPromocionCondicion = _idPromocionCondicion;
            this.idPromocionAplicacion = _idPromocionAplicacion;
            this.vigenciaInicio = _vigenciaInicio;
            this.vigenciaFin = _vigenciaFin;
            this.promosPorVenta = _promosPorVenta;
            this.visibleEnPV = _visibleEnPV;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.activo = _activo;
            this.img = _img;
            this.nombreImagen = _nombreImagen;
            this.idProveedor = _idProveedor;
            this.cantidad = _cantidad;
        }
        public Promocion(int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo, byte[] _img, string _nombreImagen, int _idProveedor)
        {
            this.idSucursal = _idSucursal;
            this.clave = _clave;
            this.nombre = _nombre;
            this.idPromocionTipo = _idPromocionTipo;
            this.idPromocionCondicion = _idPromocionCondicion;
            this.idPromocionAplicacion = _idPromocionAplicacion;
            this.vigenciaInicio = _vigenciaInicio;
            this.vigenciaFin = _vigenciaFin;
            this.promosPorVenta = _promosPorVenta;
            this.visibleEnPV = _visibleEnPV;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.activo = _activo;
            this.img = _img;
            this.nombreImagen = _nombreImagen;
            this.idProveedor = _idProveedor;
        }
        public Promocion(int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo,string _nombreImg, int _idProveedor, decimal _cantidad, int _limite)
        {
            this.idSucursal = _idSucursal;
            this.clave = _clave;
            this.nombre = _nombre;
            this.idPromocionTipo = _idPromocionTipo;
            this.idPromocionCondicion = _idPromocionCondicion;
            this.idPromocionAplicacion = _idPromocionAplicacion;
            this.vigenciaInicio = _vigenciaInicio;
            this.vigenciaFin = _vigenciaFin;
            this.promosPorVenta = _promosPorVenta;
            this.visibleEnPV = _visibleEnPV;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.activo = _activo;
            this.nombreImagen = _nombreImg;
            this.idProveedor = _idProveedor;
            this.cantidad = _cantidad;
            this.limiteTicket = _limite;
        }
        //public Promocion(int _idPromocion, int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo, string _nombreImg, int _idProveedor)
        //{
        //    this.idPromocion = _idPromocion;
        //    this.idSucursal = _idSucursal;
        //    this.clave = _clave;
        //    this.nombre = _nombre;
        //    this.idPromocionTipo = _idPromocionTipo;
        //    this.idPromocionCondicion = _idPromocionCondicion;
        //    this.idPromocionAplicacion = _idPromocionAplicacion;
        //    this.vigenciaInicio = _vigenciaInicio;
        //    this.vigenciaFin = _vigenciaFin;
        //    this.promosPorVenta = _promosPorVenta;
        //    this.visibleEnPV = _visibleEnPV;
        //    this.acumulable = _acumulable;
        //    this.limiteSucursal = _limiteSucursal;
        //    this.activo = _activo;
        //    this.nombreImagen = _nombreImg;
        //    this.idProveedor = _idProveedor;
        //}
        //public Promocion(int _idPromocion, int _idSucursal, string _clave, string _nombre, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion, DateTime _vigenciaInicio, DateTime _vigenciaFin, int _promosPorVenta, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo, string _nombreImg, int _idProveedor, int _promosVendidas)
        //{
        //    this.idPromocion = _idPromocion;
        //    this.idSucursal = _idSucursal;
        //    this.clave = _clave;
        //    this.nombre = _nombre;
        //    this.idPromocionTipo = _idPromocionTipo;
        //    this.idPromocionCondicion = _idPromocionCondicion;
        //    this.idPromocionAplicacion = _idPromocionAplicacion;
        //    this.vigenciaInicio = _vigenciaInicio;
        //    this.vigenciaFin = _vigenciaFin;
        //    this.promosPorVenta = _promosPorVenta;
        //    this.visibleEnPV = _visibleEnPV;
        //    this.acumulable = _acumulable;
        //    this.limiteSucursal = _limiteSucursal;
        //    this.activo = _activo;
        //    this.nombreImagen = _nombreImg;
        //    this.idProveedor = _idProveedor;
        //    this.promosVendidas = _promosVendidas;
        //}
        public Promocion(string _clave, string _nombre, DateTime _vigenciaInicio, DateTime _vigenciaFin, bool _visibleEnPV, bool _acumulable, int _limiteSucursal, bool _activo, int _idProveedor)
        {
            this.clave = _clave;
            this.nombre = _nombre;
            this.vigenciaInicio = _vigenciaInicio;
            this.vigenciaFin = _vigenciaFin;
            this.visibleEnPV = _visibleEnPV;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.activo = _activo;
            this.idProveedor = _idProveedor;
        }
        public Promocion(byte[] _img, string _nombreImagen)
        {
            this.img = _img;
            this.nombreImagen = _nombreImagen;
        }
        public Promocion(int _idPromocion, string _clave, int _idPromocionTipo, int _idPromocionCondicion, int _idPromocionAplicacion,
            int _promosPorVenta, bool _acumulable, int _limiteSucursal, int _idProveedor, int _promosVendidas, decimal _cantidad, DateTime _vigencia_inicio, DateTime _vigencia_fin,int _limite)
        {
            this.idPromocion = _idPromocion;
            this.clave = _clave;
            this.idPromocionTipo = _idPromocionTipo;
            this.idPromocionCondicion = _idPromocionCondicion;
            this.idPromocionAplicacion = _idPromocionAplicacion;
            this.promosPorVenta = _promosPorVenta;
            this.acumulable = _acumulable;
            this.limiteSucursal = _limiteSucursal;
            this.idProveedor = _idProveedor;
            this.promosVendidas = _promosVendidas;
            this.cantidad = _cantidad;
            this.vigenciaInicio = _vigencia_inicio;
            this.vigenciaFin = _vigencia_fin;
            this.limiteTicket = _limite;
        }
    }
}
