using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.EnlaceBanco
{
    public interface ITransaccionBanco
    {
        Result<int> guardar(TransaccionBanco transBanco);
        Result<List<TransaccionBanco>> consultarTransaccionBanco(int idMovimientoAlmanacen);
        Result<List<TransaccionBanco>> consultarTransaccionBancoPorFechaFolio(string folio, string fechaInicio, string fechaFin);
        Result<List<TransaccionBanco>> consultarTransaccionBancoPorTicket(string folioTicket);

        Result<int> guardarClip(Core.Modelos.Item transaccionClip, int idTransaccion);
        Result<int> guardarAnticipo(Anticipo anticipo);
        Result<Anticipo> consultarAnticipo(int idAnticipo);

        Result<TerminalConfiguracion> consultaTerminalConfiguracion(string ambiente);

        Result<TerminalConfiguracionBanamex> consultaTerminalConfiguracionBanamex(int idCaja,string ambiente);

        Result<int> guardarSantander(ParametrosSantander transSantander, int idTransaccion);
        Result<List<TerminalConfiguracion>> consultaTerminalConfiguracionLista();
        Result<int> actualizarDatosTerminal(TerminalConfiguracion terminal);

        Result<List<ParametrosSantander>> consultarTransaccionesSantander(DateTime fechaIni, DateTime fechaFin);

        Result<List<ParametrosBanamex>> consultarTransaccionesBanamex(DateTime fechaIni, DateTime fechaFin);
        Result<int> guardarBanamex(ParametrosBanamex transBanamex, int idTransaccion);
    }
}
