using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.Facturas
{
    public interface IFacturas
    {
        void crearXML(String cadenaTxt, String error);
        String sellar();
        void enviar();
        String timbrar();
        String obtenerPDF();

    }
}
