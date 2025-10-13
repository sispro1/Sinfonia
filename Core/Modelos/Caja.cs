using Core.Auxiliares;
using System;

namespace Core.Modelos
{
    public class Caja
    {
        public Caja(int _idCaja, int _idTipoCaja, int _idSucursal, int _idAlmacen, int _noCaja, string _nombre, bool _habilitada, bool _enUsoPV,
            String _folioRetiroActual, String _folioCorteActual, String _folioTicketActual, String _folioFacturaActual,
            String _folioCotizacionActual, String _folioDevolucionClienteActual, String _folioCompraActual,
            String _folioDevolucionProveedorActual, String _folioAjusteEntradaActual, String _folioAjusteSalidaActual,
            String _folioTransfSucEntradaActual, String _folioTransfSucSalidaActual, String _folioTransfAlmacenEntradaActual,
            String _folioTransfAlmacenSalidaActual, String _folioConsumoInternoActual, String _folioGastosActual, DateTime _fechaAlta,
            DateTime? _ultimoAcceso, bool _activo)
        {
            this.idCaja = _idCaja;
            this.idTipoCaja = _idTipoCaja;
            this.idSucursal = _idSucursal;
            this.idAlmacen = _idAlmacen;
            this.noCaja = _noCaja;
            this.nombre = _nombre;
            this.habilitada = _habilitada;
            this.enUsoPV = _enUsoPV;
            this.folioRetiroActual = _folioRetiroActual;
            this.folioCorteActual = _folioCorteActual;
            this.folioTicketActual = _folioTicketActual;
            this.folioFacturaActual = _folioFacturaActual;
            this.folioCotizacionActual = _folioCotizacionActual;
            this.folioDevolucionClienteActual = _folioDevolucionClienteActual;
            this.folioCompraActual = _folioCompraActual;
            this.folioDevolucionProveedorActual = _folioDevolucionProveedorActual;
            this.folioAjusteEntradaActual = _folioAjusteEntradaActual;
            this.folioAjusteSalidaActual = _folioAjusteSalidaActual;
            this.folioTransfSucEntradaActual = _folioTransfSucEntradaActual;
            this.folioTransfSucSalidaActual = _folioTransfSucSalidaActual;
            this.folioTransfAlmacenEntradaActual = _folioTransfAlmacenEntradaActual;
            this.folioTransfAlmacenSalidaActual = _folioTransfAlmacenSalidaActual;
            this.folioConsumoInternoActual = _folioConsumoInternoActual;
            this.folioGastosActual = _folioGastosActual;
            this.fechaAlta = _fechaAlta;
            this.ultimoAcceso = _ultimoAcceso;
            this.activo = _activo;
        }

        public Caja(int idSucursal,int idTipo, int idAlmacen, int noCaja, String nombreCaja, bool puntoVenta, bool activo)
        {
            this.idSucursal = idSucursal;
            this.idAlmacen = idAlmacen;
            this.idTipoCaja = idTipo;
            this.noCaja = noCaja;
            this.nombre = nombreCaja;
            this.enUsoPV = puntoVenta;
            this.activo = activo;
        }

        public Caja(int idCaja, String nombreCaja)
        {
            this.idCaja = idCaja;
            this.nombre = nombreCaja;
        }
        public Caja(int idCaja, String nombreCaja, int noCaja)
        {
            this.idCaja = idCaja;
            this.nombre = nombreCaja;
            this.noCaja = noCaja;
        }

