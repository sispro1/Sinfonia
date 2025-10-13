using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Interfaces.Autorizaciones;
using Core.Modelos;
using Core.Auxiliares;

namespace Negocio.Autorizaciones
{
    public class RNControlAutorizaciones
    {
        public Result<Autorizacion> verificaAutorizacion(Core.Auxiliares.EsquemaModulos modulo, Core.Auxiliares.EsquemaPermisos permiso, int idPerfil, IAutorizacion iAutorizacion, int idUsuario)
        {
            Result<Autorizacion> resultAutorizacion;
            string mensaje;
            bool mostrarMensaje;
            Autorizacion autorizacion;

            resultAutorizacion = iAutorizacion.tienePermiso(modulo, permiso, idPerfil);
            if (resultAutorizacion.isSuccess())
            {
                Autorizacion a = resultAutorizacion.getResult();
                bool autorizado = a.autorizado;
                if (autorizado)
                {
                    mensaje = "OK";
                    mostrarMensaje = false;
                }
                else {
                    mensaje = Errores.SIN_PERMISO;
                    mostrarMensaje = true;
                }
                autorizacion = new Autorizacion(autorizado, mostrarMensaje, mensaje, idUsuario, idPerfil, a.conHuella);
                resultAutorizacion = new Result<Autorizacion>(autorizacion, null);
            }

            return resultAutorizacion;
        }
    }
}
