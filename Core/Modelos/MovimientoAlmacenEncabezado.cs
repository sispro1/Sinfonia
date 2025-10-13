using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenEncabezado
    {
        public MovimientoAlmacenEncabezado(
                int _idMovimiento,
                int _idMovimientoAlmacenTipo,
                int _idSucursal,
                int _idAlmacen,
                int _idCaja,
                string _folio,
                string _observaciones,
                decimal _subtotal,
                decimal _descuento,
                decimal _totalNeto,
                DateTime _fechaRegistro,
                int _idUsuarioLogueado,
                int _idUsuarioAutorizo,
                int _idFacturacion,
            //int _idReferencia,
                string _idReferencia,
                string _referencia,
                string _codigoAutorizacion,
                string _folioFiscal,
                int _idSucursalOrigen,
                int _idSucursalDestino,
                int _idAlmacenOrigen,
                int _idProveedor,
                string _nombreProveeedor,
                string _claveProveedor,
                int _idCliente,
                string _nombreCliente,
                int _idConsolidacion,
                DateTime _fechaCancelado,
                bool _devuelto,
                int _id_movimientoCategoria
                
            )
        {
            idMovimiento = _idMovimiento;
            idMovimientoAlmacenTipo = _idMovimientoAlmacenTipo;
            idSucursal = _idSucursal;
            idAlmacen = _idAlmacen;
            idCaja = _idCaja;
            folio = _folio;
            observaciones = _observaciones;
            subtotal = _subtotal;
            descuento = _descuento;
            totalNeto = _totalNeto;
            fechaRegistro = _fechaRegistro;
            idUsuarioLogueado = _idUsuarioLogueado;
            idUsuarioAutorizo = _idUsuarioAutorizo;
            idFacturacion = _idFacturacion;
            idReferencia = _idReferencia;
            referencia = _referencia;
            codigoAutorizacion = _codigoAutorizacion;
            folioFiscal = _folioFiscal;
            idSucursalOrigen = _idSucursalOrigen;
            idSucursalDestino = _idSucursalDestino;
            idAlmacenOrigen = _idAlmacenOrigen;
            idProveedor = _idProveedor;
            nombreProveedor = _nombreProveeedor;
            claveProveedor = _claveProveedor;
            idCliente = _idCliente;
            nombreCliente = _nombreCliente;
            idConsolidacion = _idConsolidacion;
            fechaCancelado = _fechaCancelado;
            devuelto = _devuelto;
            movAlmCat = _id_movimientoCategoria;
        }
        //CONSTRUCTOR PARA GUARDAR
        public MovimientoAlmacenEncabezado(
                int _idMovimientoAlmacenTipo,
                string _nombreMovimientoAlmacenTipo,
                int _idSucursal,
                int _idAlmacen,
                int _idCaja,
                string _folio,
                string _observaciones,
                decimal _subtotal,
                decimal _descuento,
                decimal _totalNeto,
                int _idUsuarioLogueado,
                int _idUsuarioAutorizo,
            //int _idReferencia,
                string _idReferencia,
                string _referencia,
                string _codigoAutorizacion,
                string _folioFiscal,
                int _idSucursalOrigen,
                int _idSucursalDestino,
                int _idAlmacenOrigen,
                int _idProveedor,
                int _idCliente,
                decimal _totalIVA,
                decimal _totalIEPS,
                int _movCategoria
            )
        {
            idMovimientoAlmacenTipo = _idMovimientoAlmacenTipo;
            nombreMovimientoAlmacenTipo = _nombreMovimientoAlmacenTipo;
            idSucursal = _idSucursal;
            idAlmacen = _idAlmacen;
            idCaja = _idCaja;
            folio = _folio;
            observaciones = _observaciones;
            subtotal = _subtotal;
            descuento = _descuento;
            totalNeto = _totalNeto;
            idUsuarioLogueado = _idUsuarioLogueado;
            idUsuarioAutorizo = _idUsuarioAutorizo;
            idReferencia = _idReferencia;
            referencia = _referencia;
            codigoAutorizacion = _codigoAutorizacion;
            folioFiscal = _folioFiscal;
            idSucursalOrigen = _idSucursalOrigen;
            idSucursalDestino = _idSucursalDestino;
            idAlmacenOrigen = _idAlmacenOrigen;
            idProveedor = _idProveedor;
            idCliente = _idCliente;
            totalIVA = _totalIVA;
            totalIEPS = _totalIEPS;
            movAlmCat = _movCategoria;
        }

      


        public MovimientoAlmacenEncabezado(
                int _idMovimiento,
                string _nombreMovimientoAlmacenTipo,
                int _idMovimientoAlmacenTipo,
                int _idSucursal,
                int _idAlmacen,
                int _idCaja,
                string _nombreCaja,
                string _folio,
                string _observaciones,
                decimal _subtotal,
                decimal _descuento,
                decimal _totalNeto,
                DateTime _fechaRegistro,
                int _idUsuarioLogueado,
                string _nombreUsuarioLogueado,
                int _idUsuarioAutorizo,
                int _idFacturacion,
                string _referencia,
                string _codigoAutorizacion,
                string _folioFiscal,
                int _idSucursalOrigen,
                int _idSucursalDestino,
                int _idAlmacenOrigen,
                int _idProveedor,
                string _nombreProveeedor,
                string _claveProveedor,
                int _idCliente,
                string _nombreCliente,
                int _idConsolidacion,
                DateTime _fechaCancelado,
                bool _devuelto,
                int _id_movAlmCat
            )
        {
            idMovimiento = _idMovimiento;
            nombreMovimientoAlmacenTipo = _nombreMovimientoAlmacenTipo;
            idMovimientoAlmacenTipo = _idMovimientoAlmacenTipo;
            idSucursal = _idSucursal;
            idAlmacen = _idAlmacen;
            idCaja = _idCaja;
            nombreCaja = _nombreCaja;
            folio = _folio;
            observaciones = _observaciones;
            subtotal = _subtotal;
            descuento = _descuento;
            totalNeto = _totalNeto;
            fechaRegistro = _fechaRegistro;
            idUsuarioLogueado = _idUsuarioLogueado;
            nombreUsuarioLogueado = _nombreUsuarioLogueado;
            idUsuarioAutorizo = _idUsuarioAutorizo;
            idFacturacion = _idFacturacion;
            referencia = _referencia;
            codigoAutorizacion = _codigoAutorizacion;
            folioFiscal = _folioFiscal;
            idSucursalOrigen = _idSucursalOrigen;
            idSucursalDestino = _idSucursalDestino;
            idAlmacenOrigen = _idAlmacenOrigen;
            idProveedor = _idProveedor;
            nombreProveedor = _nombreProveeedor;
            claveProveedor = _claveProveedor;
            idCliente = _idCliente;
            nombreCliente = _nombreCliente;
            idConsolidacion = _idConsolidacion;
            fechaCancelado = _fechaCancelado;
            devuelto = _devuelto;
            movAlmCat = _id_movAlmCat;
            
        }
        public MovimientoAlmacenEncabezado(
                string _nombreMovimientoAlmacenTipo,
                int _idMovimientoAlmacenTipo,
                int _idSucursal,
                int _idAlmacen,
                int _idCaja,
                string _nombreCaja,
                string _folio,
                decimal _subtotal,
                decimal _descuento,
                decimal _totalNeto,
                int _idUsuarioLogueado,
                string _nombreUsuarioLogueado,
                int _idCliente
            )
        {
            nombreMovimientoAlmacenTipo = _nombreMovimientoAlmacenTipo;
            idMovimientoAlmacenTipo = _idMovimientoAlmacenTipo;
            idSucursal = _idSucursal;
            idAlmacen = _idAlmacen;
            idCaja = _idCaja;
            nombreCaja = _nombreCaja;
            folio = _folio;
            subtotal = _subtotal;
            descuento = _descuento;
            totalNeto = _totalNeto;
            idUsuarioLogueado = _idUsuarioLogueado;
            nombreUsuarioLogueado = _nombreUsuarioLogueado;
            idCliente = _idCliente;
        }
        public MovimientoAlmacenEncabezado(DateTime _fechaRegistro, string _observaciones, string _referencia, int _idProveedor, string _claveProveedor, string _nombreProveedor, decimal _descuento)
        {
            this.fechaRegistro = _fechaRegistro;
            this.observaciones = _observaciones;
            this.referencia = _referencia;
            this.idProveedor = _idProveedor;
            this.claveProveedor = _claveProveedor;
            this.nombreProveedor = _nombreProveedor;
            this.descuento = _descuento;
        }
        public MovimientoAlmacenEncabezado(String _folio, Decimal _totalNeto, DateTime _fechaRegistro, Decimal _descuento, int _articulosNum)
        {
            this.folio = _folio;
            this.fechaRegistro = _fechaRegistro;
            this.totalNeto = _totalNeto;
            this.descuento = _descuento;
            this.articulosNum = _articulosNum;
        }
        public MovimientoAlmacenEncabezado(DateTime _fechaRegistro, int _idSucursalOrigen, string _observaciones, string _referencia)
        {
            this.fechaRegistro = _fechaRegistro;
            this.idSucursalOrigen = _idSucursalOrigen;
            this.observaciones = _observaciones;
            this.referencia = _referencia;
        }
        public MovimientoAlmacenEncabezado(string _nombreMovimientoAlmacenTipo, DateTime _fechaRegistro, string _nombreUsuarioLogueado, string _nombreCaja)
        {
            this.nombreMovimientoAlmacenTipo = _nombreMovimientoAlmacenTipo;
            this.fechaRegistro = _fechaRegistro;
            this.nombreUsuarioLogueado = _nombreUsuarioLogueado;
            this.nombreCaja = _nombreCaja;
        }
        public MovimientoAlmacenEncabezado(string _nombreMovimientoAlmacenTipo, string _folio, DateTime _fechaRegistro, string _nombreUsuarioLogueado, string _referencia, string _nombreCaja, int _idSucursalOrigen)
        {
            this.nombreMovimientoAlmacenTipo = _nombreMovimientoAlmacenTipo;
            this.folio = _folio;
            this.fechaRegistro = _fechaRegistro;
            this.nombreUsuarioLogueado = _nombreUsuarioLogueado;
            this.referencia = _referencia;
            this.nombreCaja = _nombreCaja;
            this.idSucursalOrigen = _idSucursalOrigen;
        }

        public MovimientoAlmacenEncabezado()
        {

        }
        public int idMovimiento { get; private set; }
        public int idMovimientoAlmacenTipo { get; private set; }
        public string nombreMovimientoAlmacenTipo { get; private set; }
        public int idSucursal { get; private set; }
        public int idAlmacen { get; set; }
        public int idCaja { get; private set; }
        public string nombreCaja { get; private set; }
        public string folio { get; private set; }
        public string observaciones { get;  set; }
        public decimal subtotal { get; private set; }
        public decimal descuento { get; private set; }
        public decimal totalNeto { get; private set; }
        public DateTime fechaRegistro { get; private set; }
        public int idUsuarioLogueado { get; private set; }
        public string nombreUsuarioLogueado { get; private set; }
        public int idUsuarioAutorizo { get; private set; }
        public int idFacturacion { get; private set; }
        //public int idReferencia { get; set; }
        public string idReferencia { get; private set; }
        public string referencia { get;  set; }
        public string codigoAutorizacion { get; set; }
        public string folioFiscal { get; private set; }
        public int idSucursalOrigen { get; private set; }
        public int idSucursalDestino { get; private set; }
        public int idAlmacenOrigen { get; set; }
        public int idProveedor { get; private set; }
        public string claveProveedor { get; private set; }
        public string nombreProveedor { get; private set; }
        public int idCliente { get; private set; }
        public string nombreCliente { get; private set; }
        public int idConsolidacion { get; private set; }
        public DateTime fechaCancelado { get; private set; }
        public bool devuelto { get; private set; }
        public int articulosNum { get; private set; }
        public decimal totalIVA { get; private set; }
        public decimal totalIEPS { get; private set; }

        public int movAlmCat { get; private set; }
    }
}