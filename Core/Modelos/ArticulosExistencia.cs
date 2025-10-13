using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticulosExistencia
    {
        public ArticulosExistencia(int _idArticulo, int _idAlmacen, int _idArticuloExistencia, Decimal _totalEntradas, Decimal _totalSalidas, Decimal _existenciaActual, Decimal _existenciaApartado, Decimal _existenciaVenta, Decimal _existenciaIni, Decimal _costoPromedio, Decimal _costoUltimo, String _ubicacion, Decimal _stockMinimo, Decimal _stockMaximo, DateTime? _fechaUltimaCompra, DateTime? _fechaUltimaVenta)
        {
            this.idArticulo = _idArticulo;
            this.idAlmacen = _idAlmacen;
            this.idArticuloExistencia = _idArticuloExistencia;
            this.totalEntradas = _totalEntradas;
            this.totalSalidas = _totalSalidas;
            this.existenciaActual = _existenciaActual;
            this.existenciaApartado = _existenciaApartado;
            this.existenciaVenta = _existenciaVenta;
            this.costoPromedio = _costoPromedio;
            this.costoUltimo = _costoUltimo;
            this.ubicacion = _ubicacion;
            this.stockMaximo = _stockMaximo;
            this.stockMinimo = _stockMinimo;
            this.fechaUltimaCompra = _fechaUltimaCompra;
            this.fechaUltimaVenta = _fechaUltimaVenta;
            this.existenciaIni = _existenciaIni;

        }
        public ArticulosExistencia(Decimal _existenciaIni, Decimal _existenciaVenta, Decimal _stockMinimo, Decimal _stockMaximo, Decimal _totalEntradas, Decimal _existenciaApartado, Decimal _existenciaActual, Decimal _totalSalidas, Decimal _costoPromedio, Decimal _costoUltimo)
        {
            this.existenciaIni = _existenciaIni;
            this.existenciaVenta = _existenciaVenta;
            this.stockMinimo = _stockMinimo;
            this.stockMaximo = _stockMaximo;
            this.totalEntradas = _totalEntradas;
            this.existenciaApartado = _existenciaApartado;
            this.existenciaActual = _existenciaActual;
            this.totalSalidas = _totalSalidas;
            this.costoPromedio = _costoPromedio;
            this.costoUltimo = _costoUltimo;
        }
        public ArticulosExistencia(Decimal _existenciaIni, Decimal _stockMinimo, Decimal _stockMaximo,String _ubicacion)
        {
            this.existenciaIni = _existenciaIni;
            this.stockMinimo = _stockMinimo;
            this.stockMaximo = _stockMaximo;
            this.ubicacion = _ubicacion;
        }
        public int idArticulo { get; private set; }
        public int idAlmacen{ get; private set; }
        public int idArticuloExistencia { get; private set; }
        public Decimal totalEntradas { get; private set; }
        public Decimal totalSalidas { get; private set; }
        public Decimal existenciaActual { get; private set; }
        public Decimal existenciaApartado { get; private set; }
        public Decimal existenciaVenta { get; private set; }
        public Decimal existenciaIni { get; private set; }
        public Decimal costoPromedio { get; private set; }
        public Decimal costoUltimo { get; private set; }
        public String ubicacion { get; private set; }
        public Decimal stockMinimo { get; private set; }
        public Decimal stockMaximo { get; private set; }
        public DateTime? fechaUltimaCompra { get; private set; }
        public DateTime? fechaUltimaVenta { get; private set; }
    }
}