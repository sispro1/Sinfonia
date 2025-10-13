using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Repositorio
{
    public interface IUsuarioHuella
    {
        Result<bool> guardarHuella(UsuarioHuella usuarioHuella, SqlConnection sqlConn, SqlTransaction sqlTrans);
        Result<UsuarioHuella> obtenerHuella(int idUsuario);
        Result<bool> actualizarHuella(UsuarioHuella usuarioHuella);
    }
}
