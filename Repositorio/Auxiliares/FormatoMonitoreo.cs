using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.Auxiliares
{
    public class FormatoMonitoreo
    {
        const int INDEX_FOTO = 1;
        const string FORMATO_FOTO = "Foto";
        const int INDEX_VIDEO = 2;
        const string FORMATO_VIDEO = "Video";
        public FormatoMonitoreo(int _index, string _formato) {
            this.index = _index;
            this.formato = _formato;
        }
        public static List<FormatoMonitoreo> obtenerFormatos() {
            List<FormatoMonitoreo> lista = new List<FormatoMonitoreo>();
            lista.Add(new FormatoMonitoreo(INDEX_FOTO, FORMATO_FOTO));
            lista.Add(new FormatoMonitoreo(INDEX_VIDEO, FORMATO_VIDEO));
            return lista;
        }

        public static int obtenerIndex(string formato) {
            switch (formato) { 
                case FORMATO_FOTO:
                    return INDEX_FOTO;
                case FORMATO_VIDEO:
                    return INDEX_VIDEO;
                default:
                    return 0;
            }
        }
        public int index { get; set; }
        public string formato { get; set; }
    }
}
