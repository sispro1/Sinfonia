using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.ServiciosSQL
{
    public interface IJobDesapartado
    {
        Result<bool> crearJobSiNoExiste(string nombreJob, string usuarioBD, string nombreBD);
    }
}
