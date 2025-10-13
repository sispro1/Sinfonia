using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Promocion;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Repositorio.Catalogo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Promocion
{
    public partial class Promoción : WindowsFormMonitoreable
    {
        List<UnidadDeMedida> unidadMedida;
        List<CondicionPromocion> condicion;
        List<AplicaPromocion> aplica;
        List<TipoPromocion> tipoProm;
        List<PromocionCompra> lsCompra = new List<PromocionCompra>();
        List<PromocionCompra> lsRegalo = new List<PromocionCompra>();
        public String errorCarga = "";
        ICatalogosEstaticos iCatalogosEstaticos;
        IArticuloInfoGeneralABC iArticulo;
        IAgrupadorArticulo iAgrupadorArticulo;
        IFamilia iFamilia;
        IProveedorRepositorio iProveedor;
        IUnidadesDeMedida iUnidades;
        IPromocion iPromocion;
        IArticuloExistenciaABC iArticuloExistencia;
        IProveedorRepositorio iProveedorRepositorio;
        ILineaNegocioABC iLineaDeNegocio;
        IVariablesConfiguracion iConfig;
        FileStream FS;
        int carga = 0;
        byte[] img;
        int idPromocion = 0;
        bool textocambio = false;
        int sucursal;
        bool editar;
        bool eliminar = false;
        bool editarFoto = false;
        bool eliminarRegalo = false;
        bool editarConfiguracion = false;
        bool editarRegalo = false;
        bool editarCompra = false;
        bool editarArticuloDeListaCompra = false;
        bool editarArticuloDeListaRegalo = false;
        int DBLimitePromocion;
        int idProveedor;
        string nombreImagen = "";
        bool esCompra;
        int size;
        int ancho;
        int largo;
        UnidadDeMedida unidadMedidaVenta;
        UnidadDeMedida unidadMedidaCompra;
        public Promoción(ICatalogosEstaticos _iCatalogosEstaticos, IArticuloInfoGeneralABC _iArticulo, IAgrupadorArticulo _iAgrupadorArticulo, IFamilia _iFamilia, IProveedorRepositorio _iProveedor, IUnidadesDeMedida _iUnidades, IPromocion _iPromocion, IArticuloExistenciaABC _iArticuloExistencia, IProveedorRepositorio _iProveedorRepositorio, ILineaNegocioABC _iLineaDeNegocio, IVariablesConfiguracion  _iConfig)
        {
            InitializeComponent();
            this.iArticuloExistencia = _iArticuloExistencia;
            this.iCatalogosEstaticos = _iCatalogosEstaticos;
            this.iArticulo = _iArticulo;
            this.iAgrupadorArticulo = _iAgrupadorArticulo;
            this.iFamilia = _iFamilia;
            this.iProveedor = _iProveedor;
            this.iUnidades = _iUnidades;
            this.iPromocion = _iPromocion;
            this.iProveedorRepositorio = _iProveedorRepositorio;
            this.iLineaDeNegocio = _iLineaDeNegocio;
            this.iConfig = _iConfig;
        }
        public Promoción(ICatalogosEstaticos _iCatalogosEstaticos, IArticuloInfoGeneralABC _iArticulo, IAgrupadorArticulo _iAgrupadorArticulo, IFamilia _iFamilia, IProveedorRepositorio _iProveedor, IUnidadesDeMedida _iUnidades, IPromocion _iPromocion, int _idPromo, IArticuloExistenciaABC _iArticuloExistencia, IProveedorRepositorio _iProveedorRepositorio, ILineaNegocioABC _iLineaDeNegocio, IVariablesConfiguracion _iConfig)
        {
            InitializeComponent();
            this.idPromocion = _idPromo;
            this.iCatalogosEstaticos = _iCatalogosEstaticos;
            this.iArticulo = _iArticulo;
            this.iAgrupadorArticulo = _iAgrupadorArticulo;
            this.iFamilia = _iFamilia;
            this.iProveedor = _iProveedor;
            this.iUnidades = _iUnidades;
            this.iPromocion = _iPromocion;
            this.iArticuloExistencia = _iArticuloExistencia;
            this.iProveedorRepositorio = _iProveedorRepositorio;
            this.iLineaDeNegocio = _iLineaDeNegocio;
            this.iConfig = _iConfig;
        }
        /// <summary>
        ///  se genera la consulta de la promocion si el idPromocion es diferente de 0 en caso contrario muestra el formulario para ingresar una nueva promocion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFPromocion_Load(object sender, EventArgs e)
        {
            if (idPromocion != 0)
            {
                llenarCondicion();
                llenarAplicaPor();
                llenarTipo();
                llenarUnidades(true);
                llenarUnidades(false);
                crearEncabezadoTabla();
                cargarDatosPromocion();
                cargarDatosCompra();
                cargarDatosRegalo();
                editar = true;
                bloquearCompra();
                bloquearRegalo();
                tbConfPromocionXVenta.Enabled = false;
                tbCantidadConf.Enabled = false;
                txtLimite.Enabled = false;
                btnLimpiar.Text = "Nuevo";
                Result<VariableConfiguracion> res = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "MAX_PESO_IMG_PROMO");
                if (res.isSuccess())
                {
                    VariableConfiguracion v = res.getResult();
                    size = Convert.ToInt32(v.valor);
                }
                else {
                    size = 1000000;
                }
                Result<VariableConfiguracion> resAncho = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ANCHO_IMG_PROMO");
                if (resAncho.isSuccess())
                {
                    VariableConfiguracion v = resAncho.getResult();
                    ancho = Convert.ToInt32(v.valor);
                }
                else {
                    ancho = 300;
                }
                Result<VariableConfiguracion> resAltura = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ALTO_IMG_PROMO");
                if (resAltura.isSuccess())
                {
                    VariableConfiguracion v = resAltura.getResult();
                    largo = Convert.ToInt32(v.valor);
                }
                else {
                    largo = 300;
                }
            }
            else
            {
                chkActivo.Checked = true;
                chkActivo.Enabled = false;
                tbClaveCompra.Enabled = false;
                tbProductoCompra.Enabled = false;
                cbUnidadRegalo.Enabled = false;
                FechaInicio.MinDate = DateTime.Today;
                FechaFin.MinDate = DateTime.Today;
                llenarCondicion();
                llenarAplicaPor();
                llenarTipo();
                llenarUnidades(true);
                llenarUnidades(false);
                crearEncabezadoTabla();
                errorProvider1.SetError(cbUnidad, "");
                errorProvider1.SetError(cbUnidadRegalo, "");
                errorProvider1.SetError(cbCondicion, "");
                errorProvider1.SetError(cbAplicaPromocion, "");
                sucursal = Sesion.usuario.idSucursal;
                Result<VariableConfiguracion> res = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "MAX_PESO_IMG_PROMO");
                if (res.isSuccess())
                {
                    VariableConfiguracion v = res.getResult();
                    size = Convert.ToInt32(v.valor);
                }
                else
                {
                    size = 1000000;
                }
                Result<VariableConfiguracion> resAncho = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ANCHO_IMG_PROMO");
                if (resAncho.isSuccess())
                {
                    VariableConfiguracion v = resAncho.getResult();
                    ancho = Convert.ToInt32(v.valor);
                }
                else
                {
                    ancho = 300;
                }
                Result<VariableConfiguracion> resAltura = iConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "PIX_ALTO_IMG_PROMO");
                if (resAltura.isSuccess())
                {
                    VariableConfiguracion v = resAltura.getResult();
                    largo = Convert.ToInt32(v.valor);
                }
                else
                {
                    largo = 300;
                }
            }
        }
        private void crearEncabezadoTabla()
        {
            dgvRegalo.Columns.Add("clave", "Clave");
            dgvRegalo.Columns.Add("producto", "Producto");
            dgvRegalo.Columns.Add("cantidad", "Cantidad");
            dgvRegalo.Columns.Add("unidad", "Unidad");
            dgvRegalo.Columns.Add("idUnidad", "id Unidad");
            dgvCompra.Columns.Add("clave", "Clave");
            dgvCompra.Columns.Add("producto", "Producto");
            dgvCompra.Columns.Add("cantidad", "Cantidad");
            dgvCompra.Columns.Add("unidad", "Unidad");
            dgvCompra.Columns.Add("idUnidad", "id Unidad");
            dgvCompra.Columns["idUnidad"].Visible = false;
            dgvCompra.Columns["Clave"].FillWeight = 1;
            dgvCompra.Columns["Producto"].FillWeight = 2;
            dgvCompra.Columns["Cantidad"].FillWeight = 1;
            dgvCompra.Columns["Unidad"].FillWeight = 1;
            dgvRegalo.Columns["idUnidad"].Visible = false;
            dgvRegalo.Columns["Clave"].FillWeight = 1;
            dgvRegalo.Columns["Producto"].FillWeight = 2;
            dgvRegalo.Columns["Cantidad"].FillWeight = 1;
            dgvRegalo.Columns["Unidad"].FillWeight = 1;
        }
        //LLENADO DE COMBOS
        private void llenarUnidades(bool s)
        {
            Result<List<UnidadDeMedida>> res = iUnidades.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                Dictionary<int, String> comboAux = new Dictionary<int, String>();
                combo.Add(0, "SELECCIONE");
                comboAux.Add(2, "SELECCIONE");
                comboAux.Add(1, "Unidad Compra");
                comboAux.Add(0, "Unidad Venta");
                unidadMedida = res.getResult();
                foreach (var um in unidadMedida)
                {
                    combo.Add(um.idUnidadDeMedida, um.descripcion);
                }

                if (s)
                {
                    if (cbTipoPromocion.SelectedIndex != 1)
                    {
                        cbUnidad.DataSource = new BindingSource(comboAux, null);
                        cbUnidad.DisplayMember = "Value";
                        cbUnidad.ValueMember = "Key";
                    }
                    else
                    {
                        cbUnidad.DataSource = new BindingSource(combo, null);
                        cbUnidad.DisplayMember = "Value";
                        cbUnidad.ValueMember = "Key";
                    }
                    errorProvider1.SetError(cbUnidad, "");
                }
                else
                {
                    cbUnidadRegalo.DataSource = new BindingSource(combo, null);
                    cbUnidadRegalo.DisplayMember = "Value";
                    cbUnidadRegalo.ValueMember = "Key";
                    errorProvider1.SetError(cbUnidadRegalo, "");
                }
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Unidades de Medida.") + "\n";
            }
        }
        private void llenarCondicion()
        {
            Result<List<CondicionPromocion>> res = iCatalogosEstaticos.consultarCatalogoCondicionPromocion();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "SELECCIONE");
                condicion = res.getResult();
                foreach (var con in condicion)
                {
                    combo.Add(con.idCondicionPromocion, con.descripcion);
                }

                cbCondicion.DataSource = new BindingSource(combo, null);
                cbCondicion.DisplayMember = "Value";
                cbCondicion.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Condicion Promocion.") + "\n";
            }
        }
        private void llenarAplicaPor()
        {
            Result<List<AplicaPromocion>> res = iCatalogosEstaticos.consultarCatalogoAplicaPromocion();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "SELECCIONE");
                aplica = res.getResult();
                foreach (var apl in aplica)
                {
                    combo.Add(apl.idAplicaPromocion, apl.descripcion);
                }

                cbAplicaPromocion.DataSource = new BindingSource(combo, null);
                cbAplicaPromocion.DisplayMember = "Value";
                cbAplicaPromocion.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Aplica Promocion.") + "\n";
            }
        }
        private void llenarTipo()
        {
            Result<List<TipoPromocion>> res = iCatalogosEstaticos.consultarCatalogoTipoPromocion();
            if (res.isSuccess())
            {
                Dictionary<int, String> combo = new Dictionary<int, String>();
                combo.Add(0, "-- SELECCIONE --");
                tipoProm = res.getResult();
                foreach (var tipoP in tipoProm)
                {
                    combo.Add(tipoP.idTipoPromocion, tipoP.descripcion);
                }

                cbTipoPromocion.DataSource = new BindingSource(combo, null);
                cbTipoPromocion.DisplayMember = "Value";
                cbTipoPromocion.ValueMember = "Key";
            }
            else
            {
                errorCarga += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Tipo Promocion.") + "\n";
            }
        }
        /// <summary>
        /// llena el comobo de unidad dependiendo de los combos seleccionados 
        /// </summary>
        /// <param name="venta"></param>
        /// <param name="compra"></param>
        /// <param name="id"></param>
        private void llenarCatalogoUnidadArticulo(int venta, int compra, int id)
        {
            Result<UnidadDeMedida> umv = iUnidades.consultarPorId(venta);
            Result<UnidadDeMedida> umc = iUnidades.consultarPorId(compra);
            Dictionary<int, String> combo = new Dictionary<int, String>();
            combo.Add(0, "SELECCIONE");
            if (umv.isSuccess() && umc.isSuccess())
            {
                unidadMedidaVenta = umv.getResult();
                unidadMedidaCompra = umc.getResult();
                combo.Add(unidadMedidaVenta.idUnidadDeMedida, unidadMedidaVenta.descripcion);
                if (unidadMedidaVenta.idUnidadDeMedida != unidadMedidaCompra.idUnidadDeMedida)
                    combo.Add(unidadMedidaCompra.idUnidadDeMedida, unidadMedidaCompra.descripcion);
                if (id == 1)
                {
                    cbUnidad.DataSource = new BindingSource(combo, null);
                    cbUnidad.DisplayMember = "Value";
                    cbUnidad.ValueMember = "Key";
                }
                else if (id == 2)
                {
                    cbUnidadRegalo.DataSource = new BindingSource(combo, null);
                    cbUnidadRegalo.DisplayMember = "Value";
                    cbUnidadRegalo.ValueMember = "Key";
                }
            }
        }
        /// <summary>
        /// valida los campos que no sean vacios y que contengan el valor adecuado
        /// </summary>
        /// <returns></returns>
        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";
            if (string.IsNullOrWhiteSpace(tbConfClave.Text))
            {
                errorProvider1.SetError(tbConfClave, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave configuración") + "\n";
                valido = false;
            }
            else if (!Validador.esAlfanumerico(tbConfClave.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave configuración") + "\n";
                errorProvider1.SetError(tbConfClave, Errores.NO_ALFANUMERICO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbClaveProveedor.Text))
            {
                errorProvider1.SetError(tbClaveProveedor, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Proveedor") + "\n";
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbProveedor.Text))
            {
                errorProvider1.SetError(tbProveedor, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Proveedor") + "\n";
                valido = false;
            }
            /*if (string.IsNullOrWhiteSpace(tbConfNombre.Text))
            {
                errorProvider1.SetError(tbConfNombre, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre configuración") + "\n";
                valido = false;
            }
            else if (!Validador.esAlfaNumericoNombrePromocion(tbConfNombre.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_PROMOCION_CAMPO.Replace(":campo", "Nombre configuración") + "\n";
                errorProvider1.SetError(tbConfNombre, Errores.NO_ALFANUMERICO_PROMOCION);
                valido = false;
            }*/

            if (string.IsNullOrWhiteSpace(tbConfPromocionXVenta.Text))
            {
                errorProvider1.SetError(tbConfPromocionXVenta, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Promocion Por Venta") + "\n";
                valido = false;
            }
            else if (!Validador.esEnteroPositivo(tbConfPromocionXVenta.Text) && tbConfPromocionXVenta.Text != "0")
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Promocion Por Venta") + "\n";
                errorProvider1.SetError(tbConfPromocionXVenta, Errores.NO_NUMERICO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbLimitePromocion.Text))
            {
                errorProvider1.SetError(tbLimitePromocion, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Límite Promoción") + "\n";
                valido = false;
            }
            else if (!Validador.esEnteroPositivo(tbLimitePromocion.Text) && tbLimitePromocion.Text != "0")
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Límite Promoción") + "\n";
                errorProvider1.SetError(tbLimitePromocion, Errores.NO_NUMERICO);
                valido = false;
            }
            if (!fechaValidar())
            {
                mensaje += Errores.FECHAS_NO_COINCIDEN + "\n";
            }
            if(cbTipoPromocion.SelectedIndex==6){
                if (cbAplicaPromocion.SelectedIndex == 2)
                {
                    if (string.IsNullOrWhiteSpace(tbCantidadConf.Text))
                    {
                        errorProvider1.SetError(tbCantidadConf, Errores.NO_VACIO);
                        mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Monto") + "\n";
                        valido = false;
                    }
                    else if (!Validador.esDecimalPositivo(tbCantidadConf.Text, false, 0, 0))
                    {
                        mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                        errorProvider1.SetError(tbCantidadConf, Errores.NO_NUMERICO);
                        valido = false;
                    }
                    else if (Convert.ToDecimal(tbCantidadConf.Text) == 0)
                    {
                        errorProvider1.SetError(tbCantidadConf, Errores.ES_CERO);
                        mensaje = mensaje + Errores.ES_CERO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                        valido = false;
                    }
                }
                else if (cbAplicaPromocion.SelectedIndex == 1)
                {
                    if (string.IsNullOrWhiteSpace(tbCantidadConf.Text))
                    {
                        errorProvider1.SetError(tbCantidadConf, Errores.NO_VACIO);
                        mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        valido = false;
                    }
                    else if (!Validador.esDecimalPositivo(tbCantidadConf.Text, false, 0, 0))
                    {
                        mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        errorProvider1.SetError(tbCantidadConf, Errores.NO_NUMERICO);
                        valido = false;
                    }
                    else if (Convert.ToDecimal(tbCantidadConf.Text) == 0)
                    {
                        mensaje += Errores.ES_CERO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        errorProvider1.SetError(tbCantidadConf, Errores.ES_CERO);
                        valido = false;
                    }
                }
                //else {
                //    if (string.IsNullOrWhiteSpace(tbCantidadConf.Text))
                //    {
                //        errorProvider1.SetError(tbCantidadConf, Errores.NO_VACIO);
                //        mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                //        valido = false;
                //    }
                //    else if (Convert.ToInt32(tbCantidadConf.Text) == 0)
                //    {
                //        mensaje += Errores.ES_CERO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                //        errorProvider1.SetError(tbCantidadConf, Errores.ES_CERO);
                //        valido = false;
                //    }
                //    else if (!Validador.esEnteroPositivo(tbCantidadConf.Text))
                //    {
                //        mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                //        errorProvider1.SetError(tbCantidadConf, Errores.NO_NUMERICO);
                //        valido = false;
                //    }
                //}

            }
            if (editar)
            {
                if (Validador.esNumerico(tbLimitePromocion.Text))
                {
                    //if (DBLimitePromocion == 0) {
                    //    mensaje += Errores.VALOR_MENOR_AL_ALMACENADO.Replace(":campo", "Límite configuración") + "\n";
                    //    errorProvider1.SetError(tbLimitePromocion, Errores.MENOR_AL_ALMACENADO);
                    //    valido = false;
                    //}
                    //else
                    if (DBLimitePromocion > Convert.ToInt32(tbLimitePromocion.Text) && Convert.ToInt32(tbLimitePromocion.Text) != 0)
                    {
                        mensaje += Errores.VALOR_MENOR_AL_ALMACENADO.Replace(":campo", "Límite configuración") + "\n";
                        errorProvider1.SetError(tbLimitePromocion, Errores.MENOR_AL_ALMACENADO);
                        valido = false;
                    }
                }
            }
            if (lsCompra.Count == 0)
            {
                mensaje += Errores.NO_ELEMENTOS_AGREGADOS_LISTA.Replace(":lista", "Compra") + "\n";
                valido = false;
            }
            if (lsRegalo.Count == 0)
            {
                mensaje += Errores.NO_ELEMENTOS_AGREGADOS_LISTA.Replace(":lista", "Regalo") + "\n";
                valido = false;
            }
            if (chkVPV.Checked)
            {
                if (string.IsNullOrWhiteSpace(tbImagen.Text))
                {
                    mensaje += Errores.IMAGEN_OBLIGATORIA + "\n";
                    valido = false;
                }
            }
            // Validando Fecha actual
            if (!String.IsNullOrEmpty(FechaInicio.Text.Trim()) && !String.IsNullOrEmpty(FechaFin.Text.Trim()))
            {
                String sIni = FechaInicio.Text;
                String sFin = FechaFin.Text;
                DateTime fIni = DateTime.ParseExact(sIni, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fFin = DateTime.ParseExact(sFin, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Int32 dif = DateTime.Compare(fIni, fFin);
                if (dif > 0)
                {
                    mensaje = mensaje + "Fecha fin debe ser mayor a la fecha inicial" + "\n";
                    valido = false;
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        private void cambiosCampo(object sender, EventArgs e)
        {
            textocambio = true;
        }
        /// <summary>
        /// establece el valor aceptados por los campo  
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void validarCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (string.IsNullOrWhiteSpace(tb.Text))
                    errorProvider1.SetError(tb, Errores.NO_VACIO);
                else
                {
                    errorProvider1.SetError(tb, "");
                    if (tb.Name.Equals("tbConfClave") || tb.Name.Equals("tbClaveRegalo") || tb.Name.Equals("tbProductoRegalo") || tb.Name.Equals("tbProductoCompra") || tb.Name.Equals("tbClaveCompra") || tb.Name.Equals("tbClaveProveedor") || tb.Name.Equals("tbProveedor"))
                    {
                        if (tb.Name.Equals("tbConfClave"))
                        {
                            editarConfiguracion = true;
                            textocambio = true;
                        }
                        if (!Validador.esAlfanumerico(tb.Text))
                        {
                            errorProvider1.SetError(tb, Errores.NO_ALFANUMERICO);
                            return;
                        }
                    }
                    if (tb.Name.Equals("tbConfPromocionXVenta") || tb.Name.Equals("tbLimitePromocion") || tb.Name.Equals("tbCantidad") || tb.Name.Equals("tbCantidadRegalo") || tb.Name.Equals("tbCantidadConf"))
                    {
                        if (tb.Name.Equals("tbLimitePromocion"))
                        {
                            editarConfiguracion = true;
                            textocambio = true;
                        }
                        if (!Validador.esNumerico(tb.Text))
                        {
                            errorProvider1.SetError(tb, Errores.NO_NUMERICO);
                            return;
                        }
                    }
                    /*if (tb.Name.Equals("tbConfNombre"))
                    {
                        editarConfiguracion = true;
                        textocambio = true;
                        if (!Validador.esAlfaNumericoNombrePromocion(tb.Text))
                        {
                            errorProvider1.SetError(tb, Errores.NO_ALFANUMERICO_PROMOCION);
                            return;
                        }
                    }*/
                }
            }
        }
        /// <summary>
        /// valida la seccion de compra y lo campos que pertenecen a esta seccion
        /// </summary>
        /// <returns></returns>
        private bool validarSeccionCompra()
        {
            bool valido = true;
            string mensaje = "";
            if (string.IsNullOrWhiteSpace(tbClaveCompra.Text))
            {
                errorProvider1.SetError(tbClaveCompra, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Sección Compra") + "\n";
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbProductoCompra.Text))
            {
                errorProvider1.SetError(tbProductoCompra, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre configuración") + "\n";
                valido = false;
            }
            if (cbTipoPromocion.SelectedIndex != 6)
            {
                if (string.IsNullOrWhiteSpace(tbCantidad.Text))
                {
                    errorProvider1.SetError(tbCantidad, Errores.NO_VACIO);
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                    valido = false;
                }
                else if (!Validador.esDecimalPositivo(tbCantidad.Text, false, 0, 0))
                {
                    mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                    errorProvider1.SetError(tbCantidad, Errores.NO_NUMERICO);
                    valido = false;
                }
                else if (Convert.ToDecimal(tbCantidad.Text) == 0)
                {
                    errorProvider1.SetError(tbCantidad, Errores.ES_CERO);
                    mensaje = mensaje + Errores.ES_CERO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                    valido = false;
                }
                else
                {
                    int cant;
                    if (!int.TryParse(tbCantidad.Text, out cant))
                    {
                        Result<UnidadDeMedida> umv = iUnidades.consultarPorId(Convert.ToInt32(cbUnidad.SelectedValue));
                        if (umv.isSuccess())
                        {
                            if (!umv.getResult().pesable)
                            {
                                mensaje += Errores.UNIDAD_NO_PESABLE + "\n";
                                errorProvider1.SetError(cbUnidad, Errores.UNIDAD_NO_PESABLE);
                                valido = false;
                            }
                        }
                    }
                }
            }
            if (cbCondicion.SelectedIndex == 0)
            {
                mensaje += Errores.ELEGIR_OPCION_CAMPO.Replace(":campo", "Condicion") + "\n";
                errorProvider1.SetError(cbCondicion, Errores.ELEGIR_OPCION);
                valido = false;
            }
            if (cbAplicaPromocion.SelectedIndex == 0)
            {
                mensaje += Errores.ELEGIR_OPCION_CAMPO.Replace(":campo", "Aplica promoción") + "\n";
                errorProvider1.SetError(cbAplicaPromocion, Errores.ELEGIR_OPCION);
                valido = false;
            }
            else
            {
                if (cbAplicaPromocion.SelectedIndex == 1)
                {
                    if (cbUnidad.SelectedIndex == 0)
                    {
                        mensaje += Errores.ELEGIR_OPCION_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                        errorProvider1.SetError(cbUnidad, Errores.ELEGIR_OPCION);
                        valido = false;
                    }
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return valido;
        }
        /// <summary>
        /// valida la seccion de regalo y lo campos que pertenecen a esta seccion
        /// </summary>
        /// <returns></returns>
        private bool validarSeccionRegalo()
        {
            bool valido = true;
            string mensaje = "";
            if (string.IsNullOrWhiteSpace(tbClaveRegalo.Text))
            {
                errorProvider1.SetError(tbClaveRegalo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Sección Regalo") + "\n";
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbProductoRegalo.Text))
            {
                errorProvider1.SetError(tbProductoRegalo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Producto Sección Regalo") + "\n";
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(tbCantidadRegalo.Text))
            {
                errorProvider1.SetError(tbCantidadRegalo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad Regalo") + "\n";
                valido = false;
            }
            else if (!Validador.esDecimalPositivo(tbCantidadRegalo.Text, false, 0, 0))
            {
                mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad Regalo") + "\n";
                errorProvider1.SetError(tbCantidadRegalo, Errores.NO_NUMERICO);
                valido = false;
            }
            else if (Convert.ToDecimal(tbCantidadRegalo.Text) == 0)
            {
                mensaje += Errores.ES_CERO_CAMPO.Replace(":campo", "Cantidad Regalo") + "\n";
                errorProvider1.SetError(tbCantidadRegalo, Errores.ES_CERO);
                valido = false;
            }
            else
            {
                int cant;
                if (!int.TryParse(tbCantidadRegalo.Text, out cant))
                {
                    Result<UnidadDeMedida> umv = iUnidades.consultarPorId(Convert.ToInt32(cbUnidadRegalo.SelectedValue));
                    if (umv.isSuccess())
                    {
                        if (!umv.getResult().pesable)
                        {
                            mensaje += Errores.UNIDAD_NO_PESABLE + "\n";
                            errorProvider1.SetError(cbUnidadRegalo, Errores.UNIDAD_NO_PESABLE);
                            valido = false;
                        }
                    }
                }
            }
            if (cbUnidadRegalo.SelectedIndex == 0)
            {
                mensaje += Errores.ELEGIR_OPCION_CAMPO.Replace(":campo", "Cantidad Regalo") + "\n";
                errorProvider1.SetError(cbUnidadRegalo, Errores.ELEGIR_OPCION);
                valido = false;
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return valido;
        }
        /// <summary>
        /// segun el campo acepta los simbolos y caracteres 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbConfClave_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        /// <summary>
        /// segun el campo acepta los simbolos y caracteres 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbConfNombre_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            /*if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 47 || e.KeyChar == 45 || e.KeyChar == 95)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }*/
        }
        /// <summary>
        /// segun el campo acepta los simbolos y caracteres 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tbNumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 8 || e.KeyChar == 46)
            {
                e.Handled = false;
            }
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        /// <summary>
        /// Al buscar un nuevo articulo que se encuentra en la lista se encarga de subir dicho articulo a la seccion compra para que sea editado
        /// </summary>
        private void subirASeccionCompra()
        {
            for (int i = 0; lsCompra.Count > i; i++)
            {
                if (dgvCompra.Rows[i].Cells[0].Value.ToString().Equals(tbClaveCompra.Text))
                {
                    if (cbTipoPromocion.SelectedIndex != 6)
                    {
                        tbCantidad.Text = dgvCompra.Rows[i].Cells[2].Value.ToString();
                    }
                    else {
                        tbCantidad.Enabled = false;
                    }
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        cbUnidad.SelectedValue = Convert.ToInt32(dgvCompra.Rows[i].Cells[4].Value.ToString());
                    }
                }
            }
        }

        /// Al buscar un nuevo articulo que se encuentra en la lista se encarga de subir dicho articulo a la seccion compra para que sea editado
        private void subirASeccionCompraDescripcion()
        {
            for (int i = 0; lsCompra.Count > i; i++)
            {
                if (dgvCompra.Rows[i].Cells[1].Value.ToString().Equals(tbProductoCompra.Text))
                {
                    if (cbTipoPromocion.SelectedIndex != 6)
                    {
                        tbCantidad.Text = dgvCompra.Rows[i].Cells[2].Value.ToString();
                    }
                    else
                    {
                        tbCantidad.Enabled = false;
                    }
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        cbUnidad.SelectedValue = Convert.ToInt32(dgvCompra.Rows[i].Cells[4].Value.ToString());
                    }
                }
            }
        }
        /// <summary>
        /// 
        /// Al buscar un nuevo articulo que se encuentra en la lista se encarga de subir dicho articulo a la seccion regalo para que sea editado
        /// </summary>
        private void subirASeccionRegalo()
        {
            for (int i = 0; lsRegalo.Count > i; i++)
            {
                if (dgvRegalo.Rows[i].Cells[0].Value.ToString().Equals(tbClaveRegalo.Text))
                {
                    tbCantidadRegalo.Text = dgvRegalo.Rows[i].Cells[2].Value.ToString();
                    cbUnidadRegalo.SelectedValue = Convert.ToInt32(dgvRegalo.Rows[i].Cells[4].Value.ToString());
                }
            }
        }
        private void subirASeccionRegaloDescripcion()
        {
            for (int i = 0; lsRegalo.Count > i; i++)
            {
                if (dgvRegalo.Rows[i].Cells[1].Value.ToString().Equals(tbProductoRegalo.Text))
                {
                    tbCantidadRegalo.Text = dgvRegalo.Rows[i].Cells[2].Value.ToString();
                    cbUnidadRegalo.SelectedValue = Convert.ToInt32(dgvRegalo.Rows[i].Cells[4].Value.ToString());
                }
            }
        }
        /// <summary>
        /// //CONSULTAS CLAVE DESCRIPCION EGUN EL TIPO DE PROMOCION QUE SE HAYA ELEGIDO
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        private void consultaPorClave(object Sender, EventArgs e)
        {
            TextBox tb = (TextBox)Sender;
            if (!string.IsNullOrWhiteSpace(tbClaveCompra.Text))
            {
                errorProvider1.SetError(tb, "");
                if (cbTipoPromocion.SelectedIndex == 1)
                {
                    Result<Core.Modelos.Articulo> res = null;
                    Core.Modelos.Articulo a = null;
                    res = iArticulo.consultaPorClavePromociones(tb.Text, idProveedor);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (a.activo)
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.descSuper;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                            errorProvider1.SetError(cbUnidad, "");
                            subirASeccionCompra();
                            if (cbAplicaPromocion.SelectedIndex == 1)
                            {
                                cbUnidad.Enabled = true;
                            }
                        }
                        else {
                            tbClaveCompra.Text = "";
                            MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbClaveCompra.Enabled = true;
                            tbProductoCompra.Text = "";
                            tbProductoCompra.Enabled = true;
                            cbUnidad.Enabled = false;
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 2)
                {
                    Result<AgrupadorArticulo> res = null;
                    AgrupadorArticulo a = null;
                    res = iAgrupadorArticulo.consultarPorClave(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompra();
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            cbUnidad.Enabled = true;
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
                            MessageBox.Show(Errores.CLAVE_AGRUPADOR_NO_EXISTE.Replace(":agrupador", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 3)
                {
                    Result<Familia> res = null;
                    Familia a = null;
                    res = iFamilia.consultarPorClave(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompra();
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            cbUnidad.Enabled = true;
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
                            MessageBox.Show(Errores.CLAVE_FAMILIA_NO_EXISTE.Replace(":familia", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 4)
                {
                    Result<Proveedor> res = null;
                    Proveedor a = null;
                    res = iProveedor.consultarPorClave(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (!tbClaveProveedor.Text.Equals(a.clave))
                        {
                            MessageBox.Show(Errores.PROVEEDOR_NO_COINCIDE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.nombre;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            subirASeccionCompra();
                            if (cbAplicaPromocion.SelectedIndex == 1)
                            {
                                cbUnidad.Enabled = true;
                            }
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
                            MessageBox.Show(Errores.CLAVE_PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 5)
                {
                    Result<LineaNegocio> res = null;
                    LineaNegocio a = null;
                    res = iLineaDeNegocio.consultarPorClave(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompra();
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            cbUnidad.Enabled = true;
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
                            MessageBox.Show(Errores.CLAVE_LINEA_DE_PRODUCTO_NO_EXISTE.Replace(":LineaProducto", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 6)
                {
                    Result<Core.Modelos.Articulo> res = null;
                    Core.Modelos.Articulo a = null;
                    res = iArticulo.consultaPorClavePromociones(tb.Text, idProveedor);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (a.activo)
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.descSuper;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                            errorProvider1.SetError(cbUnidad, "");
                            cbUnidad.Select();
                            subirASeccionCompra();
                            if (cbAplicaPromocion.SelectedIndex == 1)
                            {
                                cbUnidad.Enabled = true;
                            }
                        }
                        else
                        {
                            tbClaveCompra.Text = "";
                            MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbClaveCompra.Enabled = true;
                            tbProductoCompra.Text = "";
                            tbProductoCompra.Enabled = true;
                            cbUnidad.Enabled = false;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// consulta por clave de articulos de la seccion regalo
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        private void consultaPorClaveRegalo(object Sender, EventArgs e)
        {
            TextBox tb = (TextBox)Sender;
            if (!string.IsNullOrWhiteSpace(tbClaveRegalo.Text))
            {
                Result<Core.Modelos.Articulo> res = null;
                Core.Modelos.Articulo a = null;
                res = iArticulo.consultaPorClave(tb.Text);
                if (res.isSuccess())
                {
                    a = res.getResult();
                    if (a.activo)
                    {
                        tbClaveRegalo.Text = a.clave;
                        tbProductoRegalo.Text = a.descSuper;
                        tbProductoRegalo.Enabled = false;
                        tbClaveRegalo.Enabled = false;
                        llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 2);
                        cbUnidadRegalo.Enabled = true;
                        errorProvider1.SetError(cbUnidadRegalo, "");
                        btnLimpiarRegalo.Enabled = true;
                        errorProvider1.SetError(tbClaveRegalo, "");
                        errorProvider1.SetError(tbProductoRegalo, "");
                        subirASeccionRegalo();
                    }
                    else {
                        tbClaveRegalo.Text = "";
                        MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE.Replace(":articulo", tbClaveRegalo.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbClaveRegalo.Text = "";
                        tbProductoRegalo.Text = "";
                    }
                }
            }
        }

        /// <summary>
        /// consulta por descripcion dependiendo del tipo de promocion sleeccionado
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        private void consultaPorDescripcion(object Sender, EventArgs e)
        {
            TextBox tb = (TextBox)Sender;

            if (!string.IsNullOrWhiteSpace(tbProductoCompra.Text))
            {
                errorProvider1.SetError(tb, "");
                if (cbTipoPromocion.SelectedIndex == 1)
                {
                    Result<Core.Modelos.Articulo> res = null;
                    Core.Modelos.Articulo a = null;
                    res = iArticulo.consultaPorDescSupPromociones(tb.Text, idProveedor);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (a.activo)
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.descSuper;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                            cbUnidad.Enabled = true;
                            errorProvider1.SetError(cbUnidad, "");
                            subirASeccionCompraDescripcion();
                        }
                        else
                        {
                            tbClaveCompra.Text = "";
                            MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            MessageBox.Show(Errores.DESCRIPCION_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                            tbClaveCompra.Enabled = true;
                            tbProductoCompra.Enabled = true;
                            cbUnidad.Enabled = false;
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 2)
                {
                    Result<AgrupadorArticulo> res = null;
                    AgrupadorArticulo a = null;
                    res = iAgrupadorArticulo.consultarPorDescripcion(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompraDescripcion();
                    }
                    else
                    {
                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Errores.DESCRIPCION_AGRUPADOR_NO_EXISTE.Replace(":agrupador", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 3)
                {
                    Result<Familia> res = null;
                    Familia a = null;
                    res = iFamilia.consultarPorDescripcion(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompraDescripcion();
                    }
                    else
                    {
                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Errores.DESCRIPCION_FAMILIA_NO_EXISTE.Replace(":familia", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 4)
                {
                    Result<Proveedor> res = null;
                    Proveedor a = null;
                    res = iProveedor.consultarPorNombre(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (!tbClaveProveedor.Text.Equals(a.clave))
                        {
                            MessageBox.Show(Errores.PROVEEDOR_NO_COINCIDE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.nombre;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            subirASeccionCompraDescripcion();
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
                            MessageBox.Show(Errores.DESCRIPCION_PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 5)
                {
                    Result<LineaNegocio> res = null;
                    LineaNegocio a = null;
                    res = iLineaDeNegocio.consultarPorDescripcion(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        tbClaveCompra.Text = a.Clave;
                        tbProductoCompra.Text = a.Descripcion;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        subirASeccionCompraDescripcion();
                    }
                    else
                    {
                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Errores.DESCRIPCION_LINEA_DE_PRODUCTO_NO_EXISTE.Replace(":LineaProducto", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                }
                if (cbTipoPromocion.SelectedIndex == 6)
                {
                    Result<Core.Modelos.Articulo> res = null;
                    Core.Modelos.Articulo a = null;
                    res = iArticulo.consultaPorDescSup(tb.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        if (a.activo)
                        {
                            tbClaveCompra.Text = a.clave;
                            tbProductoCompra.Text = a.descSuper;
                            tbProductoCompra.Enabled = false;
                            tbClaveCompra.Enabled = false;
                            errorProvider1.SetError(tbClaveCompra, "");
                            errorProvider1.SetError(tbProductoCompra, "");
                            llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                            cbUnidad.Enabled = true;
                            cbUnidad.Select();
                            errorProvider1.SetError(cbUnidad, "");
                            subirASeccionCompraDescripcion();
                        }
                        else
                        {
                            tbClaveCompra.Text = "";
                            MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            MessageBox.Show(Errores.DESCRIPCION_ARTICULO_NO_EXISTE_PARA_PROVEEDOR.Replace(":articulo", tbProductoCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                            tbClaveCompra.Enabled = true;
                            tbProductoCompra.Enabled = true;
                            cbUnidad.Enabled = false;
                        }
                    }
                }
            }
        }
        //CERRAR
        private void cerrar()
        {
            if (textocambio)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        /// <summary>
        /// atrapa el evento de enter, y busqueda avanzada
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        private void tbClaveCompra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorClave(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = "";
                //busqueda avanzada
                if (cbTipoPromocion.SelectedIndex == 4)
                {
                    if (!string.IsNullOrWhiteSpace(tbClaveProveedor.Text))
                    {
                        clave = tbClaveProveedor.Text.TrimStart().TrimEnd().ToUpper();
                    }
                }
                else {
                    clave = tbClaveCompra.Text.TrimStart().TrimEnd().ToUpper();
                }
                
                WFBusquedaAvanzadaCatalogos busquedaAvanzada;
                if (cbTipoPromocion.SelectedIndex == 1)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave,  idProveedor);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 2)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.AgrupadoresArticulo, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 3)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Familias, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 4)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Proveedores, clave, true);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 5)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.LineaDeNegocio, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 6)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave, idProveedor);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else
                {
                    MessageBox.Show(Errores.TIPO_PROMOCION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// atrapa el evento de enter, y busqueda avanzada
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        /// 
        private void tbClaveRegalo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorClaveRegalo(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                //busqueda avanzada
                string clave = tbClaveRegalo.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada;
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorIDRegalo);
                busquedaAvanzada.ShowDialog();
            }
        }

        /// <summary>
        /// dependiendo de la busqueda avanzada consulta el articulo del id 
        /// </summary>
        /// <param name="id"></param>
        private void consultarPorID(string id)
        {
            if (cbTipoPromocion.SelectedIndex == 1)
            {
                Result<Core.Modelos.Articulo> result = iArticulo.consultaPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    Core.Modelos.Articulo a = result.getResult();
                    if (a.activo)
                    {
                        tbClaveCompra.Text = a.clave;
                        tbProductoCompra.Text = a.descSuper;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                        cbUnidad.Enabled = true;
                        errorProvider1.SetError(cbUnidad, "");

                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            tbCantidad.Select();
                        }
                        else if (cbAplicaPromocion.SelectedIndex == 2)
                        {
                            tbCantidad.Select();
                        }
                    }
                    else
                    {
                        tbClaveCompra.Text = "";
                        MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 2)
            {
                Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    AgrupadorArticulo a = result.getResult();
                    tbClaveCompra.Text = a.Clave;
                    tbProductoCompra.Text = a.Descripcion;
                    tbProductoCompra.Enabled = false;
                    tbClaveCompra.Enabled = false;
                    errorProvider1.SetError(tbClaveCompra, "");
                    errorProvider1.SetError(tbProductoCompra, "");
                    cbUnidad.Enabled = true;
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        tbCantidad.Select();
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        tbCantidad.Select();
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 3)
            {
                Result<Familia> result = iFamilia.consultarPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    Familia a = result.getResult();
                    tbClaveCompra.Text = a.Clave;
                    tbProductoCompra.Text = a.Descripcion;
                    tbProductoCompra.Enabled = false;
                    tbClaveCompra.Enabled = false;
                    errorProvider1.SetError(tbClaveCompra, "");
                    errorProvider1.SetError(tbProductoCompra, "");
                    cbUnidad.Enabled = true;
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        tbCantidad.Select();
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        tbCantidad.Select();
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 4)
            {
                Result<Proveedor> result = iProveedor.consultarPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    Proveedor a = result.getResult();
                    if (!tbClaveProveedor.Text.Equals(a.clave))
                    {
                        MessageBox.Show(Errores.PROVEEDOR_NO_COINCIDE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        tbClaveCompra.Text = a.clave;
                        tbProductoCompra.Text = a.nombre;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        cbUnidad.Enabled = true;
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            tbCantidad.Select();
                        }
                        else if (cbAplicaPromocion.SelectedIndex == 2)
                        {
                            tbCantidad.Select();
                        }
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 5)
            {
                Result<LineaNegocio> result = iLineaDeNegocio.buscarPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    LineaNegocio a = result.getResult();
                    tbClaveCompra.Text = a.Clave;
                    tbProductoCompra.Text = a.Descripcion;
                    tbProductoCompra.Enabled = false;
                    tbClaveCompra.Enabled = false;
                    errorProvider1.SetError(tbClaveCompra, "");
                    errorProvider1.SetError(tbProductoCompra, "");
                    cbUnidad.Enabled = true;
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        tbCantidad.Select();
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        tbCantidad.Select();
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 6)
            {
                Result<Core.Modelos.Articulo> result = iArticulo.consultaPorId(Convert.ToInt32(id));
                if (result.isSuccess())
                {
                    Core.Modelos.Articulo a = result.getResult();
                    if (a.activo)
                    {
                        tbClaveCompra.Text = a.clave;
                        tbProductoCompra.Text = a.descSuper;
                        tbProductoCompra.Enabled = false;
                        tbClaveCompra.Enabled = false;
                        errorProvider1.SetError(tbClaveCompra, "");
                        errorProvider1.SetError(tbProductoCompra, "");
                        llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                        //cbUnidad.Enabled = true;
                        cbUnidad.Select();
                        errorProvider1.SetError(cbUnidad, "");
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            cbUnidad.Select();
                        }
                        else if (cbAplicaPromocion.SelectedIndex == 2)
                        {
                            cbUnidad.Select();
                        }
                    }
                    else
                    {
                        tbClaveCompra.Text = "";
                        MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }  
            else if (cbTipoPromocion.SelectedIndex == 0)
            {
                MessageBox.Show("elija tipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// dependiendo de la busqueda avanzada consulta el articulo del id  de la seccion regalo
        /// </summary>
        /// <param name="id"></param>
        private void consultarPorIDRegalo(string id)
        {

            Result<Core.Modelos.Articulo> result = iArticulo.consultaPorId(Convert.ToInt32(id));
            if (result.isSuccess())
            {
                Core.Modelos.Articulo a = result.getResult();
                if (a.activo)
                {
                    tbClaveRegalo.Text = a.clave;
                    tbProductoRegalo.Text = a.descSuper;
                    tbProductoRegalo.Enabled = false;
                    tbClaveRegalo.Enabled = false;
                    errorProvider1.SetError(tbClaveRegalo, "");
                    errorProvider1.SetError(tbProductoRegalo, "");
                    llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 2);
                    cbUnidadRegalo.Enabled = true;
                    errorProvider1.SetError(cbUnidadRegalo, "");
                    tbCantidadRegalo.Select();
                }
                else 
                {
                    tbClaveRegalo.Text = "";
                    MessageBox.Show(Errores.ARTICULO_NO_ACTIVO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                Error error = result.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //COMBOS VALIDACIONES aqui
        private void cbTipoPromocion_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (cbTipoPromocion.SelectedIndex == 0)
            {
                tbClaveCompra.Enabled = false;
                tbProductoCompra.Enabled = false;
                tbCantidad.Enabled = false;
                cbUnidad.Enabled = false;
                tbProductoCompra.Text = "";
                tbClaveCompra.Text = "";
                tbCantidad.Text = "";
                llenarUnidades(true);
                errorProvider1.SetError(cbUnidad, "");
                tbCantidadConf.Text = "";
                tbCantidadConf.Visible = false;
                labelCantidad.Visible = false;
            }
            else
            {
                textocambio = true;
                tbClaveCompra.Enabled = true;
                tbProductoCompra.Enabled = true;
                tbProductoCompra.Text = "";
                tbClaveCompra.Text = "";
                tbCantidad.Text = "";
                errorProvider1.SetError(tbCantidad, "");
                if (cbTipoPromocion.SelectedIndex == 6)
                {
                    if (string.IsNullOrWhiteSpace(tbClaveCompra.Text))
                    {
                        cbUnidad.Enabled = false;
                    }
                    errorProvider1.SetError(cbUnidad, "");
                    tbCantidad.Enabled = false;
                    lbUnidad.Visible = true;
                    tbCantidadConf.Visible = true;
                    txtLimite.Visible = true;
                    label7.Visible = true;
                    labelCantidad.Visible = true;
                    cbUnidad.Enabled = false;

                    if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        lbUnidad.Visible = false;
                        tbCantidad.Enabled = false;
                        llenarUnidades(true);
                        errorProvider1.SetError(cbUnidad, "");
                        dgvCompra.Columns["Unidad"].Visible = false;
                        dgvCompra.Columns["Cantidad"].Visible = false;
                        dgvCompra.Columns[2].HeaderText = "Monto";
                        labelCantidad.Text = "Monto";
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        dgvCompra.Columns["Cantidad"].Visible = false;
                        dgvCompra.Columns[2].HeaderText = "Cantidad";
                        tbCantidadConf.Text = "";
                        labelCantidad.Text = "Cantidad";
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 0)
                    {
                        labelCantidad.Text = "Cantidad";
                    }
                }
                else if (cbTipoPromocion.SelectedIndex == 4)
                {
                    if (string.IsNullOrWhiteSpace(tbClaveProveedor.Text) || string.IsNullOrWhiteSpace(tbProveedor.Text))
                    {
                        tbClaveCompra.Enabled = false;
                        tbProductoCompra.Enabled = false;
                    }
                    else {
                        tbClaveCompra.Enabled = true;
                        tbProductoCompra.Enabled = true;
                    }
                    tbCantidadConf.Text = "";
                    tbCantidadConf.Visible = false;
                    labelCantidad.Visible = false;
                    if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        tbCantidad.Enabled = true;
                        llenarUnidades(true);
                        errorProvider1.SetError(cbUnidad, "");
                        dgvCompra.Columns["Cantidad"].Visible = true;
                        dgvCompra.Columns[2].HeaderText = "Monto";
                        dgvCompra.Columns["Unidad"].Visible = false;
                        labelCantidad.Text = "Monto";
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        llenarUnidades(true);
                        errorProvider1.SetError(cbUnidad, "");
                        tbCantidad.Enabled = true;
                        cbUnidad.Enabled = true;
                        cbUnidad.Visible = true;
                        lbUnidad.Visible = true;
                        tbCantidadConf.Visible = false;
                        labelCantidad.Visible = false;
                        tbCantidadConf.Text = "";
                        tbCantidadConf.Visible = false;
                        labelCantidad.Visible = false;
                        dgvCompra.Columns["Cantidad"].Visible = true;
                        dgvCompra.Columns[2].HeaderText = "Cantidad";
                        labelCantidad.Text = "Cantidad";
                    }
                }
                else
                {
                    tbCantidadConf.Text = "";
                    tbCantidadConf.Visible = false;
                    labelCantidad.Visible = false;
                    if (cbAplicaPromocion.SelectedIndex == 2)
                    {
                        tbCantidad.Enabled = true;
                        llenarUnidades(true);
                        errorProvider1.SetError(cbUnidad, "");
                        dgvCompra.Columns["Cantidad"].Visible = true;
                        dgvCompra.Columns[2].HeaderText = "Monto";
                        dgvCompra.Columns["Unidad"].Visible = false;
                        labelCantidad.Text = "Monto";
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        llenarUnidades(true);
                        errorProvider1.SetError(cbUnidad, "");
                        tbCantidad.Enabled = true;
                        cbUnidad.Enabled = true;
                        cbUnidad.Visible = true;
                        lbUnidad.Visible = true;
                        tbCantidadConf.Visible = false;
                        labelCantidad.Visible = false;
                        tbCantidadConf.Text = "";
                        tbCantidadConf.Visible = false;
                        labelCantidad.Visible = false;
                        dgvCompra.Columns["Cantidad"].Visible = true;
                        dgvCompra.Columns[2].HeaderText = "Cantidad";
                        labelCantidad.Text = "Cantidad";
                    }
                    else if (cbAplicaPromocion.SelectedIndex == 0)
                    {

                    }
                }
            }
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        /// <summary>
        /// evento al cambiar el combo "aplica por"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbUnidades_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (cbAplicaPromocion.SelectedIndex == 0)
            {
                if (!string.IsNullOrWhiteSpace(tbClaveCompra.Text))
                {
                    Result<Core.Modelos.Articulo> res = null;
                    Core.Modelos.Articulo a = null;
                    res = iArticulo.consultaPorClave(tbClaveCompra.Text);
                    if (res.isSuccess())
                    {
                        a = res.getResult();
                        llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                        errorProvider1.SetError(cbUnidad, "");
                    }
                    else
                    {
                        if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE.Replace(":articulo", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            tbClaveCompra.Text = "";
                            tbProductoCompra.Text = "";
                        }
                    }
                    cbUnidad.Enabled = true;
                }
                else
                {
                    llenarUnidades(true);
                }
                tbCantidad.Enabled = false;
                cbUnidad.Enabled = false;
                cbUnidad.Visible = true;
                cbUnidad.Enabled = false;
                lbUnidad.Visible = true;
                cbUnidad.SelectedIndex = 0;
                tbCantidad.Text = "";
                lbCantidad.Text = "Cantidad";
            }
            else if (cbAplicaPromocion.SelectedIndex == 1)
            {
                labelCantidad.Text = "Cantidad";
                errorProvider1.SetError(cbAplicaPromocion, "");
                dgvCompra.Columns[2].HeaderText = "Cantidad";
                if (cbTipoPromocion.SelectedIndex == 6 && cbAplicaPromocion.SelectedIndex == 1)//por combinacion de articulos y por unidades
                {
                    dgvCompra.Columns["Cantidad"].Visible = false;
                }
                else {
                    dgvCompra.Columns["Cantidad"].Visible = true;
                }
                dgvCompra.Columns["Unidad"].Visible = true;
                lbCantidad.Text = "Cantidad";
                lbUnidad.Visible = true;
                cbUnidad.Visible = true;
                textocambio = true;
                if (!(cbTipoPromocion.SelectedIndex == 0))
                {
                    if (cbTipoPromocion.SelectedIndex == 1)//articulos
                    {
                        if (string.IsNullOrWhiteSpace(tbClaveCompra.Text))
                        {
                            cbUnidad.Enabled = false;
                        }
                        else
                        {
                            Result<Core.Modelos.Articulo> res = null;
                            Core.Modelos.Articulo a = null;
                            res = iArticulo.consultaPorClave(tbClaveCompra.Text);
                            if (res.isSuccess())
                            {
                                a = res.getResult();
                                llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                                errorProvider1.SetError(cbUnidad, "");
                            }
                            else
                            {
                                if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                                {
                                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    MessageBox.Show(Errores.CLAVE_ARTICULO_NO_EXISTE.Replace(":articulo", tbClaveCompra.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    tbClaveCompra.Text = "";
                                    tbProductoCompra.Text = "";
                                }
                            }
                            cbUnidad.Enabled = true;
                        }
                        tbCantidad.Enabled = true;
                    }
                    else if (cbTipoPromocion.SelectedIndex == 6)// combinacion articulos
                    {
                        tbCantidadConf.Visible = true;
                        txtLimite.Visible = true;
                        label7.Visible = true;
                        labelCantidad.Visible = true;
                        if (string.IsNullOrWhiteSpace(tbClaveCompra.Text))
                        {
                            cbUnidad.Enabled = false;
                        }
                        else
                        {
                            cbUnidad.Enabled = true;
                        }
                        tbCantidad.Enabled = false;
                    }
                    else
                    {
                        cbUnidad.Enabled = true;
                        tbCantidad.Enabled = true;
                    }
                }
            }
            else if (cbAplicaPromocion.SelectedIndex == 2)//por monto
            {
                errorProvider1.SetError(cbAplicaPromocion, "");
                lbCantidad.Text = "Monto";
                lbUnidad.Visible = false;
                cbUnidad.Visible = false;
                textocambio = true;
                if (!(cbTipoPromocion.SelectedIndex == 0))
                {
                    if (!(cbTipoPromocion.SelectedIndex == 6))
                    {
                        tbCantidad.Enabled = true;
                        cbUnidad.Enabled = false;
                        dgvCompra.Columns[2].HeaderText = "Monto";
                        dgvCompra.Columns["Unidad"].Visible = false;
                        dgvCompra.Columns["Cantidad"].Visible = true;
                        labelCantidad.Text = "Monto";
                    }
                    else if ((cbTipoPromocion.SelectedIndex == 6))
                    {
                        dgvCompra.Columns[2].HeaderText = "Monto";
                        labelCantidad.Text = "Monto";
                        dgvCompra.Columns["Unidad"].Visible = false;
                        dgvCompra.Columns["Cantidad"].Visible = false;
                        tbCantidadConf.Visible = true;
                        txtLimite.Visible = true;
                        label7.Visible = true;
                        labelCantidad.Visible = true;
                        tbCantidadConf.Text = "";
                        tbCantidad.Enabled = false;
                        cbUnidad.Enabled = false;
                    }
                }
            }
        }
        private void controlLeave(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cmb = (ComboBox)sender;

                if (cmb.SelectedIndex == 0)
                {
                    errorProvider1.SetError(cmb, Errores.ELEGIR_OPCION);
                }
                else
                {
                    textocambio = true;
                    errorProvider1.SetError(cmb, "");
                }
            }
        }
        //FECHA VALIDACION
        private bool fechaValidar()
        {
            string s = FechaInicio.Text;
            DateTime c = DateTime.ParseExact(s, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string f = FechaFin.Text;
            DateTime cf = DateTime.ParseExact(f, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime date1 = new DateTime(cf.Year, cf.Month, cf.Day, 0, 0, 0);
            DateTime date2 = new DateTime(c.Year, c.Month, c.Day, 0, 0, 0);
            int result = DateTime.Compare(date1, date2);
            if (result>=0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        private void tbDescripcionCompra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorDescripcion(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = "";
                //busqueda avanzada
                if (cbTipoPromocion.SelectedIndex == 4)
                {
                    if (!string.IsNullOrWhiteSpace(tbProveedor.Text))
                    {
                        clave = tbProveedor.Text.TrimStart().TrimEnd().ToUpper();
                    }
                }
                else
                {
                    clave = tbProductoCompra.Text.TrimStart().TrimEnd().ToUpper();
                }
                WFBusquedaAvanzadaCatalogos busquedaAvanzada;
                if (cbTipoPromocion.SelectedIndex == 1)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 2)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.AgrupadoresArticulo, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 3)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Familias, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 4)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Proveedores, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 5)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.LineaDeNegocio, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else if (cbTipoPromocion.SelectedIndex == 6)
                {
                    busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave);
                    busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                    busquedaAvanzada.ShowDialog();
                }
                else
                {
                    MessageBox.Show(Errores.TIPO_PROMOCION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Limpiar
        private void limpiar()
        {
            tbConfClave.Text = "";
            errorProvider1.SetError(tbConfClave, "");
            tbConfNombre.Text = "";
            errorProvider1.SetError(tbConfNombre, "");
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            tbConfPromocionXVenta.Text = "";
            errorProvider1.SetError(tbConfPromocionXVenta, "");
            tbLimitePromocion.Text = "";
            errorProvider1.SetError(tbLimitePromocion, "");
            tbClaveProveedor.Text = "";
            errorProvider1.SetError(tbClaveProveedor, "");
            tbProveedor.Text = "";
            errorProvider1.SetError(tbProveedor, "");

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (textocambio)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    limpiarTodo();
                }
            }
            else
            {
                limpiarTodo();
            }
        }
        //AGREGAR
        private void btnAgregarC_Click(object sender, EventArgs e)
        {
            if (validarSeccionCompra())
            {
                if (editar)
                {
                    editarCompra = true;
                    if (editarArticuloDeListaCompra)
                    {
                        textocambio = true;
                        actualizarListaCompra();
                    }
                }
                else
                {
                    //escomprap
                    if (checarListaCompra())
                    {
                        if (cbAplicaPromocion.SelectedIndex == 1)
                        {
                            PromocionCompra pc;
                            if (cbTipoPromocion.SelectedIndex == 6 || cbTipoPromocion.SelectedIndex == 1)
                            {
                                if (cbTipoPromocion.SelectedIndex == 1)
                                    pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), Convert.ToInt32(cbUnidad.SelectedValue), cbUnidad.Text);
                                else
                                    pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToInt32(cbUnidad.SelectedValue), cbUnidad.Text);    
                                
                                if (dgvCompra.Rows.Count == 0)
                                {
                                    if (cbTipoPromocion.SelectedIndex == 1)
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    else
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    lsCompra.Add(pc);
                                    if (Convert.ToInt32(cbUnidad.SelectedIndex) == 1)
                                    {
                                        esCompra = true;
                                    }
                                    else
                                    {
                                        esCompra = false;
                                    }
                                }
                                else
                                {
                                    if (cbUnidad.Items.Count == 2)
                                    {
                                        if (cbTipoPromocion.SelectedIndex == 1)
                                            dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                        else
                                            dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                        lsCompra.Add(pc);
                                    }
                                    else if (esCompra)
                                    {
                                        if (Convert.ToInt32(cbUnidad.SelectedIndex) == 2)
                                        {
                                            MessageBox.Show(Errores.NO_CORRESPONDE_UNIDAD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else {
                                            if (cbTipoPromocion.SelectedIndex == 1)
                                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                            else
                                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                            lsCompra.Add(pc);
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(cbUnidad.SelectedIndex) == 1)
                                        {
                                            MessageBox.Show(Errores.NO_CORRESPONDE_UNIDAD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                        {
                                            if (cbTipoPromocion.SelectedIndex == 1)
                                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                            else
                                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                            lsCompra.Add(pc);
                                        }
                                    }
                                
                                }
                            }
                            else {
                                 pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), Convert.ToInt32(cbUnidad.SelectedValue), cbUnidad.Text);
                                 dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                 lsCompra.Add(pc);
                            }
                            cbAplicaPromocion.Enabled = false;
                            cbTipoPromocion.Enabled = false;
                            cbCondicion.Enabled = false;
                            tbClaveCompra.Enabled = true;
                            tbProductoCompra.Enabled = true;
                            cbUnidad.Enabled = true;
                            textocambio = true;
                            tbClaveCompra.Select();
                            limpiarSeccionCompra();
                        }
                        else if (cbAplicaPromocion.SelectedIndex == 2)
                        {
                            PromocionCompra pc;
                            if (cbTipoPromocion.SelectedIndex == 6)
                            {
                                pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, 0, cbUnidad.Text);
                                 dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, 0, "s/n", 0);
                                 tbClaveCompra.Select();
                            }
                            else
                            {
                                pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), 0, cbUnidad.Text);
                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), "s/n", 0);
                            }
                            lsCompra.Add(pc);
                            cbAplicaPromocion.Enabled = false;
                            cbTipoPromocion.Enabled = false;
                            cbCondicion.Enabled = false;
                            tbClaveCompra.Enabled = true;
                            cbUnidad.Enabled = true;
                            tbProductoCompra.Enabled = true;
                            textocambio = true;
                            tbClaveCompra.Select();
                            limpiarSeccionCompra();
                        }
                    }
                    else
                    {
                        actualizarListaCompra();
                    }
                }
            }
        }

        private void btnLimpiarCompra_Click(object sender, EventArgs e)
        {
            limpiarSeccionCompra();
        }
        private void limpiarSeccionCompra()
        {
            if (dgvCompra.RowCount == 0)
            {
                esCompra = false;
            }
            tbClaveCompra.Text = "";
            tbProductoCompra.Text = "";
            tbCantidad.Text = "";
            cbUnidad.SelectedIndex = 0;
            eliminar = false;
            errorProvider1.SetError(tbClaveCompra, "");
            errorProvider1.SetError(tbProductoCompra, "");
            errorProvider1.SetError(tbCantidad, "");
            errorProvider1.SetError(cbUnidad, "");
            if (cbTipoPromocion.SelectedIndex == 1)
            {
                cbUnidad.Enabled = false;
                tbClaveCompra.Enabled = true;
                tbProductoCompra.Enabled = true;
                tbCantidad.Enabled = true;
            }
            else if (cbTipoPromocion.SelectedIndex != 1 && cbTipoPromocion.SelectedIndex != 0)
            {
                if (cbTipoPromocion.SelectedIndex == 6 && cbAplicaPromocion.SelectedIndex != 2)
                {
                    tbClaveCompra.Enabled = true;
                    tbProductoCompra.Enabled = true;
                    tbCantidad.Enabled = false;
                    cbUnidad.Enabled = false;
                }
                else
                {
                    if (cbTipoPromocion.SelectedIndex == 6)
                    {
                        tbCantidad.Enabled = false;
                    }
                    else {
                        tbCantidad.Enabled = true;
                    }
                    tbClaveCompra.Enabled = true;
                    tbProductoCompra.Enabled = true;
                    cbUnidad.Enabled = true;
                }
            }
            if (editar)
            {
                bloquearCompra();
            }
            tbClaveCompra.Select();
        }

        private void btnLimpiarRegalo_Click(object sender, EventArgs e)
        {
            limpiarSeccionRegalo();
        }
        private void limpiarSeccionRegalo()
        {
            eliminarRegalo = false;
            tbProductoRegalo.Text = "";
            tbClaveRegalo.Text = "";
            tbClaveRegalo.Enabled = true;
            tbProductoRegalo.Enabled = true;
            tbCantidadRegalo.Text = "";
            cbUnidadRegalo.Enabled = false;
            cbUnidadRegalo.SelectedIndex = 0;
            btnLimpiarRegalo.Enabled = true;
            errorProvider1.SetError(tbProductoRegalo, "");
            errorProvider1.SetError(tbClaveRegalo, "");
            errorProvider1.SetError(tbCantidadRegalo, "");
            errorProvider1.SetError(cbUnidadRegalo, "");
            if (editar)
            {
                bloquearRegalo();
            }
            tbClaveRegalo.Select();
        }
        private void tbDescripcionRegalo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == '\r')
            {
                consultaPorDescripcionRegalo(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.B)
            {
                //busqueda avanzada
                string clave = tbProductoRegalo.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada;
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(new DAOBusquedaAvanzadaCatalogos(), EsquemaBusquedaAvanzada.Articulos, clave);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorIDRegalo);
                busquedaAvanzada.ShowDialog();
            }
        }

        private void consultaPorDescripcionRegalo(object Sender, EventArgs e)
        {
            TextBox tb = (TextBox)Sender;

            if (!string.IsNullOrWhiteSpace(tbProductoRegalo.Text))
            {
                Result<Core.Modelos.Articulo> res = null;
                Core.Modelos.Articulo a = null;
                res = iArticulo.consultaPorDescSup(tb.Text);
                if (res.isSuccess())
                {
                    a = res.getResult();
                    tbClaveRegalo.Text = a.clave;
                    tbProductoRegalo.Text = a.descSuper;
                    tbProductoRegalo.Enabled = false;
                    tbClaveRegalo.Enabled = false;
                    llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 2);
                    cbUnidadRegalo.Enabled = true;
                    errorProvider1.SetError(cbUnidadRegalo, "");
                    btnLimpiarRegalo.Enabled = true;
                    errorProvider1.SetError(tbClaveRegalo, "");
                    errorProvider1.SetError(tbProductoRegalo, "");
                    subirASeccionRegaloDescripcion();
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.DESCRIPCION_ARTICULO_NO_EXISTE.Replace(":articulo", tbProductoRegalo.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbProductoRegalo.Text = "";
                        tbProductoRegalo.Text = "";
                    }
                }
            }
        }
        private void btnAgregarRegalo_Click(object sender, EventArgs e)
        {
            if (validarSeccionRegalo())
            {
                editarRegalo = true;
                if (editarArticuloDeListaRegalo)
                {
                    actualizarListaRegalo();
                }
                else
                {
                    if (checarListaRegalo())
                    {
                        
                        PromocionCompra pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveRegalo.Text, tbProductoRegalo.Text, Convert.ToDecimal(tbCantidadRegalo.Text), Convert.ToInt32(cbUnidadRegalo.SelectedValue));
                        lsRegalo.Add(pc);
                        dgvRegalo.Rows.Add(tbClaveRegalo.Text, tbProductoRegalo.Text, Convert.ToDecimal(tbCantidadRegalo.Text), cbUnidadRegalo.Text, Convert.ToInt32(cbUnidadRegalo.SelectedValue));
                        limpiarSeccionRegalo();
                    }
                    else
                    {
                        //MessageBox.Show(Errores.ELEMENTO_EXISTENTE.Replace(":campo", tbProductoRegalo.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        actualizarListaRegalo();
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }
        private void guardar()
        {
            if (camposValidos())
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.alta, "Alta Promoción");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                control.verificaAutorizacion();
            }
        }
        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                if (editar)
                {
                    bool exitoso = true;
                    if (editarConfiguracion)
                    {
                        exitoso = editarSeccionConfiguracion();
                    }
                    if (editarFoto)
                    {
                        exitoso = editarSeccionFoto();
                    }
                    if (editarCompra)
                    {
                        exitoso = editarSeccionCompra();
                    }
                    if (editarRegalo)
                    {
                        exitoso = editarSeccionRegalo();
                    }
                    if (exitoso)
                    {
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    guardarSeccionConfiguracion();
                }
            }
        }
        private void guardarSeccionConfiguracion()
        {
            if (!string.IsNullOrWhiteSpace(tbImagen.Text))
            {
                pasarImagenArray();
            }
            DateTime fechaIni = Convert.ToDateTime(FechaInicio.Value.ToString("dd/MMMM/yyyy "));
            DateTime fechaFin = Convert.ToDateTime(FechaFin.Value.ToString("dd/MMMM/yyyy "));
            Core.Modelos.Promocion p;
            if (cbTipoPromocion.SelectedIndex == 6)
            {
                    p = new Core.Modelos.Promocion(sucursal, tbConfClave.Text, tbConfNombre.Text, cbTipoPromocion.SelectedIndex, cbCondicion.SelectedIndex, cbAplicaPromocion.SelectedIndex, fechaIni, fechaFin, Convert.ToInt32(tbConfPromocionXVenta.Text), chkVPV.Checked, chkPA.Checked, Convert.ToInt32(tbLimitePromocion.Text), chkActivo.Checked, img, nombreImagen, idProveedor, Convert.ToDecimal(tbCantidadConf.Text));
            }
            else {
                 p = new Core.Modelos.Promocion(sucursal, tbConfClave.Text, tbConfNombre.Text, cbTipoPromocion.SelectedIndex, cbCondicion.SelectedIndex, cbAplicaPromocion.SelectedIndex, fechaIni, fechaFin, Convert.ToInt32(tbConfPromocionXVenta.Text), chkVPV.Checked, chkPA.Checked, Convert.ToInt32(tbLimitePromocion.Text), chkActivo.Checked, img, nombreImagen, idProveedor);
            }
            Result<int> resultConf = iPromocion.guardarConfiguracion(p);
            if (resultConf.isSuccess())
            {
                if (resultConf.getResult() == -1)
                {
                    MessageBox.Show(Errores.CLAVE_EXISTENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    idPromocion = resultConf.getResult();
                    guardarSeccionCompra();
                }
            }
            else
            {
                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void guardarSeccionCompra()
        {
            Result<int> resultConf = iPromocion.guardarSeccionCompra(idPromocion, lsCompra);
            if (resultConf.isSuccess())
            {
                guardarSeccionRegalo();
            }
            else
            {
                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void guardarSeccionRegalo()
        {
            Result<int> resultConf = iPromocion.guardarSeccionRegalo(idPromocion, lsRegalo);
            if (!resultConf.isSuccess())
                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                limpiarTodo();
                this.Close();
            }
        }
        private bool checarListaCompra()
        {
            for (int x = 0; lsCompra.Count > x; x++)
            {
                if (lsCompra[x].clave.Equals(tbClaveCompra.Text))
                {
                    return false;
                }
            }
            return true;
        }
        private bool checarListaRegalo()
        {
            for (int x = 0; lsRegalo.Count > x; x++)
            {
                if (lsRegalo[x].clave.Equals(tbClaveRegalo.Text))
                {
                    return false;
                }
            }
            return true;
        }
        private void dgvCompras_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                if (cbTipoPromocion.SelectedIndex == 1)
                {
                    Result<Core.Modelos.Articulo> res = iArticulo.consultaPorClave(dgvCompra.Rows[e.RowIndex].Cells[0].Value.ToString());
                    if (res.isSuccess())
                    {
                        Core.Modelos.Articulo a = res.getResult();
                        realizarAccionDoubleClickCompras(e);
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
                    realizarAccionDoubleClickCompras(e);
                }
            }
        }
        public void realizarAccionDoubleClickCompras(DataGridViewCellEventArgs e)
        {
            editarArticuloDeListaCompra = true;
            tbClaveCompra.Text = dgvCompra.Rows[e.RowIndex].Cells[0].Value.ToString();
            tbProductoCompra.Text = dgvCompra.Rows[e.RowIndex].Cells[1].Value.ToString();
            errorProvider1.SetError(tbClaveCompra, "");
            errorProvider1.SetError(tbProductoCompra, "");
            errorProvider1.SetError(tbCantidad, "");
            tbClaveCompra.Enabled = false;
            tbProductoCompra.Enabled = false;
            eliminar = true;
            if (idPromocion != 0)
            {
                btnAgregarC.Enabled = false;
                btnAgregarC.BackColor = System.Drawing.SystemColors.ControlLight;
                btnAgregarC.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
            if (cbTipoPromocion.SelectedIndex == 1)
            {
                tbCantidad.Text = dgvCompra.Rows[e.RowIndex].Cells[2].Value.ToString();
                Result<Core.Modelos.Articulo> res = iArticulo.consultaPorClave(tbClaveCompra.Text);
                if (res.isSuccess())
                {
                    Core.Modelos.Articulo a = res.getResult();
                    llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                    if (cbAplicaPromocion.SelectedIndex == 1)
                    {
                        if (idPromocion == 0)
                        {
                            cbUnidad.Enabled = true;
                        }
                        cbUnidad.SelectedValue = Convert.ToInt32(dgvCompra.Rows[e.RowIndex].Cells[4].Value.ToString());
                       
                    }
                }
                else
                {
                    if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (cbTipoPromocion.SelectedIndex == 6) {
                 tbCantidad.Enabled = false;
                 Result<Core.Modelos.Articulo> res = iArticulo.consultaPorClave(tbClaveCompra.Text);
                 if (res.isSuccess())
                 {
                     Core.Modelos.Articulo a = res.getResult();
                     llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 1);
                     if (cbAplicaPromocion.SelectedIndex == 1)
                     {
                         cbUnidad.SelectedValue = Convert.ToInt32(dgvCompra.Rows[e.RowIndex].Cells[4].Value.ToString());
                         if (idPromocion == 0)
                         {
                             cbUnidad.Enabled = true;
                         }
                     }
                 }
                 else
                 {
                     if (!res.getError()._message.Equals(Errores.SIN_RESULTADOS))
                     {
                         MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     }
                 }
            }
            else if (cbAplicaPromocion.SelectedIndex == 1)
            {
                tbCantidad.Text = dgvCompra.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbUnidad.SelectedValue = Convert.ToInt32(dgvCompra.Rows[e.RowIndex].Cells[4].Value.ToString());
                if (idPromocion == 0)
                {
                    cbUnidad.Enabled = true;
                }
            }
            else {
                tbCantidad.Text = dgvCompra.Rows[e.RowIndex].Cells[2].Value.ToString();
                if (idPromocion == 0)
                {
                    cbUnidad.Enabled = true;
                }
            }
        }

        private void btnEliminarCompra_Click(object sender, EventArgs e)
        {

            if (eliminar)
            {
                editarCompra = true;
                eliminarDeGridCompra();
            }
            else
            {
                eliminardeGridCurrentRow();
            }
        }
        private void eliminardeGridCurrentRow()
        {
            if (dgvCompra != null)
            {
                if (dgvCompra.CurrentRow != null)
                {
                    string x = dgvCompra.CurrentRow.Cells[0].Value.ToString();
                    for (int i = 0; lsCompra.Count > i; i++)
                    {
                        if (dgvCompra.Rows[i].Cells[0].Value.ToString().Equals(x))
                        {
                            lsCompra.RemoveAt(i);
                            dgvCompra.Rows.RemoveAt(i);
                            if (lsCompra.Count == 0)
                            {
                                cbTipoPromocion.Enabled = true;
                                cbCondicion.Enabled = true;
                                cbAplicaPromocion.Enabled = true;
                                tbClaveCompra.Enabled = true;
                                tbProductoCompra.Enabled = true;
                                if (cbTipoPromocion.SelectedIndex == 1)
                                {
                                    tbCantidad.Enabled = true;
                                    cbUnidad.Enabled = false;
                                    btnAgregarC.Enabled = true;
                                    btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                                    btnAgregarC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                                }
                                if (cbTipoPromocion.SelectedIndex == 6)
                                {
                                    tbCantidad.Enabled = false;
                                    cbUnidad.Enabled = false;
                                    btnAgregarC.Enabled = true;
                                    btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                                    btnAgregarC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                                }
                                else
                                {
                                    tbCantidad.Enabled = true;
                                    cbUnidad.Enabled = true;
                                    btnAgregarC.Enabled = true;
                                    btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                                    btnAgregarC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                                }
                            }
                            break;
                        }
                    }
                }
            }
        }
        private void eliminarDeGridCompra()
        {
            editarArticuloDeListaCompra = false;
            for (int i = 0; lsCompra.Count > i; i++)
            {
                if (dgvCompra.Rows[i].Cells[0].Value.ToString().Equals(tbClaveCompra.Text))
                {
                    lsCompra.RemoveAt(i);
                    dgvCompra.Rows.RemoveAt(i);
                    limpiarSeccionCompra();
                    if (lsCompra.Count == 0)
                    {
                        cbTipoPromocion.Enabled = true;
                        cbCondicion.Enabled = true;
                        cbAplicaPromocion.Enabled = true;
                        tbClaveCompra.Enabled = true;
                        tbProductoCompra.Enabled = true;
                        esCompra = false;
                        if (cbTipoPromocion.SelectedIndex == 1)
                        {
                            if (cbAplicaPromocion.SelectedIndex == 6) {
                                tbCantidad.Enabled = false;
                            }tbCantidad.Enabled = true;
                            cbUnidad.Enabled = false;
                            btnAgregarC.Enabled = true;
                            btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                            btnAgregarC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                        }
                        else
                        {
                            if (cbTipoPromocion.SelectedIndex == 6)
                            {
                                tbCantidad.Enabled = false;
                            }
                            else
                            {
                                tbCantidad.Enabled = true;
                            }
                            cbUnidad.Enabled = true;
                            btnAgregarC.Enabled = true;
                            btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                            btnAgregarC.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                        }
                    }
                    break;
                }
            }
        }
        private void dgvRegalo_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                Result<Core.Modelos.Articulo> res = iArticulo.consultaPorClave(dgvRegalo.Rows[e.RowIndex].Cells[0].Value.ToString());
                if (res.isSuccess())
                {
                    editarArticuloDeListaRegalo = true;
                    tbClaveRegalo.Text = dgvRegalo.Rows[e.RowIndex].Cells[0].Value.ToString();
                    tbProductoRegalo.Text = dgvRegalo.Rows[e.RowIndex].Cells[1].Value.ToString();
                    tbCantidadRegalo.Text = dgvRegalo.Rows[e.RowIndex].Cells[2].Value.ToString();
                    errorProvider1.SetError(tbProductoRegalo, "");
                    tbClaveRegalo.Enabled = false;
                    tbProductoRegalo.Enabled = false;
                    eliminarRegalo = true;
                    tbCantidadRegalo.Enabled = true;
                    cbUnidadRegalo.Enabled = false;
                    Core.Modelos.Articulo a = res.getResult();
                    llenarCatalogoUnidadArticulo(a.idUnidadCompra, a.idUnidadVenta, 2);
                    cbUnidadRegalo.SelectedValue = Convert.ToInt32(dgvRegalo.Rows[e.RowIndex].Cells[4].Value.ToString());
                    btnAgregarRegalo.Enabled = false;
                    btnAgregarRegalo.BackColor = System.Drawing.SystemColors.ControlLight;
                    btnAgregarRegalo.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            
                    if (idPromocion != 0) {
                        cbUnidadRegalo.Enabled = false;
                        tbCantidadRegalo.Enabled = false;
                    }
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
        private void btnEliminarRegalo_Click(object sender, EventArgs e)
        {
            if (eliminarRegalo)
            {
                editarRegalo = true;
                eliminarDeGridRegalo();
            }
            else
            {
                eliminardeGridCurrentRowRegalo();
            }
        }
        private void eliminardeGridCurrentRowRegalo()
        {
            if (dgvRegalo != null)
            {
                if (dgvRegalo.CurrentRow != null)
                {
                    string x = dgvRegalo.CurrentRow.Cells[0].Value.ToString();
                    for (int i = 0; lsRegalo.Count > i; i++)
                    {
                        if (dgvRegalo.Rows[i].Cells[0].Value.ToString().Equals(x))
                        {
                            lsRegalo.RemoveAt(i);
                            dgvRegalo.Rows.RemoveAt(i);
                            if (lsRegalo.Count == 0)
                            {
                                tbClaveRegalo.Enabled = true;
                                tbProductoRegalo.Enabled = true;
                                tbCantidadRegalo.Enabled = true;
                                cbUnidadRegalo.Enabled = false;
                            }
                            break;
                        }
                    }
                }
            }
        }
        private void eliminarDeGridRegalo()
        {
            editarArticuloDeListaRegalo = false;
            for (int i = 0; lsRegalo.Count > i; i++)
            {
                if (dgvRegalo.Rows[i].Cells[0].Value.ToString().Equals(tbClaveRegalo.Text))
                {
                    lsRegalo.RemoveAt(i);
                    dgvRegalo.Rows.RemoveAt(i);
                    limpiarSeccionRegalo();
                    break;
                }
            }
        }
        private void cargarDatosPromocion()
        {
            Result<Core.Modelos.Promocion> res = iPromocion.consultaPromocionId(idPromocion);
            if (res.isSuccess())
            {
                Core.Modelos.Promocion p = res.getResult();
                tbConfClave.Text = p.clave;
                tbConfNombre.Text = p.nombre;
                cbTipoPromocion.SelectedIndex = p.idPromocionTipo;
                cbAplicaPromocion.SelectedIndex = p.idPromocionAplicacion;
                cbCondicion.SelectedIndex = p.idPromocionCondicion;
                chkActivo.Checked = p.activo;
                chkPA.Checked = p.acumulable;
                FechaInicio.Value = p.vigenciaInicio;
                FechaFin.Value = p.vigenciaFin;
                tbConfPromocionXVenta.Text = p.promosPorVenta.ToString();
                DBLimitePromocion = p.limiteSucursal;
                tbLimitePromocion.Text = p.limiteSucursal.ToString();
                chkVPV.Checked = p.visibleEnPV;
                cbAplicaPromocion.Enabled = false;
                cbCondicion.Enabled = false;
                cbTipoPromocion.Enabled = false;
                cbUnidad.Enabled = false;
                cbUnidadRegalo.Enabled = false;
                FechaFin.MinDate = p.vigenciaInicio;
                tbImagen.Text = p.nombreImagen;
                idProveedor = p.idProveedor;
                tbCantidadConf.Text = p.cantidad.ToString();
                txtLimite.Text = p.limiteTicket.ToString();
                buscaProveedorPorId();
                if (p.vigenciaInicio < DateTime.Today)
                {
                    //FechaInicio.Enabled = false;
                    FechaFin.MinDate = p.vigenciaInicio;
                }
                else
                {
                    FechaInicio.MinDate = DateTime.Today;
                }
                //if (p.vigenciaFin < DateTime.Today)
                //{
                //    FechaFin.Enabled = false;
                //}
                if (string.IsNullOrWhiteSpace(tbImagen.Text))
                {
                    Result<DataTable> resp = iPromocion.imagenPromocion(idPromocion);
                    if (resp.isSuccess())
                    {
                        DataTable dt = resp.getResult();
                        if (dt.Rows.Count > 0)
                        {
                            MemoryStream ms = new MemoryStream((byte[])dt.Rows[0]["imagen"]);
                        }
                    }
                }
            }
        }
        private void cargarDatosCompra()
        {
            Result<List<PromocionCompra>> res = iPromocion.consultaPromocionCompra(idPromocion);
            if (res.isSuccess())
            {
                List<PromocionCompra> lp = res.getResult();
                if (cbAplicaPromocion.SelectedIndex == 1)
                {
                    for (int x = 0; lp.Count > x; x++)
                    {
                        if (cbTipoPromocion.SelectedIndex == 1)
                        {
                            lsCompra.Add(lp[x]);
                            dgvCompra.Rows.Add(lp[x].clave, lp[x].descSuper, lp[x].cantidad, lp[x].sUnidad, lp[x].unidad);
                        }
                        else if (cbTipoPromocion.SelectedIndex == 6)
                        {
                            lsCompra.Add(lp[x]);
                            dgvCompra.Rows.Add(lp[x].clave, lp[x].descSuper, lp[x].cantidad, lp[x].sUnidad, lp[x].unidad);
                        }
                        else {
                            lsCompra.Add(lp[x]);
                            dgvCompra.Rows.Add(lp[x].clave, lp[x].descSuper, lp[x].cantidad, lp[x].sUnidad, lp[x].unidad);
                        }
                    }
                }
                else if (cbAplicaPromocion.SelectedIndex == 2)
                {
                    for (int x = 0; lp.Count > x; x++)
                    {
                        lsCompra.Add(lp[x]);
                        dgvCompra.Rows.Add(lp[x].clave, lp[x].descSuper, lp[x].cantidad, lp[x].unidad);
                    }
                }
            }
        }
        private void cargarDatosRegalo()
        {
            Result<List<PromocionCompra>> res = iPromocion.consultaPromocionRegalo(idPromocion);
            if (res.isSuccess())
            {
                List<PromocionCompra> lp = res.getResult();
                for (int x = 0; lp.Count > x; x++)
                {
                    lsRegalo.Add(lp[x]);
                    dgvRegalo.Rows.Add(lp[x].clave, lp[x].descSuper, lp[x].cantidad, lp[x].sUnidad, lp[x].unidad);
                }
            }
        }
        private bool editarSeccionConfiguracion()
        {
            //cargarImagen();
            DateTime fechaIni = Convert.ToDateTime(FechaInicio.Value.ToString("dd/MMMM/yyyy "));
            DateTime fechaFin = Convert.ToDateTime(FechaFin.Value.ToString("dd/MMMM/yyyy "));
            Core.Modelos.Promocion p = new Core.Modelos.Promocion(tbConfClave.Text, tbConfNombre.Text, fechaIni, fechaFin, chkVPV.Checked, chkPA.Checked, Convert.ToInt32(tbLimitePromocion.Text), chkActivo.Checked, idProveedor);
            Result<int> resultConf = iPromocion.editarConfiguracion(idPromocion, p);
            if (resultConf.isSuccess())
            {
                if (resultConf.getResult() == -1)
                {
                    return false;
                }
                else
                {
                    idPromocion = resultConf.getResult();
                    editarConfiguracion = false;
                    return true;
                }
            }
            else
            {
                return false;
            }
        }
        private bool editarSeccionCompra()
        {
            Result<int> resultConf = iPromocion.guardarSeccionCompra(idPromocion, lsCompra);
            if (resultConf.isSuccess())
            {
                editarCompra = false;
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool editarSeccionRegalo()
        {
            Result<int> resultConf = iPromocion.guardarSeccionRegalo(idPromocion, lsRegalo);
            if (resultConf.isSuccess())
            {
                editarRegalo = false;
                return true;
            }
            else
            {
                return false;
            }
        }
        private void actualizarListaCompra()
        {
            textocambio = true;
            if (cbAplicaPromocion.SelectedIndex == 1)
            {
                for (int x = 0; lsCompra.Count > x; x++)
                {
                    if (lsCompra[x].clave.Equals(tbClaveCompra.Text))
                    {
                        PromocionCompra pc;
                        lsCompra.RemoveAt(x);
                        dgvCompra.Rows.RemoveAt(x);
                        //escomprap
                        if (cbTipoPromocion.SelectedIndex == 1)
                            pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), Convert.ToInt32(cbUnidad.SelectedValue), cbUnidad.Text);
                        else
                            pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToInt32(cbUnidad.SelectedValue), cbUnidad.Text);

                        if (dgvCompra.Rows.Count == 0)
                        {
                            if (cbTipoPromocion.SelectedIndex == 1)
                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                            else
                                dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                            lsCompra.Add(pc);
                            if (Convert.ToInt32(cbUnidad.SelectedIndex) == 1)
                            {
                                esCompra = true;
                            }
                            else
                            {
                                esCompra = false;
                            }
                        }
                        else
                        {
                            if (cbUnidad.Items.Count == 2)
                            {
                                if (cbTipoPromocion.SelectedIndex == 1)
                                    dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                else
                                    dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                lsCompra.Add(pc);
                            }
                            else if (esCompra)
                            {
                                if (Convert.ToInt32(cbUnidad.SelectedIndex) == 2)
                                {
                                    MessageBox.Show(Errores.NO_CORRESPONDE_UNIDAD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    if (cbTipoPromocion.SelectedIndex == 1)
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    else
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    lsCompra.Add(pc);
                                }
                            }
                            else
                            {
                                if (Convert.ToInt32(cbUnidad.SelectedIndex) == 1)
                                {
                                    MessageBox.Show(Errores.NO_CORRESPONDE_UNIDAD, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    if (cbTipoPromocion.SelectedIndex == 1)
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    else
                                        dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, tbCantidad.Text, cbUnidad.Text, Convert.ToInt32(cbUnidad.SelectedValue));
                                    lsCompra.Add(pc);
                                }
                            }

                        }
                        limpiarSeccionCompra();
                    }
                }
            }
            else if (cbAplicaPromocion.SelectedIndex == 2)
            {
                for (int x = 0; lsCompra.Count > x; x++)
                {
                    if (lsCompra[x].clave.Equals(tbClaveCompra.Text))
                    {
                        PromocionCompra pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), 0, cbUnidad.Text);
                        lsCompra.RemoveAt(x);
                        lsCompra.Add(pc);
                        dgvCompra.Rows.RemoveAt(x);
                        if (cbTipoPromocion.SelectedIndex == 6)
                        {
                            dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, 0, "s/n", 0);
                        }
                        else {
                            dgvCompra.Rows.Add(tbClaveCompra.Text, tbProductoCompra.Text, Convert.ToDecimal(tbCantidad.Text), "s/n", 0);
                        }
                        limpiarSeccionCompra();
                    }
                }
            }
        }
        private void actualizarListaRegalo()
        {
            for (int x = 0; lsRegalo.Count > x; x++)
            {
                if (lsRegalo[x].clave.Equals(tbClaveRegalo.Text))
                {
                    PromocionCompra pc = new PromocionCompra(Convert.ToInt32(cbTipoPromocion.SelectedIndex), tbClaveRegalo.Text, tbProductoRegalo.Text, Convert.ToDecimal(tbCantidadRegalo.Text), Convert.ToInt32(cbUnidadRegalo.SelectedValue));
                    lsRegalo.RemoveAt(x);
                    lsRegalo.Add(pc);
                    dgvRegalo.Rows.RemoveAt(x);
                    dgvRegalo.Rows.Add(tbClaveRegalo.Text, tbProductoRegalo.Text, Convert.ToDecimal(tbCantidadRegalo.Text), cbUnidadRegalo.Text, Convert.ToInt32(cbUnidadRegalo.SelectedValue));
                    limpiarSeccionRegalo();
                }
            }
        }
        private void limpiarTodo()
        {
            limpiar();
            limpiarSeccionCompra();
            limpiarSeccionRegalo();
            idPromocion = 0;
            editar = false;
            eliminar = false;
            eliminarRegalo = false;
            editarConfiguracion = false;
            editarRegalo = false;
            editarCompra = false;
            editarArticuloDeListaCompra = false;
            editarArticuloDeListaRegalo = false;
            lsCompra.Clear();
            lsRegalo.Clear();
            cbTipoPromocion.Enabled = true;
            cbCondicion.Enabled = true;
            cbAplicaPromocion.Enabled = true;
            cbAplicaPromocion.SelectedIndex = 0;
            cbCondicion.SelectedIndex = 0;
            cbTipoPromocion.SelectedIndex = 0;
            tbConfClave.Focus();
            chkPA.Checked = false;
            chkVPV.Checked = false;
            dgvCompra.Rows.Clear();
            dgvRegalo.Rows.Clear();
            errorProvider1.SetError(cbUnidad, "");
            errorProvider1.SetError(cbUnidadRegalo, "");
            errorProvider1.SetError(cbCondicion, "");
            errorProvider1.SetError(cbAplicaPromocion, "");
            FechaInicio.MinDate = DateTime.Today;
            FechaFin.MinDate = DateTime.Today;
            FechaInicio.Value = DateTime.Today;
            FechaFin.Value = DateTime.Today;
            FechaFin.Enabled = true;
            FechaInicio.Enabled = true;
            btnAgregarC.Enabled = true;
            btnAgregarRegalo.Enabled = true;
            btnEliminarCompra.Enabled = true;
            btnEliminarRegalo.Enabled = true;
            btnAgregarC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            btnAgregarRegalo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            btnEliminarCompra.BackColor = System.Drawing.SystemColors.HotTrack;
            btnEliminarRegalo.BackColor = System.Drawing.SystemColors.HotTrack;
            tbImagen.Text = "";
            editarFoto = false;
            nombreImagen = "";
            tbConfPromocionXVenta.Enabled = true;
            btnLimpiar.Text = "Limpiar";
            textocambio = false;
            tbCantidadConf.Text = "";
            txtLimite.Text = "";
            tbCantidadConf.Visible = false;
            labelCantidad.Visible = false;
            tbConfClave.Select();
        }
        private void bloquearCompra()
        {
            tbClaveCompra.Enabled = false;
            tbProductoCompra.Enabled = false;
            tbCantidad.Enabled = false;
            cbUnidad.Enabled = false;
            btnAgregarC.Enabled = false;
            btnAgregarC.BackColor = System.Drawing.SystemColors.ControlLight;
            btnAgregarC.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            btnEliminarCompra.Enabled = false;
            btnEliminarCompra.BackColor = System.Drawing.SystemColors.ControlLight;
            btnEliminarCompra.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
        }
        private void bloquearRegalo()
        {
            tbClaveRegalo.Enabled = false;
            tbProductoRegalo.Enabled = false;
            tbCantidadRegalo.Enabled = false;
            cbUnidadRegalo.Enabled = false;
            btnAgregarRegalo.Enabled = false;
            btnAgregarRegalo.BackColor = System.Drawing.SystemColors.ControlLight;
            btnAgregarRegalo.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            btnEliminarRegalo.Enabled = false;
            btnEliminarRegalo.BackColor = System.Drawing.SystemColors.ControlLight;
            btnEliminarRegalo.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
        }
        private void chk_CheckedChanged(object sender, EventArgs e)
        {
            if (carga != 0)
            {
                carga = 1;
                textocambio = true;
                editarConfiguracion = true;
            }
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            cargarImagen();
        }
        private void cargarImagen()
        {
            textocambio = true;
            string imgLoc;
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "JPG files (*.jpg)|*.jpg|PNF files (*.png)|*.png";
            dlg.Title = "Seleccione una imagen";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                imgLoc = dlg.FileName.ToString();
                System.IO.FileInfo f2 = new System.IO.FileInfo(imgLoc);
                if (f2.Length > size)
                {
                    MessageBox.Show(Errores.TAMAÑO_NO_PERMITIDO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    nombreImagen = dlg.SafeFileName;
                    editarFoto = true;
                    tbImagen.Text = imgLoc;
                    FS = new FileStream(@imgLoc, FileMode.Open, FileAccess.Read);
                    Image img = new Bitmap(FS);
                    if (img.Width > ancho || img.Height > largo)
                    {
                        string error = "";
                        tbImagen.Text = "";
                        error = Errores.TAMAÑO_NO_PERMITIDO.Replace("@largo", largo.ToString());
                        error = error.Replace("@ancho", ancho.ToString());
                        MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void pasarImagenArray()
        {
            img = new byte[FS.Length];
            FS.Position=0;
            FS.Read(img, 0, Convert.ToInt32(FS.Length));
        }
        private bool editarSeccionFoto()
        {
            pasarImagenArray();
            Core.Modelos.Promocion p = new Core.Modelos.Promocion(img, nombreImagen);
            Result<int> resultConf = iPromocion.editarFoto(idPromocion, p);
            if (resultConf.isSuccess())
            {
                idPromocion = resultConf.getResult();
                editarFoto = false;
                return true;
            }
            else
            {
                return false;
            }
        }
        void WFPromocion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                limpiarTodo();
            }
        }
        private bool buscarElementosExistentePorSucursal(string clave)
        {
            Result<decimal> res = iArticuloExistencia.buscarElementosExistenteAlmacenPorSucursal(clave, sucursal);
            if (res.isSuccess())
            {
                if (res.getResult() == 0)
                {
                    MessageBox.Show(Errores.SIN_EXISTENCIA_SUFICIENTE_CANTIDAD_ARTICULO.Replace(":articulo", clave), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }
        private bool checarExistenciaListaCompra()
        {
            for (int x = 0; lsCompra.Count > x; x++)
            {
                if (!buscarElementosExistentePorSucursal(dgvCompra.Rows[x].Cells[0].Value.ToString()))
                {
                    return false;
                }
            }
            return true;
        }
        private bool checarExistenciaListaRegalo()
        {
            for (int x = 0; lsRegalo.Count > x; x++)
            {
                if (!buscarElementosExistentePorSucursal(dgvRegalo.Rows[x].Cells[0].Value.ToString()))
                {
                    return false;
                }
            }
            return true;
        }
        private void tbNombreLeave(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbProveedor.Text))
            {
                if (String.IsNullOrWhiteSpace(tbClaveProveedor.Text))
                {
                    errorProvider1.SetError(tbClaveProveedor, Errores.NO_VACIO);
                    errorProvider1.SetError(tbProveedor, Errores.NO_VACIO);
                }
                else {
                    busquedaClave();
                }
            }
            else
            {
                errorProvider1.SetError(tbProveedor, "");
                busquedaNombre();
            }
        }
        private void tbNombreProveedor_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {

            if (e.KeyChar == '\r')
            {
                busquedaNombre();
            }
        }
        private void busquedaNombre()
        {
            if (!string.IsNullOrWhiteSpace(tbProveedor.Text))
            {
                Result<Proveedor> respuesta = iProveedorRepositorio.consultarPorNombre(tbProveedor.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Proveedor proveedor = respuesta.getResult();
                    idProveedor = proveedor.idProveedor;
                    tbClaveProveedor.Text = proveedor.clave;
                    tbProveedor.Text = proveedor.nombre;
                    errorProvider1.SetError(tbProveedor, "");
                    errorProvider1.SetError(tbClaveProveedor, "");
                    lsCompra.Clear();
                    dgvCompra.Rows.Clear();
                    tbClaveCompra.Text="";
                    tbProductoCompra.Text = "";
                    if (cbTipoPromocion.SelectedIndex == 4)
                    {
                        tbClaveCompra.Enabled = true;
                        tbProductoCompra.Enabled = true;
                    }
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        tbClaveProveedor.Text = "";
                        tbProveedor.Text = "";
                        MessageBox.Show(Errores.PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbProveedor.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void tbClaveLeave(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(tbClaveProveedor.Text))
            {
                if (String.IsNullOrWhiteSpace(tbProveedor.Text))
                {
                    errorProvider1.SetError(tbProveedor, Errores.NO_VACIO);
                    errorProvider1.SetError(tbClaveProveedor, Errores.NO_VACIO);
                }
                else
                {
                    busquedaNombre();
                }
            }
            else
            {
                errorProvider1.SetError(tbClaveProveedor, "");
                busquedaClave();
            }
        }
        private void busquedaClave()
        {
            if (!string.IsNullOrWhiteSpace(tbClaveProveedor.Text))
            {
                Result<Proveedor> respuesta = iProveedorRepositorio.consultarPorClave(tbClaveProveedor.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Proveedor proveedor = respuesta.getResult();
                    idProveedor = proveedor.idProveedor;
                    tbClaveProveedor.Text = proveedor.clave;
                    tbProveedor.Text = proveedor.nombre;
                    errorProvider1.SetError(tbProveedor, "");
                    errorProvider1.SetError(tbClaveProveedor, "");
                    lsCompra.Clear();
                    dgvCompra.Rows.Clear();
                    tbClaveCompra.Text = "";
                    tbProductoCompra.Text = "";
                    if (cbTipoPromocion.SelectedIndex == 4)
                    {
                        tbClaveCompra.Enabled = true;
                        tbProductoCompra.Enabled = true;
                    }
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        tbClaveProveedor.Text = "";
                        tbProveedor.Text = "";
                        MessageBox.Show(Errores.PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbClaveProveedor.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void tbNombreProveedor_keyPress(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string nombre = tbProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(),
                    EsquemaBusquedaAvanzada.Proveedores,
                    nombre);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorIDProveedor);
                busquedaAvanzada.ShowDialog();
            }
        }
        public void consultarPorIDProveedor(string id)
        {
            Result<Proveedor> resultP = iProveedorRepositorio.consultarPorId(Convert.ToInt32(id));
            if (resultP.isSuccess())
            {
                Proveedor proveedor = resultP.getResult();
                idProveedor = proveedor.idProveedor;
                tbClaveProveedor.Text = proveedor.clave;
                tbProveedor.Text = proveedor.nombre;
                errorProvider1.SetError(tbClaveProveedor, "");
                errorProvider1.SetError(tbProveedor, "");
                lsCompra.Clear();
                dgvCompra.Rows.Clear();
                tbClaveCompra.Text = "";
                tbProductoCompra.Text = "";
                    tbClaveCompra.Enabled = true;
                    tbProductoCompra.Enabled = true;
            }
            else
            {
                Error error = resultP.getError();
                if (error._message != "No se encontraron registros.")
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void tbClaveArticuloProveedor_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaClave();
            }
            if (e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }
        private void tbClaveArticuloProveedor_keyPress(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClaveProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Proveedores, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorIDProveedor); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }
        private void buscaProveedorPorId()
        {
            Result<Proveedor> res = iProveedor.consultarPorId(idProveedor);
            if (res.isSuccess())
            {
                Proveedor p = res.getResult();
                tbProveedor.Text = p.nombre;
                tbClaveProveedor.Text = p.clave;
                errorProvider1.SetError(tbProveedor, "");
                errorProvider1.SetError(tbClaveProveedor, "");
            }
        }
    }
}
