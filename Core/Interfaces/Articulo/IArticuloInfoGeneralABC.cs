using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Articulo
{
    public interface IArticuloInfoGeneralABC
    {
        Core.Modelos.Result<int> guardar(Core.Modelos.Articulo a);
        Core.Modelos.Result<int> Actualizar(Core.Modelos.Articulo a);
        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorClave(String clave);

        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorClaveC(String clave);
        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorClavePromociones(String clave, int idProveedor);
        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorId(int id);
        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorDescSup(String descSup);
        Core.Modelos.Result<Core.Modelos.Articulo> consultaPorDescSupPromociones(String descSup, int idProveedor);
        Core.Modelos.Result<bool> actualizarFechaUltimaCompra(List<ListaIDs> lstIDsArticulos, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Core.Modelos.Result<int> consultaPorClaveCodigo(String cadena);
        Result<Core.Modelos.Articulo> consultaPorClaveOCodigoBarras(string clave);
        Result<bool> consultaVentaSoloUnidadCompra(int idArticulo, int idSucursal, string textoBusqueda);
        Result<Core.Modelos.Articulo> consultaPorClaveYProveedor(string clave, int idProveedor);
        Result<List<int>> consultaPorAgrupadorArticulo(int idAgrupadorArticulo);

        Result<List<int>> consultaArticulosExcluidosConcurso();

        Result<List<int>> consultaArticulosParticipantesConcurso();
        Result<Modelos.Bascula> consultaBascula(int consecutivo);

        Result<decimal> consultaPorClaveCosto(string clave, int tipoMovimiento);


        Core.Modelos.Result<int> ActualizarExistencia(string clave);
        Result<List<int>> consultaArticulosParticipantesCosto();

        Result<List<ArticulosGanaGana>> consultaArticulosGanaGana();

        Result<List<int>> consultaArticulosCodigoBarras( int tipo, string clave);


        Result<CodigoBarraCliente> consultaPorCodigoBarra(String codigo);

        Result<CodigoBarraCliente> consultaPorCodigoBarraMulticupon(String codigo,int idCliente);
    }
}