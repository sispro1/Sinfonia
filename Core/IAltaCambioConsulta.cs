using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core
{
    public interface IAltaCambioConsulta
    {
        Respuesta consultarPorClave(string clave);
        Respuesta consultarPorDescripcion(string descripcion);
        Respuesta consultarPorID(int id);
        Respuesta consultarCatalogoCompleto();
        Respuesta guardar(Object obj);
        Respuesta actualizar(Object obj);
    }
}
