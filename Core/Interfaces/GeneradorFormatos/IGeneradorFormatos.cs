using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Interfaces.GeneradorFormatos
{
    public interface IGeneradorFormatos
    {
        /// <summary>
        /// Genera el archivo pdf con el modelo recibido
        /// </summary>
        /// <param name="origen">Modelo de formato de movimiento de almacen generico</param>
        void generarFormato(FormatoMovimientoAlmacen origen, bool esReimpresion);
        /// <summary>
        /// enera el archivo pdf con el modelo recibido
        /// </summary>
        /// <param name="origen">Modelo de formato de Movimiento de almacen Venta</param>
        //void generarFormato(FormatoVenta origen); //TicketViejo

        void generarFormato2(FormatoVenta origen); //TicketNUEVO

        /// <summary>
        /// Genera el archivo pdf con el modelo recibido
        /// </summary>
        /// <param name="origen">Modelo de formato de pago con carteja, Bancomer</param>
        void generarFormato(FormatoTicketBancomer origen);

        void generarFormato(ParametrosBanamex origen);

        void generarFormato(FormatoPromociones origen);



        void generarFormatoTira(FormatoPromociones origen, String ruta);

        void generarFormatoReimpresion(ParametrosBanamex origen);
        /// <summary>
        /// Metodo que configura el generador de formatos
        /// </summary>
        /// <param name="ruta">Ruta donde se guardara el formato</param>
        /// <param name="tipoImpresion">Tipo de impresion para este formato</param>
        void configurarGenerador(String ruta, EsquemaImpresion tipoImpresion);
        void generarFormatoAnticipo(FormatoMovimientoAlmacen formatoMovimiento, Anticipo anti, bool esReimpresionVale);
        void generarFormato(ClienteJardines clienteJardines);
    }
}
