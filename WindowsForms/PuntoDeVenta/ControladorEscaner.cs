using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorEscaner
    {
        public delegate void delegadoCodigoBarras(string codigoBarras);
        public event delegadoCodigoBarras codigoBarrasEscaneado;
        Stopwatch sw = new Stopwatch();
        string codigo = "";
        const int longitudCodigoBarras = 13;
        bool leerCodigo = false;
        /// <summary>
        /// Evento que se ejecuta cuando se presiona una tecla.
        /// Si la velocidad de tecleo es menor a 20 milisegundos se conseidera que la entrada es del escáner.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void keyPress(object sender, KeyPressEventArgs e)
        {
            //bool inicioReljo = false;
            //if (sw.IsRunning)
            //{
            //    temp = sw.ElapsedMilliseconds;
            //    inicioReljo = false;
            //}
            //else {
            //    sw.Start();
            //    inicioReljo = true;
            //}

            if (leerCodigo)
            {
                if (e.KeyChar == '\u0003')
                {
                    leerCodigo = false;
                    codigoBarrasEscaneado(codigo);
                    codigo = "";
                }
                else
                {
                    codigo += e.KeyChar;
                    e.Handled = true;
                }
            }

           if (e.KeyChar == '\x1E') leerCodigo = true;

            //if (e.KeyChar == '\r')
            //{
            //    if (temp < 100)
            //    {
            //        e.Handled = true;
            //        codigoBarrasEscaneado(codigo);
            //        codigo = "";
            //        //if (codigo.Length >= 5)
            //        //{
            //        //    codigo = codigo.Substring(codigo.Length - longitudCodigoBarras, longitudCodigoBarras);
            //        //    long cod = 0;
            //        //    if (long.TryParse(codigo, out cod))
            //        //    {
            //        //        e.Handled = true;
            //        //        codigoBarrasEscaneado(codigo);
            //        //    }
            //        //}
            //    }
            //    codigo = "";
            //}
            //else
            //{
            //    if (temp < 100)
            //    {
            //        if (primerCaracterEscaner) {
            //            primerCaracterEscaner = false;
            //            codigo += codigoEscritoLento;
            //        }
            //        if (!inicioReljo){
            //            e.Handled = true;
            //            codigo += e.KeyChar;
            //        }
            //    }
            //    else
            //    {
            //        codigoEscritoLento = e.KeyChar.ToString();
            //        primerCaracterEscaner = true;
            //    }
            //    temp = 0;
            //    sw.Restart();
            //}
        }
    }
}
