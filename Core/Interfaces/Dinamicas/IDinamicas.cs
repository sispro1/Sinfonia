using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Dinamicas
{
    public interface IDinamicas
    {
        Result<bool> existeDinamica();

        Result<bool> concursoActivo();

        Result<bool> precioGanaGana();

        Result<bool> concursoActivoJardines();

        Result<bool> concursoNestleActivo();

        Result<string> obtenerTextoPremios(string folioVenta);

        Result<int> obteNerBoletosDisponibles();

        Result<int> agregarticketBoletos(string numeroTicket,int numeroBoletos);
    }
}
