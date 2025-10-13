using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class ArticuloPuntoVenta
    {
        public ArticuloPuntoVenta(int _idArticulo, string _claveArticulo, string _nombreArticulo,decimal _cantidad, string _unidad ,int _idUnidad, decimal _precioUnitario, decimal _importe, int _idAgrupador, decimal _tasaIVA, decimal _tasaIEPS, int _idCotizacion, bool _esPromocion, Receta _receta, string _claveFamilia, string _claveAgrupador,string _claveLineaNegocio, decimal _relacionVenta, bool _esPesable, bool _esUnidadCompra, decimal _precioUnitarioSinImpuestos) {
            this.idArticulo = _idArticulo;
            this.claveArticulo = _claveArticulo;
            this.nombreArticulo = _nombreArticulo;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.idUnidad = _idUnidad;
            this.precioUnitario = _precioUnitario;
            this.precioUnitarioSinImpuestos = _precioUnitarioSinImpuestos;
            this.importe = _importe;
            this.idAgrupador = _idAgrupador;
            this.tasaIVA = _tasaIVA;
            this.tasaIEPS = _tasaIEPS;
            this.idCotizacion = _idCotizacion;
            this.esPromocion = _esPromocion;
            this.receta = _receta;
            this.claveFamilia = _claveFamilia;
            this.claveAgrupador = _claveAgrupador;
            this.claveLineaNegocio = _claveLineaNegocio;
            this.relacionVenta = _relacionVenta;
            this.esPesable = _esPesable;
            this.esUnidadCompra = _esUnidadCompra;
            //this.precioSugerido = 9;
            this.esRecarga = false;
        }
        public ArticuloPuntoVenta(int _idArticulo, string _claveArticulo, string _nombreArticulo, decimal _cantidad, string _unidad,
            int _idUnidad, decimal _precioUnitario, decimal _importe, int _idAgrupador, decimal _tasaIVA, decimal _tasaIEPS,
            int _idCotizacion, bool _esPromocion, Receta _receta, string _claveFamilia, string _claveAgrupador, string _claveLineaNegocio,
            decimal _relacionVenta, bool _esPesable, decimal _cantidadRegalo, bool _esUnidadCompra, decimal _precioUnitarioSinImpuestos,int _idAlmacen, int _idCombo, bool _cuota, decimal _contiene)
        {
            this.idArticulo = _idArticulo;
            this.claveArticulo = _claveArticulo;
            this.nombreArticulo = _nombreArticulo;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.idUnidad = _idUnidad;
            this.precioUnitario = _precioUnitario;
            this.precioUnitarioSinImpuestos = _precioUnitarioSinImpuestos;
            this.importe = _importe;
            this.idAgrupador = _idAgrupador;
            this.tasaIVA = _tasaIVA;
            this.tasaIEPS = _tasaIEPS;
            this.idCotizacion = _idCotizacion;
            this.esPromocion = _esPromocion;
            this.receta = _receta;
            this.claveFamilia = _claveFamilia;
            this.claveAgrupador = _claveAgrupador;
            this.claveLineaNegocio = _claveLineaNegocio;
            this.relacionVenta = _relacionVenta;
            this.esPesable = _esPesable;
            this.cantidadRegalo = _cantidadRegalo;
            this.esUnidadCompra = _esUnidadCompra;
            this.idAlmacen = _idAlmacen;
            //precioSugerido = 9;
            this.esRecarga = false;
            this.idCombo = _idCombo;
            this.cuota = _cuota;
            this.contiene = _contiene;
        }
        public ArticuloPuntoVenta(int _idArticulo, string _claveArticulo, string _nombreArticulo, decimal _cantidad, string _unidad, int _idUnidad, decimal _precioUnitario, decimal _importe, int _idAgrupador, decimal _tasaIVA, decimal _tasaIEPS, int _idCotizacion, bool _esPromocion, Receta _receta, string _claveFamilia, string _claveAgrupador, string _claveLineaNegocio, decimal _relacionVenta, bool _esPesable, bool _esUnidadCompra, int _idAlmacen, decimal _precioUnitarioSinImpuestos, decimal _cantidadVenta,int _idCombo,bool _cuota,decimal _contiene)
        {
            this.idArticulo = _idArticulo;
            this.claveArticulo = _claveArticulo;
            this.nombreArticulo = _nombreArticulo;
            this.cantidad = _cantidad;
            this.unidad = _unidad;
            this.idUnidad = _idUnidad;
            this.precioUnitario = _precioUnitario;
            this.precioUnitarioSinImpuestos = _precioUnitarioSinImpuestos;
            this.importe = _importe;
            this.idAgrupador = _idAgrupador;
            this.tasaIVA = _tasaIVA;
            this.tasaIEPS = _tasaIEPS;
            this.idCotizacion = _idCotizacion;
            this.esPromocion = _esPromocion;
            this.receta = _receta;
            this.claveFamilia = _claveFamilia;
            this.claveAgrupador = _claveAgrupador;
            this.claveLineaNegocio = _claveLineaNegocio;
            this.relacionVenta = _relacionVenta;
            this.esPesable = _esPesable;
            this.esUnidadCompra = _esUnidadCompra;
            this.idAlmacen = _idAlmacen;
            //precioSugerido = 9;
            this.esRecarga = false;
            this.cantidadVenta = _cantidadVenta;
            this.idCombo = _idCombo;
            this.cuota = _cuota;
            this.contiene = _contiene;
        }
        public ArticuloPuntoVenta(ArticuloPuntoVenta artPV)
        {
            this.idArticulo = artPV.idArticulo;
            this.claveArticulo = artPV.claveArticulo;
            this.nombreArticulo = artPV.nombreArticulo;
            this.cantidad = artPV.cantidad;
            this.unidad = artPV.unidad;
            this.idUnidad = artPV.idUnidad;
            this.precioUnitario = artPV.precioUnitario;
            this.precioUnitarioSinImpuestos = artPV.precioUnitarioSinImpuestos;
            this.importe = artPV.importe;
            this.idAgrupador = artPV.idAgrupador;
            this.tasaIVA = artPV.tasaIVA;
            this.tasaIEPS = artPV.tasaIEPS;
            this.idCotizacion = artPV.idCotizacion;
            this.esPromocion = artPV.esPromocion;
            this.receta = artPV.receta;
            this.claveFamilia = artPV.claveFamilia;
            this.claveAgrupador = artPV.claveAgrupador;
            this.claveLineaNegocio = artPV.claveLineaNegocio;
            this.relacionVenta = artPV.relacionVenta;
            this.esPesable = artPV.esPesable;
            this.esUnidadCompra = artPV.esUnidadCompra;
            this.idAlmacen = artPV.idAlmacen;
            this.precioSugerido = artPV.precioSugerido;
            this.esRecarga = false;
            this.vendeSinExistencia = artPV.vendeSinExistencia;
            this.precioUnitarioSinImpuestos = artPV.precioUnitarioSinImpuestos;
            this.precioUnitarioSinImpuestosSinProrrateo = artPV.precioUnitarioSinImpuestosSinProrrateo;
            this.ivaCalculado = artPV.ivaCalculado;
            this.iepsCalculado = artPV.iepsCalculado;
            this.importeVenta = artPV.importeVenta;
            this.precioUnitarioVenta = artPV.precioUnitarioVenta;
            this.precioUnitarioSinImpuestosVenta = artPV.precioUnitarioSinImpuestosVenta;
            this.precioUnitarioSinImpuestosSinProrrateoVenta = artPV.precioUnitarioSinImpuestosSinProrrateoVenta;
            this.ivaCalculadoVenta = artPV.ivaCalculadoVenta;
            this.iepsCalculadoVenta = artPV.iepsCalculadoVenta;
            this.importeUI = artPV.importeUI;
            this.precioUnitarioUI = artPV.precioUnitarioUI;
            this.ivaUI = artPV.ivaUI;
            this.iepsUI = artPV.iepsUI;
            this.margenPrecioSugerido = artPV.margenPrecioSugerido;
            this.idCombo= artPV.idCombo;
            this.cuota= artPV.cuota;
            this.contiene= artPV.contiene; 
        }

        public ArticuloPuntoVenta(Core.Modelos.Articulo art, ProductoRecargas prod)
        {
            this.idArticulo = art.idArticulo;
            this.claveArticulo = art.clave;
            this.nombreArticulo = prod.name;
            this.cantidad = 1;
            this.unidad = "PZ";
            this.idUnidad = art.idUnidadVenta;
            this.precioUnitario = prod.monto;
            this.precioUnitarioSinImpuestos = prod.monto;
            this.importe = prod.monto;
            this.idAgrupador = art.idAgrupadorArticulo;
            this.tasaIVA = art.tasaIVAVenta;
            this.tasaIEPS = art.tasaIEPSVenta;
            this.claveFamilia = art.claveFamilia;
            this.claveAgrupador = art.claveAgrupador;
            this.claveLineaNegocio = art.claveLineaNegocio;
            this.relacionVenta = art.relacionVenta;
            this.esPesable = art.unidadVentaPesable;
            this.esUnidadCompra = false;
            this.esRecarga = true;
        }


        public ArticuloPuntoVenta(Core.Modelos.Articulo art, infoPagoServicios prod)
        {
            this.idArticulo = art.idArticulo;
            this.claveArticulo = art.clave;
            this.nombreArticulo = prod.producto;
            this.cantidad = 1;
            this.unidad = "PZ";
            this.idUnidad = art.idUnidadVenta;
            this.precioUnitario = prod.total;
            this.precioUnitarioSinImpuestos = prod.total;
            this.importe = prod.total;
            this.idAgrupador = art.idAgrupadorArticulo;
            this.tasaIVA = art.tasaIVAVenta;
            this.tasaIEPS = art.tasaIEPSVenta;
            this.claveFamilia = art.claveFamilia;
            this.claveAgrupador = art.claveAgrupador;
            this.claveLineaNegocio = art.claveLineaNegocio;
            this.relacionVenta = art.relacionVenta;
            this.esPesable = art.unidadVentaPesable;
            this.esUnidadCompra = false;
            this.esServicio = true;
        }




        public ArticuloPuntoVenta(Core.Modelos.Articulo art)
        {
            this.idArticulo = art.idArticulo;
            this.claveArticulo = art.clave;
            this.nombreArticulo = art.descSuper;
            this.cantidad = 1;
            this.unidad = "PZ";
            this.idUnidad = art.idUnidadVenta;
            this.precioUnitario = 0;
            this.precioUnitarioSinImpuestos = 0;
            this.importe = 0;
            this.idAgrupador = art.idAgrupadorArticulo;
            this.tasaIVA = art.tasaIVAVenta;
            this.tasaIEPS = art.tasaIEPSVenta;
            this.claveFamilia = art.claveFamilia;
            this.claveAgrupador = art.claveAgrupador;
            this.claveLineaNegocio = art.claveLineaNegocio;
            this.relacionVenta = art.relacionVenta;
            this.esPesable = art.unidadVentaPesable;
            this.esUnidadCompra = false;
            this.esRecarga = false;
        }
        public ArticuloPuntoVenta(decimal _precioUnitarioSinImpuestosSinProrrateoVenta, decimal _tasaIVA, decimal _tasaIEPS, decimal _cantidad, decimal _relacionVenta,bool _cuota, decimal _contiene) {
            precioUnitarioSinImpuestosSinProrrateoVenta = _precioUnitarioSinImpuestosSinProrrateoVenta;
            tasaIVA = _tasaIVA;
            tasaIEPS = _tasaIEPS;
            cantidad = _cantidad;
            relacionVenta = _relacionVenta;
            cuota = _cuota;
            contiene = _contiene;
        }

        public string claveArticulo { get; private set; }
        public string nombreArticulo { get; private set; }
        public decimal cantidad { get; set; }
        public string unidad { get; private set; }
        public int idUnidad { get; private set; }
        public decimal precioUnitario { get; set; }
        public decimal importe { get; set; }
        public int idAgrupador { get; private set; }
        public int idArticulo { get; private set; }
        public decimal tasaIVA { get; private set; }
        public decimal tasaIEPS { get; private set;}
        public int idCotizacion { get; private set; }
        public bool esPromocion { get; private set; }
        public Receta receta { get; private set; }
        public string claveFamilia { get; private set; }
        public string claveAgrupador { get; private set; }
        public string claveLineaNegocio { get; private set; }
        public decimal relacionVenta { get; private set; }
        public bool esPesable { get; private set; }
        public string claveProveedor { get; set; }
        public bool esUnidadCompra { get; private set; }
        public int idAlmacen { get; set; }
        public decimal cantidadRegalo { get; set; }
        public decimal precioSugerido { get; set; }
        public bool vendeSinExistencia { get; set; }
        public bool esRecarga { get; set; }

        public bool esServicio { get; set; }
        public decimal precioUnitarioSinImpuestos { get; set; }
        public decimal precioUnitarioSinImpuestosSinProrrateo { get; set; }
        public decimal cantidadVenta { get; private set; }
        public decimal ivaCalculado { get; set; }
        public decimal iepsCalculado { get; set; }
        public decimal importeVenta { get; set; }
        public decimal precioUnitarioVenta { get; set; }
        public decimal precioUnitarioSinImpuestosVenta { get; set; }
        public decimal precioUnitarioSinImpuestosSinProrrateoVenta { get; set; }
        public decimal ivaCalculadoVenta { get; set; }
        public decimal iepsCalculadoVenta { get; set; }
        public decimal precioUnitarioUI { get; set; }
        public decimal importeUI { get; set; }
        public decimal ivaUI { get; set; }
        public decimal iepsUI { get; set; }
        public decimal margenPrecioSugerido { get; set; }

        public int idCombo { get; set; }
        public bool cuota {  get; set; }

        public decimal contiene { get; set; }

    }
}
