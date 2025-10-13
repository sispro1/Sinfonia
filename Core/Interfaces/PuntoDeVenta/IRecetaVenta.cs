using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Modelos;
using System.Data.SqlClient;

namespace Core.Interfaces.PuntoDeVenta
{
    public interface IRecetaVenta
    {
        Result<bool> guardarRecetas(List<RecetaVentaType> listaRecetas, SqlConnection sqlConn, SqlTransaction sqlTrans);
    }
}
