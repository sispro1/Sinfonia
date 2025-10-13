using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IFacturacionABC
    {
        Result<int> guardar(Facturacion facturacion, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<int> actualizar(Facturacion facturacion, int idCaja);
        Result<Facturacion> consultaPorFolio(String folio);
        Result<Facturacion> consultaPorId(int idFacturacion);
        Result<FacturacionTicket> consultaFolio(string folio);
        Result<List<FormatoFacturaConcepto>> consultaArticulosFacturacion(List<String> folios);
        Result<List<FormatoFacturaConcepto>> consultaArticulosFacturacionPendiente(List<String> folios);

        Result<String> consultaFormaPagoMaxima(List<String> folios);
        Result<bool> actualizarVentas(List<String> folios, int idFacturacion, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<int> guardarTransaccional(Facturacion facturacion, List<String> folios, int idConsolidacion, int idCaja);
        Result<List<FacturacionPendiente>> buscarFacturasPendientes();
        Result<List<FacturacionPendiente>> buscarFacturasPendientesFecha(DateTime fi, DateTime ff);
    }
}
