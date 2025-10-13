using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.EnlaceBanco
{
    public interface IMensajesEnPuntoVenta
    {
        void mostrarMensajePV(TipoMensajePV tipo, string mensaje);
        void mostrarMensajePV(TipoMensajePV tipo, string mensaje, int tamanoLetra);
        void mostrarMensajeMB(string mensaje);
        void mostrarMensajeError(Error error);
        bool mostrarMensajeRespuesta(string titulo, string mensaje);

        void Ejecutar(CodigoRespuesta3 texto,string telefono);
        void Ejecutar2(CodigoRespuesta3 texto, string telefono);

        void Ejecutar3(CodigoRespuesta3 texto, string telefono);
        void EjecutarCliente(ClienteJardines cr);
    }
}
