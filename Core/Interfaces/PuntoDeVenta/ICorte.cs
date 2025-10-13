using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface ICorte
    {
        Result<bool> realizarCorteTotal(Cierre cierre, IGuardarMovimientoCaja iGMC, ICajaRepositorio iCaja);
        Result<bool> guardarCierre(string folioCierre, Cierre cierre, SqlConnection _sqlConn, SqlTransaction _sqlTrans);
        //Result<bool> actualizarCamposCierre(string folioCierre, int idCaja, SqlConnection _sqlConn, SqlTransaction _sqlTrans);
    }
}
