using Recargas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Core.Extensiones
{
    public static class Herramientas
    {
        public static String fechaEnTexto(this DateTime fecha)
        {
            int d,m,a,ds;
            String []Mes={"Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"};
            String[] Dia = { "Domingo","Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sábado" };
            d = fecha.Day;            
            m = fecha.Month;
            a = fecha.Year;
            ds = (int)fecha.DayOfWeek;

            return Dia[ds] + " " + d + " de " + Mes[m-1] + " del " + a;
        }

        private static string enletras(string num)
        {
            string res, dec = "";
            Int64 entero;
            int decimales;
            double nro;

            try
            {
                nro = Convert.ToDouble(num);
            }
            catch
            {
                return "";
            }

            entero = Convert.ToInt64(Math.Truncate(nro));
            decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));
            if (decimales > 0)
            {
                dec = " CON " + decimales.ToString() + "/100";
            }

            res = toText(Convert.ToDouble(entero)) + dec;
            return res;
        }

        private static string toText(double value)
        {
            string Num2Text = "";
            value = Math.Truncate(value);
            if (value == 0) Num2Text = "CERO";
            else if (value == 1) Num2Text = "UNO";
            else if (value == 2) Num2Text = "DOS";
            else if (value == 3) Num2Text = "TRES";
            else if (value == 4) Num2Text = "CUATRO";
            else if (value == 5) Num2Text = "CINCO";
            else if (value == 6) Num2Text = "SEIS";
            else if (value == 7) Num2Text = "SIETE";
            else if (value == 8) Num2Text = "OCHO";
            else if (value == 9) Num2Text = "NUEVE";
            else if (value == 10) Num2Text = "DIEZ";
            else if (value == 11) Num2Text = "ONCE";
            else if (value == 12) Num2Text = "DOCE";
            else if (value == 13) Num2Text = "TRECE";
            else if (value == 14) Num2Text = "CATORCE";
            else if (value == 15) Num2Text = "QUINCE";
            else if (value < 20) Num2Text = "DIECI" + toText(value - 10);
            else if (value == 20) Num2Text = "VEINTE";
            else if (value < 30) Num2Text = "VEINTI" + toText(value - 20);
            else if (value == 30) Num2Text = "TREINTA";
            else if (value == 40) Num2Text = "CUARENTA";
            else if (value == 50) Num2Text = "CINCUENTA";
            else if (value == 60) Num2Text = "SESENTA";
            else if (value == 70) Num2Text = "SETENTA";
            else if (value == 80) Num2Text = "OCHENTA";
            else if (value == 90) Num2Text = "NOVENTA";
            else if (value < 100) Num2Text = toText(Math.Truncate(value / 10) * 10) + " Y " + toText(value % 10);
            else if (value == 100) Num2Text = "CIEN";
            else if (value < 200) Num2Text = "CIENTO " + toText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = toText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) Num2Text = "QUINIENTOS";
            else if (value == 700) Num2Text = "SETECIENTOS";
            else if (value == 900) Num2Text = "NOVECIENTOS";
            else if (value < 1000) Num2Text = toText(Math.Truncate(value / 100) * 100) + " " + toText(value % 100);
            else if (value == 1000) Num2Text = "MIL";
            else if (value < 2000) Num2Text = "MIL " + toText(value % 1000);
            else if (value < 1000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) Num2Text = Num2Text + " " + toText(value % 1000);
            }

            else if (value == 1000000) Num2Text = "UN MILLON";
            else if (value < 2000000) Num2Text = "UN MILLON " + toText(value % 1000000);
            else if (value < 1000000000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000) * 1000000);
            }

            else if (value == 1000000000000) Num2Text = "UN BILLON";
            else if (value < 2000000000000) Num2Text = "UN BILLON " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

            else
            {
                Num2Text = toText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return Num2Text;

        }

        public static String toWords(this Decimal cantidad)
        {
            cantidad = cantidad.redondear();
            cantidad = cantidad < 0 ? cantidad * -1 : cantidad;
            int centavos = (int)(cantidad * 100) - ((int)cantidad * 100);
            return toText((int)cantidad) + " PESOS " + centavos + "/100 M.N.";
        }

        public static decimal obtenerPrecioSugerido(decimal precioVenta, decimal margen)
        {
            return precioVenta * (margen/100 + 1);
        }

        public static String texto(this EsquemaCodigoRespuesta codigo)
        {
            String mensaje = "";
            switch(codigo){
                case EsquemaCodigoRespuesta.cuenta_invalida:
                    mensaje = "La cuenta proporcionada no es válida.";
                    break;
                case EsquemaCodigoRespuesta.en_proceso:
                    mensaje = "La recarga esta siendo realizada.";
                    break;
                case EsquemaCodigoRespuesta.error_general:
                case EsquemaCodigoRespuesta.fracaso:
                    mensaje = "No se pudo realizar la recarga.";
                    break;
                case EsquemaCodigoRespuesta.exito:
                    mensaje = "Recarga realizada con éxito.";
                    break;
                case EsquemaCodigoRespuesta.llamar_proveedor:
                    mensaje = "Ha ocurrido un error, por lo que no se supo el resultado de la recarga, favor de comunicarse con el proveedor con el identificador: :idTransaccion.";
                    break;
                case EsquemaCodigoRespuesta.no_optimo:
                    mensaje = "Sin información de los accesos, el servicio de recargas no funcionara.";
                    break;
                case EsquemaCodigoRespuesta.pendiente:
                    mensaje = "No se pudo determinar el resultado de la recarga.";
                    break;
                case EsquemaCodigoRespuesta.problema_interno:
                    mensaje = "Problema interno en el procesamiento de la recarga.";
                    break;
                case EsquemaCodigoRespuesta.request_id_invalido:
                    mensaje = "El TRequestID proporcionado no es válido.";
                    break;
                case EsquemaCodigoRespuesta.request_id_no_encontrado:
                    mensaje = "El TRequestID proporcionado no esta registrado.";
                    break;
                case EsquemaCodigoRespuesta.transaccion_invalida:
                    mensaje = "El TRequestID no tiene una transacci+on asociada.";
                    break;
                case EsquemaCodigoRespuesta.error_recarga:
                    mensaje = "Ocurrio un error con el sistema de recargas.";
                    break;
                default:
                    mensaje = "Problemas con el sistema de recargas";
                    break;
            }

            return mensaje;
        }

        public static decimal redondear(this decimal cantidad)
        {

            //return Math.Truncate(cantidad * 100) / 100;
            return Decimal.Round(cantidad * 100) / 100;
        }

        public static decimal formatoDecimal(this decimal cantidad)
        {
            return Decimal.Floor(cantidad * 100) / 100;
        }

        public static DateTime quitarHora(this DateTime fecha)
        {
            try
            {
                string sFecha = fecha.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                return DateTime.Parse(sFecha);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        string sFecha = fecha.ToString("MM-dd-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        return DateTime.Parse(sFecha);
                    }
                    catch (Exception)
                    {
                        string sFecha = fecha.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                        return DateTime.Parse(sFecha);
                    }
                }
                catch(Exception)
                {
                    MessageBox.Show("Error con la herramienta de formato de fecha", "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return fecha;
                }
            }
        }

        public static decimal redondearSiempreArriba(decimal numero, int decimales) {
            decimal cantidadDecimales = Convert.ToDecimal(Math.Pow(10, decimales));
            decimal truncado = Math.Truncate(numero * cantidadDecimales) / cantidadDecimales;
            if (truncado < numero)
            {
                truncado = truncado + (1 / cantidadDecimales);
            }
            return truncado;
            //return Math.Truncate(numero * 100) / 100;
        }

        public static decimal truncar(decimal numeroATruncar, int numeroDecimales)
        {
            //decimal cantidadDecimales = Convert.ToDecimal(Math.Pow(10, numeroDecimales));
            //return Math.Truncate(numeroATruncar * cantidadDecimales) / cantidadDecimales;

            return Math.Truncate(numeroATruncar*100)/100;
        }

        public static decimal manejoRedondeo(this decimal cantidad, string tipoRedondeo)
        {
            switch (tipoRedondeo)
            {
                case "redondear":
                    return Herramientas.redondear(cantidad);
                case "truncar":
                    return Herramientas.truncar(cantidad, 2);
                case "redondearArriba":
                    return Herramientas.redondearSiempreArriba(cantidad, 2);
                default:
                    return Herramientas.redondear(cantidad);
            }
        }
    }
}
