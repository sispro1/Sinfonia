using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloExistenciaABC
    {
        Result<ArticulosExistencia> ConsultarDatos(int _idArticulo, int _idAlmacen, int idSucursal);
        Result<int> Actualizar(int _idArticulo, int _idAlmacen, Decimal tbExistenciaIni, Decimal tbStockMinimo, Decimal tbStockMaximo,String tbUbicacion);
        Result<int> Guardar(int _idArticulo, int _idAlmacen, Decimal tbExistenciaIni, Decimal tbStockMinimo, Decimal tbStockMaximo, String tbUbicacion);
        Result<int> buscarElementosExistenteAlmacen(int _idArticulo, int _idAlmacen);
        Result<bool> validarYAgregarExistencia(List<ListaIDsCantidad> _lstIDsArtsCant, int _idAlmacen, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<decimal> buscarElementosExistenteAlmacenPorSucursal(string clave, int _idSucursal);
        Result<decimal> buscarElementosExistenteAlmacenPorSucursalAlmacen(string clave, int _idSucursal, int _idAlmacen);
        Result<decimal> buscarElementosExistenteAlmacenPorSucursalAlmacenMascotas(string clave, int _idSucursal, int _idAlmacen);
        Result<Tuple<bool, int>> consultarExistenciaAlmacenPV(int _idArticulo, int _idAlmacen, int _idSucursal, int _idCotizacion, decimal _cantidad, int _idCaja, int _idusuarioLogueado, int _modo);

        Result<Tuple<bool, int>> consultarExistenciaAlmacenPVPromocion(string _clave, int _idAlmacen, int _idSucursal, int _idCotizacion, decimal _cantidad, int _idCaja, int _idusuarioLogueado, int _modo);
        //Result<Tuple<bool, int>> consultarExistenciaAlmacenPV(int _idArticulo, int _idAlmacen, int _idSucursal, int _idCotizacion, decimal _cantSol, decimal _cantApart, int _idCaja, int _idusuarioLogueado, int _modo);
        Result<bool> deApartadoAVenta(int _idArticulo, int _idAlmacen, decimal _cantidad);
        Result<int> ActualizarCancelacion(int eliminados, decimal monto, List<ArticuloPuntoVenta> lEliminados, int idAlmacen, int idSucursal, int idCaja, int idusuarioLogueado, int modo);
        Result<string> validarExistencias(List<ListaIDsCantidad> lstArticulos, int idAlmacen);
    }
}