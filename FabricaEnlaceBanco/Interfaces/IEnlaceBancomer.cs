using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FabricaEnlaceBanco.Interfaces
{
    public interface IEnlaceBancomer
    {
        Result<string> cargarLlaves();
    }
}
