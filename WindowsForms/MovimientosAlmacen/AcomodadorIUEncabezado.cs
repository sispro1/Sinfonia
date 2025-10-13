using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Modelos;

namespace WindowsForms.MovimientosAlmacen
{
    /// <summary>
    /// Clase encargada de acomodar los controles del encabezado
    /// </summary>
    public class AcomodadorIUEncabezado
    {
        private static int margenIzqDer = 20;
        private static int margenSuperior = 25;
        private static int altoControl = 20;
        /// <summary>
        /// Calcula las medidas y ubicación de cada control recibido, las medidas y ubicación son asignados al mismo objeto del control
        /// </summary>
        /// <param name="controles">Lista de controles del encabezado seleccionados para el tipo de movimiento</param>
        /// <param name="movimiento">Tipo de movimiento</param>
        /// <param name="anchoContenedor">Ancho en pixeles del contedor de los controles del encabezado</param>
        /// <returns></returns>
        public static bool acomodarElementos(List<Control> controles, EsquemaMovimientosAlmacen movimiento, int anchoContenedor) {

            if (controles != null) {
                List<List<CeldaIU>> plantilla = PlantillasIUEncabezado.obtenerPlantilla(movimiento);
                int anchoCelda = 0;
                int controlActual = 0;
                int x, y, a;
                foreach (List<CeldaIU> fila in plantilla)
                {
                    anchoCelda = calcularAnchoCeldas(contarColumnas(fila), anchoContenedor);
                    foreach (CeldaIU c in fila)
                    {
                        if (controlActual < controles.Count)
                        {
                            if (c.numFilas > 0) {
                                x = calcularCoordenadaX(c.x, anchoCelda);
                                y = calcularCoordenadaY(c.y, altoControl);
                                a = calcularMedida(c.numColumnas, anchoCelda, margenIzqDer);
                                controles[controlActual].Location = new Point(x, y);
                                controles[controlActual].Size = new Size(a, calcularMedida(c.numFilas, altoControl, margenSuperior));
                                if (controles[controlActual].GetType() != typeof(CheckBox))
                                {
                                    controles[controlActual + 1].Location = new Point(x, y - 15);
                                    controles[controlActual + 1].Size = new Size(a, controles[controlActual + 1].Height);
                                    controlActual += 2;
                                }
                                else
                                {
                                    controlActual += 1;
                                }
                            }
                        }
                    }
                }
                return true;
            }else{
            return false;
            }
        }
        /// <summary>
        /// Calcula el ancho del control dependiendo del número de columnas descritas en la plantilla del tipo de moviento y del ancho del contenedor
        /// </summary>
        /// <param name="numColumnas"></param>
        /// <param name="anchoContenedor"></param>
        /// <returns></returns>
        private static int calcularAnchoCeldas(int numColumnas, int anchoContenedor) {
            if (anchoContenedor > 0)
                return (anchoContenedor - (margenIzqDer * (numColumnas + 1))) / numColumnas;
            else
                return 0;
        }
        /// <summary>
        /// Calcula la coordenada "x" dependiendo de la columna en cuestión y de la medidad calculada del control
        /// </summary>
        /// <param name="col">Número de columna en la plantilla</param>
        /// <param name="medidaControl">Medida del control</param>
        /// <returns>Regresa un entero que representa la coordenada "x" en pixeles</returns>
        private static int calcularCoordenadaX(int col, int medidaControl) {
            return (((col - 1) * medidaControl) + (col * margenIzqDer));
        }
        /// <summary>
        /// Calcula la coordenada "y" dependiendo de la fila en cuestión y de la medida calculada del control
        /// </summary>
        /// <param name="fila">Número de fila en la plantilla</param>
        /// <param name="medidaControl">Medida del control</param>
        /// <returns>Regresa un entero que representa la coordenada "y" en pixeles</returns>
        private static int calcularCoordenadaY(int fila, int medidaControl)
        {
            if (fila == 1)
            {
                return 45;
            }
            else
            {
                return ((fila * margenSuperior) + ((fila - 1) * medidaControl) + 20);
            }
        }
        /// <summary>
        /// Calcula la medida del control dependiendo de los espacios, medida inicial y el margen inicial
        /// </summary>
        /// <param name="espacios">Numero de columnas anteriores</param>
        /// <param name="medidaInicial">Ancho de la celda</param>
        /// <param name="margen">Margen entre controles</param>
        /// <returns>Entero que representa la medida en pixel</returns>
        private static int calcularMedida(int espacios, int medidaInicial, int margen) { 
            return ((medidaInicial * espacios) + ((espacios -1)*margen));
        }
        /// <summary>
        /// Cuenta el total de columnas que tiene la fila
        /// </summary>
        /// <param name="fila">Fila de la plantilla del tipo de movimiento</param>
        /// <returns>Entero que representa el conteo de columnas</returns>
        private static int contarColumnas(List<CeldaIU> fila) {
            int columnas = 0;
            foreach (CeldaIU c in fila) {
                columnas += c.numColumnas;
            }
            return columnas;
        }
    }
}
