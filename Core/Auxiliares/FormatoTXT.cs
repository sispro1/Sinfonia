using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public class FormatoTXT
    {
        public static String alinearTexto(String texto, String posicion, int tamano)
        {
            String espacios = "";
            switch (posicion)
            {
                case "center":
                    espacios = obtenerEspacios((tamano - texto.Length) / 2);
                    texto = espacios + texto + espacios;
                    break;
                case "right":
                    espacios = obtenerEspacios(tamano - texto.Length);
                    texto = espacios + texto;
                    break;
                default:
                    espacios = obtenerEspacios(tamano - texto.Length);
                    texto = texto + espacios;
                    break;
            }

            return texto;
        }

        public static String obtenerEspacios(int num)
        {
            String result = "";
            for (int i = 0; i < num; i++)
            {
                result += " ";
            }

            return result;
        }

        public static String obtenerColumnas(String[] column, String align, int tamano)
        {
            int num = column.Length;
            int columna = tamano / num;
            String result = "";

            for (int i = 0; i < num; i++)
            {
                result += alinearTexto(column[i], align, columna);
            }

            return result;
        }

        public static String obtenerColumnas(String[] column, String align, int tamano, float[] porcentaje)
        {
            int num = column.Length;
            String result = "";

            for (int i = 0; i < num; i++)
            {
                int temTam = (int)(tamano * (porcentaje[i] / 100));
                temTam = temTam == 0 ? 1 : temTam;
                String temTexto = column[i].Length > temTam ? column[i].Substring(0, temTam - 1) : column[i];
                result += alinearTexto(temTexto, align, temTam);
            }

            return result;
        }

        public static String obtenerColumnasChar(String[] column, String align, int tamano, int[] caracteres)
        {
            int num = column.Length;
            String result = "";

            for (int i = 0; i < num; i++)
            {
                String temTexto = column[i].Length > caracteres[i] ? column[i].Substring(0, caracteres[i] - 1) : column[i];
                result += alinearTexto(temTexto, align, caracteres[i]);
            }

            return result;
        }

        public static String createRenglonTXT(String texto, bool bandera)
        {
            return bandera ? texto : "";
        }

        public static void write(StreamWriter sw, String texto)
        {
            if (!texto.Trim().Equals(""))
            {
                sw.WriteLine(texto);
            }
        }

        public static string line(int tamano)
        {
            string res = "";
            for (int i = 0; i < tamano; i++)
            {
                res += "_";
            }

            return res;
        }

        public static void writeRenglon(StreamWriter sw)
        {
            sw.WriteLine("");
        }

        public static List<String> separarEnRenglones(String s, int tamano)
        {
            List<String> res = new List<string>();
            if (s.Length > tamano)
            {
                while (s.Length > tamano)
                {
                    res.Add(s.Substring(0, tamano));
                    s = s.Substring(tamano, s.Length - tamano);
                }
            }
            res.Add(s);

            return res;
        }
    }
}
