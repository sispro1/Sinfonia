using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Repositorio.Auxiliares
{
    public class ValidadorArchivoConf
    {
        private static string rutaArchivoConf = @"C:\Sinfonia\config_pv.snf";
        public static bool validarArchivoConf()
        {
            bool esValido = true;
            int noCaja = 0;
            if (System.IO.File.Exists(rutaArchivoConf))
            {
                string[] lines = System.IO.File.ReadAllLines(rutaArchivoConf);
                if (lines.Count() == 7)
                {
                    for (int i = 0; i < lines.Count(); i++)
                    {
                        if (lines[i].Contains(" "))
                        {
                            esValido = false;
                            break;
                        }
                    }
                    if (!Int32.TryParse(lines[4], out noCaja))
                        esValido = false;
                }
                else
                    esValido = false;
            }
            else
                esValido = false;

            return esValido;
        }

        public static string obtenerRutaArchivoConf()
        { return rutaArchivoConf; }
    }
}
