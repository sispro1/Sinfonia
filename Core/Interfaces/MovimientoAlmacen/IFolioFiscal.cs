using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.MovimientoAlmacen
{
    public interface IFolioFiscal
    {
        Result<FolioFiscal> consultarPorId(int id);
        Result<bool> actualizarRegistrada(int id, SqlConnection sqlConn, SqlTransaction sqlTrans);
    }
}
