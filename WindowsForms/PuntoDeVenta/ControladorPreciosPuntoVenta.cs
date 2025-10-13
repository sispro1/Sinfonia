using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.Articulo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorPreciosPuntoVenta
    {
        EsquemaTipoVenta movimiento;
        IArticuloInfoGeneralABC iAIG;
        IArticuloPrecioABC iAP;
        IUnidadesDeMedida iUM;
        IArticuloAdicionalesABC iAA;
        DataGridView DGVNombreDeProducto;
        GroupBox gpNombreProducto;
        Label lbPrecioVenta;
        Label lbPrecioSugerido;
        Label lbRelacion;
        List<int> listaArticulosCostoClientes;

        IVariablesConfiguracion iVC;
        const string VARIABLE_DECIMALES = "TIPO_RECORTE_2_DECIMALES_PV";
        string tipoRedondeo = "redondear";

        public ControladorPreciosPuntoVenta(IArticuloInfoGeneralABC _iAIG, IArticuloPrecioABC _iAP, IUnidadesDeMedida _iUM, DataGridView _DGVNombreDeProducto, GroupBox _gpNombreProducto,EsquemaTipoVenta _movimiento, Label _lbPrecioSugerido, Label _lbPrecioVenta, IArticuloAdicionalesABC _iAA, Label lbRelacion, IVariablesConfiguracion _iVC, List<int> _listaArticulosCostoClientes) {
            this.iAA = _iAA;
            this.lbPrecioSugerido = _lbPrecioSugerido;
            this.lbPrecioVenta = _lbPrecioVenta;
            this.iAIG = _iAIG;
            this.iAP = _iAP;
            this.iUM = _iUM;
            this.DGVNombreDeProducto = _DGVNombreDeProducto;
            this.gpNombreProducto = _gpNombreProducto;
            this.movimiento = _movimiento;
            this.lbRelacion = lbRelacion;
            this.iVC = _iVC;
            this.listaArticulosCostoClientes = _listaArticulosCostoClientes;

            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);
            if (res.isSuccess())
            {
                tipoRedondeo = res.getResult().valor;
            }
            else {
                tipoRedondeo = "redondear";
            }
        }
        /// <summary>
        /// Muestra en pantalla los niveles de precios encontrados del artículo seleccionado en el grid o buscado en los campos del PV
        /// </summary>
        /// <param name="art"></param>
        public void cargarPrecios(Core.Modelos.Articulo art) {

            Result<List<ArticuloPrecio>> resAP = null;

            int contador = (from ac in listaArticulosCostoClientes
                            where ac == art.idArticulo
                            select ac).Count();

            bool existeArticulo = contador > 0 ? true : false;


            if (!VariablesGlobales.activo )
            {

                resAP = iAP.consultaPrecioPorArticulo(art.idArticulo);
            }
            else
            {
                if(VariablesGlobales.idClienteCRM == 0 && existeArticulo)
                    resAP = iAP.consultaPrecioPorArticuloNoCliente(art.idArticulo);
                else
                resAP = iAP.consultaPrecioPorArticulo(art.idArticulo);
            }
            Result<UnidadDeMedida> resUni = iUM.consultarPorId(art.idUnidadCompra);
            String unidad = "";

           


            if (resAP.isSuccess())
            {

               



                gpNombreProducto.Text = art.descSuper.Length > 30 ? art.descSuper.Substring(0,30) + "..." : art.descSuper;
                List<ArticuloPrecio> lstArtPrecios = resAP.getResult();
                
                if (VariablesGlobales.idClienteCRM == 0 && (VariablesGlobales.costoclientes && existeArticulo))
                {
                    List<ArticuloPrecio> lstAuxiliar = obtenerListaPreciosNoCliente(resAP.getResult());
                    lstArtPrecios = lstAuxiliar;

                    //foreach (ArticuloPrecio item in lstArtPrecios)
                    //{
                    //    item.precioVenta= (decimal)Ajusta(Convert.ToDouble(item.precioVenta));
                    //}
                }
                if (EsquemaTipoVenta.VentaMayoreo == movimiento || EsquemaTipoVenta.Cotizacion == movimiento)
                {
                    List<ArticuloPrecio> lstArtPreciosVenta = RNArticuloInfoGeneral.convertirAVenta(lstArtPrecios, art, tipoRedondeo);
                    DGVNombreDeProducto.DataSource = lstArtPreciosVenta;
                    //unidad = unidadCompra.descripcion;
                }
                else
                {
                    List<ArticuloPrecio> lstArtPreciosVenta = RNArticuloInfoGeneral.preciosConImpuestos(lstArtPrecios, art, tipoRedondeo);

                    if (VariablesGlobales.idClienteCRM == 0 && (VariablesGlobales.costoclientes && existeArticulo))
                    {
                        foreach (ArticuloPrecio item in lstArtPreciosVenta)
                        {
                            item.precioVenta = (decimal)Ajusta(Convert.ToDouble(item.precioVenta));
                        }

                    }
                        DGVNombreDeProducto.DataSource = lstArtPreciosVenta;
                    //unidad = unidadVenta.descripcion;
                }
                if(DGVNombreDeProducto.Columns["rango"] == null){
                    DGVNombreDeProducto.Columns.Add("rango", "Cantidad");
                }
                
                DGVNombreDeProducto.Columns["idArticuloPrecio"].Visible = false;
                DGVNombreDeProducto.Columns["idArticulo"].Visible = false;
                DGVNombreDeProducto.Columns["noOrden"].Visible = false;
                DGVNombreDeProducto.Columns["margenUtilidad"].Visible = false;
                DGVNombreDeProducto.Columns["rango"].FillWeight = 1;
                DGVNombreDeProducto.Columns["rango"].DisplayIndex = 1;
                DGVNombreDeProducto.Columns["cantidad"].Visible = false;

                DGVNombreDeProducto.Columns["precioVenta"].HeaderText = "Precio Venta";
                DGVNombreDeProducto.Columns["precioVenta"].FillWeight = 1;
                DGVNombreDeProducto.Columns["precioVenta"].DisplayIndex = 2;
                DGVNombreDeProducto.Columns["precioVenta"].DefaultCellStyle.Format = "$ 0.00";
                DGVNombreDeProducto.Columns["precioVenta"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                DGVNombreDeProducto.Columns["utilidad"].Visible = false;
                DGVNombreDeProducto.Columns["fechaModificacion"].Visible = false;
                DGVNombreDeProducto.Columns["fechaAlta"].Visible = false;
                prepararRangos();

                cargarRelacion(art);
            }
            else
            {
                if (resAP.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    DGVNombreDeProducto.DataSource = null;
                }
                else
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private double Ajusta(double Precio)
        {
            double Pre = Precio;
            double nCifra = Convert.ToDouble(Precio);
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
            return nEntero + nNumDec;
        }

        private List<ArticuloPrecio> obtenerListaPreciosNoCliente(List<ArticuloPrecio> articuloPrecios)
        {
            List<ArticuloPrecio> result=new List<ArticuloPrecio>();



            List<ArticuloPrecio> aux= (from con in articuloPrecios
                                       where con.noOrden <= 3
                                       select con).ToList();


            

            ArticuloPrecio a1 =(from art in aux
                               where art.noOrden==1
                               select art).FirstOrDefault();


            ArticuloPrecio a2 = (from art in aux
                                 where art.noOrden == 2
                                 select art).FirstOrDefault();

            

            ArticuloPrecio a3 = (from art in aux
                                 where art.noOrden == 3
                                 select art).FirstOrDefault();

            Decimal NPrecio3 = (from art in aux
                                where art.noOrden == 1
                                select art.precioVenta).FirstOrDefault();

            Decimal NPrecio2 = a2.precioVenta - a3.precioVenta + NPrecio3;

            Decimal NPrecio1 = a1.precioVenta - a2.precioVenta + NPrecio2;




            a1.precioVenta = NPrecio1; 
            a2.precioVenta= NPrecio2;
            a3.precioVenta= NPrecio3;

            result.Add(a1);
            result.Add(a2);
            result.Add(a3);
            //ArticuloPrecio a2 = (from art in aux
            //                     where art.noOrden == 2
            //                     select art).FirstOrDefault();

            //ArticuloPrecio contador = (from con in articuloPrecios
            //                           where con.claveArticulo == art.claveArticulo && con.cantidad >= art.cantidadArticulo
            //                select con).Count();


            VariablesGlobales.sinCliente = true;


            return result;
        }


        private List<ArticuloPrecio> obtenerListaPreciosNoClienteNuevo(List<ArticuloPrecio> articuloPrecios)
        {
            List<ArticuloPrecio> result = new List<ArticuloPrecio>();



            List<ArticuloPrecio> aux = (from con in articuloPrecios
                                        where con.noOrden <= 3
                                        select con).ToList();




            ArticuloPrecio a1 = (from art in aux
                                 where art.noOrden == 1
                                 select art).FirstOrDefault();


            ArticuloPrecio a2 = (from art in aux
                                 where art.noOrden == 2
                                 select art).FirstOrDefault();



            ArticuloPrecio a3 = (from art in aux
                                 where art.noOrden == 3
                                 select art).FirstOrDefault();

            Decimal NPrecio3 = (from art in aux
                                where art.noOrden == 1
                                select art.precioVenta).FirstOrDefault();

            Decimal NPrecio2 = a2.precioVenta - a3.precioVenta + NPrecio3;

            Decimal NPrecio1 = a1.precioVenta - a2.precioVenta + NPrecio2;




            a1.precioVenta = NPrecio1;
            a2.precioVenta = NPrecio2;
            a3.precioVenta = NPrecio3;

            result.Add(a1);
            result.Add(a2);
            result.Add(a3);
            //ArticuloPrecio a2 = (from art in aux
            //                     where art.noOrden == 2
            //                     select art).FirstOrDefault();

            //ArticuloPrecio contador = (from con in articuloPrecios
            //                           where con.claveArticulo == art.claveArticulo && con.cantidad >= art.cantidadArticulo
            //                select con).Count();


            VariablesGlobales.sinCliente = true;


            return result;
        }

        private void cargarRelacion(Core.Modelos.Articulo art)
        {
            String unidadCompra = "";
            String unidadVenta = "";
            Result<UnidadDeMedida> res = iUM.consultarPorId(art.idUnidadCompra);

            if (res.isSuccess())
            {
                unidadCompra = res.getResult().descripcion;
                res = iUM.consultarPorId(art.idUnidadVenta);
                if (res.isSuccess())
                {
                    unidadVenta = res.getResult().descripcion;
                    lbRelacion.Text = "Rel. C/V: " + art.relacionCompra.ToString("N") + " " + unidadCompra + "/" + art.relacionVenta.ToString("N") + " " + unidadVenta;
                }
            }
        }
        /// <summary>
        /// Limpia grid de los niveles de precios
        /// </summary>
        public void vaciarGrid() {
            DGVNombreDeProducto.DataSource = null;
            gpNombreProducto.Text = "Producto";

            lbRelacion.Text = "";
        }
        public void limpiarImportes()
        {
            lbPrecioVenta.Text = "--";
            lbPrecioSugerido.Text = "--";
        }


        public void prepararRangos()
        {
            foreach (DataGridViewRow item in DGVNombreDeProducto.Rows)
            {
                int index = item.Index;
                String cantidad = "";
                if (index == DGVNombreDeProducto.Rows.Count - 1)
                {
                    cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value).ToString("N") + " o más";
                    DGVNombreDeProducto.Rows[index].Cells["rango"].Value = cantidad;
                }
                else
                {
                    cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value).ToString("N") + " a " + (Convert.ToDecimal(DGVNombreDeProducto.Rows[index + 1].Cells["cantidad"].Value) - 1).ToString("N");
                    DGVNombreDeProducto.Rows[index].Cells["rango"].Value = cantidad;
                }

                if ((Convert.ToDecimal(item.Cells["idArticuloPrecio"].Value)) == 0)
                {
                    DGVNombreDeProducto.Rows[index].DefaultCellStyle.BackColor = System.Drawing.Color.GreenYellow;
                }
            }
        }


        /*public void prepararRangos()
        {
            foreach (DataGridViewRow item in DGVNombreDeProducto.Rows){
                int index = item.Index;
                String cantidad = "";
                bool indexSiguientePromocion = index == DGVNombreDeProducto.Rows.Count - 1;
                    if(Convert.ToDecimal(DGVNombreDeProducto.Rows[index].Cells["rango"].Value) == 0)
                {

                }

                if (index == DGVNombreDeProducto.Rows.Count - 1){
                    cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value).ToString("N") + " o más";
                    DGVNombreDeProducto.Rows[index].Cells["rango"].Value = cantidad;
                    if ((Convert.ToDecimal(item.Cells["idArticuloPrecio"].Value)) == 0)
                    {
                        DGVNombreDeProducto.Rows[index].DefaultCellStyle.BackColor = System.Drawing.Color.GreenYellow;
                        DGVNombreDeProducto.Rows[index].Cells["rango"].Value = "Precio Promocion";
                    }
                }else{

                    

                   // bool siguienteEsBanda = Convert.ToDecimal(DGVNombreDeProducto.Rows[index + 1].Cells["cantidad"].Value) == Convert.ToDecimal(DGVNombreDeProducto.Rows[index].Cells["cantidad"].Value) ? true : false;
                    //string rangoFinal = siguienteEsBanda ? (Convert.ToDecimal(DGVNombreDeProducto.Rows[index + 1].Cells["cantidad"].Value) + 1).ToString("N") : (Convert.ToDecimal(DGVNombreDeProducto.Rows[index + 1].Cells["cantidad"].Value) - 1).ToString("N");

                    cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value).ToString("N") + " a " + (Convert.ToDecimal(DGVNombreDeProducto.Rows[index + 1].Cells["cantidad"].Value) - 1).ToString("N");
                    DGVNombreDeProducto.Rows[index].Cells["rango"].Value = cantidad;
                    if ((Convert.ToDecimal(item.Cells["idArticuloPrecio"].Value)) == 0)
                    {
                        DGVNombreDeProducto.Rows[index].Cells["rango"].Value = DGVNombreDeProducto.Rows[index+1].Cells["rango"].Value;
                        DGVNombreDeProducto.Rows[index].DefaultCellStyle.BackColor = System.Drawing.Color.GreenYellow;
                    }
                    
                }


          

                
            }

            foreach (DataGridViewRow item2 in DGVNombreDeProducto.Rows)
            {
                int indexp = item2.Index;
                if ((Convert.ToDecimal(item2.Cells["idArticuloPrecio"].Value)) == 0)
                {
                    DGVNombreDeProducto.Rows[indexp].Cells["rango"].Value = DGVNombreDeProducto.Rows[indexp + 1].Cells["rango"].Value;
                    DGVNombreDeProducto.Rows[indexp].DefaultCellStyle.BackColor = System.Drawing.Color.GreenYellow;
                }

            }
        }*/
    }
}
