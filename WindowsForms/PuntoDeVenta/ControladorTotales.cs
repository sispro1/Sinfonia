using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.EnlaceBanco;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorTotales
    {
        TotalesPV totales;
        Label lblTotalArticulos, lblTotal, lblTotales1, lblTotales2;
        List<ArticuloPuntoVenta> listaSuper, listaMayoreo, listaPromociones,listaCombos;
        List<int> listaArticulosExcluidos;
        List<int> listaArticulosParticipantes;
        decimal total, totalUnidadArticulo, totalCantidadArticulo, subtotal,totalconcurso;
        decimal totalTruncado, porPagarTruncado, totalIU;
        IMensajesEnPuntoVenta iConexionWF;
        //public ControladorTotales(Label _lblTotalArticulos, Label _lblTotal, List<ArticuloPuntoVenta> _listaSuper, List<ArticuloPuntoVenta> _listaMayoreo, List<ArticuloPuntoVenta> _listaPromociones, TotalesPV _totales, Label _lblTotales1, Label _lblTotales2, IMensajesEnPuntoVenta _iConexionWF, List<int> _listaArticulosExcluidos)
        //{
        //    lblTotalArticulos = _lblTotalArticulos;
        //    lblTotal = _lblTotal;
        //    lblTotales1 = _lblTotales1;
        //    lblTotales2 = _lblTotales2;
        //    listaSuper = _listaSuper;
        //    listaMayoreo = _listaMayoreo;
        //    listaPromociones = _listaPromociones;
        //    listaArticulosExcluidos = _listaArticulosExcluidos;
        //    this.iConexionWF = _iConexionWF;
        //    this.totales = _totales;
        //}

        //public ControladorTotales(Label _lblTotalArticulos, Label _lblTotal, List<ArticuloPuntoVenta> _listaSuper, List<ArticuloPuntoVenta> _listaMayoreo, List<ArticuloPuntoVenta> _listaPromociones, TotalesPV _totales, Label _lblTotales1, Label _lblTotales2, IMensajesEnPuntoVenta _iConexionWF, List<int> _listaArticulosExcluidos, List<ArticuloPuntoVenta> _listaCombos)
        //{
        //    lblTotalArticulos = _lblTotalArticulos;
        //    lblTotal = _lblTotal;
        //    lblTotales1 = _lblTotales1;
        //    lblTotales2 = _lblTotales2;
        //    listaSuper = _listaSuper;
        //    listaMayoreo = _listaMayoreo;
        //    listaPromociones = _listaPromociones;
        //    listaCombos = _listaCombos;
        //    listaArticulosExcluidos = _listaArticulosExcluidos;
        //    this.iConexionWF = _iConexionWF;
        //    this.totales = _totales;
        //}

        public ControladorTotales(Label _lblTotalArticulos, Label _lblTotal, List<ArticuloPuntoVenta> _listaSuper, List<ArticuloPuntoVenta> _listaMayoreo, List<ArticuloPuntoVenta> _listaPromociones, TotalesPV _totales, Label _lblTotales1, Label _lblTotales2, IMensajesEnPuntoVenta _iConexionWF, List<int> _listaArticulosExcluidos, List<ArticuloPuntoVenta> _listaCombos, List<int> _listaArticulosParticipantes)
        {
            lblTotalArticulos = _lblTotalArticulos;
            lblTotal = _lblTotal;
            lblTotales1 = _lblTotales1;
            lblTotales2 = _lblTotales2;
            listaSuper = _listaSuper;
            listaMayoreo = _listaMayoreo;
            listaPromociones = _listaPromociones;
            listaCombos = _listaCombos;
            listaArticulosExcluidos = _listaArticulosExcluidos;
            this.iConexionWF = _iConexionWF;
            this.totales = _totales;
            listaArticulosParticipantes = _listaArticulosParticipantes;
        }
        /// <summary>
        /// Suma las cantidades de articulos e importes de las listas de super, mayoreo y promociones y las pinta en los lblTotalArticulos y lblTotal
        /// </summary>
        public void actualizarTotales() {
            //lblTotales1.Text = "Artículos: ";
            //lblTotales2.Text = "Total: ";
            String mensaje = "";
            decimal totalArticulos = 0;
            total = 0;
            subtotal = 0;
            totales.totalIVA = 0;
            totales.totalIEPS = 0;
            totales.total = 0;
            totales.totalIU = 0;
            totalIU = 0;
            decimal totalIVA = 0, totalIEPS = 0;
            foreach (ArticuloPuntoVenta a in listaSuper) {
                if (a.esPesable)
                    totalArticulos += 1;
                else
                    totalArticulos += a.cantidad;
                total += a.importe;
                totalIU += a.importeUI;
                subtotal += a.precioUnitarioSinImpuestos * a.cantidad;
                totalIVA += a.cantidad * a.ivaCalculado;
                if(!a.cuota)
                totalIEPS += a.cantidad * a.iepsCalculado;
                else
                    totalIEPS += a.iepsCalculado;
            }
            foreach (ArticuloPuntoVenta a in listaMayoreo)
            {
                if (a.esPesable)
                    totalArticulos += 1;
                else
                    totalArticulos += a.cantidad;
                total += a.importe;
                totalIU += a.importeUI;
                subtotal += a.precioUnitarioSinImpuestos * a.cantidad;
                totalIVA += a.cantidad * a.ivaCalculado;
                if (!a.cuota)
                    totalIEPS += a.cantidad * a.iepsCalculado;
                else
                    totalIEPS += a.iepsCalculado;
            }

            foreach (ArticuloPuntoVenta a in listaCombos)
            {
                //if (a.esPesable)
                //    totalArticulos += 1;
                //else
                //    totalArticulos += a.cantidad;
                total += a.importe;
                totalIU += a.importeUI;
                subtotal += a.precioUnitarioSinImpuestos * a.cantidad;
                totalIVA += a.cantidad * a.ivaCalculado;
                if (!a.cuota)
                totalIEPS += a.cantidad * a.iepsCalculado;
                else
                    totalIEPS += a.iepsCalculado;
            }

            foreach (ArticuloPuntoVenta a in listaPromociones)
            {
                totalArticulos += a.cantidadRegalo;
            }


            foreach (ArticuloPuntoVenta a in listaCombos)
            {
                totalArticulos += a.cantidad;
            }

            //lblTotalArticulos.Text = Math.Round(totalArticulos,2).ToString("0.##");
            //lblTotal.Text = "$ " + Math.Round(total,2).ToString("0.##");
            totalTruncado = Herramientas.truncar(totalIU,2);
            mensaje = "Artículos: " + totalArticulos.ToString("0.00") + "    Total: $" + totalTruncado.ToString("0.00");
            //lblTotales1.Text = mensaje;
            iConexionWF.mostrarMensajePV(TipoMensajePV.totales, mensaje);

            totales.total = total;
            totales.totalCantidadArticulos = listaSuper.Count + listaMayoreo.Count + listaPromociones.Count+listaCombos.Count;
            totales.totalUnidadArticulos = totalArticulos;
            totales.subtotal = subtotal;
            totales.descuento = 0;
            totales.totalIVA = totalIVA;
            totales.totalIEPS = totalIEPS;
            totales.totalIU = totalIU;

           // obtenerTotalConcurso();

        }


        public decimal obtenerTotalConcurso()
        {
            totalconcurso = 0;


            List<ArticuloPuntoVenta> lstSuperAux = new List<ArticuloPuntoVenta>();
            List<ArticuloPuntoVenta> lstMayoreoAux = new List<ArticuloPuntoVenta>();

            lstSuperAux = (from art in listaSuper
                           where !(from o in listaArticulosExcluidos
                                   select o)
           .Contains(art.idArticulo)
                           select art).ToList();

            lstMayoreoAux = (from art in listaMayoreo
                           where !(from o in listaArticulosExcluidos
                                   select o)
           .Contains(art.idArticulo)
                           select art).ToList();


            totalconcurso += (from art in lstSuperAux
                              select art.importe.redondear()).Sum();


            totalconcurso += (from art in lstMayoreoAux
                              select art.importe.redondear()).Sum();

            return Herramientas.redondear(totalconcurso);
        }

        public decimal obtenerTotalConcursoNestle()
        {
            totalconcurso = 0;


            List<ArticuloPuntoVenta> lstSuperAux = new List<ArticuloPuntoVenta>();
            List<ArticuloPuntoVenta> lstMayoreoAux = new List<ArticuloPuntoVenta>();

            lstSuperAux = (from art in listaSuper
                           where (from o in listaArticulosParticipantes
                                  select o)
           .Contains(art.idArticulo)
                           select art).ToList();

            lstMayoreoAux = (from art in listaMayoreo
                             where (from o in listaArticulosParticipantes
                                    select o)
             .Contains(art.idArticulo)
                             select art).ToList();


            totalconcurso += (from art in lstSuperAux
                              select art.importe.redondear()).Sum();


            totalconcurso += (from art in lstMayoreoAux
                              select art.importe.redondear()).Sum();

            return Herramientas.redondear(totalconcurso);
        }

        public decimal obtenerTotalAPagar() {
            return totalIU;
        }
        public void limpiarTotales()
        {
            //lblTotales1.Text = "Artículos: ";
            //lblTotales2.Text = "Total: ";
            //lblTotalArticulos.Text = "00";
            //lblTotal.Text = "00.00";
            String mensaje = "Artículos: " + "00" + "    Total: " + "00.00";
            iConexionWF.mostrarMensajePV(TipoMensajePV.totales, mensaje);
            //lblTotales1.Text = mensaje;
            total = 0;
            totalconcurso = 0;
        }

        public void actualizarTotalesFormaPago(decimal total, decimal porPagar)
        {
            //lblTotales1.Text = "Total: ";
            //lblTotales2.Text = "Por Pagar: ";
            //lblTotalArticulos.Text = "$" + total.ToString("0.##");
            //lblTotal.Text = "$" + porPagar.ToString("0.##");
            string labelPorPagar = "Por Pagar: $";
            if (porPagar < 0)
            {
                labelPorPagar = "Cambio: $";
            }
            porPagarTruncado = Herramientas.formatoDecimal(porPagar);
            string mensaje = "Total: $" + totalTruncado.ToString("0.##") + "    Por Pagar: $" + porPagarTruncado.ToString("0.##");
            iConexionWF.mostrarMensajePV(TipoMensajePV.totales, mensaje);
            //lblTotales1.Text = mensaje;
        }


        public void actualizarTotalesFormaPagoCredito(decimal total, decimal porPagar)
        {
            //lblTotales1.Text = "Total: ";
            //lblTotales2.Text = "Por Pagar: ";
            //lblTotalArticulos.Text = "$" + total.ToString("0.##");
            //lblTotal.Text = "$" + porPagar.ToString("0.##");

            string labelPorPagar = "Adeudo: $";
            if (porPagar < 0)
            {
                labelPorPagar = "Cambio: $";
            }
            porPagarTruncado = Herramientas.formatoDecimal(porPagar);
            string mensaje = "Total: $" + totalTruncado.ToString("0.##") + "    Adeudo: $" + porPagarTruncado.ToString("0.##");
            iConexionWF.mostrarMensajePV(TipoMensajePV.totales, mensaje);
            //lblTotales1.Text = mensaje;
        }

        internal bool obtenerExcluidos()
        {
            totalconcurso = 0;


            List<ArticuloPuntoVenta> lstSuperAux = new List<ArticuloPuntoVenta>();
            List<ArticuloPuntoVenta> lstMayoreoAux = new List<ArticuloPuntoVenta>();

            lstSuperAux = (from art in listaSuper
                           where (from o in listaArticulosExcluidos
                                   select o)
           .Contains(art.idArticulo)
                           select art).ToList();

            lstMayoreoAux = (from art in listaMayoreo
                             where (from o in listaArticulosExcluidos
                                     select o)
             .Contains(art.idArticulo)
                             select art).ToList();


            totalconcurso += (from art in lstSuperAux
                              select art.importe.redondear()).Sum();


            totalconcurso += (from art in lstMayoreoAux
                              select art.importe.redondear()).Sum();

            
            return totalconcurso > 0;
        }
    }
}
