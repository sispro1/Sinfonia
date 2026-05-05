using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Busquedas;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Catalogo;
using WindowsForms.Modelos;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorArticulosPuntoVenta
    {
       public  List<ArticuloPuntoVenta> listaVentaSuper;
        List<ArticuloPuntoVenta> listaVentaMayoreo;
        List<ArticuloPuntoVenta> listaVentaPromociones;
        public List<ArticuloPuntoVenta> listaVentaCombos;
        List<ArticuloPuntoVenta> listaComboDetalles;
        List<Combo> lstCombosActivos;
        //List<ArticuloPuntoVenta> listaAuxiliarVerificadoraPrecios;

        ControladorPrecios ctlP;
        public delegate void delegadoIdArticulo(int idArticulo);
        public delegate void delegadoEntero(int id, bool esPromocion);
        public delegate void delagadoArticulo(Core.Modelos.Articulo articulo, bool mostrarPrecioSugerido, bool esEdicion);
        public delegate void delegadoListaAuxiliar(List<ArticuloPuntoVenta> lista);
        public event delagadoArticulo articuloBuscado;
        public delegate void delegadoEnteroDecimal(int id, decimal precio, bool esPromocion);
        public delegate void delegadoDecimal(decimal importe, Impuesto iva, Impuesto ieps);
        public delegate void delegadoVacio();
        public event delegadoVacio listaVentaModificada;
        public event delegadoVacio limpiarGrid;
        public event delegadoIdArticulo cantidadEditadaCero;
        public event delegadoVacio nuevoArticulo;
        public event delegadoVacio iniciarMonitoreo;
        //public event delegadoListaAuxiliar listaAuxiliarAlterada;

        bool esEdicion = false;
        ErrorProvider provErrores;

        EsquemaTipoVenta tipoVenta;
        IArticuloInfoGeneralABC iAIG;
        IUnidadesDeMedida iUM;
        IArticuloPrecioABC iAP;
        IImpuestoRespositorio iIR;
        IArticuloAdicionalesABC iAA;
        IVariablesConfiguracion iVC;
        IArticuloExistenciaABC iAE;
        ICotizacion iCotizacion;
        List<UnidadDeMedida> lstUnidades;
        TextBox tbCodigoArticulo;
        GroupBox gpNombreProducto;
        TextBox tbNombreArticulo;
        TextBox tbCant;
        ComboBox cmbUnidad;
        Label lbPrecioSugerido;
        Label lbPrecioVenta;
        Impuesto ieps;
        Impuesto iva;
        int idUnidadCompraActual = 0;
        int idUnidadVentaActual = 0;
        int idUnidadEdicion = 0;
        decimal relacionVentaActual = 0;
        decimal relacionCompraActual = 0;
        int idArticulo = 0;
        decimal cantidadAnticipada = 1;
        int idAlmacen = 0;
        int idCotizacionActual = 0;
        bool unidadActualPesable = false;
        ArticuloAdicionales adicionalesActual = null;
        Receta receta = null;
        decimal cantidadAEditar = 0;
        ValidadorPuntoVenta validador;
        string textoBusquedaClave = "";
        bool cotizacionCargadaCompleta = true;
        public bool errorCargar = false;
        public string mensajeError = "";
        bool esRecarga = false;
        bool esServicio = false;
        int idAlmacenPorArticuloActual = 0;
        bool vieneDeBusquedaAvanzada = false;
        decimal cantidadVenta = 0;
        bool facturaConEfectivo = false;
        ArticuloPuntoVenta ultimoArticuloAgregado = null;
        bool mostrarPreciosAlBuscarArticulo = true;
        const string VARIABLE_MOSTRAR_PRECIOS = "PRECIOS_BUSCAR_ARTICULO_PV";
        UltimoArticuloAgregado ultimoAgregado = new UltimoArticuloAgregado();
        bool articuloBascula = false;

        List<int> listaArticulosCostoClientes;
        public ControladorArticulosPuntoVenta(IArticuloInfoGeneralABC _iAIG, TextBox _tbCodigoArticulo, TextBox _tbNombreArticulo, TextBox _tbCant, ComboBox _cmbUnidad, IUnidadesDeMedida _iUM, EsquemaTipoVenta _tipoVenta, IArticuloPrecioABC _iAP, GroupBox _gpNombreProducto, Label _lbPrecioSugerido, Label _lbPrecioVenta, IImpuestoRespositorio _iIR, IArticuloAdicionalesABC _iAA, ControladorGridPuntoVenta _ctlAGPV, ControladorPrecios _ctlP, IVariablesConfiguracion _iVC, ErrorProvider _provErrores, IArticuloExistenciaABC _iAE, List<ArticuloPuntoVenta> _listaVentaSuper, List<ArticuloPuntoVenta> _listaVentaMayoreo, int _idAlmacen, ValidadorPuntoVenta _validador, ICotizacion _iCotizacion,List<Combo> _listaCmbActivos, List<ArticuloPuntoVenta> _listaCombos, List<ArticuloPuntoVenta> _listaCombosDetalle,List<int> _listaArticulosCostoClientes)
        {
            this.iVC              = _iVC;
            this.ctlP             = _ctlP;
            this.iAA              = _iAA;
            this.lbPrecioSugerido = _lbPrecioSugerido;
            this.lbPrecioVenta    = _lbPrecioVenta;
            this.gpNombreProducto = _gpNombreProducto;
            this.iAP              = _iAP;
            this.iUM              = _iUM;
            this.iIR              = _iIR;
            this.iCotizacion      = _iCotizacion;
            this.cmbUnidad        = _cmbUnidad;
            this.tipoVenta        = _tipoVenta;
            this.tbCodigoArticulo = _tbCodigoArticulo;
            this.tbNombreArticulo = _tbNombreArticulo;
            this.tbCant           = _tbCant;
            this.iAIG             = _iAIG;
            this.provErrores      = _provErrores;
            this.iAE              = _iAE;
            this.idAlmacen        = _idAlmacen;
            this.validador        = _validador;
            listaVentaSuper       = _listaVentaSuper;
            listaVentaMayoreo     = _listaVentaMayoreo;
            lstCombosActivos      = _listaCmbActivos;
            listaVentaCombos = _listaCombos;
            listaComboDetalles = _listaCombosDetalle;

            tbCodigoArticulo.KeyDown += tbClaveKeyDown;
            tbCodigoArticulo.Leave   += tbClaveLeave;
            tbNombreArticulo.KeyDown += tbNombreKeyDown;
            tbNombreArticulo.Leave   += tbNombreLeave;
            tbCant.Leave             += tbCantLeave;
            tbCant.TextChanged       += tbCantLeave;
            tbCant.KeyDown           += tbCantidadKeyDown;

            //this.listaAuxiliarVerificadoraPrecios = new List<ArticuloPuntoVenta>();
            consultarUnidadesDeMedida();
            consultarVariablesConfig();
            listaArticulosCostoClientes = _listaArticulosCostoClientes;
        }

        private void consultarVariablesConfig()
        {
            Result<VariableConfiguracion> resV = iVC.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, VARIABLE_MOSTRAR_PRECIOS);

            if (resV.isSuccess())
            {
                if (!Boolean.TryParse(resV.getResult().valor, out mostrarPreciosAlBuscarArticulo))
                {
                    mostrarPreciosAlBuscarArticulo = true;
                }
            }
        }

        private void tbClaveLeave(object sender, EventArgs e)
        {
            consultarArticuloPorClave("", false);
        }


        public void establecerCombosActivos(List<Combo> lstCombos)
        {
            lstCombosActivos.Clear();
            lstCombosActivos = lstCombos;
        }

        private void tbNombreLeave(object sender, EventArgs e)
        {
            consultarArticuloPorNombre();
        }

        private void tbCantLeave(object sender, EventArgs e)
        {
            //llenarPrecios();
        }

        /// <summary>
        /// Realiza una consulta de artículo por clave o código de barras median+QF059   0.76
        /// te la intefaz IArticuloInfoGeneralABC
        /// </summary>
        private void consultarArticuloPorClave(string barras, bool vieneDeEscaner)
        {
            articuloBascula = false;
            string claveReal = "";
            decimal peso_real = 0;

            if (barras.Equals(""))
            {
                textoBusquedaClave = tbCodigoArticulo.Text;
            }
            else
            {
                textoBusquedaClave = barras;
            }

            



                
            if (!string.IsNullOrWhiteSpace(textoBusquedaClave))
                {
                /*EMPIEZA*/

                if (textoBusquedaClave.Length == 6 && char.IsDigit(textoBusquedaClave[0]))
                {
                    VariablesGlobales.idClienteCRM = 0;
                    VariablesGlobales.esEmpleado = false;
                    VariablesGlobales.validoVeces = false;
                    WFClienteCRM ventanaCliente= new WFClienteCRM(textoBusquedaClave);
                    ventanaCliente.verificarClientePorLlavero();
                    ventanaCliente.StartPosition = FormStartPosition.CenterScreen;
                    //ventanaCliente.contrato = (Core.Interfaces.EnlaceBanco.IMensajesEnPuntoVenta)this;
                   // ventanaCliente.ShowDialog();
                    if (VariablesGlobales.idClienteCRM == 0 && !VariablesGlobales.validoVeces)
                    {
                        MessageBox.Show("Este Llavero no ha sido Asignado a un Cliente, llena la información que se pide a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //ventanaCliente.mostrarTelefono = true();
                        ventanaCliente.setLlavero("");
                        ventanaCliente.ShowDialog();
                        VariablesGlobales.llavero = textoBusquedaClave;
                    }
                    else if (!ventanaCliente.validado && VariablesGlobales.mensajeTexto)
                    {
                        ventanaCliente.ShowDialog();
                        ventanaCliente.setLlavero(textoBusquedaClave);
                        VariablesGlobales.llavero = textoBusquedaClave;
                    }
                    else if(VariablesGlobales.idClienteCRM != 0 && !VariablesGlobales.mensajeTexto)
                    {
                        VariablesGlobales.llavero = textoBusquedaClave;
                    }

                    else
                    {
                        VariablesGlobales.llavero = "";
                    }

                    tbCodigoArticulo.Text = "";


                }


                //if (textoBusquedaClave.Length == 6 && char.IsDigit(textoBusquedaClave[0]))
                //{
                //    VariablesGlobales.idClienteCRM = 0;
                //    VariablesGlobales.esEmpleado = false;
                //    VariablesGlobales.validoVeces = false;
                //    WFClienteCRM ventanaCliente = new WFClienteCRM(textoBusquedaClave);
                //    ventanaCliente.verificarClientePorLlavero();
                //    ventanaCliente.StartPosition = FormStartPosition.CenterScreen;
                //    //ventanaCliente.contrato = (Core.Interfaces.EnlaceBanco.IMensajesEnPuntoVenta)this;
                //    // ventanaCliente.ShowDialog();
                //    if (VariablesGlobales.idClienteCRM == 0 && !VariablesGlobales.validoVeces)
                //    {
                //        MessageBox.Show("Este Llavero no ha sido Asignado a un Cliente, llena la información que se pide a continuación.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //        ventanaCliente.ShowDialog();
                //        VariablesGlobales.llavero = textoBusquedaClave;
                //    }

                //    else
                //    {
                //        VariablesGlobales.llavero = "";
                //    }

                //    tbCodigoArticulo.Text = "";


                //}


                /*TERMINA*/

                else if (textoBusquedaClave.Length == 9 && char.IsDigit(textoBusquedaClave[0]))
                {

                    if (VariablesGlobales.idClienteCRM == 0)
                    {
                        MessageBox.Show("Si deseas escanear un codigo de barras debes identificar al cliente primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tbCodigoArticulo.Text = "";
                        tbCodigoArticulo.Focus();
                    }
                    else
                    {
                        //Va a la tabla de cupones y adquiere dus datos aquí mismo se compara si es valido por fecha de registro
                        CodigoBarraCliente codigo=buscarCodigoBarrasCliente();


                        VariablesGlobales.codigo = codigo;

                        if (VariablesGlobales.codigo != null)
                        {
                            MessageBox.Show("Código asignado correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            VariablesGlobales.multiCodigo = false;
                            int tipo = 0;
                            //Clasifica el alacance del cupón
                            switch (codigo.Tipo.Substring(codigo.Tipo.Length-1,1))
                            {
                                //Todos los artículos
                                case "T":
                                    tipo = 1; 
                                    break;    
                                    case "P"://Por proveedor
                                        tipo = 2;
                                    break;
                                    case "L": tipo = 3;//Por línea de Negocio
                                    break;
                                    case "F": tipo = 4;//Por familia
                                    break;
                                    case "A": tipo = 5;//Por artículo específico mediante la clave
                                    break;

                                default: tipo = 0;
                                    break;
                            }
                            //el codigo.Clave hace referencia a la clave ya sea de artículo (RF202A), familia (AA), linea de negocio (M(mascotas), proveedor (CUA))
                            Result<List<int>> resAP = iAIG.consultaArticulosCodigoBarras(tipo,codigo.Clave);
                            if (resAP.isSuccess())
                            {//Regresa todos los artículos los cuales compla con la condición
                                VariablesGlobales.listaArticulosCodigoBarras = resAP.getResult();

                            }

                        }

                        tbCodigoArticulo.Text = "";
                        tbCodigoArticulo.Focus();

                    }

                }


                else if (textoBusquedaClave.Length == 10 && textoBusquedaClave.StartsWith("9900"))
                {

                    if (VariablesGlobales.idClienteCRM == 0)
                    {
                        MessageBox.Show("Si deseas escanear un codigo de barras debes identificar al cliente primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tbCodigoArticulo.Text = "";
                        tbCodigoArticulo.Focus();
                    }
                    else
                    {
                        CodigoBarraCliente codigo = buscarCodigoBarrasClienteMulticupon(VariablesGlobales.idClienteCRM);


                        VariablesGlobales.codigo = codigo;

                        if (VariablesGlobales.codigo != null)
                        {
                            MessageBox.Show("Código asignado correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            VariablesGlobales.multiCodigo = true;

                            int tipo = 0;
                            switch (codigo.Tipo.Substring(codigo.Tipo.Length - 1, 1))
                            {

                                case "T":
                                    tipo = 1;
                                    break;
                                case "P":
                                    tipo = 2;
                                    break;
                                case "L":
                                    tipo = 3;
                                    break;
                                case "F":
                                    tipo = 4;
                                    break;
                                case "A":
                                    tipo = 5;
                                    break;

                                default:
                                    tipo = 0;
                                    break;
                            }

                            Result<List<int>> resAP = iAIG.consultaArticulosCodigoBarras(tipo, codigo.Clave);
                            if (resAP.isSuccess())
                            {
                                VariablesGlobales.listaArticulosCodigoBarras = resAP.getResult();

                            }

                        }

                        tbCodigoArticulo.Text = "";
                        tbCodigoArticulo.Focus();

                    }

                }

                else
                {





                    Result<Core.Modelos.Articulo> res;
                    if (textoBusquedaClave.Contains("+") || textoBusquedaClave.Contains("¡"))
                    {

                        articuloBascula = true;

                        Result<Core.Modelos.Bascula> resBascula;
                        int consecutivo = Convert.ToInt32(textoBusquedaClave.Substring(3, 5));

                        resBascula = iAIG.consultaBascula(consecutivo);

                        if (resBascula.isSuccess())
                        {

                            claveReal = resBascula.getResult().ClaveArt;

                            peso_real = resBascula.getResult().PesoArt;
                        }

                    }

                    if (articuloBascula)
                    {
                        res = iAIG.consultaPorClaveOCodigoBarras(claveReal);
                    }
                    else
                    {
                        res = iAIG.consultaPorClaveOCodigoBarras(textoBusquedaClave);
                    }
                    if (res.isSuccess())
                    {
                        if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper) || ((tipoVenta.Equals(EsquemaTipoVenta.VentaMayoreo) || tipoVenta.Equals(EsquemaTipoVenta.Cotizacion)) && res.getResult().cantidadVenta == 0))
                        {
                            if (res.getResult().activo)
                            {
                                vieneDeBusquedaAvanzada = false;
                                llenarArticuloPorResult(res);

                                if (articuloBascula)
                                {
                                    tbCant.Text = peso_real.ToString();
                                    tbCodigoArticulo.Text = claveReal;
                                    agregarArticuloDesdeCampos();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Este artículo no se puede vender por el momento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                limpiarGrid();
                                tbNombreArticulo.Text = "";
                                cmbUnidad.SelectedIndex = 0;
                                tbCodigoArticulo.Select();
                            }

                        }
                        else
                        {
                            limpiarGrid();
                            tbNombreArticulo.Text = "";
                            cmbUnidad.SelectedIndex = 0;

                            if (((tipoVenta.Equals(EsquemaTipoVenta.VentaMayoreo) || tipoVenta.Equals(EsquemaTipoVenta.Cotizacion)) && res.getResult().cantidadVenta > 0))
                            {
                                MessageBox.Show(Errores.NO_ART_EQ_MAYOREO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                            else
                            {
                                MessageBox.Show(Errores.SIN_RESULTADOS_ARTICULO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                            tbCodigoArticulo.Select();




                        }
                    }
                    else
                    {
                        limpiarGrid();
                        tbNombreArticulo.Text = "";
                        cmbUnidad.SelectedIndex = 0;

                        if (vieneDeEscaner)
                        {
                            limpiarCampos();
                        }

                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_RESULTADOS_ARTICULO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        tbCodigoArticulo.Select();
                    }
                }
            }
        
        }

        private CodigoBarraCliente buscarCodigoBarrasCliente()
        {
            Result<CodigoBarraCliente> res = iAIG.consultaPorCodigoBarra(tbCodigoArticulo.Text);

            if (res.isSuccess())
            {


                if (res.getResult().usado)
                {
                    MessageBox.Show("Este Cupon ya fue utilizado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                else if (!res.getResult().vigente)
                {
                    MessageBox.Show("Este Cupon ya no esta vigente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                else
                {
                    return res.getResult();
                }
                //else
                //{
                //    MessageBox.Show("Este artículo no se puede vender por el momento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    limpiarGrid();
                //    tbCodigoArticulo.Text = "";
                //    cmbUnidad.SelectedIndex = 0;
                //}
            }
            else
            {
                MessageBox.Show("No existe el código Buscado: "+ tbCodigoArticulo.Text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }



        private CodigoBarraCliente buscarCodigoBarrasClienteMulticupon(int idCliente)
        {
            Result<CodigoBarraCliente> res = iAIG.consultaPorCodigoBarraMulticupon(tbCodigoArticulo.Text,idCliente);

            if (res.isSuccess())
            {


                if (res.getResult().usado)
                {
                    MessageBox.Show("Este Cupon ya fue utilizado por este cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                else if (!res.getResult().vigente)
                {
                    MessageBox.Show("Este Cupon ya no esta vigente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
                else
                {
                    return res.getResult();
                }
                //else
                //{
                //    MessageBox.Show("Este artículo no se puede vender por el momento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    limpiarGrid();
                //    tbCodigoArticulo.Text = "";
                //    cmbUnidad.SelectedIndex = 0;
                //}
            }
            else
            {
                MessageBox.Show("No existe el código Buscado: " + tbCodigoArticulo.Text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }




        /// <summary>
        /// Realiza una consulta de artículo por nombre mediante la intefaz IArticuloInfoGeneralABC
        /// </summary>
        private void consultarArticuloPorNombre()
        {
            Result<Core.Modelos.Articulo> res = iAIG.consultaPorDescSup(tbNombreArticulo.Text);

            if (res.isSuccess())
            {
                if (res.getResult().activo)
                {
                    vieneDeBusquedaAvanzada = false;
                    llenarArticuloPorResult(res);
                }
                else
                {
                    MessageBox.Show("Este artículo no se puede vender por el momento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    limpiarGrid();
                    tbCodigoArticulo.Text = "";
                    cmbUnidad.SelectedIndex = 0;
                }
            }
            else
            {
                limpiarGrid();

                tbCodigoArticulo.Text   = "";
                cmbUnidad.SelectedIndex = 0;

                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS_ARTICULO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tbNombreKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultarArticuloPorNombre();
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaArticulo busquedaAvanzada = new WFBusquedaAvanzadaArticulo(new DAOBusquedaAvanzadaArticulo(), iVC, tbCodigoArticulo.Text);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaArticulo.delegadoBusqueda(consultarArticuloPorID);
                busquedaAvanzada.StartPosition = FormStartPosition.CenterScreen;
                busquedaAvanzada.ShowDialog();
            }
        }

        private void tbClaveKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                //consultarArticuloPorClave("");

                if(tbCodigoArticulo.Text != "")
                {
                    tbCant.Focus();
                }
                else
                {
                    tbCodigoArticulo.Focus();
                    tbCodigoArticulo.Select();
                }
                

                if (!tbNombreArticulo.Text.Equals(""))
                {
                    agregarArticuloDesdeCampos();
                }
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaArticulo busquedaAvanzada = new WFBusquedaAvanzadaArticulo(new DAOBusquedaAvanzadaArticulo(), iVC, tbCodigoArticulo.Text);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaArticulo.delegadoBusqueda(consultarArticuloPorID);
                busquedaAvanzada.StartPosition = FormStartPosition.CenterScreen;
                busquedaAvanzada.ShowDialog();
            }
        }



        private void tbCantidadKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                agregarArticuloDesdeCampos();
            }
        }

        /// <summary>
        /// Realiza una consulta de artículo por ID mediante la intefaz IArticuloInfoGeneralABC
        /// </summary>
        /// <param name="ID"></param>
        private void consultarArticuloPorID(string ID)
        {
            Result<Core.Modelos.Articulo> res = iAIG.consultaPorId(Convert.ToInt16(ID));

            if (res.isSuccess())
            {
                if (res.getResult().activo)
                {
                    vieneDeBusquedaAvanzada = true;
                    llenarArticuloPorResult(res);
                    agregarArticuloDesdeCampos();
                }
                else
                {
                    MessageBox.Show("Este artículo no se puede vender por el momento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    limpiarGrid();
                    tbCodigoArticulo.Text = "";
                    tbNombreArticulo.Text = "";
                    cmbUnidad.SelectedIndex = 0;
                    MessageBox.Show(Errores.NO_ACTIVO_ELEMENTO.Replace(":elemento", "Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS_ARTICULO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Recibe un objeto de tipo ArticuloPuntoVenta, llena los campos de artículo con los datos del objeto y activa el modo edición.
        /// </summary>
        /// <param name="art">Objeto con los datos del articulo que se va a editar</param>
        public void establecerEdicion(ArticuloPuntoVenta art)
        {
            if (!esRecarga && !esServicio)
            {
                
                
                textoBusquedaClave                = "";
                Result<Core.Modelos.Articulo> res = iAIG.consultaPorClaveOCodigoBarras(art.claveArticulo);

                if (res.isSuccess())
                {
                    esEdicion = true;

                    tbCant.Focus();
                    
                    idUnidadEdicion = art.idUnidad;

                    llenarArticuloPorResult(res);

                    tbCodigoArticulo.Text = art.claveArticulo;
                    tbNombreArticulo.Text = art.nombreArticulo;
                    tbCant.Text           = art.cantidad.ToString();

                    if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                    {

                        cantidadAEditar = art.cantidad;
                    }
                        
                    else
                    {
                        cantidadAEditar = art.cantidad * art.relacionVenta;
                    }

                    cmbUnidad.SelectedValue  = art.idUnidad;
                    idCotizacionActual       = 0;
                    tbCodigoArticulo.Enabled = false;
                    tbCant.Focus();
                    tbCant.SelectAll();
                }
                else
                {
                    idUnidadEdicion          = 0;
                    tbCodigoArticulo.Text    = "";
                    tbNombreArticulo.Text    = "";
                    tbCant.Text              = "";
                    cmbUnidad.SelectedValue  = 0;
                    idCotizacionActual       = 0;
                    tbCodigoArticulo.Enabled = true;
                    esEdicion                = false;
                    tbCodigoArticulo.Focus();
                    cantidadAEditar = 0;
                }
            }
        }

        private void llenarArticuloPorResult(Result<Core.Modelos.Articulo> res)
        {
            Core.Modelos.Articulo a = res.getResult();
            idUnidadCompraActual    = a.idUnidadCompra;
            idUnidadVentaActual     = a.idUnidadVenta;
            relacionVentaActual     = a.relacionVenta;
            relacionCompraActual    = a.relacionCompra;

            llenarComboUnidadesDeMedida(a.idUnidadVenta, a.idUnidadCompra, a.unidadVentaPesable, a.unidadCompraPesable);
            guardarImpuestos(a.idIVAVenta, a.idIEPSVenta);

            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                tbNombreArticulo.Text = a.descSuper;
            }
            else
            {
                tbNombreArticulo.Text = a.descMayoreo;
            }

            idArticulo            = a.idArticulo;
            tbCodigoArticulo.Text = a.clave;

            if (unidadActualPesable)
            {
                tbCant.Text = cantidadAnticipada.ToString();
            }
            else
            {
                tbCant.Text = Decimal.ToInt32(cantidadAnticipada).ToString();
            }

            cantidadVenta = a.cantidadVenta;

            Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(idArticulo);

            if (resAdicionales.isSuccess())
            {
                adicionalesActual = resAdicionales.getResult();
            }
            else
            {
                adicionalesActual = null;
            }
           
            if (adicionalesActual.esRecarga||adicionalesActual.esServicio)
            {
                limpiarArticulo();
                modoNuevoArticulo();
                MessageBox.Show(Errores.NO_RECARGA_CAMPOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                articuloBuscado(a, mostrarPreciosAlBuscarArticulo, esEdicion);
                tbCant.Focus();
            }

            //llenarPrecios();
        }

        private void guardarImpuestos(int idIvaVenta, int idIepsVenta)
        {

            Result<Impuesto> resIeps = iIR.consultarPorId(idIepsVenta);

            if (resIeps.isSuccess())
            {
                Result<Impuesto> resIva = iIR.consultarPorId(idIvaVenta);

                if (resIva.isSuccess())
                {
                    ieps = resIeps.getResult();
                    iva = resIva.getResult();
                }
            }
        }
        private void llenarComboUnidadesDeMedida(int idUnidadVenta, int idUnidadCompra, bool uvPesable, bool ucPesable)
        {
            List<UnidadDeMedida> lstUnidadAux = new List<UnidadDeMedida>();
            lstUnidadAux.Insert(0, new UnidadDeMedida(0, "--"));

            foreach (UnidadDeMedida u in lstUnidades)
            {
                if (u.idUnidadDeMedida == idUnidadCompra)
                {
                    lstUnidadAux.Add(u);
                }
                else if (u.idUnidadDeMedida == idUnidadVenta)
                {
                    lstUnidadAux.Add(u);
                }
            }

            cmbUnidad.DataSource    = lstUnidadAux;
            cmbUnidad.DisplayMember = "descripcion";
            cmbUnidad.ValueMember   = "idUnidadDeMedida";

            if (idUnidadEdicion == 0)
            {
                if (EsquemaTipoVenta.VentaSuper.Equals(tipoVenta))
                {
                    cmbUnidad.SelectedValue = idUnidadVentaActual;
                    unidadActualPesable     = uvPesable;
                }
                else
                {
                    cmbUnidad.SelectedValue = idUnidadCompraActual;
                    unidadActualPesable     = ucPesable;
                }
            }
            else
            {
                cmbUnidad.SelectedValue = idUnidadEdicion;

                if (idUnidadCompra == idUnidadEdicion)
                {
                    unidadActualPesable = ucPesable;
                }
                else
                {
                    unidadActualPesable = uvPesable;
                } 
            }
        }

        private void consultarUnidadesDeMedida()
        {
            Result<List<UnidadDeMedida>> resUM = iUM.consultarCatalogoCompleto();

            if (resUM.isSuccess())
            {
                lstUnidades = resUM.getResult();
                cmbUnidad.Items.Add("--");
            }
            else
            {
                lstUnidades = new List<UnidadDeMedida>();
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalgo", "Unidad de Medida") + "\n";
                errorCargar = true;
            }
        }

        //private void llenarPrecios()
        //{
        //    decimal c = 0;
        //    if (!string.IsNullOrWhiteSpace(tbCant.Text) && idArticulo != 0 && Decimal.TryParse(tbCant.Text.Trim(), out c))
        //    {
        //        precioAux = ctlP.obtenerPrecioArticulo(idArticulo, c, Convert.ToInt32(cmbUnidad.SelectedValue), lsAGPV);
        //        cargarPreciosVentaSugerido(idArticulo, precioAux, false);
        //        //calcularImporte(precioAux, iva, ieps);
        //        tbUnitario.Text = Math.Round(precioAux, 2).ToString();
        //    }
        //    else {
        //        tbUnitario.Text = "";
        //    }
        //}

        private void agregarArticuloALista(ArticuloPuntoVenta artPV, bool vieneDeCotizacion, ArticuloPuntoVenta artPVAux)
        {
            bool existeEnLista = false;
            bool valido        = false;

            if (adicionalesActual.esRecarga||adicionalesActual.esServicio)
            {
                valido = true;
            }
            else
            {
                valido = ctlP.obtenerNivelesPrecioEnLista(artPV.idArticulo).Count > 0;
            }

            if (valido)
            {
                if (existenciaValida(artPV, vieneDeCotizacion))
                {
                    limpiarCampos();
                    artPV.idAlmacen = idAlmacenPorArticuloActual;

                    if (adicionalesActual != null)
                    {
                        artPV.vendeSinExistencia      = adicionalesActual.vendeSinExistencia;
                        artPVAux.vendeSinExistencia   = adicionalesActual.vendeSinExistencia;
                        artPV.margenPrecioSugerido    = adicionalesActual.precioSugerido;
                        artPVAux.margenPrecioSugerido = adicionalesActual.precioSugerido;
                    }

                    if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                    {
                        foreach (ArticuloPuntoVenta a in listaVentaSuper)
                        {
                            if ((a.idArticulo == artPV.idArticulo) && (a.idUnidad == artPV.idUnidad))
                            {
                                ultimoAgregado.esEdicion        = esEdicion;
                                ultimoAgregado.cantidadOriginal = a.cantidad;

                                //a.cantidad = artPV.cantidad;
                                if (esEdicion)
                                {
                                    a.cantidad = artPV.cantidad;
                                }
                                else
                                {
                                    a.cantidad = a.cantidad + artPV.cantidad;
                                }
                                    
                                existeEnLista = true;
                            }
                        }

                        if (!existeEnLista)
                        {
                            listaVentaSuper.Insert(0, artPV);
                            ultimoAgregado.esEdicion        = false;
                            ultimoAgregado.cantidadOriginal = 0;
                        }
                    }
                    else
                    {
                        foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
                        {
                            if ((a.idArticulo == artPV.idArticulo) && (a.idUnidad == artPV.idUnidad))
                            {
                                ultimoAgregado.esEdicion        = esEdicion;
                                ultimoAgregado.cantidadOriginal = a.cantidad;

                                //a.cantidad = artPV.cantidad;
                                if (esEdicion)
                                {
                                    a.cantidad = artPV.cantidad;
                                }
                                else
                                {
                                    a.cantidad = a.cantidad + artPV.cantidad;
                                }

                                existeEnLista = true;
                            }
                        }

                        if (!existeEnLista)
                        {
                            listaVentaMayoreo.Insert(0, artPV);
                            ultimoAgregado.esEdicion        = false;
                            ultimoAgregado.cantidadOriginal = 0;
                        }
                    }



                    List<ArticuloPuntoVenta> lstAux = new List<ArticuloPuntoVenta>(); 

                    lstAux.AddRange(listaVentaMayoreo);

                    lstAux.AddRange(listaVentaSuper);

                    List<Combo> lstCombosAplicados=VerificarCombos(ref listaVentaSuper, ref listaVentaMayoreo);


                    //listaAuxiliarAlterada(listaAuxiliarVerificadoraPrecios);
                    ultimoArticuloAgregado = new ArticuloPuntoVenta(artPV);
                    listaVentaModificada();

                    if (!existeEnLista && (listaVentaSuper.Count + listaVentaMayoreo.Count) == 1)
                    {
                        iniciarMonitoreo();
                    }

                    
                }
                else
                {
                    if (vieneDeBusquedaAvanzada)
                    {
                        limpiarCampos();
                        limpiarGrid();
                    }
                }
            }

            if (vieneDeBusquedaAvanzada)
            {
                establecerEsRecarga(false);
                establecerEsServicio(false);
            }
            else
            {
                establecerEsRecarga(adicionalesActual.esRecarga);
                establecerEsServicio(adicionalesActual.esServicio);
            }
        }

        private List<Combo> VerificarCombos(ref List<ArticuloPuntoVenta> listaVentaSuper, ref List<ArticuloPuntoVenta> listaVentaMayoreo)
        {

            List<Combo> lstConseguidos = new List<Combo>();

            List<ArticuloPuntoVenta> auxSuper = listaVentaSuper;
            List<ArticuloPuntoVenta> auxMay = listaVentaMayoreo;

            bool aplicaCombo;

            foreach (Combo item in lstCombosActivos)
            {
                aplicaCombo = true;

                if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                {

                    foreach (ArticulosCombo art in item.ArtsCombo)
                    {



                        int contador = (from con in auxSuper
                                        where con.claveArticulo == art.claveArticulo && con.cantidad >= art.cantidadArticulo
                                        select con).Count();


                        if (contador == 0)
                        {
                            aplicaCombo = false;
                            break;
                        }



                    }


                    if (aplicaCombo)
                    {
                        obtenerCantidadesCombo(item);
                    }

                }

                else
                {
                    foreach (ArticulosCombo art in item.ArtsCombo)
                    {
                        //foreach(ArticuloPuntoVenta artmay in auxMay)
                        //{
                        //    artmay.cantidad=artmay.cantidad*artmay.relacionVenta;
                        //}


                        int contador = (from con in auxMay
                                        where con.claveArticulo == art.claveArticulo && (con.cantidad * con.relacionVenta) >= art.cantidadArticulo 
                                        select con).Count();


                        if (contador == 0)
                        {
                            aplicaCombo = false;
                            break;
                        }



                    }


                    if (aplicaCombo)
                    {
                        obtenerCantidadesCombo(item);

                        //obtenerpreciosCombo();
                    }
                }


            }


           

            return lstConseguidos;
        }

        //private void obtenerpreciosCombo()
        //{
        //    throw new NotImplementedException();
        //}

        private void obtenerCantidadesCombo(Combo combo)
        {

            int cantidadminima=0;
            foreach (ArticulosCombo item in combo.ArtsCombo)
            {


                //decimal cantidadNecesaria=0;
                //decimal cantidadArticulo = 0;
                decimal cantidadArticulo = 0;
                if (tipoVenta == EsquemaTipoVenta.VentaSuper)
                {

                    cantidadArticulo = (from con in listaVentaSuper
                                        where con.claveArticulo == item.claveArticulo
                                        select con.cantidad).FirstOrDefault();

                }
                else
                {
                    cantidadArticulo = (from con in listaVentaMayoreo
                                        where con.claveArticulo == item.claveArticulo
                                        select con.cantidad).FirstOrDefault();

                    decimal relacion = (from con in listaVentaMayoreo
                                                          where con.claveArticulo == item.claveArticulo
                                                          select con.relacionVenta).FirstOrDefault();

                    cantidadArticulo = cantidadArticulo * relacion;
                }

                    int cantidadcombos = 0;

                    cantidadcombos = (int)(cantidadArticulo / item.cantidadArticulo);

                    cantidadminima = cantidadcombos < cantidadminima ? cantidadcombos : cantidadminima == 0 ? cantidadcombos : cantidadminima;

                
            }



            //Agregar la cantidad minima de combos

            int ContadorLista =(from cons in listaVentaCombos
                                where cons.claveArticulo==combo.claveCombo
                                select cons).Count();

            if (ContadorLista == 0) {


                ArticuloPuntoVenta artPV = new ArticuloPuntoVenta(combo.idCombo, combo.claveCombo, combo.descCombo, cantidadminima, "PZ", 5, combo.precioCombo, combo.precioCombo*cantidadminima, 0, 0, 0, 0, false, receta, "", "", "", 1, false, 0, true, 0, cantidadminima,combo.idCombo,false,0);



                listaVentaCombos.Add(artPV);

            }
            else
            {
                decimal Cantidad = (from cons in listaVentaCombos
                                     where cons.claveArticulo == combo.claveCombo
                                    select cons.cantidad).FirstOrDefault();


                ArticuloPuntoVenta artPV2 = (from cons2 in listaVentaCombos
                                     where cons2.claveArticulo == combo.claveCombo
                                     select cons2).FirstOrDefault();

                listaVentaCombos.Remove(artPV2);


                ArticuloPuntoVenta artPV = new ArticuloPuntoVenta(combo.idCombo, combo.claveCombo, combo.descCombo, cantidadminima+ Cantidad, "PZ", 5, 0, 0, 0, 0, 0, 0, false, receta, "", "", "", 1, false, 0, true, 0, cantidadminima+ (int)Cantidad,combo.idCombo,false,0);



                listaVentaCombos.Add(artPV);



            }



            // quitar esa cantidad de las listas


            foreach(ArticulosCombo item in combo.ArtsCombo)
            {

                if (tipoVenta == EsquemaTipoVenta.VentaSuper)
                {

                    decimal cantidadRestar = cantidadminima * item.cantidadArticulo;

                    //Recorrer artículos que cumplen la promoción

                    //Obtener el artículo de la lista de venta
                    ArticuloPuntoVenta artPV = listaVentaSuper.Find(x => x.claveArticulo == item.claveArticulo);

                    //ArticuloPuntoVenta artPV = listaVentaSuper.Find(x => x.claveArticulo == item.claveArticulo);
                    ArticuloPuntoVenta artPV2 = (new ArticuloPuntoVenta(artPV));
                    //Calcular la cantidad a restar
                    artPV.cantidad -= cantidadRestar;
                    //Si la cantidad es 0 se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                    if (artPV.cantidad == 0)
                        //Quitar artículo de la lista de venta
                        listaVentaSuper.Remove(artPV);
                    //Si sobra cantidad se resta también a la cantidad
                    else
                    {
                        //Calcular el importe para restar
                        decimal importeArtQuitar = cantidadRestar * artPV.precioUnitario;
                        //Restar importe
                        artPV.importe -= importeArtQuitar;
                    }

                    artPV2.cantidad = cantidadRestar;
                    artPV2.idCombo=combo.idCombo;

                    bool existeEnLista = false;

                    foreach (ArticuloPuntoVenta a in listaComboDetalles)
                    {
                        if ((a.idArticulo == artPV2.idArticulo) && (a.idUnidad == artPV2.idUnidad) && (a.idCombo==artPV2.idCombo))
                        {
                            ultimoAgregado.esEdicion = esEdicion;
                            ultimoAgregado.cantidadOriginal = a.cantidad;

                            //a.cantidad = artPV.cantidad;
                            if (esEdicion)
                            {
                                a.cantidad = artPV2.cantidad;
                            }
                            else
                            {
                                a.cantidad = a.cantidad + artPV2.cantidad;
                            }

                            existeEnLista = true;
                        }
                    }

                    if (!existeEnLista)
                    {
                        listaComboDetalles.Insert(0, artPV2);
                        ultimoAgregado.esEdicion = false;
                        ultimoAgregado.cantidadOriginal = 0;
                    }

                }
                else
                {
                    decimal cantidadRestar = cantidadminima * item.cantidadArticulo;

                    //Recorrer artículos que cumplen la promoción

                    //Obtener el artículo de la lista de venta
                    ArticuloPuntoVenta artPV = listaVentaMayoreo.Find(x => x.claveArticulo == item.claveArticulo);

                    cantidadRestar = cantidadRestar / artPV.relacionVenta;
                    //ArticuloPuntoVenta artPV = listaVentaSuper.Find(x => x.claveArticulo == item.claveArticulo);
                    ArticuloPuntoVenta artPV2 = (new ArticuloPuntoVenta(artPV));
                    //Calcular la cantidad a restar
                    artPV.cantidad -= cantidadRestar;
                    //Si la cantidad es 0 se quita el artículo de la lista para no hacer cálculos de más en las promociones siguientes
                    if (artPV.cantidad == 0)
                        //Quitar artículo de la lista de venta
                        listaVentaMayoreo.Remove(artPV);
                    //Si sobra cantidad se resta también a la cantidad
                    else
                    {
                        //Calcular el importe para restar
                        decimal importeArtQuitar = cantidadRestar * artPV.precioUnitario;
                        //Restar importe
                        artPV.importe -= importeArtQuitar;
                    }

                    artPV2.cantidad = cantidadRestar;
                    artPV2.idCombo = combo.idCombo;

                    bool existeEnLista = false;

                    foreach (ArticuloPuntoVenta a in listaComboDetalles)
                    {
                        if ((a.idArticulo == artPV.idArticulo) && (a.idUnidad == artPV.idUnidad))
                        {
                            ultimoAgregado.esEdicion = esEdicion;
                            ultimoAgregado.cantidadOriginal = a.cantidad;

                            //a.cantidad = artPV.cantidad;
                            if (esEdicion)
                            {
                                a.cantidad = artPV2.cantidad;
                            }
                            else
                            {
                                a.cantidad = a.cantidad + artPV2.cantidad;
                            }

                            existeEnLista = true;
                        }
                    }

                    if (!existeEnLista)
                    {




                        listaComboDetalles.Insert(0, artPV2);
                        ultimoAgregado.esEdicion = false;
                        ultimoAgregado.cantidadOriginal = 0;
                    }

                }




            }



        }

        public void modoNuevoArticulo()
        {
            cantidadAEditar          = 0;
            tbCodigoArticulo.Enabled = true;
            esEdicion                = false;
            idUnidadEdicion          = 0;
            nuevoArticulo();
            tbCodigoArticulo.Focus();
        }

        private bool existenciaValida(ArticuloPuntoVenta artPV, bool vieneDeCotizacion)
        {
            decimal cantidad = 0;

            if (vieneDeCotizacion)
            {
                cantidad = artPV.cantidad;
            }
            else
            {
                if (tbCant.Text.Trim().Equals(""))
                {
                    cantidad = cantidadAnticipada;
                }
                else
                {
                    cantidad = Convert.ToDecimal(tbCant.Text.Trim());
                }
            }

            if (!unidadActualPesable)
            {
                cantidad = (int)(cantidad);
            }
                
            if (artPV.cantidadVenta == 0)
            {
                if (tipoVenta == EsquemaTipoVenta.VentaMayoreo || tipoVenta == EsquemaTipoVenta.Cotizacion)
                {
                    cantidad = cantidad * relacionVentaActual;
                }
            }
            else
            {
                cantidad = cantidad * artPV.cantidadVenta;
            }

            if (adicionalesActual != null)
            {
                if (adicionalesActual.vendeSinExistencia)
                {
                    artPV.vendeSinExistencia   = adicionalesActual.vendeSinExistencia;
                    idAlmacenPorArticuloActual = idAlmacen;
                    return true;
                }
                else
                {
                    //Result<Tuple<bool, int>> resExistencia = iAE.consultarExistenciaAlmacenPV(idArticulo, idAlmacen, Sesion.usuario.idSucursal, artPV.idCotizacion, cantidad, cantidadAEditar, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, (int)tipoVenta);
                    Result<Tuple<bool, int>> resExistencia = iAE.consultarExistenciaAlmacenPV(idArticulo, idAlmacen, Sesion.usuario.idSucursal, artPV.idCotizacion, (cantidad - cantidadAEditar), Sesion.usuario.idCaja, Sesion.usuario.idUsuario, (int)tipoVenta);

                    if (resExistencia.isSuccess())
                    {
                        Tuple<bool, int> exis = resExistencia.getResult();

                        if (exis.Item1)
                        {
                            idAlmacenPorArticuloActual = exis.Item2;
                            return true;
                        }
                        else
                        {
                            idAlmacenPorArticuloActual = 0;

                            if (!vieneDeCotizacion)
                            {
                                MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                cotizacionCargadaCompleta = false;
                            }
                                
                            return false;
                        }
                    }
                    else
                    {
                        if (!vieneDeCotizacion)
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Existencia"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            cotizacionCargadaCompleta = false;
                        }

                        return false;
                    }
                }
            }
            else
            {
                if (!vieneDeCotizacion)
                {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Adicionales del articulo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    cotizacionCargadaCompleta = false;
                }

                return false;
            }
        }

        public void agregarArticuloDesdeCampos()
        {
            if (idAlmacen != 0)
            {
                decimal cantidad = 0;
                bool puedeAgregarArticuloPorRecarga = true;


                //RESTRICCION RECARGAS GRID
                if ((listaVentaSuper.Count + listaVentaMayoreo.Count) > 0 && !esEdicion)
                {
                    if ((adicionalesActual.esRecarga || esRecarga ) ||(adicionalesActual.esServicio))
                    {
                        puedeAgregarArticuloPorRecarga = false;
                    }
                }

                if (puedeAgregarArticuloPorRecarga)
                {
                    if (adicionalesActual != null)
                    {
                        if (validador.camposArticuloValidos(unidadActualPesable, adicionalesActual.esRecarga,adicionalesActual.esServicio, esEdicion))
                        {
                            if (tbCant.Text.Trim().Equals(""))
                            {
                                cantidad = cantidadAnticipada;
                            }
                            else
                            {
                                cantidad = Convert.ToDecimal(tbCant.Text.Trim());
                            }

                            if (!unidadActualPesable && (cantidad % 1 > 0))
                            {
                                MessageBox.Show(Errores.NO_PESABLE_DECIMAL, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                if (unidadActualPesable && cantidad < Convert.ToDecimal("0.1"))
                                {
                                    MessageBox.Show("No puede vender menos de 100 gramos", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    //Si están editando un artículo y ponen cantidad 0, eliminar el artículo
                                    if (esEdicion && cantidad == 0)
                                    {
                                        MessageBox.Show(Errores.ARTICULO_ELIMINADO_POR_CANTIDAD_CERO, "Artículo Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                        cantidadEditadaCero(idArticulo);
                                    }
                                    //Si no, continuar con el flujo normal, agregar artículo al grid
                                    else
                                    {
                                        if (adicionalesActual.pideReceta && !esEdicion)
                                        {
                                            WFFolioReceta wfFolio = new WFFolioReceta();
                                            wfFolio.recetaIngresado += recibirFolioReceta;
                                            wfFolio.ShowDialog();
                                        }
                                        else
                                        {
                                            receta = null;
                                        }

                                        Result<Core.Modelos.Articulo> res = iAIG.consultaPorClaveOCodigoBarras(tbCodigoArticulo.Text);

                                        if (res.isSuccess())
                                        {
                                            Core.Modelos.Articulo a = res.getResult();
                                            int idUn = Convert.ToInt32(cmbUnidad.SelectedValue);
                                            bool esUnidadCompra = false;

                                            if (idUn == a.idUnidadCompra)
                                            {
                                                esUnidadCompra = true;
                                            }

                                            if (cantidadVenta > 0)
                                            {
                                                cantidad *= cantidadVenta;
                                            }

                                            ArticuloPuntoVenta artPV = new ArticuloPuntoVenta(a.idArticulo, tbCodigoArticulo.Text, tbNombreArticulo.Text, cantidad, cmbUnidad.Text, idUn, 0, 0, a.idAgrupadorArticulo, iva.Tasa, ieps.Tasa, 0, false, receta, a.claveFamilia, a.claveAgrupador, a.claveLineaNegocio, relacionVentaActual, unidadActualPesable, esUnidadCompra, idAlmacenPorArticuloActual, 0, a.cantidadVenta,0,a.cuota,a.contenido);
                                            ArticuloPuntoVenta artPVAux = new ArticuloPuntoVenta(a.idArticulo, tbCodigoArticulo.Text, tbNombreArticulo.Text, cantidad, cmbUnidad.Text, idUn, 0, 0, a.idAgrupadorArticulo, iva.Tasa, ieps.Tasa, 0, false, receta, a.claveFamilia, a.claveAgrupador, a.claveLineaNegocio, relacionVentaActual, unidadActualPesable, esUnidadCompra, idAlmacenPorArticuloActual, 0, a.cantidadVenta,0,a.cuota,a.contenido);
                                            agregarArticuloALista(artPV, false, artPVAux);
                                        }
                                        else
                                        {
                                            if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                                            {
                                                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(Errores.NO_AGREGAR_ES_RECARGA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    modoNuevoArticulo();
                }
            }
            else
            {
                MessageBox.Show(Errores.NO_ALMACEN_ELEGIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Si se eligió facturar con pago en efectivo, esta función valida que el tope de venta no sea mayor a 2000 pesos, en caso de pasar del monto, función regresara FALSE y el articulo no será agregado a la venta.
        /// </summary>
        private void topeVentaValido()
        {
            //if (facturaConEfectivo)
            //{

            //}
            //else {
            //    return true;
            //}
        }

        private void recibirFolioReceta(Receta _receta)
        {
            receta = _receta;
        }

        public void agregarArticulosCotizacion(List<ArticuloPuntoVenta> listaCotizacion)
        {
            foreach (ArticuloPuntoVenta a in listaCotizacion)
            {
                idCotizacionActual                         = a.idCotizacion;
                idArticulo                                 = a.idArticulo;
                relacionVentaActual                        = a.relacionVenta;
                Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(a.idArticulo);

                if (resAdicionales.isSuccess())
                {
                    adicionalesActual = resAdicionales.getResult();
                }
                    
                else
                {
                    adicionalesActual = null;
                }

                agregarArticuloALista(a, true, a);
            }

            if (!cotizacionCargadaCompleta)
            {
                MessageBox.Show(Errores.COTIZACION_CARGADA_INCOMPLETA_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Result<bool> resQ  = iCotizacion.quitarCotizacionApartada(idCotizacionActual);
            idCotizacionActual = 0;
        }

        public void agregarArticuloRecarga(ArticuloPuntoVenta a)
        {
            idArticulo                                 = a.idArticulo;
            relacionVentaActual                        = a.relacionVenta;
            Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(a.idArticulo);

            if (resAdicionales.isSuccess())
            {
                adicionalesActual = resAdicionales.getResult();
            }
            else
            {
                adicionalesActual = null;
            }
                

            agregarArticuloALista(a, false, a);
        }


        public void agregarArticuloServicio(ArticuloPuntoVenta a)
        {
            idArticulo = a.idArticulo;
            relacionVentaActual = a.relacionVenta;
            Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(a.idArticulo);

            if (resAdicionales.isSuccess())
            {
                adicionalesActual = resAdicionales.getResult();
            }
            else
            {
                adicionalesActual = null;
            }


            agregarArticuloALista(a, false, a);
        }



        public void agregarArticuloPromocion(ArticuloPuntoVenta a)
        {
            idArticulo = a.idArticulo;
            relacionVentaActual = a.relacionVenta;
            Result<ArticuloAdicionales> resAdicionales = iAA.consultaPorIdArticulo(a.idArticulo);

            if (resAdicionales.isSuccess())
            {
                adicionalesActual = resAdicionales.getResult();
            }
            else
            {
                adicionalesActual = null;
            }


            agregarArticuloALista(a, true, a);
        }

        public void limpiarCampos()
        {
            tbCodigoArticulo.Text = "";
            provErrores.SetError(tbCodigoArticulo, "");
            tbNombreArticulo.Text   = "";
            tbCant.Text             = "";
            cmbUnidad.SelectedValue = 0;
            idArticulo              = 0;
            cantidadAnticipada      = 1;
        }

        public void establecerIdCotizacion(int idCot)
        {
            idCotizacionActual = idCot;
        }

        public void establecerCantidadAnticipada(decimal cantidad)
        {
            cantidadAnticipada = cantidad;
        }

        public void establecerMovimiento(EsquemaTipoVenta tipoVenta)
        {
            this.tipoVenta = tipoVenta;
        }

        public void establecerUnidad()
        {
            if (EsquemaTipoVenta.VentaSuper.Equals(tipoVenta))
            {
                cmbUnidad.SelectedValue = idUnidadVentaActual;
            }
            else
            {
                cmbUnidad.SelectedValue = idUnidadCompraActual;
            }
        }

        private bool ventaSoloUnidadCompra()
        {
            Result<bool> res = iAIG.consultaVentaSoloUnidadCompra(idArticulo, Sesion.usuario.idSucursal, textoBusquedaClave);

            if (res.isSuccess())
            {
                return res.getResult();
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Bloquea o desbloquea los campos del artículo para no poder agregar más. Si el parametro viene en true, será bloqueada, si viene en false, será desboqueada.
        /// </summary>
        /// <param name="bloqueda"></param>
        public void ventaBloqueada(bool bloqueda)
        {
            if (bloqueda)
            {
                tbCant.Enabled           = false;
                tbCodigoArticulo.Enabled = false;
            }
            else
            {
                tbCant.Enabled           = true;
                tbCodigoArticulo.Enabled = true;
            }

            validador.limpiarErrorProvider();
        }

        public void agregarArticuloDesdeEscaner(string codigoBarras)
        {
            consultarArticuloPorClave(codigoBarras, true);

            if (adicionalesActual != null)
            {
                agregarArticuloDesdeCampos();
            }
        }

        public void establecerEsRecarga(bool _esRecarga)
        {
            esRecarga = _esRecarga;

            if (esRecarga)
            {
                ventaBloqueada(true);
            }
            else
            {
                ventaBloqueada(false);
                modoNuevoArticulo();
            }
        }

        public void establecerEsServicio(bool _esServicio)
        {
            esServicio = _esServicio;

            if (esServicio)
            {
                ventaBloqueada(true);
            }
            else
            {
                ventaBloqueada(false);
                modoNuevoArticulo();
            }
        }

        public void limpiarArticulo()
        {
            idCotizacionActual        = 0;
            tbNombreArticulo.Text     = "";
            tbNombreArticulo.Text     = "";
            tbCant.Text               = "";
            cmbUnidad.SelectedIndex   = 0;
            unidadActualPesable       = false;
            adicionalesActual         = null;
            receta                    = null;
            cantidadAEditar           = 0;
            textoBusquedaClave        = "";
            cotizacionCargadaCompleta = true;
            idUnidadCompraActual      = 0;
            idUnidadVentaActual       = 0;
            idUnidadEdicion           = 0;
            relacionVentaActual       = 0;
            relacionCompraActual      = 0;
            idArticulo                = 0;
            cantidadAnticipada        = 1;
            lbPrecioSugerido.Text     = "";
            lbPrecioVenta.Text        = "";
            esEdicion                 = false;
        }

        public bool eliminarArticulosExistencia(List<ArticuloPuntoVenta> listaEliminados)
        {
            decimal monto  = 0;
            int eliminados = 0;

            foreach (ArticuloPuntoVenta c in listaEliminados)
            {
                monto      = monto + c.importeUI;
                eliminados = eliminados + 1;
            }

            Result<int> res = iAE.ActualizarCancelacion(eliminados, monto, listaEliminados, idAlmacen, Sesion.usuario.idSucursal, Sesion.usuario.idCaja, Sesion.usuario.idUsuario, (int)tipoVenta);

            if (res.isSuccess())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void establecerIdAlmacen(int idAlmacen)
        {
            this.idAlmacen = idAlmacen;
        }

        public bool valorEsRecarga()
        {
            return esRecarga;
        }

        public bool valorEsServicio()
        {
            return esServicio;
        }

        public void establecerFacturaConEfectivo(bool facturaConEfectivo)
        {
            this.facturaConEfectivo = facturaConEfectivo;
        }

        /*public List<ArticuloPuntoVenta> obtenerListaAuxiliar()
        {
            return listaAuxiliarVerificadoraPrecios;
        }*/

        public UltimoArticuloAgregado obtenerUltimoArticuloAgregado()
        {
            ultimoAgregado.articulo = ultimoArticuloAgregado;
            return ultimoAgregado;
        }

        /*public void eliminarArticuloEnListaAuxiliar(int idArt)
        {
            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                listaAuxiliarVerificadoraPrecios.Clear();

                foreach (ArticuloPuntoVenta a in listaVentaSuper)
                {
                    listaAuxiliarVerificadoraPrecios.Add(new ArticuloPuntoVenta(a));
                }
            }
            else
            {
                listaAuxiliarVerificadoraPrecios.Clear();

                foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
                {
                    listaAuxiliarVerificadoraPrecios.Add(new ArticuloPuntoVenta(a));
                }
            }

            listaAuxiliarAlterada(listaAuxiliarVerificadoraPrecios);
        }*/

        public void focusSobreCampoClaveArticulo()
        {
            tbCodigoArticulo.Select();
        }

        public decimal obtenerImporteTotalSuper()
        {
            decimal total = 0;
            decimal totalSinDescuento = 0;

            foreach (ArticuloPuntoVenta a in listaVentaSuper)
            {
                int contador = (from ac in listaArticulosCostoClientes
                                where ac == a.idArticulo
                                select ac).Count();

                bool existeArticulo = contador > 0 ? true : false;

                if (!existeArticulo)
                    totalSinDescuento += a.importeUI;

                total += a.importeUI;
            }

            VariablesGlobales.totalSinDescuento = totalSinDescuento;

            return Herramientas.formatoDecimal(total);
        }

        public decimal obtenerImporteTotalCombo()
        {
            decimal total = 0;
            

            foreach (ArticuloPuntoVenta a in listaVentaCombos)
            {
                total += a.importeUI;
            }
            
            return Herramientas.formatoDecimal(total);
        }


        public bool hayArticulosRecarga()
        {
            bool existe = false;

            foreach (ArticuloPuntoVenta a in listaVentaSuper)
            {
                if (a.claveLineaNegocio == "T")
                {
                    existe= true;
                }
            }

            foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
            {
                if (a.claveLineaNegocio == "T")
                {
                    existe = true;
                }
            }

            return existe;
        }

        public bool hayArticulosServicio()
        {
            bool existe = false;

            foreach (ArticuloPuntoVenta a in listaVentaSuper)
            {
                if (a.claveArticulo.Contains("SX"))
                {
                    existe = true;
                }
            }

            foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
            {
                if (a.claveArticulo.Contains("SX"))
                {
                    existe = true;
                }
            }

            return existe;
        }

        public decimal obtenerImporteTotalMayoreo()
        {
            decimal total = 0;
            decimal totalSinDescuento = VariablesGlobales.totalSinDescuento;
            foreach (ArticuloPuntoVenta a in listaVentaMayoreo)
            {
                int contador = (from ac in listaArticulosCostoClientes
                                where ac == a.idArticulo
                                select ac).Count();

                bool existeArticulo = contador > 0 ? true : false;

                if (!existeArticulo)
                    totalSinDescuento += a.importeUI;

                total += a.importeUI;
            }
            VariablesGlobales.totalSinDescuento = totalSinDescuento;
            return Herramientas.formatoDecimal(total);
        }
    }

}