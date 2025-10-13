using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoCaja
{
    public interface IGuardarMovimientoCaja
    {
        Result<Tuple<int, string>> guardar(Core.Modelos.MovimientoCaja movCaja, List<Core.Modelos.MovimientoDesgloce> movDesgloce, ICajaRepositorio iCaja, SqlConnection sqlConn, SqlTransaction sqlTrans);

        Result<Tuple<int, string>> guardarGasto(Core.Modelos.MovimientoCaja movCaja, List<Core.Modelos.MovimientoDesgloce> movDesgloce, ICajaRepositorio iCaja, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<int> habilitarCaja(int idCaja);
        Result<int> guardarArqueo(Arqueo arqueo, List<ArqueoDesgloce> arqueoDesgloce, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<bool> guardarListaPV(List<Core.Modelos.MovimientoCaja> lstMovsCaja, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<DataTable> consultarRetirosPendientes(int idSucursal);
        Result<DataTable> consultarAjustesConLimite(int idSucursal, int numRetiros, int tipoMovimiento);
        Result<int> actualizaRetirosRealizados(int idSucursal, int idTiraBanco, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<FormatoAjuste> consultaInfoFormatoAjuste(String folio, EsquemaMovimientoCajaTipo tipoMovimiento);
        Result<List<FormatoDesgloce>> consultaInfoFormatoDesgloce(int idMovimientoCaja);
        Result<List<ResumenCorte>> consultarCorte(int idCaja);
        Result<List<ResumenCorte>> consultarUltimoCorte(int idCaja);
        Result<List<Tuple<String, Decimal>>> consultaFormasPagoTicket(String folio);
        Result<int> consolida(int idCaja);
        Result<int> guardarManiobra(int idMovimientoCaja, int idProveedor, SqlConnection _sqlConn, SqlTransaction _sqlTrans);
        Result<string> guardarListaCredito(List<Modelos.MovimientoCaja> lstMovsCaja, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<decimal> guardarCreditoPago(int idCliente, int idMovCaja,decimal monto ,SqlConnection sqlConn, SqlTransaction sqlTrans);
    }
}
