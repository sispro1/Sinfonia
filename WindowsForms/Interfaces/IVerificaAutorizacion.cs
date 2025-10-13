using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Interfaces
{
    public interface IVerificaAutorizacion
    {
        Result<Autorizacion> verificarAutorizacion(EsquemaModulos modulo, EsquemaPermisos permiso, string titulo, string nombreUsuario);
    }
}
