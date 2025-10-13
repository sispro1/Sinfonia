using Core.Auxiliares;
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

namespace GeneradorFormatos.MovimientosAlmacen
{
    public class PlantillaMovimiento
    {
        FormatoMovimientoAlmacen movimiento;
        IVariablesConfiguracion ivc;
        String title;
        int caracteres = 106;
        public PlantillaMovimiento(FormatoMovimientoAlmacen movimiento)
        {
            this.movimiento = movimiento;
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
                getTotalesSW(sw);
                getFooterSW(sw);
            }
        }

        public void getHeaderSW(StreamWriter sr)
        {
            FormatoTXT.write(sr, FormatoTXT.alinearTexto("", "center", caracteres));
            FormatoTXT.write(sr, FormatoTXT.alinearTexto("SUCURSAL: " + Sesion.usuario.sucursal, "center", caracteres));
            //Left
            List<String> left = new List<string>();


            //left.Add(FormatoTXT.createRenglonTXT("SUCURSAL: " + Sesion.usuario.sucursal, movimiento.bloqueA));
           
            left.Add( FormatoTXT.createRenglonTXT("Tipo : " + movimiento.tipo, movimiento.bloqueA));
            left.Add( FormatoTXT.createRenglonTXT((movimiento.transAlmacenes ? "Doc. Entrada" : "Documento") + " : " + movimiento.documento, movimiento.bloqueA));
            left.Add( FormatoTXT.createRenglonTXT((movimiento.transAlmacenes ? "Doc. Salida" : "Referencia") + " : " + movimiento.referencia, movimiento.bloqueA));
            left.Add( FormatoTXT.createRenglonTXT("Almacén : " + movimiento.almacen, !movimiento.transAlmacenes && movimiento.bloqueA));
            left.Add( FormatoTXT.createRenglonTXT("Cliente : " + movimiento.cliente, movimiento.bloqueC));
            left.Add( FormatoTXT.createRenglonTXT("Proveedor : " + movimiento.proveedor, movimiento.tieneProveedor));
            left.Add( FormatoTXT.createRenglonTXT("Dirección : " + movimiento.direccion, movimiento.bloqueB));
            left.Add( FormatoTXT.createRenglonTXT("Colonia : " + movimiento.colonia, movimiento.bloqueB));
            left.Add( FormatoTXT.createRenglonTXT("Ciudad : " + movimiento.ciudad, movimiento.tieneCiudad));
            left.Add( FormatoTXT.createRenglonTXT("C.Postal : " + movimiento.cpostal, movimiento.bloqueB));
            left.Add( FormatoTXT.createRenglonTXT("Vendedor : " + movimiento.vendedor, movimiento.bloqueC));
            left.Add( FormatoTXT.createRenglonTXT("Caja : " + movimiento.caja, movimiento.bloqueA));
            left.Add( FormatoTXT.createRenglonTXT("Cajero : " + movimiento.cajero, movimiento.bloqueA));

            left = left.Where(x => !string.IsNullOrEmpty(x)).ToList();
            

            //right 
            List<String> right = new List<String>();
            right.Add( FormatoTXT.createRenglonTXT("Fecha : " + DateTime.Now.ToString("dd-MM-yyyy HH:mm"), movimiento.bloqueA));
            right.Add( FormatoTXT.createRenglonTXT("Almacén origen : " + movimiento.almacenOrigen, movimiento.tieneAlmacenO));
            right.Add( FormatoTXT.createRenglonTXT("Almacén destino : " + movimiento.almacenDestino, movimiento.tieneAlmacenD));
            right.Add( FormatoTXT.createRenglonTXT("Sucursal origen : " + movimiento.tiendaOrigen, movimiento.tieneSucursalO));
            right.Add( FormatoTXT.createRenglonTXT("Sucursal destino : " + movimiento.tiendaDestino, movimiento.tieneSucursalD));
            right.Add( FormatoTXT.createRenglonTXT("Observaciones : ", movimiento.tieneObservaciones));

            right = right.Where(x => !string.IsNullOrEmpty(x)).ToList();

            if (movimiento.tieneObservaciones)
            {
                List<String> obs = new List<string>();
                obs = FormatoTXT.separarEnRenglones(movimiento.observaciones, caracteres / 2);
                right = right.Concat(obs).ToList();
            }

            FormatoTXT.writeRenglon(sr);
            FormatoTXT.writeRenglon(sr);
            FormatoTXT.write(sr, FormatoTXT.alinearTexto(title, "center", caracteres));
            FormatoTXT.writeRenglon(sr);
            FormatoTXT.writeRenglon(sr);

            int lines = right.Count > left.Count ? right.Count : left.Count;
            for (int i = 0; i < lines; i++)
            {
                string rightStr = right.Count >= i + 1 ? right[i] : "";
                string leftStr = left.Count >= i + 1 ? left[i] : "";
                FormatoTXT.write(sr, FormatoTXT.obtenerColumnas(new string[] { leftStr, rightStr }, "left", caracteres));
            }

            FormatoTXT.writeRenglon(sr);
        }

        public void getBodySW(StreamWriter sw)
        {
            String[] headers = { "CODIGO", "DESCRIPCIÓN", "CANTIDAD", "UNID", "COSTO", "IMPORTE" };
            float[] widths = { 15, 30, 15, 10, 15, 15 };

            FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(headers,"center",caracteres,widths));
            FormatoTXT.write(sw, FormatoTXT.line(caracteres));

            foreach (var item in movimiento.articulos)
            {
                String[] articulo = { item.claveArticulo, item.descripcionArticulo, item.cantidad.ToString("N"), item.descripcionUnidad, item.precio.ToString("N"), item.subTotal.ToString("N") };
                FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(articulo,"left",caracteres, widths));                
            }
        }

        private void getTotalesSW(StreamWriter sw)
        {
            List<String> left = new List<string>();
            List<String> right = new List<string>();

            float[] widths = { 60, 40 };
            
            left = left.Concat(FormatoTXT.separarEnRenglones(movimiento.total.toWords(), (caracteres / 2) - 1)).ToList();
            left.Add("Articulos : " + movimiento.articulos.Count);

            right.Add(FormatoTXT.line((int)(caracteres * (widths[1]/100))));
            right.Add("SUBTOTAL : $" + movimiento.subTotal);
            right.Add("DESCUENTO : $" + movimiento.descuento);
            right.Add("IEPS : $" + movimiento.ieps);
            right.Add("IVA : $" + movimiento.iva);
            right.Add("TOTAL : $" + movimiento.total);

            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);

            int lines = right.Count > left.Count ? right.Count : left.Count;
            for (int i = 0; i < lines; i++)
            {
                string rightStr = right.Count >= i + 1 ? right[i] : "";
                string leftStr = left.Count >= i + 1 ? left[i] : "";
                FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new string[] { leftStr, rightStr }, "left", caracteres, widths));
            }            
        }

        public void getFooterSW(StreamWriter sw)
        {
            int tamLine = (caracteres / 2) - 5;

            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new String[]{"Elaboró", "Supervisó"}, "center", caracteres));
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.writeRenglon(sw);
            FormatoTXT.write(sw, FormatoTXT.obtenerColumnas(new String[]{FormatoTXT.line(tamLine), FormatoTXT.line(tamLine)}, "center", caracteres ));
        }

    }
}
