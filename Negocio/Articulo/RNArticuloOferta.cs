using Core.Extensiones;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Negocio.Articulo
{
    public class RNArticuloOferta
    {
        bool editar = false;
        ArticuloOferta artOferta;
        public RNArticuloOferta(ArticuloOferta _artOferta)
        {
            this.artOferta = _artOferta;
        }

        public bool esCantidadValida(DataTable dt)
        {
            if (artOferta.cantidadMinima > artOferta.cantidadMaxima)
                if(artOferta.cantidadMaxima != 0)
                return false;

            bool traslapada = false;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt16(row[2]) == artOferta.noOrden)
                    continue;
                if (Convert.ToDecimal(row[5]) >= artOferta.cantidadMinima && Convert.ToDecimal(row[5]) <= artOferta.cantidadMaxima)
                { traslapada = true; }

                if (Convert.ToDecimal(row[6]) >= artOferta.cantidadMinima && Convert.ToDecimal(row[6]) <= artOferta.cantidadMaxima)
                { traslapada = true; }
            }

            return !traslapada;
        }
        public bool esCantidadValidaLista(List<ArticuloOferta> lista, int prioridad)
        {
            if (artOferta.cantidadMinima > artOferta.cantidadMaxima)
                if(artOferta.cantidadMaxima != 0)
                    return false;

            bool traslapada = false;
            foreach (ArticuloOferta ao in lista)
            {
                if (ao.noOrden == artOferta.noOrden)
                    continue;
                if (ao.cantidadMinima >= artOferta.cantidadMinima && ao.cantidadMinima <= artOferta.cantidadMaxima)
                { traslapada = true; }

                if (ao.cantidadMaxima >= artOferta.cantidadMinima && ao.cantidadMaxima <= artOferta.cantidadMaxima)
                { traslapada = true; }
            }
            return !traslapada;
        }
        
        public int obtenerRow(DataTable dt)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if ((int)row[2] == artOferta.noOrden)
                {
                    return count;
                }
                count++;
            }
            return -1;
        }

        public bool validarOferta(DataTable dt)
        {
            int row = obtenerRow(dt);
            bool abajo = compararAbajo(row, dt);
            bool arriba = compararArriba(row, dt);
            if (abajo && arriba)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool validarOfertaLista(List<ArticuloOferta> lista, int tipo, int prioridad, bool editar)
        {
            if (editar)
            {
                bool abajo = compararAbajoLista(lista, tipo, prioridad);
                bool arriba = compararArribaLista(lista, tipo, prioridad);
                if (abajo && arriba)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                bool abajo = compararAbajoLista(lista, tipo, prioridad);
                bool arriba = compararArribaLista(lista, tipo, prioridad);
                if (abajo && arriba)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public bool validarMax0Lista(List<ArticuloOferta> lista, decimal cantMax) 
        {
            foreach (ArticuloOferta a in lista) 
            {
                if (a.cantidadMaxima == 0 && a.cantidadMinima < cantMax)
                    return false;
            }
            return true;
        }

        public bool validarMax0EnEdicion(List<ArticuloOferta> lista, decimal cantMax) 
        {
            foreach (ArticuloOferta a in lista)
            {
                if (a.cantidadMaxima == 0 && a.cantidadMinima < cantMax)
                    return false;
            }
            return true;
        }
        public bool validarOfertaListaMedio(List<ArticuloOferta> lista, int tipo, int prioridad)
        {

            bool abajo = compararAbajoListaInserta(lista, tipo, prioridad);
            bool arriba = compararArribaListaInserta(lista, tipo, prioridad);
            if (abajo && arriba)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool esCantidadValidaListaInserta(List<ArticuloOferta> lista, int prioridad)
        {
            if (artOferta.cantidadMinima > artOferta.cantidadMaxima)
                if(artOferta.cantidadMaxima != 0)
                    return false;

            bool traslapada = false;
            foreach (ArticuloOferta ao in lista)
            {
                if (ao.noOrden == artOferta.noOrden)
                    continue;
                if (ao.cantidadMinima >= artOferta.cantidadMinima && ao.cantidadMinima <= artOferta.cantidadMaxima)
                { 
                    if(artOferta.cantidadMaxima != 0)
                        traslapada = true; 
                }

                if (ao.cantidadMaxima >= artOferta.cantidadMinima && ao.cantidadMaxima <= artOferta.cantidadMaxima)
                {
                    if(artOferta.cantidadMaxima != 0)
                        traslapada = true; 
                }
            }
            return !traslapada;
        }
        private bool compararAbajoListaInserta(List<ArticuloOferta> lista, int tipo, int prioridad)
        {
            if (!esCantidadValidaListaInserta(lista, prioridad))
                return false;
            if (lista.Count == 0)
            {
                return true;
            }
            if (prioridad == 1)
                return true;
            if (lista[prioridad - 2].margenUtilidad > artOferta.margenUtilidad)
            {
                if (lista[prioridad - 2].precioVenta > artOferta.precioVenta)
                {
                    if (lista[prioridad - 2].utilidad > artOferta.utilidad)
                    {
                        if (lista[prioridad - 2].cantidadMinima < artOferta.cantidadMinima)
                            return true;
                    }
                }
            }
            return false;
        }
        private bool compararArribaListaInserta(List<ArticuloOferta> lista, int tipo, int prioridad)
        {
            if (!esCantidadValidaListaInserta(lista, prioridad))
                return false;
            if (prioridad == lista.Count) { return true; }
            if (lista[prioridad].margenUtilidad < artOferta.margenUtilidad)
            {
                if (lista[prioridad].precioVenta < artOferta.precioVenta)
                {
                    if (lista[prioridad].utilidad < artOferta.utilidad)
                    {
                        if (lista[prioridad].cantidadMinima > artOferta.cantidadMaxima)
                            return true;
                    }
                }
            }
            return false;
        }
        private bool compararAbajoLista(List<ArticuloOferta> lista, int tipo, int prioridad)
        {
            if (!esCantidadValidaLista(lista, prioridad))
                return false;
            if (lista.Count == 0)
            {
                return true;
            }
            if (prioridad == 1)
                return true;
            else if (lista[prioridad - 2].margenUtilidad > artOferta.margenUtilidad)
            {
                if (lista[prioridad - 2].precioVenta > artOferta.precioVenta)
                {
                    if (lista[prioridad - 2].utilidad > artOferta.utilidad)
                    {
                        if (lista[prioridad - 2].cantidadMinima < artOferta.cantidadMinima)
                            return true;
                    }
                }
            }
            return false;
        }
        private bool compararArribaLista(List<ArticuloOferta> lista, int tipo, int prioridad)
        {
            if (!esCantidadValidaLista(lista, prioridad))
                return false;
            if (prioridad == lista.Count) { return true; }
            if (lista[prioridad -2].margenUtilidad < artOferta.margenUtilidad)
            {
                if (lista[prioridad -2].precioVenta < artOferta.precioVenta)
                {
                    if (lista[prioridad-2 ].utilidad < artOferta.utilidad)
                    {
                        if (lista[prioridad-2 ].cantidadMinima > artOferta.cantidadMaxima)
                            return true;
                    }
                }
            }
            return false;
        }
        private bool compararAbajo(int row, DataTable dt)
        {
            if (!esCantidadValida(dt))
                return false;
            if (row == 0) { return true; }
            if (Convert.ToDecimal(dt.Rows[row - 1][3]) > artOferta.margenUtilidad)
            {
                if (Convert.ToDecimal(dt.Rows[row - 1][4]) > artOferta.precioVenta)
                {
                    if (Convert.ToDecimal(dt.Rows[row - 1][7]) > artOferta.utilidad)
                    {
                        if (Convert.ToDecimal(dt.Rows[row - 1][6]) < artOferta.cantidadMinima)
                            return true;
                    }
                }
            }
            return false;
        }
        private bool compararArriba(int row, DataTable dt)
        {
            if (!esCantidadValida(dt))
                return false;
            if (row + 1 == dt.Rows.Count) { return true; }
            if (Convert.ToDecimal(dt.Rows[row + 1][3]) < artOferta.margenUtilidad)
            {
                if (Convert.ToDecimal(dt.Rows[row + 1][4]) < artOferta.precioVenta)
                {
                    if (Convert.ToDecimal(dt.Rows[row + 1][7]) < artOferta.utilidad)
                    {
                        if (Convert.ToDecimal(dt.Rows[row + 1][5]) > artOferta.cantidadMaxima)
                            return true;
                    }
                }
            }
            return false;
        }
        public bool comparaAUltimoLista(List<ArticuloOferta> lista, int tipo, int prioridad)
        {
            if (lista.Count == 0)
            {
                return true;
            }
            else {
                if (compararAbajoLista(lista, tipo, prioridad))
                {
                    return true;
                }
                return false;
            }
        }

        public static Decimal calculaPrecio(Decimal margen, Decimal costo)
        {
            Decimal res = 0;
            //res = Math.Truncate(((costo * (margen / 100)) + costo)*100)/100;
            res = Math.Round(((costo * (margen / 100)) + costo), 2);
            return res;
        }

        public static Decimal calculaMargenUtilidad(Decimal precio, Decimal costo)
        {
            //Decimal tempPrecio = Math.Truncate(precio*100)/100;
            //Decimal res = (tempPrecio * 100) / costo;
            //res = res - 100;
            //res = Math.Truncate(res*100)/100;
            //return res;
            Decimal tempPrecio = Math.Round(precio, 2);
            Decimal res = (tempPrecio * 100) / costo;
            res = res - 100;
            res = Math.Round(res, 2);
            return res;
        }

        public static Decimal calculaMontoUtilidad(Decimal precio, Decimal costo)
        {
            //Decimal tempPrecio = Math.Truncate(precio * 100) / 100;
            //Decimal res = Math.Truncate((tempPrecio - costo)*100)/100;
            //return res;
            Decimal tempPrecio = Math.Round(precio, 2);
            Decimal res = Math.Round((tempPrecio - costo), 2);
            return res;
        }

        public static List<ArticuloOferta> organizarPrioridades(List<ArticuloOferta> listaOfertas)
        {
            List<ArticuloOferta> listaNueva = new List<ArticuloOferta>();
            ArticuloOferta oferta;
            for (int i = 0; i < listaOfertas.Count; i++)
            {
                if (listaOfertas[i].tipo == 3)
                {
                    oferta = new ArticuloOferta(
                            listaOfertas[i].idArticuloOferta,
                            listaOfertas[i].idArticulo,
                            i + 1,
                            listaOfertas[i].margenUtilidad,
                            listaOfertas[i].precioVenta,
                            listaOfertas[i].cantidadMinima,
                            listaOfertas[i].cantidadMaxima,
                            listaOfertas[i].utilidad,
                            listaOfertas[i].fechaInicio,
                            listaOfertas[i].fechaTermino,
                            listaOfertas[i].fechaModificacion,
                            listaOfertas[i].fechaAlta,
                            listaOfertas[i].activo
                        );
                    listaNueva.Add(oferta);
                }
            }
            return listaNueva;
        }

        public static decimal quitarImpuestoAPrecio(decimal precio, Core.Modelos.Articulo art) { 
            return Herramientas.redondearSiempreArriba(precio / (1 + (art.tasaIVAVenta/100 + art.tasaIEPSVenta/100)),6);
        }
        public static decimal sumarImpuestoAPrecio(decimal precio, Core.Modelos.Articulo art)
        {
            return Herramientas.truncar(precio * (1 + (art.tasaIVAVenta / 100 + art.tasaIEPSVenta / 100)),4);
        }
    }
}