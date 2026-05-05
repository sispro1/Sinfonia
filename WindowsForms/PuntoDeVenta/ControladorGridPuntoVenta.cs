using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Negocio.PuntoDeVenta;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorGridPuntoVenta
    {
        List<ArticuloPuntoVenta> listaVentaSuper;
        List<ArticuloPuntoVenta> listaVentaMayoreo;
        List<ArticuloPuntoVenta> listaPromociones;
        List<ArticuloPuntoVenta> listaCombos;
        List<ArticuloPuntoVenta> listaCombosDetalles;
        List<ArticuloPuntoVenta> listaEliminados;
        List<ArticuloPuntoVenta> idsArticulosSinPrecio = new List<ArticuloPuntoVenta>();

         List<Combo> listaCombosActivos = new List<Combo>();

        public delegate void delegadoCambioPrecios(int idArticulo, decimal precioUnitario, bool esPromocion);
        public event delegadoCambioPrecios filaCambiada;
        public delegate void delegadoArticuloPV(ArticuloPuntoVenta art);
        public event delegadoArticuloPV filaEnter;
        public delegate void delegadoVacio();
        public delegate void delegadoVieneProrrateo(bool vieneDeProrrateo);
        public event delegadoVieneProrrateo gridActualizado;
        public event delegadoVacio listaVentaModificada;
        public delegate void delegadoIdArticulo(int idArticulo);
        public event delegadoIdArticulo articuloEliminado;
        public event delegadoVacio gridLeaveFocus;

        DataGridView DGVVenta;
        TextBox tbCodigoArticulo;
        List<ArticuloAgrupadorCantidad> lsAPV= new List<ArticuloAgrupadorCantidad>();
        ControladorPrecios ctlP;
        EsquemaTipoVenta tipoVenta;
        IArticuloInfoGeneralABC iAIG;
        IVariablesConfiguracion iVC;

        decimal importe;
        const string VARIABLE_DECIMALES = "TIPO_RECORTE_2_DECIMALES_PV";
        string tipoRedondeo             = "redondear";

        Color colorBackPromocion               = Color.GreenYellow;
        Color colorLetrasPromocion             = SystemColors.WindowText;
        Color colorBackPromocionSeleccionado   = Color.OrangeRed;
        Color colorLetrasPromocionSeleccionado = Color.White;


        Color colorBackPromocionGana = Color.Orange;



        bool gridBloqueado = false;
        bool esEdicion     = false;

        //public ControladorGridPuntoVenta(EsquemaTipoVenta _movimiento, DataGridView _DGVVenta, decimal _importe, TextBox _tbCodigoArticulo, List<ArticuloPuntoVenta> _listaVentaSuper, List<ArticuloPuntoVenta> _listaVentaMayoreo, List<ArticuloPuntoVenta> _listaEliminados, ControladorPrecios _ctlP, List<ArticuloPuntoVenta> _listaPromociones, IVariablesConfiguracion _iVC)
        //{
        //    this.tbCodigoArticulo  = _tbCodigoArticulo;
        //    this.tipoVenta         = _movimiento;
        //    this.DGVVenta          = _DGVVenta;
        //    this.importe           = _importe;
        //    this.listaVentaSuper   = _listaVentaSuper;
        //    this.listaVentaMayoreo = _listaVentaMayoreo;
        //    this.listaEliminados   = _listaEliminados;
        //    this.listaPromociones  = _listaPromociones;
        //    this.ctlP              = _ctlP;
        //    this.iVC               = _iVC;

        //    DGVVenta.CurrentCellChanged += new System.EventHandler(DGVVentaCurrentCellChanged);
        //    DGVVenta.KeyDown            += new System.Windows.Forms.KeyEventHandler(this.DGVVenta_KeyDown);
        //    DGVVenta.LostFocus          += new System.EventHandler(gridLostFocus);

        //    crearEncabezadoTabla();
        //    formatoLetraGrid();

        //    Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);

        //    if (res.isSuccess())
        //    {
        //        tipoRedondeo = res.getResult().valor;
        //    }
        //    else
        //    {
        //        tipoRedondeo = "redondear";
        //    }
        //}


        public ControladorGridPuntoVenta(EsquemaTipoVenta _movimiento, DataGridView _DGVVenta, decimal _importe, TextBox _tbCodigoArticulo, List<ArticuloPuntoVenta> _listaVentaSuper, List<ArticuloPuntoVenta> _listaVentaMayoreo, List<ArticuloPuntoVenta> _listaEliminados, ControladorPrecios _ctlP, List<ArticuloPuntoVenta> _listaPromociones, IVariablesConfiguracion _iVC, List<ArticuloPuntoVenta> _listaCombos, List<ArticuloPuntoVenta> _listaCombosDetalles, List<Combo> _listacombosActivos)
        {
            this.tbCodigoArticulo = _tbCodigoArticulo;
            this.tipoVenta = _movimiento;
            this.DGVVenta = _DGVVenta;
            this.importe = _importe;
            this.listaVentaSuper = _listaVentaSuper;
            this.listaVentaMayoreo = _listaVentaMayoreo;
            this.listaEliminados = _listaEliminados;
            this.listaPromociones = _listaPromociones;
            this.ctlP = _ctlP;
            this.iVC = _iVC;
            this.listaCombos = _listaCombos;
            this.listaCombosActivos = _listacombosActivos;
            this.listaCombosDetalles = _listaCombosDetalles;


            DGVVenta.CurrentCellChanged += new System.EventHandler(DGVVentaCurrentCellChanged);
            DGVVenta.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGVVenta_KeyDown);
            DGVVenta.LostFocus += new System.EventHandler(gridLostFocus);

            crearEncabezadoTabla();
            formatoLetraGrid();

            Result<VariableConfiguracion> res = iVC.obtenerVariableSN(Sesion.usuario.idSucursal, VARIABLE_DECIMALES);

            if (res.isSuccess())
            {
                tipoRedondeo = res.getResult().valor;
            }
            else
            {
                tipoRedondeo = "redondear";
            }
        }

        private void DGVVenta_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!gridBloqueado)
                {
                    if (DGVVenta.CurrentRow != null)
                    {
                        if (!Convert.ToBoolean(DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.ES_PROMOCION].Value.ToString()))
                        {
                            if (e.KeyCode == Keys.Delete)
                            {
                                eliminarDelGrid();
                            }

                            if (e.KeyCode == Keys.Enter)
                            {
                                int index = DGVVenta.CurrentRow.Index;
                                DGVVenta.Rows[index].Selected = true;
                                e.Handled = true;

                                mandarArticulo();
                            }
                        }
                    }
                }

                if (e.Control && e.KeyCode == Keys.A)
                {
                    e.SuppressKeyPress = true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error de KeyDown", "Error Controlador Grid Punto De Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void crearEncabezadoTabla()
        {
            DGVVenta.Columns.Add("clave", "CLAVE");
            DGVVenta.Columns.Add("producto", "NOMBRE");
            DGVVenta.Columns.Add("unidad", "UD");
            DGVVenta.Columns.Add("cantidad", "CT");
            DGVVenta.Columns.Add("idUnidad", "id Unidad");
            DGVVenta.Columns.Add("unitario", "PRECIO");
            DGVVenta.Columns.Add("importe", "IMPORTE");
            DGVVenta.Columns.Add("agrupador", "AGRUPADOR");
            DGVVenta.Columns.Add("idArticulo", "ID");
            DGVVenta.Columns.Add("esPromocion", "ES PROMOCION");
            DGVVenta.Columns.Add("idCotizacion", "COTIZACION");
            DGVVenta.Columns.Add("tasaIVA", "TASAIVA");
            DGVVenta.Columns.Add("tasaIEPS", "TASAIEPS");
            DGVVenta.Columns.Add("folioReceta", "FOLIORECETA");
            DGVVenta.Columns.Add("precioSinImpuestos", "PRECIOSINIMPUESTOS");
            DGVVenta.Columns.Add("super", "SUPER");

            DGVVenta.Columns["idArticulo"].Visible = false;
            DGVVenta.Columns["idUnidad"].Visible = false;
            DGVVenta.Columns["clave"].FillWeight = 4;
            DGVVenta.Columns["producto"].FillWeight = 10;
            DGVVenta.Columns["cantidad"].FillWeight = 3;
            DGVVenta.Columns["unidad"].FillWeight = 2;
            DGVVenta.Columns["idUnidad"].Visible = false;
            DGVVenta.Columns["unitario"].FillWeight = 6;
            DGVVenta.Columns["importe"].FillWeight = 8;
            DGVVenta.Columns["agrupador"].Visible = false;
            DGVVenta.Columns["esPromocion"].Visible = false;
            DGVVenta.Columns["idCotizacion"].Visible = false;
            DGVVenta.Columns["tasaIVA"].Visible = false;
            DGVVenta.Columns["tasaIEPS"].Visible = false;
            DGVVenta.Columns["folioReceta"].Visible = false;
            DGVVenta.Columns["unitario"].DefaultCellStyle.Format = "C2";
            DGVVenta.Columns["importe"].DefaultCellStyle.Format = "C2";
            DGVVenta.Columns["precioSinImpuestos"].Visible = false;
            DGVVenta.Columns["super"].Visible = false;
            
        }

        public void actualizarGridPorProrrateo()
        {
            DGVVenta.Rows.Clear();
            List<ArticuloPuntoVenta> listaParaActualizar;
            List<ArticuloPuntoVenta> idsArticulosSinPrecio = new List<ArticuloPuntoVenta>();

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                listaParaActualizar = listaVentaSuper;
            }
            else
            {
                listaParaActualizar = listaVentaMayoreo;
            }
                
            foreach (ArticuloPuntoVenta a in listaParaActualizar)
            {
                if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                {
                    agregarArticuloAGrid(a,true);
                }
                else
                {
                    agregarArticuloAGrid(a,false);
                }
            }

            foreach (ArticuloPuntoVenta a in idsArticulosSinPrecio)
            {
                listaParaActualizar.Remove(a);
            }

            foreach (ArticuloPuntoVenta a in listaPromociones)
            {
                agregarArticuloAGrid(a,false);
            }

            foreach (ArticuloPuntoVenta a in listaCombos)
            {
                agregarArticuloAGrid(a,false);
            }

            actualizarColoresPromociones();

            if (DGVVenta.Rows.Count > 0)
            {
                gridActualizado(true);
                gridLostFocus(null, null);
            }
        }

        public void actualizarPreciosLista(List<ArticuloPuntoVenta> lista, bool esMayoreo)
        {

            VariablesGlobales.total = 0;
            VariablesGlobales.cotizaSinCliente = false;
            decimal total = 0;
            idsArticulosSinPrecio = new List<ArticuloPuntoVenta>();
            decimal ivaCalculado  = 0;
            decimal iepsCalculado = 0;

            List<ArticuloPuntoVenta> lstAux;

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                lstAux = listaVentaMayoreo;
            }
            else
            {
                lstAux = listaVentaSuper;
            }

            VariablesGlobales.totalAhorrado = 0;

            VariablesGlobales.totalAhorradoMensaje = 0;

            foreach (ArticuloPuntoVenta a in lista)
            {

                bool esConDescuento = false;

                ArticuloPuntoVenta b = new ArticuloPuntoVenta(a);

                ArticuloPuntoVenta c = new ArticuloPuntoVenta(a);
                // cambiar precio para recarga
                decimal precio = 0;
                decimal precioReal = 0;
                decimal precioSinImpuestos = 0;

                if (a.esRecarga)
                {
                    precio             = a.precioUnitario;
                    precioSinImpuestos = a.precioUnitarioSinImpuestos;
                }
                else
                {
                    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                    decimal cantidadArticulo = 0;
                    precio = ctlP.obtenerPrecioArticuloNuevo(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad(),true);

                    if (a.esServicio)
                    {
                        precio = a.importe;
                    }

                    if (VariablesGlobales.cotizaSinCliente && !a.esServicio)
                    {
                        precioReal = ctlP.obtenerPrecioArticulo2(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad());
                        b.precioUnitarioSinImpuestosSinProrrateoVenta = precioReal;
                       // RNPuntoDeVenta.calcularPrecios(b, esMayoreo, tipoRedondeo: tipoRedondeo);

                        RNPuntoDeVenta.calcularPrecios(b, esMayoreo, tipoRedondeo: tipoRedondeo);

                        //b.precioUnitarioUI = (decimal)Ajusta(Convert.ToDouble(b.precioUnitarioUI));

                        VariablesGlobales.total += b.importeUI;

                        
                    }

                    else if(VariablesGlobales.costoclientes)
                    {


                        precioReal = ctlP.obtenerPrecioArticulo3(c.idArticulo, cantidadArticulo, c.idUnidad, obtenerListaArticulosAgrupadorCantidad());
                        c.precioUnitarioSinImpuestosSinProrrateoVenta = precioReal;
                        // RNPuntoDeVenta.calcularPrecios(b, esMayoreo, tipoRedondeo: tipoRedondeo);

                        RNPuntoDeVenta.calcularPreciosSinCliente(c, esMayoreo, tipoRedondeo: tipoRedondeo);

                        //b.precioUnitarioUI = (decimal)Ajusta(Convert.ToDouble(b.precioUnitarioUI));

                        VariablesGlobales.totalAhorrado += c.importeUI;
                        if(precioReal>0)
                        esConDescuento = true;
                    }




                }

                if (precio != -1)
                {
                    if (a.esRecarga)
                    {
                        a.precioUnitarioSinImpuestosSinProrrateoVenta = precioSinImpuestos;
                    }
                    else
                    {
                        a.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                        
                    }

                    if (a.esServicio)
                    {
                        a.precioUnitario = a.precioUnitario;
                        a.precioUnitarioSinImpuestos = a.precioUnitarioSinImpuestos;
                        a.importe = a.importe;
                    }

                    if (VariablesGlobales.cotizaSinCliente && !a.esServicio)
                    {

                        RNPuntoDeVenta.calcularPreciosSinCliente(a, esMayoreo, tipoRedondeo: tipoRedondeo);

                        VariablesGlobales.totalAhorradoMensaje += a.importeUI - b.importeUI;

                    }
                    else
                    {
                        RNPuntoDeVenta.calcularPrecios(a, esMayoreo, tipoRedondeo: tipoRedondeo);

                        if (esConDescuento)
                        {                            
                            VariablesGlobales.totalAhorrado = VariablesGlobales.totalAhorrado - a.importeUI;
                        }
                        //else
                        //{
                        //    VariablesGlobales.totalAhorrado = VariablesGlobales.totalAhorrado + a.importeUI;
                        //}
                    }                        
                }
                else
                {
                    idsArticulosSinPrecio.Add(a);
                }
            }

            VariablesGlobales.listaArticulosGananana = ctlP.obtenerListaArticulosGananana();

            foreach (ArticuloPuntoVenta a in lstAux)
            {
                // cambiar precio para recarga
                decimal precio             = 0;
                decimal precioSinImpuestos = 0;

                if (a.esRecarga)
                {
                    precio             = a.precioUnitario;
                    precioSinImpuestos = a.precioUnitarioSinImpuestos;
                }
                else
                {
                    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                    decimal cantidadArticulo = 0;
                    precio = ctlP.obtenerPrecioArticuloNuevo(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad(),true);
                }

                if (precio != -1)
                {
                    a.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                    RNPuntoDeVenta.calcularPrecios(a, !esMayoreo, tipoRedondeo: tipoRedondeo);
                }
                else
                {
                    idsArticulosSinPrecio.Add(a);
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

        public void actualizarPreciosListaCombo(List<ArticuloPuntoVenta> lista, List<ArticuloPuntoVenta> listaDetalles, bool esMayoreo)
        {
            idsArticulosSinPrecio = new List<ArticuloPuntoVenta>();
            decimal ivaCalculado = 0;
            decimal iepsCalculado = 0;

            List<ArticuloPuntoVenta> lstAux;

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                lstAux = listaDetalles;
            }
            else
            {
                lstAux = listaDetalles;
            }

            foreach (ArticuloPuntoVenta a in lista)
            {
                // cambiar precio para recarga
                decimal precioCombo = 0;
                //decimal precioSinImpuestos = 0;



                Combo combo = (from con in listaCombosActivos
                                where con.claveCombo == a.claveArticulo
                                select con).FirstOrDefault();




                foreach (ArticuloPuntoVenta art in lstAux)
                {
                    // cambiar precio para recarga
                    decimal precio = 0;
                    decimal precioSinImpuestos = 0;


                    ArticulosCombo articuloCombo = (from cons in combo.ArtsCombo
                                                        where cons.claveArticulo == art.claveArticulo
                                                        select cons).FirstOrDefault();


                    if (articuloCombo != null)
                    {

                        precio = articuloCombo.precioArticulo / art.relacionVenta;

                        //if (a.esRecarga)
                        //{
                        //    precio = art.precioUnitario;
                        //    precioSinImpuestos = art.precioUnitarioSinImpuestos;
                        //}
                        //else
                        //{
                        //    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                        //    decimal cantidadArticulo = 0;
                        //precio = ctlP.obtenerPrecioArticulo(art.idArticulo, cantidadArticulo, art.idUnidad, obtenerListaArticulosAgrupadorCantidad());
                        //}

                        //if (precio != -1)
                        //{
                        art.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                        art.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                        RNPuntoDeVenta.calcularPrecios(art, !esMayoreo, tipoRedondeo: tipoRedondeo);
                    }
                    //}
                    //else
                    //{
                    //    idsArticulosSinPrecio.Add(art);
                    //}
                }


                precioCombo = combo.precioCombo;

               
                a.precioUnitarioSinImpuestosSinProrrateoVenta = precioCombo;
                a.precioUnitarioSinImpuestosSinProrrateoVenta = precioCombo;
                RNPuntoDeVenta.calcularPrecios(a, !esMayoreo, tipoRedondeo: tipoRedondeo);




                //if (a.esRecarga)
                //{
                //    precio = a.precioUnitario;
                //    precioSinImpuestos = a.precioUnitarioSinImpuestos;
                //}
                //else
                //{
                //    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                //    decimal cantidadArticulo = 0;
                //    precio = ctlP.obtenerPrecioArticulo(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad());
                //}

                //if (precio != -1)
                //{
                //    if (a.esRecarga)
                //    {
                //        a.precioUnitarioSinImpuestosSinProrrateoVenta = precioSinImpuestos;
                //    }
                //    else
                //    {
                //        a.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                //    }
                //    RNPuntoDeVenta.calcularPrecios(a, esMayoreo, tipoRedondeo: tipoRedondeo);
                //}
                //else
                //{
                //    idsArticulosSinPrecio.Add(a);
                //}




            }

            //foreach (ArticuloPuntoVenta a in lstAux)
            //{
            //    // cambiar precio para recarga
            //    decimal precio = 0;
            //    decimal precioSinImpuestos = 0;

            //    if (a.esRecarga)
            //    {
            //        precio = a.precioUnitario;
            //        precioSinImpuestos = a.precioUnitarioSinImpuestos;
            //    }
            //    else
            //    {
            //        //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
            //        decimal cantidadArticulo = 0;
            //        precio = ctlP.obtenerPrecioArticulo(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad());
            //    }

            //    if (precio != -1)
            //    {
            //        a.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
            //        RNPuntoDeVenta.calcularPrecios(a, !esMayoreo, tipoRedondeo: tipoRedondeo);
            //    }
            //    else
            //    {
            //        idsArticulosSinPrecio.Add(a);
            //    }
            //}
        }

        public void actualizarGrid()
        {
            DGVVenta.Rows.Clear();

            List<ArticuloPuntoVenta> listaParaActualizar;

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                listaParaActualizar = listaVentaSuper;
            }
            else
            {
                listaParaActualizar = listaVentaMayoreo;
            }

            foreach (ArticuloPuntoVenta a in listaParaActualizar)
            {
                if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                {
                    agregarArticuloAGrid(a,true);
                }
                else
                {
                    agregarArticuloAGrid(a,false);
                }
            }

            foreach(ArticuloPuntoVenta a in idsArticulosSinPrecio){
                listaParaActualizar.Remove(a);
            }

            foreach (ArticuloPuntoVenta a in listaPromociones)
            {
                agregarArticuloAGrid(a,false);
            }

            foreach (ArticuloPuntoVenta a in listaCombos)
            {
                agregarArticuloAGrid(a,false);
            }

            actualizarColoresPromociones();

            if (DGVVenta.Rows.Count > 0)
            {
                gridActualizado(false);
                gridLostFocus(null, null);
            }
        }

        //public void agregarAlGridPorScanner(string codigo) 
        //{
        //    Result<Core.Modelos.Articulo> resArt = iAIG.consultaPorClaveOCodigoBarras(codigo);
        //    if (resArt.isSuccess()) {
        //        Core.Modelos.Articulo art = resArt.getResult();
        //        ArticuloPuntoVenta apv = new ArticuloPuntoVenta(art.idArticulo, art.clave, art.descSuper, 1, art.)
        //    }
        //}

        private void agregarArticuloAGrid(ArticuloPuntoVenta artPVAct,bool esSuper)
        {
                //DGVVenta.Rows.Add(artPVAct.claveArticulo, artPVAct.nombreArticulo, artPVAct.unidad, artPVAct.cantidad.ToString("0.##"), artPVAct.idUnidad, decimal.Parse(artPVAct.precioUnitario.ToString("N2"), NumberStyles.Currency), decimal.Parse(artPVAct.importe.ToString("N2"), NumberStyles.Currency), artPVAct.idAgrupador, artPVAct.idArticulo, artPVAct.esPromocion, artPVAct.idCotizacion, artPVAct.tasaIVA, artPVAct.tasaIEPS, artPVAct.receta == null ? "" : artPVAct.receta.folio, artPVAct.precioUnitarioSinImpuestos);
            DGVVenta.Rows.Add(artPVAct.claveArticulo, artPVAct.nombreArticulo, artPVAct.unidad, artPVAct.cantidad.ToString("0.##"), artPVAct.idUnidad, artPVAct.precioUnitarioUI, artPVAct.importeUI, artPVAct.idAgrupador, artPVAct.idArticulo, artPVAct.esPromocion, artPVAct.idCotizacion, artPVAct.tasaIVA, artPVAct.tasaIEPS, artPVAct.receta == null ? "" : artPVAct.receta.folio, artPVAct.precioUnitarioSinImpuestos,esSuper);
        }

        public void eliminarDelGrid()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea eliminar el articulo " + DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.NOMBRE_ART].Value.ToString() + "?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dRes == DialogResult.Yes)
            {
                int idArt = Convert.ToInt32(DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.ID_ARTICULO].Value.ToString());
                if(idArt != 0)
                {
                    eliminarArticuloDeLista(idArt);
                }
                else
                {
                    string claveCombo = (DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.CODIGO_ART].Value.ToString());
                    eliminarArticuloDeListaCombo(claveCombo);
                }
                
            }
        }

        public void eliminarArticuloDeLista(int idArt)
        {
            ArticuloPuntoVenta artPV = null;
            List<ArticuloPuntoVenta> lArtPVAux = new List<ArticuloPuntoVenta>();
            List<ArticuloPuntoVenta> lArtPVAuxM = new List<ArticuloPuntoVenta>();

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                for (int i = 0; i < listaVentaSuper.Count; i++)
                {
                    if (listaVentaSuper[i].idArticulo == idArt)
                    {
                        artPV = listaVentaSuper[i];
                        lArtPVAux.Add(artPV);
                    }
                }

                listaVentaSuper.Remove(artPV);

                

                foreach (ArticuloPuntoVenta a in lArtPVAux)
                {

                    listaEliminados.Insert(0, a);
                    listaVentaSuper.Remove(a);
                }
            }
            else
            {
                for (int i = 0; i < listaVentaMayoreo.Count; i++)
                {
                    if (listaVentaMayoreo[i].idArticulo == idArt)
                    {
                        artPV = listaVentaMayoreo[i];
                        lArtPVAuxM.Add(artPV);
                    }
                }

                listaVentaMayoreo.Remove(artPV);

                foreach (ArticuloPuntoVenta a in lArtPVAuxM)
                {
                    listaEliminados.Insert(0, a);
                    listaVentaMayoreo.Remove(a);
                }
            }

            //articuloEliminado(idArt);
            listaVentaModificada();
        }



        public void eliminarArticuloDeListaCombo(string ClaveCombo)
        {
            ArticuloPuntoVenta artPV = null;
            List<ArticuloPuntoVenta> lArtPVAux = new List<ArticuloPuntoVenta>();
            List<ArticuloPuntoVenta> lArtPVAuxM = new List<ArticuloPuntoVenta>();


            Combo combo = (from con in listaCombosActivos
                           where con.claveCombo == ClaveCombo
                           select con).FirstOrDefault();




            foreach (ArticulosCombo art in combo.ArtsCombo)
            {
                // cambiar precio para recarga
                decimal precio = 0;
                decimal precioSinImpuestos = 0;


                ArticuloPuntoVenta articuloCombo = (from cons in listaCombosDetalles
                                                where cons.claveArticulo == art.claveArticulo
                                                select cons).FirstOrDefault();


                lArtPVAux.Add(articuloCombo);
                listaCombosDetalles.Remove(articuloCombo);



                //precio = articuloCombo.precioArticulo / art.relacionVenta;

                ////if (a.esRecarga)
                ////{
                ////    precio = art.precioUnitario;
                ////    precioSinImpuestos = art.precioUnitarioSinImpuestos;
                ////}
                ////else
                ////{
                ////    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                ////    decimal cantidadArticulo = 0;
                ////precio = ctlP.obtenerPrecioArticulo(art.idArticulo, cantidadArticulo, art.idUnidad, obtenerListaArticulosAgrupadorCantidad());
                ////}

                ////if (precio != -1)
                ////{
                //art.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                //art.precioUnitarioSinImpuestosSinProrrateoVenta = precio;
                //RNPuntoDeVenta.calcularPrecios(art, !esMayoreo, tipoRedondeo: tipoRedondeo);
                //}
                //else
                //{
                //    idsArticulosSinPrecio.Add(art);
                //}
            }


            ArticuloPuntoVenta artCombo = (from cons in listaCombos
                                                where cons.claveArticulo == ClaveCombo
                                                select cons).FirstOrDefault();


            listaCombos.Remove(artCombo);

            foreach (ArticuloPuntoVenta a in lArtPVAux)
            {

                listaEliminados.Insert(0, a);
                //listaVentaSuper.Remove(a);
            }

            //if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            //{
            //    for (int i = 0; i < listaVentaSuper.Count; i++)
            //    {
            //        if (listaVentaSuper[i].idArticulo == idArt)
            //        {
            //            artPV = listaVentaSuper[i];
            //            lArtPVAux.Add(artPV);
            //        }
            //    }

            //    listaVentaSuper.Remove(artPV);



            //    foreach (ArticuloPuntoVenta a in lArtPVAux)
            //    {

            //        listaEliminados.Insert(0, a);
            //        listaVentaSuper.Remove(a);
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < listaVentaMayoreo.Count; i++)
            //    {
            //        if (listaVentaMayoreo[i].idArticulo == idArt)
            //        {
            //            artPV = listaVentaMayoreo[i];
            //            lArtPVAuxM.Add(artPV);
            //        }
            //    }

            //    listaVentaMayoreo.Remove(artPV);

            //    foreach (ArticuloPuntoVenta a in lArtPVAuxM)
            //    {
            //        listaEliminados.Insert(0, a);
            //        listaVentaMayoreo.Remove(a);
            //    }
            //}




            //articuloEliminado(idArt);
            listaVentaModificada();
        }

        private void generarLista()
        {
            if (lsAPV != null)
            {
                lsAPV.Clear();
            }
            for (int x = 0; DGVVenta.Rows.Count > x; x++)
            {
                ArticuloAgrupadorCantidad agc = new ArticuloAgrupadorCantidad(Convert.ToInt32(DGVVenta.Rows[x].Cells[8].Value), Convert.ToInt32(DGVVenta.Rows[x].Cells[7].Value), Convert.ToDecimal(DGVVenta.Rows[x].Cells[3].Value));
                lsAPV.Add(agc);
            }
        }

        private void mandarArticulo()
        {
            DataGridViewRow r = DGVVenta.CurrentRow;
            int idArticulo    = Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_ARTICULO].Value.ToString());
            decimal relacionVenta;

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                relacionVenta = listaVentaSuper.Find(x => x.idArticulo == idArticulo).relacionVenta;
            }
            else
            {
                relacionVenta = listaVentaMayoreo.Find(x => x.idArticulo == idArticulo).relacionVenta;
            }

            ArticuloPuntoVenta apv = new ArticuloPuntoVenta(
                Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_ARTICULO].Value.ToString()),
                r.Cells[(int)GridPuntoVenta.CODIGO_ART].Value.ToString(),
                r.Cells[(int)GridPuntoVenta.NOMBRE_ART].Value.ToString(),
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.CANTIDAD].Value.ToString()),
                r.Cells[(int)GridPuntoVenta.UNIDAD].Value.ToString(),
                Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_UNIDAD].Value.ToString()),
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.PRECIO_UNITARIO].Value.ToString()),
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.IMPORTE].Value.ToString()),
                Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_AGRUPADOR].Value.ToString()),
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.TASA_IVA].Value.ToString()),
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.TASA_IEPS].Value.ToString()),
                Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_COTIZACION].Value.ToString()),
                Convert.ToBoolean(r.Cells[(int)GridPuntoVenta.ES_PROMOCION].Value.ToString()),
                null,
                "",
                "",
                "",
                relacionVenta,
                false,
                false,
                Convert.ToDecimal(r.Cells[(int)GridPuntoVenta.PRECIO_SIN_IMPUESTOS].Value.ToString())
            );

            esEdicion = true;
            filaEnter(apv);
        }

        public List<ArticuloAgrupadorCantidad> obtenerListaArticulosAgrupadorCantidad()
        {
            List<ArticuloAgrupadorCantidad> lsAGPV = new List<ArticuloAgrupadorCantidad>();
            ArticuloAgrupadorCantidad aac;
            List<ArticuloPuntoVenta> listaQueRecorrer;
            decimal cantidad = 0;

            foreach (ArticuloPuntoVenta a in listaVentaSuper)
            {
                cantidad = a.cantidad;
                aac      = new ArticuloAgrupadorCantidad(a.idArticulo, a.idAgrupador, cantidad);
                lsAGPV.Add(aac);
            }

            foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
            {
                cantidad = a.cantidad * a.relacionVenta;
                aac      = new ArticuloAgrupadorCantidad(a.idArticulo, a.idAgrupador, cantidad);
                lsAGPV.Add(aac);
            }
            
            return lsAGPV;
        }

        private void actualizarColoresPromociones()
        {
            string val = "";

            int id = 0;

            foreach (DataGridViewRow r in DGVVenta.Rows)
            {
                val = r.Cells[(int)GridPuntoVenta.ES_PROMOCION].Value.ToString();

                if (Convert.ToBoolean(val))
                {
                    for (int i = 0; i < r.Cells.Count; i++)
                    {
                        r.Cells[i].Style.BackColor = colorBackPromocion;
                        r.Cells[i].Style.ForeColor = colorLetrasPromocion;
                    }
                }
                else
                {
                    id = Convert.ToInt32(r.Cells[(int)GridPuntoVenta.ID_ARTICULO].Value.ToString());



                    int cont = (from ac in VariablesGlobales.listaArticulosGananana
                                where ac == id
                                select ac).Count();

                    if (cont > 0)
                    {
                        for (int i = 0; i < r.Cells.Count; i++)
                        {
                            r.Cells[i].Style.BackColor = colorBackPromocionGana;
                            r.Cells[i].Style.ForeColor = colorLetrasPromocion;
                        }
                    }

                }
                //else
                //{
                //    for (int i = 0; i < r.Cells.Count; i++)
                //    {
                //        r.Cells[i].Style.BackColor = colorBackPromocionGana;
                //        r.Cells[i].Style.ForeColor = colorLetrasPromocion;
                //    }
                //}
            }
        }


        


        //private void actualizarColoresGanaGana()
        //{
        //    string val = "";

        //    string 

        //    foreach (DataGridViewRow r in DGVVenta.Rows)
        //    {
        //        val = r.Cells[(int)GridPuntoVenta.ES_SUPER].Value.ToString();

        //        if (Convert.ToBoolean(val))
        //        {
        //            for (int i = 0; i < r.Cells.Count; i++)
        //            {
        //                r.Cells[i].Style.BackColor = colorBackPromocion;
        //                r.Cells[i].Style.ForeColor = colorLetrasPromocion;
        //            }
        //        }
        //    }
        //}

        private void DGVVentaCurrentCellChanged(object sender, EventArgs e)
        {
            if (DGVVenta.CurrentRow != null)
            {
                bool esPromocion = Convert.ToBoolean(DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.ES_PROMOCION].Value.ToString());

                if (esPromocion)
                {
                    DGVVenta.DefaultCellStyle.SelectionBackColor = colorBackPromocionSeleccionado;
                    DGVVenta.DefaultCellStyle.SelectionForeColor = colorLetrasPromocionSeleccionado;
                }
                else
                {
                    DGVVenta.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                    DGVVenta.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                }

                filaCambiada(Convert.ToInt32(DGVVenta.CurrentRow.Cells[(int)GridPuntoVenta.ID_ARTICULO].Value.ToString()), Convert.ToDecimal(DGVVenta.CurrentRow.Cells[Convert.ToInt32(GridPuntoVenta.PRECIO_UNITARIO)].Value.ToString()), esPromocion);
            }
        }

        public void establecerMovimiento(EsquemaTipoVenta tipoVenta)
        {
            this.tipoVenta = tipoVenta;
        }

        public void seleccionarPrimerElementoGrid()
        {
            DGVVenta.Focus();

            if (DGVVenta != null)
            {
                if (DGVVenta.Rows != null)
                {
                    if (DGVVenta.Rows.Count > 0)
                    {
                        //DGVVenta.Rows[0].Selected = true;
                        //DGVVenta.Rows[0].Cells[0].Selected = true;
                        DGVVenta.CurrentCell = DGVVenta.Rows[0].Cells[0];
                    }
                }
            }
        }

        public void seleccionarUltimoElementoGrid()
        {
            DGVVenta.Focus();

            if (DGVVenta != null)
            {
                if (DGVVenta.Rows != null)
                {
                    if (DGVVenta.Rows.Count > 0)
                    {
                        //DGVVenta.Rows[DGVVenta.Rows.Count - 1].Selected = true;
                        ///DGVVenta.Rows[DGVVenta.Rows.Count - 1].Cells[0].Selected = true;
                        DGVVenta.CurrentCell = DGVVenta.Rows[DGVVenta.Rows.Count - 1].Cells[0];
                    }
                }
            }
        }

        public void limpiarGrid()
        {
            DGVVenta.Rows.Clear();
            listaVentaSuper.Clear();
            listaVentaMayoreo.Clear();
            listaPromociones.Clear();
            listaEliminados.Clear();
            listaCombos.Clear();
            listaCombosDetalles.Clear();
        }

        /// <summary>
        /// Obtener número de artículos de que hay en el grid.
        /// </summary>
        /// <returns>Número de artículos</returns>
        public int numeroArticulos()
        {
            return DGVVenta.Rows.Count;
        }

        private void gridLostFocus(object sender, EventArgs e)
        {
            DGVVenta.ClearSelection();
            gridLeaveFocus();
        }

        private void formatoLetraGrid()
        {
            System.Windows.Forms.DataGridViewCellStyle style = new System.Windows.Forms.DataGridViewCellStyle();
            style.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            style.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            style.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            style.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            style.ForeColor = System.Drawing.SystemColors.ControlText;
            this.DGVVenta.DefaultCellStyle = style;
            this.DGVVenta.AlternatingRowsDefaultCellStyle = style;
            System.Windows.Forms.DataGridViewCellStyle styleHeaders = new System.Windows.Forms.DataGridViewCellStyle();
            styleHeaders.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            styleHeaders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            styleHeaders.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            styleHeaders.ForeColor = System.Drawing.SystemColors.Window;
            styleHeaders.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            styleHeaders.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            styleHeaders.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGVVenta.ColumnHeadersDefaultCellStyle = styleHeaders;
        }

        public void establecerBloqueraGrid(bool bloquearGrid)
        {
            this.gridBloqueado = bloquearGrid;
        }

        public void establecerNuevoArticulo()
        {
            this.esEdicion = false;
        }

        public decimal obtenerCantidadArticuloEnGrid(int idArticulo)
        { 
            List<ArticuloPuntoVenta> listaARecorrer;

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                listaARecorrer = listaVentaSuper;
            }
            else
            {
                listaARecorrer = listaVentaMayoreo;
            }

            foreach (ArticuloPuntoVenta a in listaARecorrer)
            {
                if (a.idArticulo == idArticulo)
                {
                    return a.cantidad;
                }
            }

            return 0;
        }
        //precios especiales obtener
        internal List<int> obtenerOfertasEspeciales(List<ArticuloPuntoVenta> lista, bool esMayoreo)
        {
            List<int> listaId = new List<int>();



            foreach (ArticuloPuntoVenta a in lista)
            {
                int id = 0;
                // cambiar precio para recarga
                decimal precio = 0;
                decimal precioSinImpuestos = 0;

                if (a.esRecarga)
                {
                    precio = a.precioUnitario;
                    precioSinImpuestos = a.precioUnitarioSinImpuestos;
                }
                else
                {
                    //Se manda cero porque en este caso la lista que se obtiene de la función obtenerListaArticulosAgrupadorCantidad() ya tiene las cantidades actualizadas
                    decimal cantidadArticulo = 0;
                    precio = ctlP.obtenerPrecioArticuloNuevo(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad(),true);

                    id = ctlP.obtenerPrecioArticuloID(a.idArticulo, cantidadArticulo, a.idUnidad, obtenerListaArticulosAgrupadorCantidad());

                    if (id > 0)
                    {
                        listaId.Add(id);
                    }

                }


            }

            return listaId;
        }
    }
}