using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Cierre
    {
        public int idCierre { get; set; }
        public int idSucursal { get; set; }
        public int idCaja { get; set; }
        public int idMovimientoInicial { get; set; }
        public int idMovimientoFinal { get; set; }
        public string folioInicial { get; set; }
        public string folioFinal { get; set; }
        public DateTime fechaInicio { get; set; }
        public DateTime fechaFinal { get; set; }
        public DateTime fechaCorte { get; set; }
        public int idUsuarioLogueado { get; set; }
        public int idUsuarioAutorizo { get; set; }
        public decimal dotacionInicial { get; set; }
        public decimal totalIncrementos { get; set; }
        public decimal totalRetiros { get; set; }
        public decimal totalCambio { get; set; }
        public decimal totalGastos { get; set; }
        public decimal totalEfecCaja { get; set; }
        public decimal totalCashback { get; set; }
        public decimal totalComision { get; set; }
        public decimal totalOtrasFormasPago { get; set; }
        public decimal totalVenta { get; set; }
        public decimal totalDevoluciones { get; set; }
        public Cierre()
        {
            this.dotacionInicial = 0;
            this.totalIncrementos = 0;
            this.totalRetiros = 0;
            this.totalCambio = 0;
            this.totalGastos = 0;
            this.totalEfecCaja = 0;
            this.totalOtrasFormasPago = 0;
            this.totalVenta = 0;
            this.totalDevoluciones = 0;
            this.totalCashback = 0;
            this.totalComision = 0;
        }
        public Cierre(int _idCierre, int _idSucursal, int _idCaja, int _idMovimientoInicial, int _idMovimientoFinal, string _folioInicial,
            string _folioFinal, DateTime _fechaInicio, DateTime _fechaFinal, DateTime _fechaCorte, int _idUsuarioLogueado,
            int _idUsuarioAutorizo, decimal _dotacionInicial, decimal _totalIncrementos, decimal _totalRetiros, decimal _totalCambio,
            decimal _totalGastos, decimal _totalEfecCaja, decimal _totalOtrasFormasPago, decimal _totalVenta, decimal _totalDevoluciones)
        {
            this.idCierre = _idCierre;
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idMovimientoInicial = _idMovimientoInicial;
            this.idMovimientoFinal = _idMovimientoFinal;
            this.folioInicial = _folioInicial;
            this.folioFinal = _folioFinal;
            this.fechaInicio = _fechaInicio;
            this.fechaFinal = _fechaFinal;
            this.fechaCorte = _fechaCorte;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
            this.dotacionInicial = _dotacionInicial;
            this.totalIncrementos = _totalIncrementos;
            this.totalRetiros = _totalRetiros;
            this.totalCambio = _totalCambio;
            this.totalGastos = _totalGastos;
            this.totalEfecCaja = _totalEfecCaja;
            this.totalOtrasFormasPago = _totalOtrasFormasPago;
            this.totalVenta = _totalVenta;
            this.totalDevoluciones = _totalDevoluciones;
        }
        public Cierre(int _idSucursal, int _idCaja, int _idUsuarioLogueado, int _idUsuarioAutorizo, decimal _dotacionInicial,
            decimal _totalIncrementos, decimal _totalRetiros, decimal _totalCambio, decimal _totalGastos, decimal _totalEfecCaja,
            decimal _totalOtrasFormasPago, decimal _totalVenta, decimal _totalDevoluciones)
        {
            this.idSucursal = _idSucursal;
            this.idCaja = _idCaja;
            this.idUsuarioLogueado = _idUsuarioLogueado;
            this.idUsuarioAutorizo = _idUsuarioAutorizo;
            this.dotacionInicial = _dotacionInicial;
            this.totalIncrementos = _totalIncrementos;
            this.totalRetiros = _totalRetiros;
            this.totalCambio = _totalCambio;
            this.totalGastos = _totalGastos;
            this.totalEfecCaja = _totalEfecCaja;
            this.totalOtrasFormasPago = _totalOtrasFormasPago;
            this.totalVenta = _totalVenta;
            this.totalDevoluciones = _totalDevoluciones;
        }
    }
}
