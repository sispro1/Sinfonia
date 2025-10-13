using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.Articulo;
using Repositorio.Articulo;
using Repositorio.Catalogo;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.Catalogo;

namespace WindowsForms.Articulo
{
    public partial class WFArticulos : WindowsFormMonitoreable
    {
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;

        ICodigo iCodigo;
        IArticuloInfoGeneralABC iArticulo;
        ISubcategoriaABC iSubcategoria;
        List<Subcategoria> subcategorias;
        ILineaNegocioABC iLinea;
        List<LineaNegocio> lineas;
        IMarca iMarca;
        List<Marca> marcas;
        ISubmarca iSubmarca;
        List<Submarca> submarcas;
        List<AgrupadorArticulo> agrupadores;
        IFamilia iFamilia;
        List<Familia> familias;
        IAgrupadorArticulo iAgrupador;
        IUnidadesDeMedida iUnidad;
        List<UnidadDeMedida> unidades;
        IImpuestoRespositorio iImpuesto;
        List<Impuesto> impuestos;
        IArticuloPrecioABC iArtPrecio;
        int idArticulo = 0;
        Core.Modelos.Articulo articulo;
        bool editar;
        bool editarPrecio;
        bool costos;
        int noOrden = 0;
        int idArticuloPrecio;
        public bool combosCargados = true;
        public String errorCarga = "";
        private string codBar1 = "";
        private string codBar2 = "";

        private WFArticuloProveedor wfArtProv;
        private WFCodigoEquivalente wfCodEq;
        private WFArticuloOferta wfOfertas;
        private WFArticuloExistencia wfExist;
        private WFArticuloAdicionales wfAdic;

        private int pestañaAnterior = 0;

        //Constantes para la tabla precios
        private const int ID_ARTICULO_PRECIO = 0;
        private const int ID_ARTICULO = 1;
        private const int NO_ORDEN = 2;
        private const int PRECIO_VENTA = 3;
        private const int CANTIDAD = 4;
        private const int MARGEN_UTILIDAD = 5;
        private const int UTILIDAD = 6;
        private const int FECHA_MODIFICACION = 7;
        private const int FECHA_ALTA = 8;

        private Decimal utilidadMinima;
        private UnidadDeMedida unidadCompra;
        private UnidadDeMedida unidadVenta;
        decimal cantidadParaPrimerOrden = 0;

        public WFArticulos(ICodigo iCodigo, IArticuloInfoGeneralABC iArticulo, ISubcategoriaABC iSubcategoria, ILineaNegocioABC iLinea, IMarca iMarca, ISubmarca iSubmarca, IAgrupadorArticulo iAgrupador, IUnidadesDeMedida iUnidad, IImpuestoRespositorio iImpuesto, IArticuloPrecioABC iArtPrecio, IFamilia _iFamilia)
        {
            InitializeComponent();

            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPrecios.DefaultCellStyle = dataGridViewCellStyle2;

            this.iCodigo = iCodigo;
            this.iArticulo = iArticulo;
            this.iSubcategoria = iSubcategoria;
            this.iLinea = iLinea;
            this.iMarca = iMarca;
            this.iSubmarca = iSubmarca;
            this.iAgrupador = iAgrupador;
            this.iFamilia = _iFamilia;
            this.iUnidad = iUnidad;
            this.iImpuesto = iImpuesto;
            this.iArtPrecio = iArtPrecio;
            llenarFamilias();
            llenarSubcategorias();
            llenarLineaNegocio();
            llenarMarcas();
            llenarSubmarcas(0);
            llenarAgrupadores();
            llenarUnidades();
            llenarImpuestos();
            limpiarErroresCombos();
            if (!errorCarga.Equals(""))
            {
                return;
            }
            else
            {
                cargaDePestañas();
                editar = false;

                daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
            }
            //combosCargados = true;
            tbClave.Select();
        }
        public void focusEnCampoClave() {
            groupBox1.Focus();
            tbClave.Focus();
            tbBarras1.Focus();
        }

        private void limpiarErroresCombos()
        {
            proveedorErrores.SetError(cmbFamilia, "");
            proveedorErrores.SetError(cbAgrupadorArticulo, "");
            proveedorErrores.SetError(cbLineaNegocio, "");
            proveedorErrores.SetError(cbSubcategoria, "");
            proveedorErrores.SetError(cbMarca, "");
            proveedorErrores.SetError(cbSubmarca, "");
            proveedorErrores.SetError(cbIVACompra, "");
            proveedorErrores.SetError(cbIVAVenta, "");
            proveedorErrores.SetError(cbIEPSCompra, "");
            proveedorErrores.SetError(cbIEPSVenta, "");
            proveedorErrores.SetError(cbUnidadCompra, "");
            proveedorErrores.SetError(cbUnidadVenta, "");
        }

        private void cargaDePestañas()
        {
            wfArtProv = new WFArticuloProveedor(new DAOArticuloProveedor(), new DAOProveedor());
            wfCodEq = new WFCodigoEquivalente(new DAOArticuloCodigoEquivalente());
            wfOfertas = new WFArticuloOferta(new DAOArticuloOferta(), new DAOArticulo(), new DAOUnidadDeMedida());
            wfExist = new WFArticuloExistencia(new DAOAlmacen(), new DAOArticuloExistencia(), new DAOUnidadDeMedida(), new DAOArticulo());
            wfAdic = new WFArticuloAdicionales(new DAOArticuloAdicionales(), new DAOArticuloSucursalMayoreo(), new DAOSucursal());

            wfArtProv.TopLevel = false;
            wfArtProv.Visible = true;
            wfArtProv.FormBorderStyle = FormBorderStyle.None;
            wfArtProv.Dock = DockStyle.Fill;
            tabControl1.TabPages[1].Controls.Add(wfArtProv);

            wfExist.TopLevel = false;
            wfExist.Visible = true;
            wfExist.FormBorderStyle = FormBorderStyle.None;
            wfExist.Dock = DockStyle.Fill;
            tabControl1.TabPages[2].Controls.Add(wfExist);

            wfCodEq.TopLevel = false;
            wfCodEq.Visible = true;
            wfCodEq.FormBorderStyle = FormBorderStyle.None;
            wfCodEq.Dock = DockStyle.Fill;
            tabControl1.TabPages[3].Controls.Add(wfCodEq);

            wfOfertas.TopLevel = false;
            wfOfertas.Visible = true;
            wfOfertas.FormBorderStyle = FormBorderStyle.None;
            wfOfertas.Dock = DockStyle.Fill;
            tabControl1.TabPages[4].Controls.Add(wfOfertas);

            wfAdic.TopLevel = false;
            wfAdic.Visible = true;
            wfAdic.FormBorderStyle = FormBorderStyle.None;
            wfAdic.Dock = DockStyle.Fill;
            tabControl1.TabPages[5].Controls.Add(wfAdic);
        }

        public void llenarSubcategorias()
        {
            Result<List<Subcategoria>> res = iSubcategoria.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                subcategorias = res.getResult();
                foreach (var sub in subcategorias)
                {
                    combo.Add(sub.IdSubcategoria, sub.Descripcion);
                }

                cbSubcategoria.DataSource = new BindingSource(combo, null);
                cbSubcategoria.DisplayMember = "Value";
                cbSubcategoria.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Subcategorías.") + "\n";
            }
        }

