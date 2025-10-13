using Core.Extensiones;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Negocio.PuntoDeVenta
{
    public class RNPuntoDeVenta
    {
        /// <summary>
        /// Obtiene la comisión por artículo de la comision recibida por parametro, la comisión se divide proporcional al precio de cada artículo.
        /// </summary>
        /// <param name="listaSuper"></param>
        /// <param name="listaMayoreo"></param>
        /// <param name="comision"></param>
        public static void prorrateoComisionPagoTarjeta(List<ArticuloPuntoVenta> listaSuper, List<ArticuloPuntoVenta> listaMayoreo, List<ArticuloPuntoVenta> listaCombos, decimal comision, string tipoRedondeo)
        {
            decimal comisionTotal = comision;
            decimal importeTotal = 0;
            decimal importeArticulo, comisionArticulo, unitarioSinImpuesto = 0, unitario;
            decimal iva = 0, ieps = 0;
            decimal totalArticulos = listaSuper.Count + listaMayoreo.Count;
            decimal contadorArticulosConComision = 0;
            decimal comisionTotalAplicada = 0;
            decimal precioUnitarioUI = 0;
            decimal importeUI = 0;
            /*foreach(Core.Modelos.MovimientoCaja m in movsCaja){
                comisionTotal += m.comision;
            }*/
            foreach (Core.Modelos.ArticuloPuntoVenta a in listaSuper) {
                importeTotal += a.precioUnitarioSinImpuestosSinProrrateo * a.cantidad;
            }
            foreach (Core.Modelos.ArticuloPuntoVenta a in listaMayoreo)
            {
                importeTotal += a.precioUnitarioSinImpuestosSinProrrateo * a.cantidad;
            }
            foreach (Core.Modelos.ArticuloPuntoVenta a in listaCombos)
            {
                importeTotal += a.precioUnitarioSinImpuestosSinProrrateo * a.cantidad;
            }
            //foreach (Core.Modelos.ArticuloPuntoVenta a in listaSuper)
            //{
            //    contadorArticulosConComision++;
            //    importeArticulo = a.precioUnitarioSinImpuestosSinProrrateo * a.cantidad;
            //    if (contadorArticulosConComision == totalArticulos)
            //    {
            //        comisionArticulo = comision - comisionTotalAplicada;
            //    }
            //    else
            //    {
            //        comisionArticulo = Herramientas.formatoDecimal(importeArticulo * comisionTotal / importeTotal);
            //    }
            //    comisionTotalAplicada += comisionArticulo;
            //    calcularPrecios(a, false, tipoRedondeo, comisionArticulo);
            //    /*
            //    comisionArticulo = (comisionArticulo / (1 + ((a.tasaIVA / 100) + (a.tasaIEPS / 100))));
            //    importeArticulo += comisionArticulo;
            //    unitarioSinImpuesto = importeArticulo / a.cantidad;
            //    iva = (unitarioSinImpuesto * (a.tasaIVA / 100));
            //    ieps = (unitarioSinImpuesto * (a.tasaIEPS / 100));
            //    importeArticulo = importeArticulo + (iva*a.cantidad) + (ieps*a.cantidad);
            //    unitario = importeArticulo / a.cantidad;

            //    a.precioUnitario = unitario;
            //    a.precioUnitarioSinImpuestos = unitarioSinImpuesto;
            //    a.importe = a.precioUnitario * a.cantidad;
            //    a.ivaCalculado = iva;
            //    a.iepsCalculado = ieps;

            //    a.precioUnitarioVenta = a.precioUnitario;
            //    a.precioUnitarioSinImpuestosVenta = a.precioUnitarioSinImpuestos;
            //    a.importeVenta = a.importe;
            //    a.ivaCalculadoVenta = a.ivaCalculado;
            //    a.iepsCalculadoVenta = a.iepsCalculado;

            //    a.precioUnitarioUI = Herramientas.truncar(a.precioUnitario, 2);
            //    a.importeUI = Herramientas.redondear(a.importe);
            //     * */

            //}
            //foreach (Core.Modelos.ArticuloPuntoVenta a in listaMayoreo)
            //{
            //    contadorArticulosConComision++;
            //    importeArticulo = a.precioUnitarioSinImpuestosSinProrrateoVenta * a.cantidad * a.relacionVenta;
            //    if (contadorArticulosConComision == totalArticulos)
            //    {
            //        comisionArticulo = comision - comisionTotalAplicada;
            //    }
            //    else
            //    {
            //        comisionArticulo = (importeArticulo * comisionTotal / importeTotal);
            //    }
            //    comisionTotalAplicada += comisionArticulo;
            //    calcularPrecios(a, true, tipoRedondeo, comisionArticulo);

            //    comisionArticulo = (comisionArticulo / (1 + ((a.tasaIVA / 100) + (a.tasaIEPS / 100))));
            //    importeArticulo += comisionArticulo;
            //    unitarioSinImpuesto = importeArticulo / a.cantidad / a.relacionVenta;
            //    iva = (unitarioSinImpuesto * (a.tasaIVA / 100));
            //    ieps = (unitarioSinImpuesto * (a.tasaIEPS / 100));
            //    importeArticulo = importeArticulo + (importeArticulo * (a.tasaIVA / 100)) + (importeArticulo * (a.tasaIEPS / 100));
            //    unitario = importeArticulo / a.cantidad / a.relacionVenta;

            //    a.precioUnitarioVenta = unitario;
            //    a.precioUnitarioSinImpuestosVenta = unitarioSinImpuesto;
            //    a.importeVenta = a.precioUnitarioVenta * a.cantidad;
            //    a.ivaCalculadoVenta = iva;
            //    a.iepsCalculadoVenta = ieps;

            //    a.precioUnitario = a.precioUnitarioVenta * a.relacionVenta;
            //    a.precioUnitarioSinImpuestos = a.precioUnitarioSinImpuestosVenta * a.relacionVenta;
            //    a.importe = a.importeVenta * a.relacionVenta;
            //    a.ivaCalculado = a.ivaCalculadoVenta * a.relacionVenta;
            //    a.iepsCalculado = a.iepsCalculadoVenta * a.relacionVenta;

            //    a.precioUnitarioUI = Herramientas.truncar(a.precioUnitario, 2);
            //    a.importeUI = Herramientas.redondear(a.importe);
            //}
        }
        /// <summary>
        /// Calculo y asigna al mismo objeto, los precios del artículo
        /// </summary>
        /// <param name="a"></param>
        /// <param name="comision"></param>
        public static void calcularPrecios(ArticuloPuntoVenta articulo, bool esAUnidadCompra, string tipoRedondeo, decimal comision = 0)
        {
            decimal importeArticulo, comisionArticulo, unitarioSinImpuesto = 0, unitario, unitarioIepsSinIVA;
            decimal iva = 0, ieps = 0;
            decimal multiplicador = 1;
            if (esAUnidadCompra)
                multiplicador = articulo.relacionVenta;

            comisionArticulo = comision;

            importeArticulo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * articulo.cantidad * multiplicador;
            comisionArticulo = (comisionArticulo / (1 + ((articulo.tasaIVA / 100) + (articulo.tasaIEPS / 100))));
            importeArticulo += comisionArticulo;
            unitarioSinImpuesto = importeArticulo / articulo.cantidad / multiplicador;

            unitarioIepsSinIVA = 0;
            if (!articulo.cuota)
            {
                unitarioIepsSinIVA = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));
            }
            else
            {
                unitarioIepsSinIVA = importeArticulo + ((articulo.contiene*(articulo.cantidad*multiplicador))*articulo.tasaIEPS);
            }



                unitarioIepsSinIVA = unitarioIepsSinIVA / articulo.cantidad / multiplicador;
            //unitarioSinImpuesto = unitarioIepsSinIVA / articulo.cantidad / multiplicador;

            iva = (unitarioIepsSinIVA * (articulo.tasaIVA / 100));
            //iva = (unitarioIepsSinIVA * (articulo.tasaIVA / 100));

            if (!articulo.cuota)
            {
                ieps = (unitarioSinImpuesto * (articulo.tasaIEPS / 100));
            }
            else
            {
                ieps = ((articulo.tasaIEPS*(articulo.contiene*(articulo.cantidad*multiplicador))));
            }

            decimal baseArticulo = 0;
            if (!articulo.cuota)
            {
                baseArticulo = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));
            }
            else
            {
                baseArticulo = importeArticulo + ((articulo.contiene* (articulo.cantidad*multiplicador)) * articulo.tasaIEPS);
            }
            importeArticulo = baseArticulo + (baseArticulo * (articulo.tasaIVA / 100));
            //importeArticulo = importeArticulo + (importeArticulo * (articulo.tasaIVA / 100)) + (importeArticulo * (articulo.tasaIEPS / 100));
            // importeArticulo = (importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100)))* (1+(articulo.tasaIVA / 100));
            unitario = importeArticulo / articulo.cantidad / multiplicador;

            //articulo.precioUnitarioVenta = Math.Truncate(unitario*100)/100;
            articulo.precioUnitarioVenta = /*Math.Round(*/unitario/*,2)*/;
            articulo.precioUnitarioSinImpuestosVenta = unitarioSinImpuesto;
            articulo.importeVenta = articulo.precioUnitarioVenta * articulo.cantidad;
            articulo.ivaCalculadoVenta = iva;
            articulo.iepsCalculadoVenta = ieps;


            articulo.precioUnitario = articulo.precioUnitarioVenta * multiplicador;
            articulo.precioUnitarioSinImpuestos = articulo.precioUnitarioSinImpuestosVenta * multiplicador;
            articulo.precioUnitarioSinImpuestosSinProrrateo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * multiplicador;
            articulo.importe = articulo.importeVenta * multiplicador;
            articulo.ivaCalculado = articulo.ivaCalculadoVenta * multiplicador;
            if (!articulo.cuota)
            {
                articulo.iepsCalculado = articulo.iepsCalculadoVenta * multiplicador;
            }
            else
            {
                articulo.iepsCalculado = articulo.iepsCalculadoVenta;
            }
            articulo.precioUnitarioUI = manejoRedondeo(articulo.precioUnitario, tipoRedondeo);

            //double Pre = Convert.ToDouble(articulo.precioUnitarioUI);
            //double nCifra = Convert.ToDouble(articulo.precioUnitarioUI);
            //double nEntero = Math.Truncate(nCifra);
            //double nDifEnt = nCifra - nEntero;
            //double nNumDec = 0;
            //if (nDifEnt < 0)
            //{
            //    nEntero = nEntero - 1;
            //    nDifEnt = nCifra - nEntero;
            //}
            //if (nEntero <= 15)
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
            //    if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
            //    if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
            //    if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
            //    if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
            //    if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
            //    if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
            //    if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
            //    if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.90;
            //}
            //else if (nEntero > 15 && nEntero <= 100)
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
            //    if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
            //    if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
            //    if (nDifEnt > 0.97 & nDifEnt < 0.999999999) nNumDec = 0.98;
            //}
            //else
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.98;
            //}

            //articulo.precioUnitarioUI=Convert.ToDecimal( nEntero + nNumDec);

            //articulo.importe = articulo.precioUnitarioUI * multiplicador;


            articulo.importeUI = manejoRedondeo(articulo.importe, tipoRedondeo);






            articulo.precioSugerido = articulo.precioUnitario * (1 + (articulo.margenPrecioSugerido / 100));
        }


        public static void calcularPreciosSinCliente(ArticuloPuntoVenta articulo, bool esAUnidadCompra, string tipoRedondeo, decimal comision = 0)
        {
            decimal importeArticulo, comisionArticulo, unitarioSinImpuesto = 0, unitario, unitarioIepsSinIVA;
            decimal iva = 0, ieps = 0;
            decimal multiplicador = 1;
            if (esAUnidadCompra)
                multiplicador = articulo.relacionVenta;

            comisionArticulo = comision;

            importeArticulo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * articulo.cantidad * multiplicador;
            comisionArticulo = (comisionArticulo / (1 + ((articulo.tasaIVA / 100) + (articulo.tasaIEPS / 100))));
            importeArticulo += comisionArticulo;
            unitarioSinImpuesto = importeArticulo / articulo.cantidad / multiplicador;

            unitarioIepsSinIVA = 0;
            if (!articulo.cuota)
            {
                unitarioIepsSinIVA = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));
            }
            else
            {
                unitarioIepsSinIVA = importeArticulo + ((articulo.contiene*(articulo.cantidad*multiplicador)) * articulo.tasaIEPS);
            }
            

            unitarioIepsSinIVA = unitarioIepsSinIVA / articulo.cantidad / multiplicador;
            //unitarioSinImpuesto = unitarioIepsSinIVA / articulo.cantidad / multiplicador;

            iva = (unitarioIepsSinIVA * (articulo.tasaIVA / 100));
            //iva = (unitarioIepsSinIVA * (articulo.tasaIVA / 100));
            
            if (!articulo.cuota)
            {
                ieps = (unitarioSinImpuesto * (articulo.tasaIEPS / 100));
            }
            else
            {
                ieps = ((articulo.tasaIEPS * (articulo.contiene*(articulo.cantidad*multiplicador))));
            }

            decimal baseArticulo = 0;
            if (!articulo.cuota)
            {
                baseArticulo = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));
            }
            else
            {
                baseArticulo = importeArticulo + ((articulo.contiene*(articulo.cantidad*multiplicador)) * articulo.tasaIEPS);
            }
            importeArticulo = baseArticulo + (baseArticulo * (articulo.tasaIVA / 100));
            //importeArticulo = importeArticulo + (importeArticulo * (articulo.tasaIVA / 100)) + (importeArticulo * (articulo.tasaIEPS / 100));
            // importeArticulo = (importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100)))* (1+(articulo.tasaIVA / 100));
            unitario = importeArticulo / articulo.cantidad / multiplicador;

            //articulo.precioUnitarioVenta = Math.Truncate(unitario*100)/100;
            articulo.precioUnitarioVenta = /*Math.Round(*/unitario/*,2)*/;


            double Pre = Convert.ToDouble(articulo.precioUnitarioVenta);
            double nCifra = Convert.ToDouble(articulo.precioUnitarioVenta);
            double nEntero = Math.Truncate(nCifra);
            double nDifEnt = nCifra - nEntero;
            double nNumDec = 0;
            if (nDifEnt < 0)
            {
                nEntero = nEntero - 1;
                nDifEnt = nCifra - nEntero;
            }
            if (nEntero <= 15)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
                if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
                if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
                if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
                if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
                if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
                if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
                if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
                if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.90;
            }
            else if (nEntero > 15 && nEntero <= 100)
            {
                if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
                if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
                if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
                if (nDifEnt > 0.97 & nDifEnt < 0.999999999) nNumDec = 0.98;
            }
            else
            {
                if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.98;
            }

            articulo.precioUnitarioVenta=Convert.ToDecimal( nEntero + nNumDec);

            decimal precioSinImpuestos = 0, valorIeps = 0,valorIva=0;


            if (!articulo.cuota)
            {
                QuitarImpuestos(articulo.precioUnitarioVenta, articulo.tasaIVA / 100, articulo.tasaIEPS / 100, out  precioSinImpuestos, out  valorIeps, out  valorIva);
            }
            else
            {
                QuitarImpuestosCuota(articulo.precioUnitarioVenta, articulo.tasaIVA / 100, articulo.tasaIEPS,articulo.contiene*articulo.cantidad,multiplicador, out precioSinImpuestos, out valorIeps, out valorIva);
            }



            //Calcular precio sin ieps


            //calcular precio sin iva




             articulo.precioUnitarioSinImpuestosVenta = precioSinImpuestos;
            articulo.importeVenta = articulo.precioUnitarioVenta * articulo.cantidad;
            articulo.ivaCalculadoVenta = valorIva;
            articulo.iepsCalculadoVenta = valorIeps;


            articulo.precioUnitario = articulo.precioUnitarioVenta * multiplicador;
            articulo.precioUnitarioSinImpuestos = articulo.precioUnitarioSinImpuestosVenta * multiplicador;
            articulo.precioUnitarioSinImpuestosSinProrrateo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * multiplicador;
            articulo.importe = articulo.importeVenta * multiplicador;
            articulo.ivaCalculado = articulo.ivaCalculadoVenta * multiplicador;
            if(!articulo.cuota)
            articulo.iepsCalculado = articulo.iepsCalculadoVenta * multiplicador;
            else
                articulo.iepsCalculado = articulo.iepsCalculadoVenta;

            articulo.precioUnitarioUI = manejoRedondeo(articulo.precioUnitario, tipoRedondeo);

            //double Pre = Convert.ToDouble(articulo.precioUnitarioUI);
            //double nCifra = Convert.ToDouble(articulo.precioUnitarioUI);
            //double nEntero = Math.Truncate(nCifra);
            //double nDifEnt = nCifra - nEntero;
            //double nNumDec = 0;
            //if (nDifEnt < 0)
            //{
            //    nEntero = nEntero - 1;
            //    nDifEnt = nCifra - nEntero;
            //}
            //if (nEntero <= 15)
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt <= 0.1499999) nNumDec = 0.10;
            //    if (nDifEnt > 0.1499999 && nDifEnt <= 0.2499999) nNumDec = 0.20;
            //    if (nDifEnt > 0.2499999 && nDifEnt <= 0.3499999) nNumDec = 0.30;
            //    if (nDifEnt > 0.3499999 && nDifEnt <= 0.4499999) nNumDec = 0.40;
            //    if (nDifEnt > 0.4499999 && nDifEnt <= 0.5499999) nNumDec = 0.50;
            //    if (nDifEnt > 0.5499999 && nDifEnt <= 0.6499999) nNumDec = 0.60;
            //    if (nDifEnt > 0.6499999 && nDifEnt <= 0.7499999) nNumDec = 0.70;
            //    if (nDifEnt > 0.7499999 && nDifEnt <= 0.8499999) nNumDec = 0.80;
            //    if (nDifEnt > 0.8499999 && nDifEnt < 1) nNumDec = 0.90;
            //}
            //else if (nEntero > 15 && nEntero <= 100)
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt <= 0.5099999) nNumDec = 0.50;
            //    if (nDifEnt > 0.5099999 && nDifEnt <= 0.9099999) nNumDec = 0.90;
            //    if (nDifEnt > 0.9099999 && nDifEnt < 1.0) nNumDec = 1;
            //    if (nDifEnt > 0.97 & nDifEnt < 0.999999999) nNumDec = 0.98;
            //}
            //else
            //{
            //    if (nDifEnt > 0.0499999 && nDifEnt < 1.0) nNumDec = 0.98;
            //}

            //articulo.precioUnitarioUI=Convert.ToDecimal( nEntero + nNumDec);

            //articulo.importe = articulo.precioUnitarioUI * multiplicador;


            articulo.importeUI = manejoRedondeo(articulo.importe, tipoRedondeo);






            articulo.precioSugerido = articulo.precioUnitario * (1 + (articulo.margenPrecioSugerido / 100));
        }

        private static void QuitarImpuestosCuota(decimal precioFinal, decimal tasaIva, decimal tasaIeps, decimal contiene,decimal multiplicador ,out decimal precioSinImpuestos, out decimal valorIeps, out decimal valorIva)
        {
            // Primero, calculamos el precio sin impuestos usando las tasas.
            decimal precioSinIva = precioFinal / (1 + tasaIva);

            // 2. Calcular IEPS (valor fijo)
            valorIeps = tasaIeps * (contiene * multiplicador);

            // 3. Precio neto (sin IVA ni IEPS)
            precioSinImpuestos = precioSinIva - valorIeps;

            // 4. Valor IVA (sobre el precio sin IVA)
            valorIva = precioSinIva * tasaIva;
        }

        public static void QuitarImpuestos(decimal precioFinal, decimal tasaIva, decimal tasaIeps,
                                       out decimal precioSinImpuestos, out decimal valorIeps, out decimal valorIva)
        {
            // Primero, calculamos el precio sin impuestos usando las tasas.
            // La fórmula inversa de aplicar IEPS e IVA es: precioSinImpuestos = precioFinal / ((1 + tasaIeps) * (1 + tasaIva))

            precioSinImpuestos = precioFinal / ((1 + tasaIeps) * (1 + tasaIva));

            // Calculamos el valor de IEPS sobre el precio sin impuestos
            valorIeps = precioSinImpuestos * tasaIeps;

            // Calculamos el valor de IVA sobre el precio sin impuestos + IEPS
            valorIva = (precioSinImpuestos + valorIeps) * tasaIva;
        }



        public static void calcularPreciosMayoreoReimpresion(ArticuloPuntoVenta articulo, bool esAUnidadCompra, string tipoRedondeo, decimal comision = 0)
        {
            decimal importeArticulo, comisionArticulo, unitarioSinImpuesto = 0, unitario, baseArticulo;
            decimal iva = 0, ieps = 0;
            decimal multiplicador = 1;
            if (esAUnidadCompra)
                multiplicador = articulo.relacionVenta;

            comisionArticulo = comision;

            //importeArticulo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * articulo.cantidad;
            //importeArticulo = Math.Truncate(articulo.precioUnitarioSinImpuestosSinProrrateoVenta * articulo.cantidad*100)/100;
            importeArticulo = Math.Round(articulo.precioUnitarioSinImpuestosSinProrrateoVenta * articulo.cantidad, 3);
            comisionArticulo = (comisionArticulo / (1 + ((articulo.tasaIVA / 100) + (articulo.tasaIEPS / 100))));
            importeArticulo += comisionArticulo;
            unitarioSinImpuesto = importeArticulo / articulo.cantidad / multiplicador;

            if (!articulo.cuota)
            {
                ieps = (unitarioSinImpuesto * (articulo.tasaIEPS / 100));
            }
            else
            {
                ieps = ((articulo.tasaIEPS * (articulo.contiene * (articulo.cantidad * multiplicador))));
            }


            //ieps = (unitarioSinImpuesto * (articulo.tasaIEPS / 100));


            iva = ((unitarioSinImpuesto + ieps) * (articulo.tasaIVA / 100));

            //baseArticulo = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));

            if (!articulo.cuota)
            {
                baseArticulo = importeArticulo + (importeArticulo * (articulo.tasaIEPS / 100));
            }
            else
            {
                baseArticulo = importeArticulo + ((articulo.contiene * (articulo.cantidad * multiplicador)) * articulo.tasaIEPS);
            }

            importeArticulo = baseArticulo + (baseArticulo * (articulo.tasaIVA / 100));
            unitario = importeArticulo / articulo.cantidad / multiplicador;

            articulo.precioUnitarioVenta = unitario;
            articulo.precioUnitarioSinImpuestosVenta = unitarioSinImpuesto;
            articulo.importeVenta = articulo.precioUnitarioVenta * articulo.cantidad;
            articulo.ivaCalculadoVenta = iva;
            articulo.iepsCalculadoVenta = ieps;


            articulo.precioUnitario = articulo.precioUnitarioVenta * multiplicador;
            articulo.precioUnitarioSinImpuestos = articulo.precioUnitarioSinImpuestosVenta * multiplicador;
            articulo.precioUnitarioSinImpuestosSinProrrateo = articulo.precioUnitarioSinImpuestosSinProrrateoVenta * multiplicador;
            articulo.importe = articulo.importeVenta * multiplicador;
            articulo.ivaCalculado = articulo.ivaCalculadoVenta * multiplicador;
            articulo.iepsCalculado = articulo.iepsCalculadoVenta;

            articulo.precioUnitarioUI = manejoRedondeo(articulo.precioUnitario, tipoRedondeo);
            articulo.importeUI = manejoRedondeo(articulo.importe, tipoRedondeo);


            articulo.precioSugerido = articulo.precioUnitario * (1 + (articulo.margenPrecioSugerido / 100));
        }
        public static decimal manejoRedondeo(decimal cantidad, string tipoRedondeo) { 
            switch(tipoRedondeo){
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