        public Caja(int idCaja)
        {
            this.idCaja = idCaja;
        }
        /// <summary>
        /// Funcion para crear un modelo de Caja con el folio a modificar
        /// </summary>
        /// <param name="tipoMovimiento">Tipo de movimiento de almacen</param>
        /// <param name="idCaja"></param>
        /// <param name="folio">Folio nuevo</param>
        /// <param name="total"></param>
        /// <returns></returns>
        public static Caja crearCajaConFolio(EsquemaMovimientosAlmacen tipoMovimiento, int idCaja, String folio, decimal total)
        {
            Caja caja = new Caja(idCaja);
            switch (tipoMovimiento)
            {
                case EsquemaMovimientosAlmacen.AjusteInventarioEntrada:
                    caja.setFolioAjusteEntradaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.AjusteInventarioSalida:
                    caja.setFolioAjusteSalidaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.Compra:
                    caja.setFolioCompraActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaSalida:
                    caja.setFolioConsumoInternoActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.ConsumoInterno:
                    caja.setFolioConsumoInternoActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    caja.setFolioDevolucionClienteActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    caja.setFolioDevolucionProveedorActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada:
                    caja.setFolioTransfAlmacenEntradaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida:
                    caja.setFolioTransfAlmacenSalidaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    caja.setFolioTransfSucEntradaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    caja.setFolioTransfSucSalidaActual(folio);
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                    if (total > 0)
                    {
                        caja.setFolioTransfAlmacenEntradaActual(folio);
                    }
                    else if(total < 0)
                    {
                        caja.setFolioTransfAlmacenSalidaActual(folio);
                    }
                    
                    break;
                case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                    if (total > 0)
                    {
                        caja.setFolioTransfAlmacenEntradaActual(folio);
                    }
                    else if (total < 0)
                    {
                        caja.setFolioTransfAlmacenSalidaActual(folio);
                    }
                    break;
                case EsquemaMovimientosAlmacen.Caducado:
                    if (total > 0)
                    {
                        caja.setFolioTransfAlmacenEntradaActual(folio);
                    }
                    else if (total < 0)
                    {
                        caja.setFolioTransfAlmacenSalidaActual(folio);
                    }

                    break;
                default:
                    caja = null;
                    break;
            }

            return caja;
        }
        /// <summary>
        /// Funcion para crear un modelo de Caja con el folio a modificar
        /// </summary>
        /// <param name="tipoMovimiento">Tipo de movimiento de caja</param>
        /// <param name="idCaja"></param>
        /// <param name="folio">Folio nuevo</param>
        /// <returns></returns>
        public static Caja crearCajaConFolio(EsquemaMovimientoCajaTipo tipoMovimiento, int idCaja, String folio)
        {
            Caja caja = new Caja(idCaja);
            switch (tipoMovimiento)
            {
                case EsquemaMovimientoCajaTipo.Gasto:
                    caja.setFolioGastosActual(folio);
                    break;
                case EsquemaMovimientoCajaTipo.Retiro:
                    caja.setFolioRetiroActual(folio);
                    break;
                default:
                    caja = null;
                    break;
            }

            return caja;
        }

        public void setFolioRetiroActual (String folio){ this.folioRetiroActual = folio; }
        public void setFolioCorteActual (String folio){ this.folioCorteActual = folio; }
        public void setFolioTicketActual (String folio){ this.folioTicketActual = folio; }
        public void setFolioFacturaActual (String folio){ this.folioFacturaActual = folio; }
        public void setFolioCotizacionActual (String folio){ this.folioCotizacionActual = folio; }
        public void setFolioDevolucionClienteActual (String folio){ this.folioDevolucionClienteActual = folio; }
        public void setFolioCompraActual (String folio){ this.folioCompraActual = folio; }
        public void setFolioDevolucionProveedorActual (String folio){ this.folioDevolucionProveedorActual = folio; }
        public void setFolioAjusteEntradaActual (String folio){ this.folioAjusteEntradaActual = folio; }
        public void setFolioAjusteSalidaActual (String folio){ this.folioAjusteSalidaActual = folio; }
        public void setFolioTransfSucEntradaActual (String folio){ this.folioTransfSucEntradaActual = folio; }
        public void setFolioTransfSucSalidaActual (String folio){ this.folioTransfSucSalidaActual = folio; }
        public void setFolioTransfAlmacenEntradaActual (String folio){ this.folioTransfAlmacenEntradaActual = folio; }
        public void setFolioTransfAlmacenSalidaActual (String folio){ this.folioTransfAlmacenSalidaActual = folio; }
        public void setFolioConsumoInternoActual (String folio){ this.folioConsumoInternoActual = folio; }
        public void setFolioGastosActual (String folio){ this.folioGastosActual = folio; }

        public int idCaja { get; private set; }
        public int idTipoCaja { get; private set; }
        public int idSucursal { get; private set; }
        public int idAlmacen { get; private set; }
        public int noCaja { get; private set; }
        public string nombre { get; private set; }
        public bool habilitada { get; private set; }
        public bool enUsoPV { get; private set; }
        public String folioRetiroActual { get; private set; }
        public String folioCorteActual { get; private set; }
        public String folioTicketActual { get; private set; }
        public String folioFacturaActual { get; private set; }
        public String folioCotizacionActual { get; private set; }
        public String folioDevolucionClienteActual { get; private set; }
        public String folioCompraActual { get; private set; }
        public String folioDevolucionProveedorActual { get; private set; }
        public String folioAjusteEntradaActual { get; private set; }
        public String folioAjusteSalidaActual { get; private set; }
        public String folioTransfSucEntradaActual { get; private set; }
        public String folioTransfSucSalidaActual { get; private set; }
        public String folioTransfAlmacenEntradaActual { get; private set; }
        public String folioTransfAlmacenSalidaActual { get; private set; }
        public String folioConsumoInternoActual { get; private set; }
        public String folioGastosActual { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public DateTime? ultimoAcceso { get; private set; }
        public bool activo { get; private set; }
    }
}
