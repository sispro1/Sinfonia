using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Promocion
{
    public interface IPromocion
    {
        Result<int> guardarConfiguracion(Core.Modelos.Promocion promocion);
        Result<int> guardarSeccionCompra(int idPromocion, List<PromocionCompra> lsCompra);
        Result<int> guardarSeccionRegalo(int idPromocion, List<PromocionCompra> lsRegalo);
        Result <DataTable> consultarPromociones();
        Result<Core.Modelos.Promocion> consultaPromocionId(int id);
        Result<List<PromocionCompra>> consultaPromocionCompra(int id);
        Result<List<PromocionCompra>> consultaPromocionRegalo(int id);
        Result<int> editarConfiguracion(int idPromocion, Core.Modelos.Promocion promocion);
        Result<DataTable> filtrarPromocion(string clave, string nombre, int tipo, int estatus);
        Result<DataTable> imagenPromocion(int id);
        Result<int> editarFoto(int id, Core.Modelos.Promocion promocion);
        Result<List<int>> consultarIDsGaleriaPromocion();
        Result<List<Core.Modelos.Promocion>> consultaListaPromocionesActivas(int idSucursal);
        Result<List<PromocionCompra>> consultaListaPromocionesCompraActivas(int idSucursal);
        Result<List<PromocionCompra>> consultaListaPromocionesRegaloActivas(int idSucursal);
        Result<List<PromocionVenta>> consultaPromocionVentaPorMovimiento(int idMovimiento);
        Result<bool> actualizarPromocionAplicadas(List<PromocionVenta> lstPV);
        Result<int> consultarPromocionesAplicadas(int idPromocion);
    }
}