        public void llenarLineaNegocio()
        {
            Result<List<LineaNegocio>> res = iLinea.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                lineas = res.getResult();
                foreach (var linea in lineas)
                {
                    combo.Add(linea.IdLineaNegocio, linea.Descripcion);
                }

                cbLineaNegocio.DataSource = new BindingSource(combo, null);
                cbLineaNegocio.DisplayMember = "Value";
                cbLineaNegocio.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Líneas de negocio.") + "\n";
            }
        }

        public void llenarMarcas()
        {
            Result<List<Marca>> res = iMarca.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                marcas = res.getResult();
                foreach (var marca in marcas)
                {
                    combo.Add(marca.ID, marca.Descripcion);
                }

                cbMarca.DataSource = new BindingSource(combo, null);
                cbMarca.DisplayMember = "Value";
                cbMarca.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Marcas.") + "\n";
            }
        }

        public void llenarSubmarcas(int idMarca)
        {
            if (idMarca != 0)
            {
                Result<List<Submarca>> res = iSubmarca.consultaPorMarca(idMarca);
                if (res.isSuccess())
                {
                    submarcas = res.getResult();
                }
                else
                {
                    if (res.getError()._message == Errores.SIN_RESULTADOS)
                    {
                        cbSubmarca.Enabled = false;
                        cbSubmarca.SelectedIndex = 0;
                        //MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Submarca"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show("No hay Submarcas para marca :marca.".Replace(":marca", cbMarca.GetItemText(cbMarca.SelectedItem)), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Submarca"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                submarcas = new List<Submarca>();
            }

            Dictionary<int, String> combo = new Dictionary<int, String>();
            combo.Add(0, "-- SELECCIONE --");


            foreach (var submarca in submarcas)
            {
                combo.Add(submarca.IdSubmarca, submarca.Descripcion);
            }

            cbSubmarca.DataSource = new BindingSource(combo, null);
            cbSubmarca.DisplayMember = "Value";
            cbSubmarca.ValueMember = "Key";
        }

        private void cargarSubmarcaPorMarca(object sender, EventArgs e)
        {
            if (cbMarca.SelectedIndex == 0)
            {
                if (combosCargados)
                    proveedorErrores.SetError(cbMarca, Errores.NO_VACIO);
                cbSubmarca.Enabled = false;
                cbSubmarca.SelectedIndex = 0;
            }
            else
            {
                Console.WriteLine("CARGARSUBMARCAPORMARCA");
                proveedorErrores.SetError(cbMarca, "");
                cbSubmarca.Enabled = true;
                llenarSubmarcas(((KeyValuePair<int, String>)cbMarca.SelectedItem).Key);
            }

        }
        public void llenarFamilias()
        {
            //<<<<<<
            Result<List<Familia>> res = iFamilia.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                familias = res.getResult();
                foreach (var f in familias)
                {
                    combo.Add(f.ID, f.Descripcion);
                }

                cmbFamilia.DataSource = new BindingSource(combo, null);
                cmbFamilia.DisplayMember = "Value";
                cmbFamilia.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Agrupadores de artículo.") + "\n";
            }
        }
        public void llenarAgrupadores()
        {
            Result<List<AgrupadorArticulo>> res = iAgrupador.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                agrupadores = res.getResult();
                foreach (var agrupador in agrupadores)
                {
                    combo.Add(agrupador.IdAgrupadorArticulo, agrupador.Descripcion);
                }

                cbAgrupadorArticulo.DataSource = new BindingSource(combo, null);
                cbAgrupadorArticulo.DisplayMember = "Value";
                cbAgrupadorArticulo.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Agrupadores de artículo.") + "\n";
            }
        }

        public void llenarUnidades()
        {
            Result<List<UnidadDeMedida>> res = iUnidad.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, " -- ");
                unidades = res.getResult();
                foreach (var unidad in unidades)
                {
                    combo.Add(unidad.idUnidadDeMedida, unidad.descripcion);
                }

                cbUnidadCompra.DataSource = new BindingSource(combo, null);
                cbUnidadCompra.DisplayMember = "Value";
                cbUnidadCompra.ValueMember = "Key";

                cbUnidadVenta.DataSource = new BindingSource(combo, null);
                cbUnidadVenta.DisplayMember = "Value";
                cbUnidadVenta.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Unidades de medida.") + "\n";
            }
        }
        public void llenarAgrupadorFamilia()
        {
            Result<List<AgrupadorArticulo>> res = iAgrupador.consultarCatalogoPorFamilia(Convert.ToInt32(cmbFamilia.SelectedValue));
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                agrupadores = res.getResult();
                foreach (var agrupador in agrupadores)
                {
                    combo.Add(agrupador.IdAgrupadorArticulo, agrupador.Descripcion);
                }

                cbAgrupadorArticulo.DataSource = new BindingSource(combo, null);
                cbAgrupadorArticulo.DisplayMember = "Value";
                cbAgrupadorArticulo.ValueMember = "Key";
                cbAgrupadorArticulo.Enabled = true;

                if (articulo != null)
                {
                    if (articulo.idAgrupadorArticulo > 0)
                    {
                        cbAgrupadorArticulo.SelectedValue = articulo.idAgrupadorArticulo;
                    }
                }
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Agrupadores de artículo.") + "\n";
                cbAgrupadorArticulo.Enabled = false;
            }
        }

        public void llenarImpuestos()
        {
            Result<List<Impuesto>> res = iImpuesto.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> comboIVA = new Dictionary<int, String>();
                Dictionary<int, String> comboIEPS = new Dictionary<int, String>();
                comboIVA.Add(0, " -- ");
                comboIEPS.Add(0, " -- ");
                impuestos = res.getResult();
                foreach (var impuesto in impuestos)
                {
                    Regex Val = new Regex(@"(\s*\d*)*I.?V.?A(\s*\d*)*");
                    Regex ValIEPS = new Regex(@"(\s*\d*)*I.?E.?P.?(\s*\d*)*");
                    if (Val.IsMatch(impuesto.Descripcion))
                    {
                        comboIVA.Add(impuesto.IdImpuesto, impuesto.Tasa.ToString());
                    }
                    else if (ValIEPS.IsMatch(impuesto.Descripcion))
                    {
                        comboIEPS.Add(impuesto.IdImpuesto, impuesto.Tasa.ToString());
                    }

                }

                cbIVACompra.DataSource = new BindingSource(comboIVA, null);
                cbIVACompra.DisplayMember = "Value";
                cbIVACompra.ValueMember = "Key";

                cbIVAVenta.DataSource = new BindingSource(comboIVA, null);
                cbIVAVenta.DisplayMember = "Value";
                cbIVAVenta.ValueMember = "Key";

                cbIEPSCompra.DataSource = new BindingSource(comboIEPS, null);
                cbIEPSCompra.DisplayMember = "Value";
                cbIEPSCompra.ValueMember = "Key";

                cbIEPSVenta.DataSource = new BindingSource(comboIEPS, null);
                cbIEPSVenta.DisplayMember = "Value";
                cbIEPSVenta.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Impuestos.") + "\n";
            }
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                if (camposValidos())
                {
                    Core.Modelos.Articulo a = crearArticulo();
                    Result<int> res = null;
                    if (editar)
                    {
                        res = iArticulo.Actualizar(a);
                        if (res.isSuccess())
                        {
                            idArticulo = res.getResult();
                            articulo = new Core.Modelos.Articulo(idArticulo, a);
                            pintarArticulo(a);
                            llenarPrecios(idArticulo);
                            MessageBox.Show("Actualizado exitoso.", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        res = iArticulo.guardar(a);
                        if (res.isSuccess())
                        {
                            idArticulo = res.getResult();
                            a.tasaIVAVenta = Decimal.Parse(((KeyValuePair<int, String>)cbIVAVenta.SelectedItem).Value);
                            a.tasaIVACompra = Decimal.Parse(((KeyValuePair<int, String>)cbIVACompra.SelectedItem).Value);
                            a.tasaIEPSVenta = Decimal.Parse(((KeyValuePair<int, String>)cbIEPSVenta.SelectedItem).Value);
                            a.tasaIEPSCompra = Decimal.Parse(((KeyValuePair<int, String>)cbIEPSCompra.SelectedItem).Value);
                            articulo = new Core.Modelos.Articulo(idArticulo, a);
                            chkCompra.Checked = false;
                            pintarArticulo(a);
                            llenarPrecios(idArticulo);
                            costos = true;
                            MessageBox.Show("Guardado exitoso.", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("No tienes permiso para guardar", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                tbClave.Text = "";
                tbClave.Enabled = true;
                tbClaveSat.Text = "";
                tbClaveSat.Enabled = true;
                tbBarras1.Text = "";
                tbBarras2.Text = "";
                cbAgrupadorArticulo.SelectedValue = 0;
                cbLineaNegocio.SelectedValue = 0;
                cbSubcategoria.SelectedValue = 0;
                cbMarca.SelectedValue = 0;
                cbSubmarca.SelectedValue = 0;
                tbDescSuper.Text = "";
                tbDescMayoreo.Text = "";
                tbTipo.Text = "";
                cbUnidadCompra.SelectedValue = 0;
                cbUnidadVenta.SelectedValue = 0;
                tbRelacionVenta.Text = "";
                chkInventariable.Checked = true;
                cbIVACompra.SelectedValue = 0;
                cbIVAVenta.SelectedValue = 0;
                cbIEPSCompra.SelectedValue = 0;
                cbIEPSVenta.SelectedValue = 0;
                chkActivo.Checked = true;
                chkActivo.Enabled = false;
                idArticulo = 0;
                articulo = null;
                chkCompra.Checked = false;
                chkCompra.Enabled = false;
                tbUltimoCostoCompra.Text = "";
                tbUltimoCostoVenta.Text = "";
                lblCostoPromedio.Text = "$ 00.00 pesos";
                editar = false;
                tbClave.Focus();
                cmbFamilia.SelectedIndex = 0;
                cbAgrupadorArticulo.Enabled = false;

                codBar1 = "";
                codBar2 = "";

                btnGuardar.Text = "Guardar";

                unidadCompra = null;
                unidadVenta = null;
                utilidadMinima = 0;

                proveedorErrores.SetError(tbClave, "");
                proveedorErrores.SetError(tbClaveSat, "");
                proveedorErrores.SetError(tbDescSuper, "");
                proveedorErrores.SetError(tbDescMayoreo, "");
                proveedorErrores.SetError(tbBarras1, "");
                proveedorErrores.SetError(tbBarras2, "");
                proveedorErrores.SetError(tbRelacionVenta, "");
                proveedorErrores.SetError(cbAgrupadorArticulo, "");
                proveedorErrores.SetError(cbLineaNegocio, "");
                proveedorErrores.SetError(cbSubcategoria, "");
                proveedorErrores.SetError(cbMarca, "");
                proveedorErrores.SetError(cbSubmarca, "");
                proveedorErrores.SetError(cbIVACompra, "");
                proveedorErrores.SetError(cbIVAVenta, "");
                proveedorErrores.SetError(cbIEPSCompra, "");
                proveedorErrores.SetError(cbIEPSVenta, "");
                proveedorErrores.SetError(cbUnidadCompra, "");
                proveedorErrores.SetError(cbUnidadVenta, "");
                proveedorErrores.SetError(tbUltimoCostoCompra, "");

                //Precios
                tbCantidadCambioPrecio.Enabled = false;
                tbMargenUtilidad.Enabled = false;
                tbPrecioVenta.Enabled = false;

                tbMargenUtilidad.Text = "";
                tbPrecioVenta.Text = "";
                tbCantidadCambioPrecio.Text = "";
                tbUtilidad.Text = "";

                proveedorErrores.SetError(tbMargenUtilidad, "");
                proveedorErrores.SetError(tbPrecioVenta, "");
                proveedorErrores.SetError(tbCantidadCambioPrecio, "");
                proveedorErrores.SetError(tbUtilidad, "");

                editarPrecio = false;
                dgvPrecios.DataSource = null;

                btnAgregar.Enabled = false;
                btnQuitar.Enabled = false;
                this.Text = "Artículo";
                costos = false;

                wfOfertas.limpiarCampos();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = null;
            if (editar)
            {
                control = new ControlAutorizacionesIU(EsquemaModulos.articulo, EsquemaPermisos.edicion, "Autorizacion para editar");
            }
            else
            {
                control = new ControlAutorizacionesIU(EsquemaModulos.articulo, EsquemaPermisos.alta, "Autorizacion para guardar");
            }
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
            control.verificaAutorizacion();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void fldClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorClave(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Articulos, tbClave.Text);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(manejoResultadoBusquedaAvanzada);
                busquedaAvanzada.ShowDialog();
            }
        }

        private void fldDescSuper_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorDescSup(sender, e);
            }
            else if (e.Control && e.KeyValue == 66)
            {
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Articulos, tbDescSuper.Text);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(manejoResultadoBusquedaAvanzada);
                busquedaAvanzada.ShowDialog();
            }
        }

        public Core.Modelos.Articulo crearArticulo()
        {
            String clave = tbClave.Text.Trim();
            String claveSAT = tbClaveSat.Text.Trim();
            String codigoBarras1 = tbBarras1.Text.Trim();
            String codigoBarras2 = tbBarras2.Text.Trim();
            int idFamilia = ((KeyValuePair<int, String>)cmbFamilia.SelectedItem).Key;
            int idAgrupadorArticulo = 0;
            if (cbAgrupadorArticulo.SelectedItem != null)
                idAgrupadorArticulo = ((KeyValuePair<int, String>)cbAgrupadorArticulo.SelectedItem).Key;
            int idLineaNegocio = ((KeyValuePair<int, String>)cbLineaNegocio.SelectedItem).Key;
            int idSubcategoria = ((KeyValuePair<int, String>)cbSubcategoria.SelectedItem).Key;
            int idMarca = ((KeyValuePair<int, String>)cbMarca.SelectedItem).Key;
            int idSubmarca = ((KeyValuePair<int, String>)cbSubmarca.SelectedItem).Key;
            String descSuper = tbDescSuper.Text.Trim();
            String descMayoreo = tbDescMayoreo.Text.Trim();
            String tipo = tbTipo.Text.Trim();
            int idUnidadCompra = ((KeyValuePair<int, String>)cbUnidadCompra.SelectedItem).Key;
            int idUnidadVenta = ((KeyValuePair<int, String>)cbUnidadVenta.SelectedItem).Key;
            Decimal relacionCompra = Convert.ToDecimal(tbRelacionCompra.Text);
            Decimal relacionVenta = Convert.ToDecimal(tbRelacionVenta.Text);
            bool esInventariable = chkInventariable.Checked;
            int idIVACompra = ((KeyValuePair<int, String>)cbIVACompra.SelectedItem).Key;
            int idIVAVenta = ((KeyValuePair<int, String>)cbIVAVenta.SelectedItem).Key;
            int idIEPSCompra = ((KeyValuePair<int, String>)cbIEPSCompra.SelectedItem).Key;
            int idIEPSVenta = ((KeyValuePair<int, String>)cbIEPSVenta.SelectedItem).Key;
            bool activo = chkActivo.Checked;
            Decimal costoUltimo = Convert.ToDecimal(tbUltimoCostoCompra.Text);

            Core.Modelos.Articulo a = new Core.Modelos.Articulo(clave, claveSAT, codigoBarras1, codigoBarras2, idAgrupadorArticulo, idLineaNegocio, idSubcategoria, idMarca, idSubmarca, descSuper, descMayoreo, tipo, idUnidadCompra, idUnidadVenta, relacionCompra, relacionVenta, esInventariable, idIVACompra, idIVAVenta, idIEPSCompra, idIEPSVenta, activo, costoUltimo, idFamilia);

            return a;
        }

        public void pintarArticulo(Core.Modelos.Articulo a)
        {
            string formatoDecimal = "0.0";

            tbClave.Text = a.clave;
            tbClaveSat.Text = a.claveSAT;
            tbBarras1.Text = a.codigoBarras1;
            tbBarras2.Text = a.codigoBarras2;
            cmbFamilia.SelectedValue = a.idFamilia;
            cbAgrupadorArticulo.SelectedValue = a.idAgrupadorArticulo;
            cbLineaNegocio.SelectedValue = a.idLineaNegocio;
            cbSubcategoria.SelectedValue = a.idSubcategoria;
            cbMarca.SelectedValue = a.idMarca;
            cbSubmarca.SelectedValue = a.idSubmarca;
            tbDescSuper.Text = a.descSuper;
            tbDescMayoreo.Text = a.descMayoreo;
            tbTipo.Text = a.tipo;
            cbUnidadCompra.SelectedValue = a.idUnidadCompra;
            cbUnidadVenta.SelectedValue = a.idUnidadVenta;
            tbRelacionCompra.Text = a.relacionCompra.ToString(formatoDecimal);
            tbRelacionVenta.Text = a.relacionVenta.ToString(formatoDecimal);
            chkInventariable.Checked = a.esInventariable;
            cbIVACompra.SelectedValue = a.idIVACompra;
            cbIVAVenta.SelectedValue = a.idIVAVenta;
            cbIEPSCompra.SelectedValue = a.idIEPSCompra;
            cbIEPSVenta.SelectedValue = a.idIEPSVenta;
            chkActivo.Checked = a.activo;
            tbUltimoCostoCompra.Text = a.costoUltimo.ToString("F");
            lblCostoPromedio.Text = "$ " + a.costoPromedio.ToString("F") + " pesos";

            codBar1 = a.codigoBarras1;
            codBar2 = a.codigoBarras2;

            chkCompra.Enabled = true;
            chkActivo.Enabled = true;
            tbClave.Enabled = false;
            tbClaveSat.Enabled = false;
            btnGuardar.Text = "Actualizar";
            editar = true;
            wfAdic.cargarDatos(idArticulo);
            utilidadMinima = wfAdic.utilidadMinima;
            unidadCompra = unidades[cbUnidadCompra.SelectedIndex - 1];
            unidadVenta = unidades[cbUnidadVenta.SelectedIndex - 1];
            Console.WriteLine("utilidad minima: " + utilidadMinima);
        }

        private void fldRelacionCompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }

            return;
        }

        private void fldRelacionVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }

            return;
        }

        private void fldBarras1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void fldBarras2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void fldClave_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void fldClaveSat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void fldDescSuper_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool val = Validador.esAlfanumericoConCaracteresEspeciales(texto);
            if (val || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else {
                e.Handled = true;
            }
        }

        private void fldDescMayoreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool val = Validador.esAlfanumericoConCaracteresEspeciales(texto);
            if (val || char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void fldTipo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";

            if (string.IsNullOrWhiteSpace(tbClave.Text))
            {
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave") + "\n";
                proveedorErrores.SetError(tbClave, Errores.NO_VACIO);
                valido = false;
            }

            else if (!Validador.esAlfanumerico(tbClave.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave") + "\n";
                proveedorErrores.SetError(tbClave, Errores.NO_ALFANUMERICO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbClaveSat.Text))
            {
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                proveedorErrores.SetError(tbClaveSat, Errores.NO_VACIO);
                valido = false;
            }

            else if (!Validador.esAlfanumerico(tbClaveSat.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                proveedorErrores.SetError(tbClaveSat, Errores.NO_ALFANUMERICO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbDescSuper.Text))
            {
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción Super") + "\n";
                proveedorErrores.SetError(tbDescSuper, Errores.NO_VACIO);
                valido = false;
            }
            else if (!Validador.esAlfanumericoConCaracteresEspeciales(tbDescSuper.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripcion Super") + "\n";
                proveedorErrores.SetError(tbDescSuper, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbDescMayoreo.Text))
            {
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción Mayoreo") + "\n";
                proveedorErrores.SetError(tbDescMayoreo, Errores.NO_VACIO);
                valido = false;
            }
            else if (!Validador.esAlfanumericoConCaracteresEspeciales(tbDescMayoreo.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripcion Mayoreo") + "\n";
                proveedorErrores.SetError(tbDescMayoreo, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                valido = false;
            }
            if (!string.IsNullOrWhiteSpace(tbBarras1.Text))
            {
                if (!codBar1.Equals(tbBarras1.Text))
                {
                    if (!Validador.esAlfanumericoConEspacio(tbBarras1.Text))
                    {
                        mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Código de barras 1") + "\n";
                        proveedorErrores.SetError(tbBarras1, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                        valido = false;
                    }
                    else
                    {
                        Result<bool> result = iCodigo.buscaCodigoEnArticuloYEquivalente(tbBarras1.Text);
                        if (result.isSuccess())
                        {
                            if (result.getResult())
                            {
                                mensaje += Errores.NO_DUPLICADO.Replace(":campo", "Código de barras 1") + "\n";
                                valido = false;
                            }
                        }
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(tbBarras2.Text))
            {
                if (codBar2 == null || !codBar2.Equals(tbBarras2.Text))
                {
                    if (tbBarras2.Text.Equals(tbBarras1.Text))
                    {
                        mensaje = mensaje + Errores.CODIGO_IGUAL + "\n";
                        proveedorErrores.SetError(tbBarras2, Errores.CODIGO_IGUAL);
                        valido = false;
                    }
                    else
                    {
                        if (!Validador.esAlfanumericoConEspacio(tbBarras2.Text))
                        {
                            mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Código de barras 2") + "\n";
                            proveedorErrores.SetError(tbBarras2, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                            valido = false;
                        }
                        else
                        {
                            Result<bool> result = iCodigo.buscaCodigoEnArticuloYEquivalente(tbBarras2.Text);
                            if (result.isSuccess())
                            {
                                if (result.getResult())
                                {
                                    mensaje += Errores.NO_DUPLICADO.Replace(":campo", "Código de barras 2") + "\n";
                                    valido = false;
                                }
                            }
                        }
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(tbRelacionVenta.Text))
            {
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Relación Venta") + "\n";
                proveedorErrores.SetError(tbRelacionVenta, Errores.NO_VACIO);
                valido = false;
            }
            else if (Convert.ToDecimal(tbRelacionVenta.Text) <= 0)
            {
                mensaje = mensaje + Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Relación Venta") + "\n";
                proveedorErrores.SetError(tbRelacionVenta, Errores.NO_VACIO);
                valido = false;
            }
            if (cbLineaNegocio.SelectedIndex == 0)
            {
                mensaje = mensaje + "LÍnea de negocio debe estar seleccionada.\n";
                proveedorErrores.SetError(cbLineaNegocio, Errores.NO_VACIO);
                valido = false;
            }
            if (cmbFamilia.SelectedIndex == 0)
            {
                mensaje = mensaje + "Familia debe estar seleccionada.\n";
                proveedorErrores.SetError(cmbFamilia, Errores.NO_VACIO);
                valido = false;
            }
            if (cbSubcategoria.SelectedIndex == 0)
            {
                mensaje = mensaje + "SubcategorÍa debe estar seleccionada.\n";
                proveedorErrores.SetError(cbSubcategoria, Errores.NO_VACIO);
                valido = false;
            }
            if (cbMarca.SelectedIndex == 0)
            {
                mensaje = mensaje + "Marca debe estar seleccionada.\n";
                proveedorErrores.SetError(cbMarca, Errores.NO_VACIO);
                valido = false;
            }
            if (cbSubmarca.SelectedIndex == 0)
            {
                mensaje = mensaje + "Submarca debe estar seleccionada.\n";
                proveedorErrores.SetError(cbSubmarca, Errores.NO_VACIO);
                valido = false;
            }
            if (cbIVACompra.SelectedIndex == 0 || cbIVACompra.SelectedIndex == -1)
            {
                mensaje = mensaje + "IVA compra debe estar seleccionado.\n";
                proveedorErrores.SetError(cbIVACompra, Errores.NO_VACIO);
                valido = false;
            }
            if (cbIVAVenta.SelectedIndex == 0 || cbIVAVenta.SelectedIndex == -1)
            {
                mensaje = mensaje + "IVA venta debe estar seleccionado.\n";
                proveedorErrores.SetError(cbIVAVenta, Errores.NO_VACIO);
                valido = false;
            }
            if (cbIEPSCompra.SelectedIndex == 0 || cbIEPSCompra.SelectedIndex == -1)
            {
                mensaje = mensaje + "IEPS compra debe estar seleccionado.\n";
                proveedorErrores.SetError(cbIEPSCompra, Errores.NO_VACIO);
                valido = false;
            }
            if (cbIEPSVenta.SelectedIndex == 0 || cbIEPSVenta.SelectedIndex == -1)
            {
                mensaje = mensaje + "IEPS venta debe estar seleccionado.\n";
                proveedorErrores.SetError(cbIEPSVenta, Errores.NO_VACIO);
                valido = false;
            }
            if (cbUnidadCompra.SelectedIndex == 0)
            {
                mensaje = mensaje + "Unidad de compra debe estar seleccionada.\n";
                proveedorErrores.SetError(cbUnidadCompra, Errores.NO_VACIO);
                valido = false;
            }
            if (cbUnidadVenta.SelectedIndex == 0)
            {
                mensaje = mensaje + "Unidad de venta debe estar seleccionada.\n";
                proveedorErrores.SetError(cbUnidadVenta, Errores.NO_VACIO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbUltimoCostoCompra.Text))
            {
                mensaje = mensaje + "Último costo no puede estar vacío.\n";
                proveedorErrores.SetError(tbUltimoCostoCompra, Errores.NO_VACIO);
                valido = false;
            }
            else if (Convert.ToDecimal(tbUltimoCostoCompra.Text) <= 0)
            {
                mensaje = mensaje + Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Último costo") + "\n";
                proveedorErrores.SetError(tbUltimoCostoCompra, Errores.NO_VACIO);
                valido = false;
            }
            if (cbUnidadCompra.SelectedIndex == cbUnidadVenta.SelectedIndex) {
                tbRelacionVenta.Text = tbRelacionCompra.Text;
            }

            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }

        private void consultaPorClave(object Sender, EventArgs e)
        {
            Result<Core.Modelos.Articulo> res = null;
            Core.Modelos.Articulo a = null;

            if (tbClave.Text.Length > 0)
            {
                proveedorErrores.SetError(tbClave, "");
                res = iArticulo.consultaPorClave(tbClave.Text);
                if (res.isSuccess())
                {
                    a = res.getResult();
                    idArticulo = a.idArticulo;
                    articulo = new Core.Modelos.Articulo(idArticulo, a);
                    pintarArticulo(a);
                    llenarPrecios(idArticulo);
                    chkCompra.Checked = false;
                    this.Text = a.clave + "-" + a.descSuper;
                    if (a.costoUltimo == 0)
                        costos = false;
                    else
                        costos = true; 
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                proveedorErrores.SetError(tbClave, Errores.NO_VACIO);
            }

        }

        private void consultaPorDescSup(object Sender, EventArgs e)
        {
            Result<Core.Modelos.Articulo> res = null;
            Core.Modelos.Articulo a = null;


            if (tbDescSuper.Text.Length > 0)
            {
                proveedorErrores.SetError(tbDescSuper, "");
                res = iArticulo.consultaPorDescSup(tbDescSuper.Text);
                if (res.isSuccess())
                {
                    a = res.getResult();
                    idArticulo = a.idArticulo;
                    articulo = new Core.Modelos.Articulo(idArticulo, a);
                    pintarArticulo(a);
                    llenarPrecios(a.idArticulo);
                    chkCompra.Checked = false;
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                proveedorErrores.SetError(tbDescSuper, Errores.NO_VACIO);
            }
        }

        #region Precios
        private void llenarPrecios(int idArticulo)
        {     
            tbPrecioVenta.Enabled = true;
            btnAgregar.Enabled = true;
            btnQuitar.Enabled = true;
            btnLimpiarPrecio.Enabled = true;
            Result<List<ArticuloPrecio>> resAP = iArtPrecio.consultaPrecioPorArticulo(idArticulo);
            String unidad = "";
            if (resAP.isSuccess())
            {
                idArticuloPrecio = 0;
                List<ArticuloPrecio> lstArtPreciosSinImpuestos = resAP.getResult();
                List<ArticuloPrecio> lstArtPrecios = new List<ArticuloPrecio>();
                foreach (ArticuloPrecio a in lstArtPreciosSinImpuestos)
                    lstArtPrecios.Add(RNArticuloInfoGeneral.ponerImpuestosAPrecio(a, articulo));
                if (chkCompra.Checked)
                {
                    List<ArticuloPrecio> lstArtPreciosVenta = RNArticuloInfoGeneral.convertirPrecioYCantidadACompra(lstArtPrecios, articulo);
                    dgvPrecios.DataSource = lstArtPreciosVenta;
                    unidad = unidadCompra.descripcion;
                }
                else
                {
                    dgvPrecios.DataSource = lstArtPrecios;
                    unidad = unidadVenta.descripcion;
                }
                tbCantidadCambioPrecio.Enabled = true;
                dgvPrecios.Columns["idArticuloPrecio"].Visible = false;
                dgvPrecios.Columns["idArticulo"].Visible = false;
                dgvPrecios.Columns["noOrden"].HeaderText = "Prioridad";
                dgvPrecios.Columns["precioVenta"].HeaderText = "Precio Venta";
                dgvPrecios.Columns["margenUtilidad"].HeaderText = "Margen Utilidad";
                dgvPrecios.Columns["precioVenta"].DefaultCellStyle.Format = "0.00##";
                dgvPrecios.Columns["cantidad"].HeaderText = "Cantidad";
                dgvPrecios.Columns["cantidad"].DefaultCellStyle.Format = "0.00 " + unidad;
                dgvPrecios.Columns["utilidad"].HeaderText = "Utilidad";
                dgvPrecios.Columns["utilidad"].DefaultCellStyle.Format = "0.00##";
                dgvPrecios.Columns["fechaModificacion"].Visible = false;
                dgvPrecios.Columns["fechaAlta"].Visible = false;
                tbCantidadCambioPrecio.Text = "";
                if (string.IsNullOrWhiteSpace(tbUltimoCostoCompra.Text))
                {
                    tbMargenUtilidad.Enabled = false;
                    tbCantidadCambioPrecio.Enabled = false;
                    tbPrecioVenta.Enabled = false;
                }
                validarReglasPrecios();
            }
            else
            {
                btnQuitar.Enabled = false;
                tbCantidadCambioPrecio.Enabled = false;
                tbCantidadCambioPrecio.Text = "0";
                if (resAP.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    dgvPrecios.DataSource = null;
                }
                else
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            limpiarPrecios();
        }

        void tbMargenUtilidad_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                TextBox tb = (TextBox)sender;
                int position = tb.SelectionStart;
                String texto = tb.Text;
                texto = texto.Insert(position, "" + e.KeyChar);
                Regex Val = new Regex(@"^[-]{0,1}[0-9]{0,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
            return;
        }

        void tbMargenUtilidad_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                calcularPrecioVentaPorMargen();
            }
        }

        void tbPrecioVenta_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                calcularCostoPorPrecioVenta();
            }
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                TextBox tb = (TextBox)sender;
                int position = tb.SelectionStart;
                String texto = tb.Text;
                texto = texto.Insert(position, "" + e.KeyChar);
                Regex Val = new Regex(@"^[-]{0,1}[0-9]{0,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
            return;
        }

        void tbCantidadCambioPrecio_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
            return;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregarPrecio();
        }

        private void agregarPrecio()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbMargenUtilidad.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Margen Utilidad");
                proveedorErrores.SetError(tbMargenUtilidad, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbPrecioVenta.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Precio de Venta");
                proveedorErrores.SetError(tbPrecioVenta, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbCantidadCambioPrecio.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad");
                proveedorErrores.SetError(tbCantidadCambioPrecio, Errores.NO_VACIO);
            }
            else
            {
                Decimal cant = Convert.ToDecimal(tbCantidadCambioPrecio.Text);
                Decimal relacionV;
                if (cant < 0)
                {
                    alerta = Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Cantidad");
                    proveedorErrores.SetError(tbCantidadCambioPrecio, Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Cantidad"));
                }else{
                    if(!unidadVenta.pesable){
                        if (!chkCompra.Checked)
                        {
                            if (!Validador.esEntero(cant.ToString("0.##")))
                            {
                                alerta = Errores.NO_ENTERO.Replace(":campo", "Cantidad");
                                proveedorErrores.SetError(tbCantidadCambioPrecio, Errores.NO_ENTERO.Replace(":campo", "Cantidad"));
                                tbCantidadCambioPrecio.Select();
                            }
                        }
                        else {
                            if (Decimal.TryParse(tbRelacionVenta.Text, out relacionV)) {
                                Decimal cantV = cant * relacionV;
                                if (!Validador.esEntero(cantV.ToString("0.##")))
                                {
                                    alerta = Errores.CANTIDAD_PRECIO_NO_ENTERO_UV;
                                    proveedorErrores.SetError(tbCantidadCambioPrecio, Errores.CANTIDAD_PRECIO_NO_ENTERO_UV);
                                    tbCantidadCambioPrecio.Select();
                                }   
                            }
                        }
                    }
                }
            }
            if (string.IsNullOrWhiteSpace(tbUtilidad.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Utilidad");
                proveedorErrores.SetError(tbUtilidad, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                decimal cantidad;
                if (dgvPrecios.Rows.Count == 0 || (editarPrecio && noOrden == 1))
                {
                    cantidad = cantidadParaPrimerOrden;
                }else{
                    cantidad = Convert.ToDecimal(tbCantidadCambioPrecio.Text);
                }
                decimal margenUtilidad = Convert.ToDecimal(tbMargenUtilidad.Text);
                decimal precioVenta = Convert.ToDecimal(tbPrecioVenta.Text);
                decimal utilidad = Convert.ToDecimal(tbUtilidad.Text);
                if (noOrden == 0)
                {
                    noOrden = dgvPrecios.Rows.Count + 1;
                }
                ArticuloPrecio artPrecio = new ArticuloPrecio(idArticuloPrecio, idArticulo, noOrden, margenUtilidad, precioVenta, cantidad, utilidad);
                Result<int> resV;
                ArticuloPrecio artPreciosVenta = null;
                artPrecio = RNArticuloInfoGeneral.quitarImpuestosAPrecio(artPrecio, articulo);

                if (chkCompra.Checked)
                {
                    artPreciosVenta = RNArticuloInfoGeneral.convertirAVentaArticulo(artPrecio, articulo);
                    resV = iArtPrecio.validarPrecio(artPreciosVenta);
                }
                else
                {
                    resV = iArtPrecio.validarPrecio(artPrecio);
                }
                if (resV.isSuccess())
                {
                    if (resV.getResult() == 1)
                    {
                        if (editarPrecio)
                        {
                            Result<int> resAP;
                            if (chkCompra.Checked)
                            {
                                resAP = iArtPrecio.actualizar(artPreciosVenta);
                            }
                            else
                            {
                                resAP = iArtPrecio.actualizar(artPrecio);
                            }
                            if (resAP.isSuccess())
                            {
                                limpiarPrecios();
                                llenarPrecios(idArticulo);
                                MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            Result<int> resAP;
                            if (chkCompra.Checked)
                            {
                                resAP = iArtPrecio.guardar(artPreciosVenta);
                            }
                            else
                            {
                                resAP = iArtPrecio.guardar(artPrecio);
                            }
                            if (resAP.isSuccess())
                            {
                                idArticuloPrecio = resAP.getResult();
                                llenarPrecios(idArticulo);
                                MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                                dgvPrecios.Focus();
                                limpiarPrecios();
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Precio no cumple con las restricciones.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Error al intentar validar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void limpiarPrecios()
        {
            if (tbCantidadCambioPrecio.Enabled)
            {
                tbCantidadCambioPrecio.Text = "";
            }
            else
            {
                tbCantidadCambioPrecio.Text = "0";
                cantidadParaPrimerOrden = 0;
            }

            tbPrecioVenta.Text = "";
            tbUtilidad.Text = "";
            tbMargenUtilidad.Text = "";
            tbMargenUtilidad.Focus();
            proveedorErrores.SetError(tbMargenUtilidad, "");
            proveedorErrores.SetError(tbCantidadCambioPrecio, "");
            proveedorErrores.SetError(tbPrecioVenta, "");
            proveedorErrores.SetError(tbUtilidad, "");
            noOrden = 0;
            idArticuloPrecio = 0;
            editarPrecio = false;
        }
        private void llenarCamposPrecioParaEdicion(int index) { 
            idArticuloPrecio = (int)dgvPrecios.Rows[index].Cells[ID_ARTICULO_PRECIO].Value;
            idArticulo = (int)dgvPrecios.Rows[index].Cells[ID_ARTICULO].Value;
            noOrden = (int)dgvPrecios.Rows[index].Cells[NO_ORDEN].Value;
            tbMargenUtilidad.Text = dgvPrecios.Rows[index].Cells[MARGEN_UTILIDAD].Value.ToString();
            decimal precioVentaString = (decimal)dgvPrecios.Rows[index].Cells[PRECIO_VENTA].Value;
            tbPrecioVenta.Text = precioVentaString.ToString("0.00##");
            decimal cantidadString = (decimal)dgvPrecios.Rows[index].Cells[CANTIDAD].Value;
            tbCantidadCambioPrecio.Text = cantidadString.ToString("0.00");
            decimal utilidadString = (decimal)dgvPrecios.Rows[index].Cells[UTILIDAD].Value;
            tbUtilidad.Text = utilidadString.ToString("0.00##");
            editarPrecio = true;
            if (noOrden == 1)
            {
                tbCantidadCambioPrecio.Enabled = false;
                /*
                int cantidad = (int)Convert.ToDecimal(tbCantidadCambioPrecio.Text);
                if (unidadVenta.pesable)
                {
                    tbCantidadCambioPrecio.Enabled = true;
                }
                else
                {
                    tbCantidadCambioPrecio.Enabled = cantidad != 1;
                }
                if (chkCompra.Checked)
                {
                    cantidadParaPrimerOrden = (1 * articulo.relacionCompra) / articulo.relacionVenta;
                }
                else
                {
                    cantidadParaPrimerOrden = 1;
                }
                    * */
            }
            else
            {
                tbCantidadCambioPrecio.Enabled = true;
            }
            tbPrecioVenta.Select();
        }
        void dgvPrecios_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                llenarCamposPrecioParaEdicion(e.RowIndex);
            }
        }

        private void dgvPrecios_CellClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                idArticuloPrecio = (int)dgvPrecios.Rows[e.RowIndex].Cells[ID_ARTICULO_PRECIO].Value;
            }
            btnQuitar.Enabled = true;
        }

        void dgvPrecios_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                int index = ((DataGridView)sender).CurrentRow.Index;
                llenarCamposPrecioParaEdicion(index);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            quitarPrecio();
        }

        private void quitarPrecio()
        {
            if (dgvPrecios.CurrentRow != null)
            {
                if (noOrden == 0)
                {
                    idArticuloPrecio = Convert.ToInt32(dgvPrecios.CurrentRow.Cells[ID_ARTICULO_PRECIO].Value);
                    noOrden = Convert.ToInt32(dgvPrecios.CurrentRow.Cells[NO_ORDEN].Value);
                }
                DialogResult dRes = MessageBox.Show("¿Seguro que desea eliminar precio de prioridad :prioridad?".Replace(":prioridad", noOrden.ToString()), "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    Result<bool> resE = iArtPrecio.eliminar(idArticuloPrecio);
                    if (resE.isSuccess())
                    {
                        limpiarPrecios();
                        dgvPrecios.ClearSelection();
                        idArticuloPrecio = 0;
                        llenarPrecios(idArticulo);
                        tbMargenUtilidad.Focus();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay selección.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void validarMargenUtilidad(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbMargenUtilidad.Text))
            {
                proveedorErrores.SetError(tbMargenUtilidad, Errores.NO_VACIO);
            }
            else
            {
                proveedorErrores.SetError(tbMargenUtilidad, "");
                calcularPrecioVentaPorMargen();
            }
        }

        public void calcularCosto()
        {
            decimal ultimoCosto = Convert.ToDecimal(tbUltimoCostoCompra.Text);
            decimal margenUtilidad = Convert.ToDecimal(tbMargenUtilidad.Text) / 100;
            decimal precioVenta = (ultimoCosto * margenUtilidad) + ultimoCosto;
            tbPrecioVenta.Text = precioVenta.ToString("F");
            decimal utilidad = precioVenta - ultimoCosto;
            tbUtilidad.Text = utilidad.ToString();
        }

        private void btnLimpiarPrecio_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiarPrecios();
            }
        }

        private void tbPrecioVenta_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPrecioVenta.Text))
            {
                proveedorErrores.SetError(tbPrecioVenta, Errores.NO_VACIO);
            }
            else
            {
                proveedorErrores.SetError(tbPrecioVenta, "");
                calcularCostoPorPrecioVenta();
            }
        }

        private void calcularCostoPorPrecioVenta()
        {
            decimal ultimoCosto;
            decimal relacionVenta;
            if (decimal.TryParse(tbUltimoCostoCompra.Text, out ultimoCosto))
            {
                if (ultimoCosto == 0)
                {
                    MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Último Costo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbMargenUtilidad.Text = "";
                    tbUtilidad.Text = "";
                }
                else {
                    if (decimal.TryParse(tbRelacionVenta.Text, out relacionVenta))
                    {
                        decimal precioVenta;
                        if (decimal.TryParse(tbPrecioVenta.Text, out precioVenta))
                        {
                            if (!chkCompra.Checked)
                                ultimoCosto = ultimoCosto / relacionVenta;
                            decimal margenUtilidad;
                            if (ultimoCosto == 0)
                            {
                                margenUtilidad = 100;
                            }
                            else
                            {
                                margenUtilidad = Herramientas.truncar(((precioVenta - ultimoCosto) / ultimoCosto) * 100, 2);
                            }
                            tbMargenUtilidad.Text = margenUtilidad.ToString();
                            decimal utilidad = Herramientas.truncar(precioVenta - ultimoCosto, 4);
                            tbUtilidad.Text = utilidad.ToString();
                        }
                        else
                        {
                            if (!tbPrecioVenta.Text.Equals("-"))
                                MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Precio de Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbMargenUtilidad.Text = "";
                            tbUtilidad.Text = "";
                        }
                    }
                    else
                    {
                        MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Relacion Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbMargenUtilidad.Text = "";
                        tbUtilidad.Text = "";
                    }
                }
            }
            else
            {
                MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Último Costo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbMargenUtilidad.Text = "";
                tbUtilidad.Text = "";
            }
        }
        private void calcularPrecioVentaPorMargen()
        {
            decimal ultimoCosto;
            decimal relacionVenta;
            if (decimal.TryParse(tbUltimoCostoCompra.Text, out ultimoCosto))
            {
                if (decimal.TryParse(tbRelacionVenta.Text, out relacionVenta))
                {
                    decimal margen;
                    if (decimal.TryParse(tbMargenUtilidad.Text, out margen))
                    {
                        margen = margen / 100;
                        if(!chkCompra.Checked)
                            ultimoCosto = ultimoCosto / relacionVenta;
                        decimal precioVenta = (ultimoCosto * margen) + ultimoCosto;
                        tbPrecioVenta.Text = precioVenta.ToString("0.###");
                        decimal utilidad = precioVenta - ultimoCosto;
                        tbUtilidad.Text = utilidad.ToString("0.##");
                    }
                    else
                    {
                        if(!tbMargenUtilidad.Text.Equals("-"))
                            MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Precio de Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbPrecioVenta.Text = "";
                        tbUtilidad.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Relacion Venta"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbPrecioVenta.Text = "";
                    tbUtilidad.Text = "";
                }

            }
            else
            {
                MessageBox.Show(Errores.CANTIDAD_INVALIDAD_CAMPO.Replace(":campo", "Último Costo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbPrecioVenta.Text = "";
                tbUtilidad.Text = "";
            }
        }

        private void validarReglasPrecios()
        {
            int noOrden;
            decimal utilidad1 = 0, utilidad2;
            decimal precio1 = 0, precio2;
            Decimal cantidad1 = 0, cantidad2;
            decimal margenU1 = 0, margenU2;
            bool errorRegla = false;
            decimal cantidadV = 0;

            foreach (DataGridViewRow row in dgvPrecios.Rows)
            {
                noOrden = Convert.ToInt32(row.Cells[NO_ORDEN].Value);
                if (noOrden == 1)
                {
                    utilidad1 = Convert.ToDecimal(row.Cells[UTILIDAD].Value);
                    precio1 = Convert.ToDecimal(row.Cells[PRECIO_VENTA].Value);
                    cantidad1 = Convert.ToDecimal(row.Cells[CANTIDAD].Value);
                    margenU1 = Convert.ToDecimal(row.Cells[MARGEN_UTILIDAD].Value);

                    Decimal cant = 1;
                    if (cantidad1 != 0)
                    {
                        errorRegla = true;
                    }
                }
                else
                {
                    utilidad2 = Convert.ToDecimal(row.Cells[UTILIDAD].Value);
                    precio2 = Convert.ToDecimal(row.Cells[PRECIO_VENTA].Value);
                    cantidad2 = Convert.ToDecimal(row.Cells[CANTIDAD].Value);
                    margenU2 = Convert.ToDecimal(row.Cells[MARGEN_UTILIDAD].Value);
                    if (utilidad1 < utilidad2)
                    {
                        errorRegla = true;
                    }
                    else if (precio1 < precio2)
                    {
                        errorRegla = true;
                    }
                    else if (cantidad1 > cantidad2)
                    {
                        errorRegla = true;
                    }
                    else if (margenU1 < margenU2)
                    {
                        errorRegla = true;
                    }

                    if (!unidadVenta.pesable)
                    {
                        if (chkCompra.Checked)
                        {
                            cantidadV = cantidad2 * articulo.relacionVenta;
                        }
                        else {
                            cantidadV = cantidad2;
                        }
                        if (!Validador.esEntero(cantidadV.ToString("0.##")))
                        {
                            errorRegla = true;
                        }
                    }


                    utilidad1 = utilidad2;
                    precio1 = precio2;
                    cantidad1 = cantidad2;
                    margenU1 = margenU2;
                }
                if (errorRegla)
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                    errorRegla = false;
                }
            }
        }
        #endregion

        private void validarDecimalEntrada(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                TextBox tb = (TextBox)sender;
                int position = tb.SelectionStart;
                String texto = tb.Text;
                texto = texto.Insert(position, "" + e.KeyChar);
                Regex Val = new Regex(@"^[0-9]{1,14}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }

            return;
        }

        private void validarCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (!tb.Name.Equals("tbTipo") && !tb.Name.Equals("tbBarras2") && !tb.Name.Equals("tbBarras1"))
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                        proveedorErrores.SetError(tb, Errores.NO_VACIO);
                    else
                        proveedorErrores.SetError(tb, "");
                }
                else
                {
                    proveedorErrores.SetError(tb, "");
                }
            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if (combosCargados)
                    if (cb.SelectedIndex == 0)
                        proveedorErrores.SetError(cb, Errores.NO_VACIO);
                    else
                    {
                        proveedorErrores.SetError(cb, "");
                        if (cb == cbIEPSCompra)
                        {
                            cbIEPSVenta.SelectedIndex = cbIEPSCompra.SelectedIndex;
                        }
                        else if (cb == cbIEPSVenta)
                        {
                            cbIEPSCompra.SelectedIndex = cbIEPSVenta.SelectedIndex;
                        }
                    }

                if (cb.Equals(cbUnidadVenta) && cbUnidadVenta.SelectedIndex > 0)
                    unidadVenta = unidades[cbUnidadVenta.SelectedIndex - 1];
                if (cb.Equals(cbUnidadCompra) && cbUnidadCompra.SelectedIndex > 0)
                    unidadCompra = unidades[cbUnidadCompra.SelectedIndex - 1];
            }
        }

        private void validarCampoNumerico(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                    proveedorErrores.SetError(tb, Errores.NO_VACIO);
                else
                {
                    if (Convert.ToDecimal(tb.Text) <= 0)
                    {
                        proveedorErrores.SetError(tb, Errores.CANTIDAD_INVALIDA);
                    }
                    else
                    {
                        if (((TextBox)sender).Name.Equals("tbUltimoCostoCompra") || ((TextBox)sender).Name.Equals("tbRelacionCompra") || ((TextBox)sender).Name.Equals("tbRelacionVenta"))
                        {
                            if (validarTextBox(tbRelacionCompra) && validarTextBox(tbRelacionVenta) && validarTextBox(tbUltimoCostoCompra))
                            {
                                Console.WriteLine("nombre: " + ((TextBox)sender).Name);
                                Decimal relacionCompra = Convert.ToDecimal(tbRelacionCompra.Text);
                                Decimal relacionVenta = Convert.ToDecimal(tbRelacionVenta.Text);
                                Decimal ultimoCosto = Convert.ToDecimal(tbUltimoCostoCompra.Text);
                                if (relacionCompra > 0 && relacionVenta > 0 && ultimoCosto > 0)
                                {
                                    decimal ultimoCostoVenta = (Convert.ToDecimal(tbUltimoCostoCompra.Text) * relacionCompra) / relacionVenta;
                                    tbUltimoCostoVenta.Text = ultimoCostoVenta.ToString();
                                }
                            }
                        }
                        proveedorErrores.SetError(tb, "");
                    }
                }
            }
        }


        /*************BUSQUEDA AVANZADA*****************/
        private void manejoResultadoBusquedaAvanzada(string ID)
        {
            Result<Core.Modelos.Articulo> res = null;
            Core.Modelos.Articulo a = null;
            res = iArticulo.consultaPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                a = res.getResult();
                idArticulo = Convert.ToInt16(ID);
                articulo = new Core.Modelos.Articulo(idArticulo, a);
                pintarArticulo(a);
                llenarPrecios(idArticulo);
                if (a.costoUltimo == 0)
                    costos = false;
                else
                    costos = true; 
            }
            else
            {
                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        /***********ATAJOS*************/
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                tabControl1.SelectedTab = tabPage1;
                limpiar();
            }
            if (e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar_Click(sender, e);
            }
            if (e.Control && e.KeyCode == Keys.R)
            {
                if (btnLimpiarPrecio.Enabled)
                {
                    btnLimpiarPrecio_Click(sender, e);
                }
            }
            if (e.Control && e.KeyCode == Keys.A)
            {
                if (btnAgregar.Enabled)
                {
                    agregarPrecio();
                }
            }
            if (e.Control && e.KeyCode == Keys.E)
            {
                if (btnQuitar.Enabled)
                {
                    quitarPrecio();
                }
            }
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (idArticulo == 0)
            {
                MessageBox.Show(Errores.FALTA_ARTICULO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
            else
            {
                apagarMonitoreo();
                TabControl tabControl = (TabControl)sender;
                switch (tabControl1.SelectedIndex)
                {
                    case 0:
                        if (wfAdic.utilidadMinima != utilidadMinima)
                        {
                            utilidadMinima = wfAdic.utilidadMinima;
                            Console.WriteLine("Nueva Utilidad minima: " + utilidadMinima);
                            llenarPrecios(idArticulo);
                        }
                        this.iniciarMonitoreo((int)EsquemaModulos.articulo);
                        break;
                    case 1:
                        wfArtProv.cargarDatos(idArticulo);
                        wfArtProv.iniciarMonitoreo((int)EsquemaModulos.articuloProveedor);
                        break;
                    case 2:
                        wfExist.cargarDatos(articulo);
                        wfExist.iniciarMonitoreo((int)EsquemaModulos.articuloExistencia);
                        break;
                    case 3:
                        wfCodEq.cargarDatos(idArticulo);
                        wfCodEq.iniciarMonitoreo((int)EsquemaModulos.articuloEquivalentes);
                        break;
                    case 4:
                        if (!costos)
                        {
                            MessageBox.Show(Errores.FALTA_COSTO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            e.Cancel = true;
                        }
                        else
                        {
                            wfOfertas.cargarDatos(idArticulo);
                            wfOfertas.iniciarMonitoreo((int)EsquemaModulos.articuloOferta);
                        }
                        break;
                    case 5:
                        //wfAdic.cargarDatos(idArticulo);
                        wfAdic.iniciarMonitoreo((int)EsquemaModulos.articuloAdicionales);
                        break;
                }
                pestañaAnterior = tabControl1.SelectedIndex;
            }
        }

        private void apagarMonitoreo() {
            switch (pestañaAnterior)
            {
                case 0:
                    this.terminarMonitoreo();
                    break;
                case 1:
                    wfArtProv.terminarMonitoreo();
                    break;
                case 2:
                    wfExist.terminarMonitoreo();
                    break;
                case 3:
                    wfCodEq.terminarMonitoreo();
                    break;
                case 4:
                    wfOfertas.terminarMonitoreo();
                    break;
                case 5:
                    wfAdic.terminarMonitoreo();
                    break;
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (idArticulo != 0)
            {
                if (chkCompra.Checked == true)
                {
                    // Calcular precio unidades de compra
                }
                else
                {
                    // Calcular precio a unidades de venta
                }
                llenarPrecios(idArticulo);
                if (tbMargenUtilidad.Text.Length != 0)
                {
                    calcularCosto();
                }
            }
        }

        private bool validarTextBox(TextBox campo)
        {
            bool ok = true;
            if (string.IsNullOrWhiteSpace(campo.Text))
            {
                ok = false;
            }
            else
            {
                if (campo.Text.Equals(""))
                {
                    ok = false;
                }
            }

            return ok;
        }

        private void cmbFamilia_changed_index(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbFamilia.SelectedIndex) == 0)
            {
                cbAgrupadorArticulo.SelectedValue = 0;
                cbAgrupadorArticulo.Enabled = false;
            }
            else {
                proveedorErrores.SetError(cmbFamilia, "");
                llenarAgrupadorFamilia();
            }

        }

    }
}