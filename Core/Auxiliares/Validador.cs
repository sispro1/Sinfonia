using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Core.Auxiliares
{
    public static class Validador
    {
        private static Regex val;
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico y los caracteres & . - _ / , ! ¡ ¿ ? ´ % ( ) + 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConCaracteresEspeciales(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&*\%*\.*\-_*\/*\,*´*\+*\'*\s*\(*\)*#*]+$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumerico(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&\,\.\s]+$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico y el espacio 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConEspacio(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&\s]+$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico y el espacio 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConEspacioPunto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&\s\.]+$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico y espacio y la coma
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConEspacioYComa(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&(\s|,)]+$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico con coma
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConComa(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&,]+$");
                return val.IsMatch(texto);
            }
        }
        public static bool esEntero(string texto, bool tieneLimites, int min, int max)
        {
            if (string.IsNullOrEmpty(texto))
                return false;
            else
            {
                val = new Regex("^[-]?[0-9]+$");
                if (val.IsMatch(texto))
                {
                    if (!tieneLimites)
                        return true;

                    var entero = Int32.Parse(texto);
                    if (entero > min && entero < max && entero != 0)
                        return true;
                }
                
                return false;
            }
        }
        public static bool esEnteroPositivo(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return false;
            else
            {
                val = new Regex("^[1-9]+[0-9]*$");
                if (val.IsMatch(texto))
                {
                   return true;
                }
                return false;
            }
        }
        public static bool esDecimal(string texto, bool tieneLimites, Decimal min, Decimal max)
        {
            if (String.IsNullOrEmpty(texto))
                return false;
            else
            {
              val = new Regex(@"^[-]{0,1}[0-9]{1,9}([.][0-9]{0,4})?$");
                if (val.IsMatch(texto))
                {
                    if (!tieneLimites)
                        return true;

                    var dec = Decimal.Parse(texto);
                    if (dec >= min && dec < max  && dec != 0)
                        return true;
                }

                return false;
            }
        }
        /// <summary>
        /// Verifica el texto recibido, valida si el texto recibido es decimal entre los limites indicados. Permite hasta 4 decimales 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esDecimalPositivo(string texto, bool tieneLimites, Decimal min, Decimal max)
        {
            if (String.IsNullOrEmpty(texto))
                return false;
            else
            {
                val = new Regex(@"^[0-9]{1,9}([.][0-9]{0,4})?$");
                if (val.IsMatch(texto))
                {
                    if (!tieneLimites)
                        return true;

                    var dec = Decimal.Parse(texto);
                    if (dec >= min && dec <= max)
                        return true;
                }

                return false;
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir valores numericos con hasta 9 enteros y hasta 4 decimales
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esNumerico(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[0-9]{0,8}([.][0-9]{0,4})?$");
                return val.IsMatch(texto);
            }
        }

        /// <summary>
        /// Verifica el texto recibido, debe permitir valores numericos con hasta 9 enteros y hasta 4 decimales
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esNumerico(string texto, int caracteres)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[0-9]{1," + caracteres + "}?$");
                return val.IsMatch(texto);
            }
        }
        
        public static bool esNumericoYNegativo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^-*[0-9]{1,8}([.][0-9]{0,4})?$");
                return val.IsMatch(texto);
            }
        }
        public static bool esAlfaNumericoUbicacion(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w\s-*/*]+$"); 
                return val.IsMatch(texto);
            }
        }
        public static bool esAlfaNumericoNombrePromocion(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w\s-*_*/*]+$");
                return val.IsMatch(texto);
            }
        }
        public static bool esEntero(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[0-9]{1,8}?$");
                return val.IsMatch(texto);
            }
        }
        /// <summary>
        /// Verifica el texto recibido, debe permitir alfanumerico con el espacio y el signo $ 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>Regresar verdadero si la cadena coincide con la validación</returns>
        public static bool esAlfanumericoConEspacioySignoPesos(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&$,. ]+$");
                return val.IsMatch(texto);
            }
        }
        public static bool esBIT(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[0-1]{0,1}?$");
                return val.IsMatch(texto);
            }
        }
        public static bool esAlfanumericoConEspacioCelda(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&\s]{1,50}$");
                return val.IsMatch(texto);
            }
        }
        public static bool esBool(string texto)
        {
            if (texto.ToUpper().Equals("TRUE") || texto.ToUpper().Equals("FALSE"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool esAlfanumericoProveedor(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }
            else
            {
                val = new Regex(@"^[\w&\.\-_\/\,´\+\'\)\(\s*]+$");
                return val.IsMatch(texto);
            }
        }
    }
}
