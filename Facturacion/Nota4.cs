using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion
{
    public class Nota4
    {

        String UUIDAnterior;
        String devolucion;
        bool tieneCFDI = false; 
        public  Nota4(string _FolioDevolucion)
        {
            devolucion = _FolioDevolucion;
        }



        public string ObtenerDatosDevolucion()
        {
            return devolucion;
        }

    }


    public class DatosDevolución
    {
        public int idDevolucion { get; set; }
        public String idVenta { get; set; }

    }
}
