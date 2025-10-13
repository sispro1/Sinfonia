using Core.Modelos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Repositorio.Configuraciones;
using System.IO;
using Core.Auxiliares;

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class PlantillaCompra
    {
        FormatoMovimientoAlmacen movimiento;
        Font font;
        IVariablesConfiguracion ivc;
        String title;
        int caracteres = 106;

        public PlantillaCompra(FormatoMovimientoAlmacen fma)
        {
            this.movimiento = fma;
            this.ivc = new DAOVariableConfiguracion();
            cargarInformacionBasica();
        }

        private void cargarInformacionBasica()
        {
            Result<VariableConfiguracion> res = ivc.obtenerVariableSN(Sesion.usuario.idSucursal, "TITULO_TICKET");

            if (res.isSuccess())
            {
                title = res.getResult().valor;
            }
            else
            {
                title = "ABARROTES CASA VARGAS S.A DE C.V";
            }
        }

        /// <summary>
        /// Plantilla Impresion del Movimiento de Compra
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento de almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        public void createTXT(String ruta)
        {
            FileInfo fi = new FileInfo(ruta);
            if (fi.Exists)
            {
                fi.Delete();
            }

            using (StreamWriter sw = fi.CreateText())
            {
                getHeaderSW(sw);
                getBodySW(sw);
                getFooterSW(sw);
            }
        }

        /// <summary>
        /// Elementos del header
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento de almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        private void getHeaderSW(StreamWriter sw)
        {
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw, FormatoTXT.alinearTexto(title, "center", caracteres));
            FormatoTXT.writeRenglon(sw);

            FormatoTXT.write(sw, FormatoTXT.alinearTexto("COMPROBANTE DE COMPRA", "center", caracteres));
            FormatoTXT.writeRenglon(sw);

            getHeader1SW(sw);
            getHeader2SW(sw);
        }

        /// <summary>
        /// Primera seccion de elementos del header
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento de almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        private void getHeader1SW(StreamWriter sw)
        {
            FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new string[] { movimiento.direccion, "RECEPCION DE COMPRA No. : " + movimiento.documento  }, "left", caracteres));
            FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new string[] { "Sucursal : ***" + movimiento.tiendaOrigen + "***" }, "left", caracteres));
            FormatoTXT.write(sw, FormatoTXT.line(caracteres));
            FormatoTXT.writeRenglon(sw);
        }

        /// <summary>
        /// Segunda seccion de elementos del header
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento de almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        private void getHeader2SW(StreamWriter sw)
        {
            List<String> left = new List<string>();
            List<String> right = new List<string>();

            left = left.Concat(FormatoTXT.separarEnRenglones("Proveedor : " + movimiento.proveedor, (caracteres / 2) - 1)).ToList();
            left.Add("Dirección : " + movimiento.direccion);
            left.Add("Ciudad : " + movimiento.ciudad);
            left.Add("R.F.C : " + movimiento.rfc);
            left.Add("Almacén : " + movimiento.almacen);

            right.Add("Clave : " + movimiento.claveProveedor);
            //right.Add("Fecha Compra : " + movimiento.fechaMovimiento.ToString("dd-MM-yyyy HH:mm"));
            right.Add("Fecha Compra : " + movimiento.fechaMovimiento.ToString("dd-MM-yyyy"));
            right.Add("Factura No. : " + movimiento.folioFactura);
            right.Add("Fecha Impresion : " + DateTime.Now.ToString("dd-MM-yyyy HH:mm"));

            int lines = right.Count > left.Count ? right.Count : left.Count;
            for (int i = 0; i < lines; i++)
            {
                string rightStr = right.Count >= i + 1 ? right[i] : "";
                string leftStr = left.Count >= i + 1 ? left[i] : "";
                FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new string[] { leftStr, rightStr }, "left", caracteres));
            }

            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw, FormatoTXT.line(caracteres));
            FormatoTXT.writeRenglon(sw);
        }

        /// <summary>
        /// Elemento del cuerpo de la plantilla
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento de almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        private void getBodySW(StreamWriter sw)
        {
            String[] headers = { "Cant.", "Clave", "Un", "Descripcion", "RV", "%e", "%v", "CtoUn", "Importe", "Ieps", "IVA", "CtoNeto", "PMay", "PSup", "" };
            int[] widths = {    7,         6,      3,       15,         6,   6,     6,     8,        10,        7,     7,       9,       7,      7,    1 };

            FormatoTXT.write(sw, FormatoTXT.obtenerColumnasChar(headers, "left", caracteres, widths));
            FormatoTXT.write(sw, FormatoTXT.line(caracteres));
            FormatoTXT.writeRenglon(sw);

            foreach (var item in movimiento.articulos)
            {
                FormatoCompra compra = new FormatoCompra(item);
                String[] articulo = { 
                                    item.cantidad.ToString("N"),                                    item.claveArticulo,                                    item.descripcionUnidad,                                    item.descripcionArticulo,                                    item.relacionVenta.ToString("N"),                                    item.tasaIeps.ToString("N"),                                    item.tasaIVA.ToString("N"),                                    item.precio.ToString("N"),                                    item.subTotal.ToString("N"),                                    item.ieps.ToString("N"),                                    item.iva.ToString("N"),                                    compra.CostoNeto.ToString("N"),                                    item.precioMayoreo.ToString("N"),                                    item.precioSuper.ToString("N"),                                    compra.valido
                                    };                

                FormatoTXT.write(sw, FormatoTXT.obtenerColumnasChar(articulo, "left", caracteres, widths));
            }

            FormatoTXT.writeRenglon(sw);
        }

        /// <summary>
        /// Elementos del pie de pagina de la plantilla
        /// </summary>
        /// <param name="movimiento">Modelo del movimiento del almacen</param>
        /// <param name="font">Fuente de texto</param>
        /// <returns></returns>
        private void getFooterSW(StreamWriter sw)
        {
            Decimal totalArticulos = movimiento.articulos.Sum(item => item.cantidad);
            Decimal subtotal1 = movimiento.subTotal - movimiento.descuento;
            Decimal subtotal2 = subtotal1 + movimiento.ieps;
            List<String> left = new List<string>();
            List<String> right = new List<string>();
            float[] widths = { 60, 40 };

            left = left.Concat(FormatoTXT.separarEnRenglones(movimiento.total.toWords(),(caracteres/2) - 1)).ToList();
            left.Add("Total de Articulos : " + totalArticulos.ToString("N"));
            left = left.Concat(FormatoTXT.separarEnRenglones("Observaciones : " + movimiento.observaciones, (caracteres / 2) - 1)).ToList();

            right.Add(FormatoTXT.line((int)(caracteres * (widths[1]/100))));
            right.Add("IMPORTE : $ " + movimiento.subTotal);
            right.Add("DESCUENTO : $ " + movimiento.descuento);
            right.Add("SUBTOTAL1 : $ " + subtotal1);
            right.Add("IMP. IEPS : $ " + movimiento.ieps);
            right.Add("SUBTOTAL2 : $ " + subtotal2);
            right.Add("IMP. IVA : $ " + movimiento.iva);
            right.Add("TOTAL : $ " + movimiento.total);

            int lines = right.Count > left.Count ? right.Count : left.Count;
            for (int i = 0; i < lines; i++)
            {
                string rightStr = right.Count >= i + 1 ? right[i] : "";
                string leftStr = left.Count >= i + 1 ? left[i] : "";
                FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new string[] { leftStr, rightStr }, "left", caracteres, widths));
            }

            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw,FormatoTXT.alinearTexto("REVISO CAPTURA : ____________________________", "left", caracteres));

            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw, FormatoTXT.alinearTexto("FIRMA : ____________________________", "left", caracteres));

        }
    }
}
