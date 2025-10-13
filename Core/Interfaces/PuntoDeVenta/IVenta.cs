using Core.Interfaces.Articulo;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface IVenta
    {
        Result<string> guardarVenta(decimal subtotal, decimal descuento, decimal total, decimal totalIVA, decimal totalIEPS, List<Core.Modelos.MovimientoCaja> lstMovsCaja, List<ArticuloPuntoVenta> lstArticulos, List<Tuple<PromocionCompra, decimal>> lstPromosEntregar, int idAlmacen, int idCliente, List<ListaIDs> lstIDsTransacciones, IGuardarMovimientoCaja iGMC, IRecetaVenta iRV, IGuardarMovimientoAlmacen iMA, IMovimientoAlmacenEncabezado iMAE, IMovimientoAlmacenDetalle iMAD, IAlmacenABC iAlmacen,string observaciones);

        Result<decimal> guardarPagoCredito(List<Core.Modelos.MovimientoCaja> lstMovsCaja,IGuardarMovimientoCaja igMC,int idCliente);

        bool guardarTicketLocal(int idCliente,string sFolioVenta, string cveSucursal, string region,int saldo, int totalIntentos, decimal totalConcurso, DateTime fechaTicket,string telefono,int idUsuario,int esRegistrado);

        void actualizarTiempoVenta(string folio, int segundos);
        Result<int> guardarCredito(string folioVenta);
        Result<decimal> ConsultarMontoCredito(int idCliente);
        Result<decimal> guardarDevolucionCredito(int id_movimiento_almacen);
        void actualizarClienteSucursal(string folioVenta, int idClienteCRM);
        void actualizarCantidadOfertas(string folioVenta);
        void ActualizarEstatusVenta(string folioVenta);
    }
}
