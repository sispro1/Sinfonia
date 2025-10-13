using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Consolidacion
{
    public interface IConsolidacion
    {
        Result<List<Core.Modelos.Consolidacion>> consultarMovimientos(int sucursal);
        Result<List<Core.Modelos.Caja>> consultarPorSucursalHabilitadas(int sucursal);
        Result<List<Core.Modelos.Consolidacion>> Consolidar(List<Core.Modelos.Consolidacion> listaAConsolidar, int idSucursal, int Autorizo, BackgroundWorker hCodigo);
        Result<List<FormatoFacturaConcepto>> consultaDatosArticuloConsolidacion(int idConsolidacion, bool esPendiente);
        Result<String> consultaFormaPagoMaxima(int idConsolidacion);
        Result<bool> actualizarConsolidacion(int idConsolidacion, int idFacturacion, SqlConnection sqlConn, SqlTransaction sqlTrans, int idCaja);
    }
}
