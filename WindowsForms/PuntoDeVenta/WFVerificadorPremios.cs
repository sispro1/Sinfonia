using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public partial class WFVerificadorPremios : Form
    {
        ControladorPrecios ctlPrecios;
        ControladorPremios ctlPremios;
        ControladorEscaner ctlEscaner;
        IArticuloInfoGeneralABC iArticulo;
        IVariablesConfiguracion iVariables;
        IUnidadesDeMedida iUnidad;
        IArticuloAdicionalesABC iAAdicional;
        string unidad;
        string unidadCompra;
        decimal precioAux;
        List<ArticuloPremioCantidad> listaPremios;
        ConcursoDetalle concurso;
        decimal ivaVenta;
        decimal iepsVenta;
        decimal relacionVenta = 0;
        public WFVerificadorPremios(ControladorPrecios _ctlPrecios, ControladorEscaner _ctlEscaner, IArticuloInfoGeneralABC _iArticulo, IVariablesConfiguracion _iVariables, IUnidadesDeMedida _iUnidad, IArticuloAdicionalesABC _iAAdicional)
        {
            InitializeComponent();
            ctlPrecios = _ctlPrecios;
            ctlEscaner = _ctlEscaner;
            this.iAAdicional = _iAAdicional;
            this.iArticulo = _iArticulo;
            this.iUnidad = _iUnidad;
            this.iVariables = _iVariables;
          //  ctlEscaner.codigoBarrasEscaneado += codigoBarrasEscaneado;
        }

        public WFVerificadorPremios(ControladorPremios _ctlPremios)
        {
            InitializeComponent();
            ctlPremios = _ctlPremios;
            //ctlPrecios = _ctlPrecios;
            //ctlEscaner = _ctlEscaner;
            //this.iAAdicional = _iAAdicional;
            //this.iArticulo = _iArticulo;
            //this.iUnidad = _iUnidad;
            //this.iVariables = _iVariables;
            //ctlEscaner.codigoBarrasEscaneado += codigoBarrasEscaneado;
        }
        /// <summary>
        /// Cuando el escáner escanea un código de barras se busca la clave del artículo para posteriormente buscar los precios.
        /// </summary>
        /// <param name="codigoBarras"></param>
        //private void codigoBarrasEscaneado(string codigoBarras)
        //{
        //    Result<Core.Modelos.Articulo> res = iArticulo.consultaPorClaveOCodigoBarras(codigoBarras);
        //    if (res.isSuccess())
        //    {
        //        tbClaveCB.Text = res.getResult().clave;
        //        buscarArticulo();
        //    }
        //}
        /// <summary>
        /// Se busca el artículo en base de datos por clave o por código de barras, utiliza lo escrito en el campo tbClaveCB.
        /// Si se encuentra el artículo, se buscan precios y margen
        /// </summary>
        //private void buscarArticulo() {
        //    if (lblNivelesPrecio.Text.Equals(""))
        //    {
        //        if (!tbClaveCB.Text.Trim().Equals(""))
        //        {
        //            if (Validador.esAlfanumerico(tbClaveCB.Text.Trim()))
        //            {
        //                Result<Core.Modelos.Articulo> res;
        //                res = iArticulo.consultaPorClaveOCodigoBarras(tbClaveCB.Text.Trim());
        //                if (res.isSuccess())
        //                {
        //                    obtenerUnidad(res.getResult().idUnidadVenta, res.getResult().idUnidadCompra);
        //                    labelClave.Text = res.getResult().clave;
        //                    lbDesc.Text = res.getResult().descSuper;
        //                    relacionVenta = res.getResult().relacionVenta;
        //                    lbRelacionVenta.Text = "Relación Venta: " + relacionVenta;
        //                    ivaVenta = res.getResult().tasaIVAVenta;
        //                    iepsVenta = res.getResult().tasaIEPSVenta;
        //                    buscarPrecios(res.getResult().idArticulo);
        //                    obtenerMargen(res.getResult().idArticulo);
        //                }
        //                else
        //                {
        //                    MessageBox.Show(Errores.ARTICULO_NO_EXISTE.Replace(":articulo", tbClaveCB.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                }
        //            }
        //            else {
        //                MessageBox.Show(Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave o Código Barras"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave o Código Barras"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}
        /// <summary>
        /// Busca niveles de precios en base deol artículo buscado por el usuario y encontrado por el sistema.
        /// </summary>
        /// <param name="idArticulo"></param>
        private void buscarPrecios(int id_concurso) {
            //listaPrecios = ctlPrecios.obtenerNivelesPrecioEnLista(idArticulo);

            concurso = ctlPremios.obtenerDetalleConcurso(id_concurso);
            label2.Text = concurso.Nombre +" ("+concurso.Mes+")";
            lblDescripcionConcurso.Text = concurso.Descripcion;

            listaPremios = ctlPremios.obtenerNivelesPremioEnLista(id_concurso);
            generarListaPremiosEnString(listaPremios);


            List<TipVenta> ListaTips = new List<TipVenta>();

            ListaTips = ctlPremios.obtenerTipVenta();
            int contador = ListaTips.Count;


            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "Venta";
            dataGridView1.Columns[1].Name = "Premio";
            

            string[] row = new string[] {"Por cada $1000 te ganas", "$10" };
            dataGridView1.Rows.Add(row);
            row = new string[] { "A partir de $5000 en lugar de $50 te ganas", "$100" };
            dataGridView1.Rows.Add(row);

            dataGridView1.Columns[0].Width = 70;
            dataGridView1.ReadOnly = true;

            dataGridView1.AutoResizeColumns();

            // Configure the details DataGridView so that its columns automatically
            // adjust their widths when the data changes.
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView1.Visible = false;

            //this.dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.None;
//            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            //row = new string[] { "3", "Product 3", "3000" };
            //dataGridView1.Rows.Add(row);
            //row = new string[] { "4", "Product 4", "4000" };
            //dataGridView1.Rows.Add(row);

            // int index = Random.Next(contador);
            //System.Console.WriteLine(ListaTips[index]);


            Random rnd = new Random();

            
                int index = rnd.Next(ListaTips.Count);
            TipVenta objTip = ListaTips[index];

            lblTip.Text += ": "+objTip.Tip;



            decimal totalVendido = ctlPremios.obtenerTotalVendido(12, Sesion.usuario.idUsuario);
            decimal Ganancia = obtenerGananciaPorTotal(listaPremios.OrderBy(o => o.noOrden).ToList(), totalVendido);
            decimal siguienteNivel=obtenerSiguienteNivel(listaPremios.OrderBy(o => o.noOrden).ToList(), totalVendido);

            string mensaje = siguienteNivel == 0 ? "  ¡No te detengas, puedes seguir generando ganancias!" : " el siguiente nivel de recompensa es al llegar a: $" +siguienteNivel.ToString("0.00") +" ánimo!!";
            lbSugerido.Text = "Has Vendido $" +totalVendido.ToString("0.00") + " hasta hoy("+DateTime.Now+")"+ " Tu Ganancia: $"+Ganancia.ToString("0.00") + mensaje;

        
            //lbDesc.Visible = true;
            //labelClave.Visible = true;
            //lbSugerido.Visible = true;
            //lbRelacionVenta.Visible = true;
            //btnBuscar.Visible = false;
            //tbClaveCB.Visible = false;
            //BackgroundWorker bgw = new BackgroundWorker();
            //bgw.WorkerReportsProgress = true;
            //bgw.DoWork += muestraResultadoBusquedaPorTiempoEnBack;
            //bgw.ProgressChanged += progresoMostrarResultado;
            //bgw.RunWorkerAsync();
            //bgw.RunWorkerCompleted += finMostrarResultados;
        }

        private decimal obtenerSiguienteNivel(List<ArticuloPremioCantidad> listaPremios, decimal totalVendido)
        {

            Decimal siguiente = 0;


                ArticuloPremioCantidad obj = listaPremios.Where(x => totalVendido < x.cantidad).FirstOrDefault();
                if (obj!=null)
                {

                    siguiente = obj.cantidad;
                }
                else
                {
                    siguiente = 0;
                }
            

            return siguiente;
        }

        private decimal obtenerGananciaPorTotal(List<ArticuloPremioCantidad> listaPremios, decimal totalVendido)
        {
            Decimal Ganancia = 0;

            if (totalVendido == 0)
            {
                Ganancia = 0;

            }
            else
            {
              

                ArticuloPremioCantidad obj = listaPremios.OrderByDescending(o => o.cantidad).Where(x => totalVendido >= x.cantidad).FirstOrDefault();
                if (obj!=null)
                {
                    decimal multiplicador = Math.Truncate(totalVendido / obj.cantidad);

                    Ganancia = obj.premio * multiplicador;
                    //Ganancia = obj.premio * totalVendido / obj.cantidad;
                }
                else
                {
                    Ganancia = 0;
                }

                if (totalVendido > 5000)
                {
                    decimal multiplicador = Math.Truncate(totalVendido / 5000);

                    Ganancia = multiplicador * obj.premio;

                    decimal resta = totalVendido - (multiplicador * 5000) ;

                    int multi2 = Convert.ToInt32((totalVendido%5000) / 1000);

                    Ganancia = Ganancia + (multi2 * 10);
                }
            }

            return Ganancia;
        }

        /// <summary>
        /// Función en background que muestra los datos encontrados por un tiempo limitado por la variable de configuración "SEG_VERIF_PRECIOS".
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void muestraResultadoBusquedaPorTiempoEnBack(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker bgw = sender as BackgroundWorker;
            Result<VariableConfiguracion> res = iVariables.obtenerVariableSN(Sesion.usuario.idSucursal, "SEG_VERIF_PRECIOS");
            int tope = 4;
            if (res.isSuccess())
            {
                tope = Convert.ToInt32(res.getResult().valor);
            }
            else {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            tope = tope * 1000;
            int conteo = 0;
            while(conteo < tope){
                bgw.ReportProgress((tope - conteo) / 1000);
                Thread.Sleep(1000);
                conteo += 1000;
            }
        }
        /// <summary>
        /// Se utiliza par actualizar el tiempo restante en pantalla.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void progresoMostrarResultado(object sender, ProgressChangedEventArgs e)
        {
            lblTiempoRestante.Text = (e.ProgressPercentage.ToString());
        }
        /// <summary>
        /// Al finalizar el tiempo en que se muestran los precios encontrados, esta función limpia los campos.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void finMostrarResultados(object sender, RunWorkerCompletedEventArgs e)
        {
            //btnBuscar.Visible = true;
            //tbClaveCB.Visible = true;
           // lbDesc.Visible = false;
           // labelClave.Visible = false;
            lbSugerido.Visible = false;
            //tbClaveCB.Text = "";
            lblNivelesPrecio.Text = "";
            //lbUnidad.Text = "";
            lbPrecio.Text = "";
           // lbDesc.Text = "";
            lblTiempoRestante.Text = "";
            //lbUnidadCompra.Text = "";
            //lbPrecioCompra.Text = "";
          //  lbRelacionVenta.Text = "";
           // lbRelacionVenta.Visible = false;
        }
        /// <summary>
        /// Cambia la lista de precios a un string y lo muestra en pantalla
        /// </summary>
        /// <param name="listaPrecios"></param>
        private void generarListaPreciosEnString(List<ArticuloPrecioCantidad> listaPrecios)
        {
            string cantidadColumna = "";
            string unidadColumna = "";
            string precioColumna = "";
            string unidadCompraColumna = "";
            string precioCompraColumna = "";
            int x = 0;
            for (int y=0; y<listaPrecios.Count; y++)
            {
                if (y == 0)
                    precioAux = listaPrecios[y].precio;

                if (y == listaPrecios.Count-1)
                {
                    cantidadColumna += "A partir de "+(listaPrecios[y].cantidad).ToString("0.##") +"\n";
                }
                else {
                    cantidadColumna += "De "+(listaPrecios[y].cantidad).ToString("0.##") +" - " +(listaPrecios[y+1].cantidad-1).ToString("0.##") + "\n";
                }
                unidadColumna += unidad + "\n";
                precioColumna += "$" + listaPrecios[y].precio.ToString("N") + "\n";
                unidadCompraColumna += unidadCompra + "\n";
                precioCompraColumna += "$" + (listaPrecios[y].precio * relacionVenta).ToString("N") + "\n";
            }
            lblNivelesPrecio.Text = cantidadColumna;
            //lbUnidad.Text = unidadColumna;
            lbPrecio.Text = precioColumna;
            //lbUnidadCompra.Text = unidadCompraColumna;
            
            //lbPrecioCompra.Text = precioCompraColumna;
            
        }



        private void generarListaPremiosEnString(List<ArticuloPremioCantidad> listaPremios)
        {
            string cantidadColumna = "";
            string unidadColumna = "";
            string precioColumna = "";
            string unidadCompraColumna = "";
            string precioCompraColumna = "";
            int x = 0;
            for (int y = 0; y < listaPremios.Count; y++)
            {
                if (y == 0)
                    precioAux = listaPremios[y].premio;

                //if (y == listaPremios.Count - 1)
                //{
                //    cantidadColumna += "A partir de " + (listaPremios[y].cantidad).ToString("0.##") + "\n";
                //}
                //else
                //{
                //    cantidadColumna += "De " + (listaPremios[y].cantidad).ToString("0.##") + " - " + (listaPremios[y + 1].cantidad - 1).ToString("0.##") + "\n";
                //}

                if (y == listaPremios.Count - 1)
                {
                    cantidadColumna += "A partir de  $" + (listaPremios[y].cantidad).ToString("0.##") + " en lugar de $50 te llevas............" + "\n";
                }
                else
                {
                    cantidadColumna += "Por cada  $" + (listaPremios[y].cantidad).ToString("0.##") + " Te ganas......................................" + "\n";
                }

                //unidadColumna += unidad + "\n";
                precioColumna += "$" + listaPremios[y].premio.ToString("N") + "\n";
                unidadCompraColumna += unidadCompra + "\n";
                precioCompraColumna += "$" + (listaPremios[y].premio).ToString("N") + "\n";
            }
            lblNivelesPrecio.Text = cantidadColumna;
           // lbUnidad.Text = unidadColumna;
            lbPrecio.Text = precioColumna;
            //lbUnidadCompra.Text = unidadCompraColumna;
            //lbPrecioCompra.Text = precioCompraColumna;

        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                this.Close();
            }
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnBuscarClick(object sender, EventArgs e)
        {
           // buscarArticulo();
        }

        private void tbClaveCBKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
               // buscarArticulo();
            }
        }

        private void tbClaveCBKeyPress(object sender, KeyPressEventArgs e)
        {
            //TextBox tb = (TextBox)sender;
            //int position = tb.SelectionStart;
            //String texto = tb.Text;
            //texto = texto.Insert(position, "" + e.KeyChar);
            //if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            //{
            //    e.Handled = false;
            //}
            //else {
            //    e.Handled = true;
            //}

        }
        public void obtenerUnidad(int idUnidad, int idUnidadCompra) {
            //Result<UnidadDeMedida> res = iUnidad.consultarPorId(idUnidad);
            //if(res.isSuccess()){
            //    UnidadDeMedida um = res.getResult();
            //    unidad = um.descripcion;
            //}
            //res = iUnidad.consultarPorId(idUnidadCompra);
            //if (res.isSuccess())
            //{
            //    UnidadDeMedida um = res.getResult();
            //    unidadCompra = um.descripcion;
            //}
        }
        public void obtenerMargen(int idArticulo) {
            //Result<ArticuloAdicionales> res = iAAdicional.consultaPorIdArticulo(idArticulo);
            //if (res.isSuccess())
            //{
            //    ArticuloAdicionales adc = res.getResult();
            //    //precioAux = precioAux + (precioAux * adc.precioSugerido) / precioAux;
            //    lbSugerido.Text = "$"+Herramientas.obtenerPrecioSugerido(precioAux,adc.precioSugerido).ToString("N");
            //}
        }
        /// <summary>
        /// El evento se manda al controlador escáner para permitir que reciba la información de entrada del teclado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
    

        private void WFVerificadorPremios_Load(object sender, EventArgs e)
        {
            buscarPrecios(1);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }


}
