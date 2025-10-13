using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Negocio.Articulo;
using Repositorio.Articulo;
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

namespace WindowsForms.Articulo
{
    public partial class WFArticuloOferta : WindowsFormMonitoreable
    {
        IArticuloOfertaABC iArticuloOferta;
        IArticuloInfoGeneralABC iArticulo;
        IUnidadesDeMedida iUnidad;
        DataTable dt;
        int idArticulo;
        int idArticuloOferta;
        int prioridadMaxima; 
        bool editar;
        bool editarTipo;
        bool calculandoPrecioUtilidad = false;
        string relacion;
        Core.Modelos.Articulo  articulo;
        Core.Modelos.UnidadDeMedida unidadVenta;
        RNArticuloOferta rn;
        ArticuloOferta artOferta;
        List<ArticuloOferta> ofertasBanda = new List<ArticuloOferta>();
        List<ArticuloOferta> ofertasVolante = new List<ArticuloOferta>();
        List<ArticuloOferta> ofertasEspeciales = new List<ArticuloOferta>();
        String mensajeOfertaNoValida = "Oferta no válida.";
        public WFArticuloOferta(IArticuloOfertaABC iArticuloOferta, IArticuloInfoGeneralABC _iArticulo, IUnidadesDeMedida _iUnidadesDeMedida)
        {
            this.iArticulo = _iArticulo;
            this.iArticuloOferta = iArticuloOferta;
            this.iUnidad = _iUnidadesDeMedida;
            InitializeComponent();
        }
        public  void cargarDatos(int id)
        {
            cargarTipoOferta();
            proveedorErrores.SetError(cmbTipoOferta, "");
            idArticulo = id;
            cargarArticulo();
            tbPrioridad.Enabled = false;
            tbPorcentajeUtilidad.Enabled = false;
            cargarDgvOfertas();
            cargarListasOferta();
            //calculaPrioridadMaxima();
            tbFechaInicio.MinDate = Convert.ToDateTime(DateTime.Today);
            tbFechaFin.MinDate = Convert.ToDateTime(DateTime.Today);
            establecerHoraLimiteFin();
            establecerHoraLimiteInicio();
            proveedorErrores.SetError(cmbTipoOferta, "");

        }
        private void cargarTipoOferta() {
            Result<List<TipoOferta>> result = iArticuloOferta.consultarListaTipoOferta();
            if (result.isSuccess())
            {
                List<TipoOferta> lstTipoOferta = result.getResult();
                lstTipoOferta.Insert(0, new TipoOferta(0, "-- SELECCIONE --"));
                cmbTipoOferta.DataSource = lstTipoOferta;
                cmbTipoOferta.ValueMember = "idTipoOferta";
                cmbTipoOferta.DisplayMember = "descripcion";
                cmbTipoOferta.SelectedIndex = 0;
            }
            else
            {
                Error error = result.getError();
                if (error._message == Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show("No existen familias.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void cargarArticulo() {
            Result < Core.Modelos.Articulo > res = iArticulo.consultaPorId(idArticulo);
            if (res.isSuccess())
            {
                articulo = res.getResult();
                Result<UnidadDeMedida> unidadResp = iUnidad.consultarPorId(articulo.idUnidadVenta);
                if (unidadResp.isSuccess())
                {
                    Result<UnidadDeMedida> unidadRespC = iUnidad.consultarPorId(articulo.idUnidadCompra);
                    if (unidadRespC.isSuccess())
                    {
                        unidadVenta = unidadResp.getResult();
                        UnidadDeMedida unidadCompra = unidadRespC.getResult();
                        relacion = "Relación Compra/Venta = " + articulo.relacionCompra.ToString("0.##") + unidadCompra.descripcion + "/" + articulo.relacionVenta.ToString("0.##") + unidadVenta.descripcion;
                        lblRelacion.Text = relacion;
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else {
                MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cargarDgvOfertas()
        {
            Result<DataTable> result = iArticuloOferta.consultarPorIdArticulo(idArticulo);
            if (result.isSuccess())
            {
            dt = result.getResult();
                dgvOfertas.DataSource = dt;
                dgvOfertas.Columns["id_articulo_oferta"].FillWeight = 1;
                dgvOfertas.Columns["No"].FillWeight = 1;
                dgvOfertas.Columns["% MU"].FillWeight = 2;
                dgvOfertas.Columns["PVenta"].FillWeight = 2;  
                dgvOfertas.Columns["Cant Min"].FillWeight = 2;
                dgvOfertas.Columns["Cant Max"].FillWeight = 2;
                dgvOfertas.Columns["Utilidad"].FillWeight = 2;
                dgvOfertas.Columns["Fecha Inicial"].FillWeight = 3;
                dgvOfertas.Columns["Fecha Final"].FillWeight = 3;
                dgvOfertas.Columns["Oferta Tipo"].FillWeight = 2;
                dgvOfertas.Columns["id_Oferta_Tipo"].FillWeight = 1;
               
                dgvOfertas.Columns["id_articulo_oferta"].Visible = false;
                dgvOfertas.Columns["id_articulo"].Visible = false;
                dgvOfertas.Columns["fecha_inicio"].Visible = false;
                dgvOfertas.Columns["fecha_termino"].Visible = false;
                dgvOfertas.Columns["fecha_modificacion"].Visible = false;
                dgvOfertas.Columns["fecha_alta"].Visible = false;
                dgvOfertas.Columns["activo"].Visible = false;
                dgvOfertas.Columns["id_Oferta_Tipo"].Visible = false;
                dgvOfertas.ReadOnly = false;
                foreach (DataColumn c in dt.Columns)
                {
                    c.ReadOnly = false;
                }
                foreach (DataRow r in dt.Rows)
                {
                    //r["PVenta"] = Math.Truncate(RNArticuloOferta.sumarImpuestoAPrecio(Convert.ToDecimal(r["PVenta"].ToString()), articulo)*100)/100;
                    r["PVenta"] = Math.Round(RNArticuloOferta.sumarImpuestoAPrecio(Convert.ToDecimal(r["PVenta"].ToString()), articulo), 2);
                }
                if (chkCantidadUnidadCompra.Checked)
                {
                    decimal pVenta, cantidadMin, cantidadMax;

                    foreach (DataRow r in dt.Rows)
                    {
                        pVenta        = Convert.ToDecimal(r["PVenta"]);
                        cantidadMin   = Convert.ToDecimal(r["Cant Min"]);
                        cantidadMax   = Convert.ToDecimal(r["Cant Max"]);
                        r["Cant Min"] = cantidadMin / articulo.relacionVenta;
                        r["Cant Max"] = cantidadMax / articulo.relacionVenta;
                        r["PVenta"]   = pVenta * articulo.relacionVenta;
                    }
                }
                
                dgvOfertas.ReadOnly = true;
            }
        }
        private void cargarListasOferta() {
            ofertasBanda.Clear();
            ofertasEspeciales.Clear();
            ofertasVolante.Clear();
            Result<List<ArticuloOferta>> result = iArticuloOferta.consultarListaPorIdArticulo(idArticulo);
            if (result.isSuccess())
            {
                List<ArticuloOferta> lAux = result.getResult();
                foreach (ArticuloOferta ao in lAux){
                    if(ao.tipo==1){
                        ofertasBanda.Add(ao);
                    }
                    else if(ao.tipo==2){
                        ofertasVolante.Add(ao);
                    }
                    else{
                        ofertasEspeciales.Add(ao);
                    }
                }
            }
            else
            {
                Error error = result.getError();
                if (error._message != "No se encontraron registros.")
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void quitarOferta()
        {
            int id;
            string mensaje = "¿Seguro que deseas eliminar la oferta número :numero?";
            if (editar)
            {
                id = idArticuloOferta;
                mensaje = mensaje.Replace(":numero", tbPrioridad.Text);
            }
            else
            {
                id = Convert.ToInt32(dgvOfertas.CurrentRow.Cells[0].Value.ToString());
                string prioridad = dgvOfertas.CurrentRow.Cells[2].Value.ToString();
                mensaje = mensaje.Replace(":numero", prioridad);
            }

            
            DialogResult dRes = MessageBox.Show(mensaje, "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes) {
                Result<bool> result = iArticuloOferta.eliminar(id);
                if (result.isSuccess())
                {
                    dgvOfertas.ClearSelection();
                    cambiarPrioridades();
                    cargarDgvOfertas();
                    limpiarCampos();
                    cargarListasOferta();
                    //calculaPrioridadMaxima();
                    tbPrioridad.Text = "";
                    cmbTipoOferta.SelectedIndex = 0;
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != "No se encontraron registros.")
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void cambiarPrioridades()
        {
            Result<List<ArticuloOferta>> result = iArticuloOferta.consultarListaPorIdArticulo(idArticulo);
            List<ArticuloOferta> ofertas;

            if (result.isSuccess())
            {
                ofertas = RNArticuloOferta.organizarPrioridades(result.getResult());
                foreach (ArticuloOferta ao in ofertas)
                {
                    iArticuloOferta.actualizarPrioridad(ao);
                }
            }
            else
            {
            }
        }
        private void calculaPrioridadMaxima()
        {
            Result<int> result = iArticuloOferta.consultaOrdenMaxima(idArticulo, Convert.ToInt32(cmbTipoOferta.SelectedValue));
            prioridadMaxima = result.getResult();
            tbPrioridad.Text = prioridadMaxima.ToString();
        }
        private void agregarOferta()
        {            
            if (camposValidos()) 
            {
                int noOrden = Convert.ToInt32(tbPrioridad.Text);
                Decimal margenUtilidad = Convert.ToDecimal(tbMargenUtilidad.Text);
                Decimal precioVenta = Convert.ToDecimal(tbPrecioVenta.Text);
                Decimal cantidadMin = Convert.ToDecimal(tbCantidadMin.Text);
                Decimal cantidadMax = Convert.ToDecimal(tbCantidadMax.Text);
                if (chkCantidadUnidadCompra.Checked) {
                    precioVenta /= articulo.relacionVenta;
                    cantidadMin /= articulo.relacionVenta;
                    cantidadMax /= articulo.relacionVenta;
                }
                precioVenta = RNArticuloOferta.quitarImpuestoAPrecio(precioVenta, articulo);
                Decimal porcentajeUtilidad = Convert.ToDecimal(tbPorcentajeUtilidad.Text);
                DateTime fechaIni = DateTime.ParseExact(tbFechaInicio.Text + " " + tbHoraInicio.Text, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text + " " + tbHoraFin.Text, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                artOferta = new ArticuloOferta(noOrden, margenUtilidad, precioVenta, cantidadMin, cantidadMax, porcentajeUtilidad, fechaIni, fechaFin, Convert.ToInt32(cmbTipoOferta.SelectedValue));
                if (editar)
                {
                    rn = new RNArticuloOferta(artOferta);
                    bool res = false;
                    if (Convert.ToInt32(cmbTipoOferta.SelectedValue) == 1)
                    {
                        if (rn.validarMax0EnEdicion(ofertasBanda, artOferta.cantidadMaxima))
                        {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasBanda.Count + 1)
                            {
                                res = rn.validarOfertaLista(ofertasBanda, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text), editar);
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasBanda, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else {
                            mensajeOfertaNoValida = "No puedes agregar cantidad máxima en 0, debes eliminar las ofertas de menor prioridad para continuar.";
                        }
                    }
                    else if (Convert.ToInt32(cmbTipoOferta.SelectedValue) == 2)
                    {
                        if (rn.validarMax0EnEdicion(ofertasVolante, artOferta.cantidadMaxima))
                        {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasVolante.Count + 1)
                            {
                                res = rn.validarOfertaLista(ofertasVolante, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text), editar);
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasVolante, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else
                        {
                            mensajeOfertaNoValida = "No puedes agregar cantidad máxima en 0, debes eliminar las ofertas de menor prioridad para continuar.";
                        }
                    }
                    else {
                        if (rn.validarMax0EnEdicion(ofertasEspeciales, artOferta.cantidadMaxima))
                        {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasEspeciales.Count + 1)
                            {
                                res = rn.validarOfertaLista(ofertasEspeciales, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text), editar);
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasEspeciales, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else
                        {
                            mensajeOfertaNoValida = "No puedes agregar cantidad máxima en 0, debes eliminar las ofertas de menor prioridad para continuar.";
                        }
                    }
                    //bool res = rn.validarOferta(dt);
                    if (res)
                    {
                        ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.articuloOferta, EsquemaPermisos.edicion, "Autorización para Modificar Oferta");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                        control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionActualizar);
                        control.verificaAutorizacion();
                    }
                    else
                    {
                        MessageBox.Show(mensajeOfertaNoValida, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                else {
                    rn = new RNArticuloOferta(artOferta);
                    bool res= false;
                    if (Convert.ToInt32(cmbTipoOferta.SelectedValue) == 1)
                    {
                        if (rn.validarMax0Lista(ofertasBanda, artOferta.cantidadMaxima))
                        {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasBanda.Count + 1)
                            {
                                res = rn.comparaAUltimoLista(ofertasBanda, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasBanda, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else {
                            mensajeOfertaNoValida = "Ya existe una oferta con cantidad máxima en 0, para agregar más debes borrar o editar dicha oferta.";
                        }
                    }
                    else if (Convert.ToInt32(cmbTipoOferta.SelectedValue) == 2)
                    {
                        if (rn.validarMax0Lista(ofertasVolante, artOferta.cantidadMaxima)) {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasVolante.Count + 1)
                            {
                                res = rn.comparaAUltimoLista(ofertasVolante, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasVolante, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else
                        {
                            mensajeOfertaNoValida = "Ya existe una oferta con cantidad máxima en 0, para agregar más debes borrar o editar dicha oferta.";
                        }
                    }
                    else {
                        if (rn.validarMax0Lista(ofertasEspeciales,artOferta.cantidadMaxima)) {
                            if (Convert.ToInt32(tbPrioridad.Text) == ofertasEspeciales.Count + 1)
                            {
                                res = rn.comparaAUltimoLista(ofertasEspeciales, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                            else
                            {
                                res = rn.validarOfertaListaMedio(ofertasEspeciales, Convert.ToInt32(cmbTipoOferta.SelectedValue), Convert.ToInt32(tbPrioridad.Text));
                            }
                        }
                        else
                        {
                            mensajeOfertaNoValida = "Ya existe una oferta con cantidad máxima en 0, para agregar más debes borrar o editar dicha oferta.";
                        }
                    }
                    
                    //bool res = rn.comparaAUltimo(dt);
                    if (res)
                    {
                        ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.articuloOferta, EsquemaPermisos.alta, "Autorización para Alta de Ofertas");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                        control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                        control.verificaAutorizacion();
                    }
                    else
                    {
                        MessageBox.Show(mensajeOfertaNoValida, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }

            }
        }
        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                Result<int> result = iArticuloOferta.guardar(artOferta, idArticulo);
                if (result.isSuccess())
                {
                    idArticuloOferta = result.getResult();
                    tbFechaInicio.MinDate = Convert.ToDateTime(DateTime.Today);
                    limpiarCampos();
                    cargarDgvOfertas();
                    cargarListasOferta();
                    //calculaPrioridadMaxima();
                    tbPrioridad.Text = "";
                    MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void realizarAccionActualizar(bool autorizado)
        {
            Result<int> result = iArticuloOferta.actualizar(artOferta, idArticuloOferta);
            if (result.isSuccess())
            {
                limpiarCampos();
                cmbTipoOferta.SelectedIndex = 0;
                cargarDgvOfertas();
                calculaPrioridadMaxima();
                MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void limpiarCampos()
        {
            try
            {
                
                tbMargenUtilidad.Text     = "";
                tbPorcentajeUtilidad.Text = "";
                tbPrecioVenta.Text        = "";
                tbCantidadMin.Text        = "";
                tbCantidadMax.Text        = "";

                try
                {
                    DateTime hoy = DateTime.Today;
                    string hoyString = hoy.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //string hoyString = hoy.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

                    if (tbFechaInicio.MaxDate < hoy)
                    {
                        tbFechaInicio.MaxDate = hoy;
                        tbFechaInicio.MinDate = hoy;
                    }
                    else
                    {
                        tbFechaInicio.MinDate = hoy;
                        tbFechaInicio.MaxDate = hoy;
                    }

                    if (tbFechaFin.MaxDate < hoy)
                    {
                        tbFechaFin.MinDate = hoy;
                    }
                    else
                    {
                        tbFechaFin.MinDate = hoy;
                    }

                    tbFechaInicio.Text = hoyString;
                    tbFechaFin.Text = hoyString;
                    hoy = DateTime.Now;
                    hoyString = hoy.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime c = DateTime.ParseExact(hoyString, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);

                    if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
                    {
                        if (Convert.ToDateTime(c) <= tbHoraInicio.MaxDate)
                            tbHoraInicio.MinDate = Convert.ToDateTime(c);
                        else
                        {
                            tbHoraInicio.MaxDate = Convert.ToDateTime(c);
                            tbHoraInicio.MinDate = Convert.ToDateTime(c);
                        }
                        if (Convert.ToDateTime(c) <= tbHoraFin.MaxDate)
                            tbHoraFin.MinDate = Convert.ToDateTime(c);
                    }
                    else
                    {
                        establecerHoraLimiteDefault();
                    }

                    tbHoraInicio.Text = hoyString;
                    tbHoraFin.Text = hoyString;

                }
                catch (Exception)
                {
                    DateTime hoy = DateTime.Today;
                    //string hoyString = hoy.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    string hoyString = hoy.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

                    if (tbFechaInicio.MaxDate < hoy)
                    {
                        tbFechaInicio.MaxDate = hoy;
                        tbFechaInicio.MinDate = hoy;
                    }
                    else
                    {
                        tbFechaInicio.MinDate = hoy;
                        tbFechaInicio.MaxDate = hoy;
                    }

                    if (tbFechaFin.MaxDate < hoy)
                    {
                        tbFechaFin.MinDate = hoy;
                    }
                    else
                    {
                        tbFechaFin.MinDate = hoy;
                    }

                    tbFechaInicio.Text = hoyString;
                    tbFechaFin.Text = hoyString;
                    hoy = DateTime.Now;
                    hoyString = hoy.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime c = DateTime.ParseExact(hoyString, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);

                    if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
                    {
                        if (Convert.ToDateTime(c) <= tbHoraInicio.MaxDate)
                            tbHoraInicio.MinDate = Convert.ToDateTime(c);
                        else
                        {
                            tbHoraInicio.MaxDate = Convert.ToDateTime(c);
                            tbHoraInicio.MinDate = Convert.ToDateTime(c);
                        }
                        if (Convert.ToDateTime(c) <= tbHoraFin.MaxDate)
                            tbHoraFin.MinDate = Convert.ToDateTime(c);
                    }
                    else
                    {
                        establecerHoraLimiteDefault();
                    }

                    tbHoraInicio.Text = hoyString;
                    tbHoraFin.Text = hoyString;
                }

                if(cmbTipoOferta.SelectedValue != null)
                {
                    cmbTipoOferta.SelectedIndex = 0;
                }

                proveedorErrores.SetError(cmbTipoOferta, "");
                proveedorErrores.SetError(tbMargenUtilidad, "");
                proveedorErrores.SetError(tbPorcentajeUtilidad, "");
                proveedorErrores.SetError(tbPrecioVenta, "");
                proveedorErrores.SetError(tbCantidadMin, "");
                proveedorErrores.SetError(tbCantidadMax, "");
                proveedorErrores.SetError(tbFechaInicio, "");
                proveedorErrores.SetError(tbFechaInicio, "");
                proveedorErrores.SetError(cmbTipoOferta, "");

                editar = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error De Proceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregarOferta();
        }
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            quitarOferta();
        }
        private void validarCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (tb.Text.Length == 0)
                    proveedorErrores.SetError(tb, Errores.NO_VACIO);
                else
                {
                    proveedorErrores.SetError(tb, "");
                    if (tb.Name.Equals("tbMargenUtilidad") && !calculandoPrecioUtilidad)
                    {
                        if (tbMargenUtilidad.Text == "-" || tbMargenUtilidad.Text == ".")
                            return;
                        if (!Validador.esNumericoYNegativo(tb.Text))
                        {
                            proveedorErrores.SetError(tbMargenUtilidad, Errores.NO_NUMERICO);
                            return;
                        }
                        calculandoPrecioUtilidad = true;
                        tbPrecioVenta.Text = RNArticuloOferta.calculaPrecio(Convert.ToDecimal(tb.Text), articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta).ToString();
                        tbPorcentajeUtilidad.Text = RNArticuloOferta.calculaMontoUtilidad(Convert.ToDecimal(tbPrecioVenta.Text), articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta).ToString();
                    }
                    if (tb.Name.Equals("tbPrecioVenta") && !calculandoPrecioUtilidad)
                    {
                        if (tbPrecioVenta.Text == "-" || tbPrecioVenta.Text == ".")
                            return;
                        if (!Validador.esNumerico(tb.Text))
                        {
                            proveedorErrores.SetError(tbPrecioVenta, Errores.NO_NUMERICO);
                            return;
                        }
                        calculandoPrecioUtilidad = true;
                        Decimal precioVenta = Convert.ToDecimal(tb.Text);
                        precioVenta = RNArticuloOferta.quitarImpuestoAPrecio(precioVenta, articulo);
                        tbMargenUtilidad.Text = RNArticuloOferta.calculaMargenUtilidad(precioVenta, articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta).ToString();
                        tbPorcentajeUtilidad.Text = RNArticuloOferta.calculaMontoUtilidad(precioVenta, articulo.costoUltimo * articulo.relacionCompra / articulo.relacionVenta).ToString();
                    }

                    if (calculandoPrecioUtilidad)
                    {
                        calculandoPrecioUtilidad = false;
                    }
                }
            }
        }
        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";

            // Validando Margen de Utilidad
            if (String.IsNullOrEmpty(tbMargenUtilidad.Text.Trim()))
            {
                proveedorErrores.SetError(tbMargenUtilidad, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Margen Utilidad") + "\n";
                valido = false;
            }
            else if (!Validador.esDecimal(tbMargenUtilidad.Text, false, 0, 0))
            {
                proveedorErrores.SetError(tbMargenUtilidad, Errores.PORCENTAJE_0_A_100);
                mensaje = mensaje + Errores.PORCENTAJE_0_A_100.Replace(":campo", "Margen Utilidad") + "\n";
                valido = false;
            }

            // Validando Precio
            if (String.IsNullOrEmpty(tbPrecioVenta.Text.Trim()))
            {
                proveedorErrores.SetError(tbPrecioVenta, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Precio Venta") + "\n";
                valido = false;
            }
            else 
            {
                decimal precio = 0;
                if (decimal.TryParse(tbPrecioVenta.Text, out precio))
                {
                    if (precio < 0)
                    {
                        proveedorErrores.SetError(tbPrecioVenta, Errores.NO_DECIMAL_POSITIVO);
                        mensaje = mensaje + Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Precio Venta") + "\n";
                        valido = false;
                    }
                }
                else
                {
                    proveedorErrores.SetError(tbPrecioVenta, Errores.NO_DECIMAL_POSITIVO);
                    mensaje = mensaje + Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Precio Venta") + "\n";
                    valido = false;
                }
                //bool esEntero = Validador.esEntero(tbPrecioVenta.Text, true, 0, 1000000);
                //bool esDecimal = Validador.esDecimal(tbPrecioVenta.Text, true, 0, 1000000);
                //Decimal decimalPart = -1;
                //if (esDecimal)
                //{
                //    Decimal num = Convert.ToDecimal(tbPrecioVenta.Text);
                //    decimalPart = num % Convert.ToDecimal(1.0);
                //}

                //if (!esEntero)
                //{
                //    if ((esDecimal && decimalPart != 0))
                //    {
                //        proveedorErrores.SetError(tbCantidadMin, Errores.UNIDAD_NO_PESABLE_DECIMAL);
                //        mensaje = mensaje + Errores.UNIDAD_NO_PESABLE_DECIMAL.Replace(":campo", "Precio Venta") + "\n";
                //        valido = false;
                //    }
                //}
            }

            // Validando Cantidad Minima
            if (String.IsNullOrEmpty(tbCantidadMin.Text.Trim()))
            {
                proveedorErrores.SetError(tbCantidadMin, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad Mínima") + "\n";
                valido = false;
            }
            else if (unidadVenta.pesable)
            {
                decimal cmin;
                string cminString;
                if (chkCantidadUnidadCompra.Checked)
                {
                    if (Decimal.TryParse(tbCantidadMin.Text, out cmin))
                    {
                        cminString = (cmin * articulo.relacionVenta).ToString("0.##");
                    }
                    else
                    {
                        cminString = tbCantidadMin.Text;
                    }
                }
                else {
                    cminString = tbCantidadMin.Text;
                }
                
                if (!Validador.esDecimalPositivo(cminString, true, 0, 1000000))
                {
                    proveedorErrores.SetError(tbCantidadMin, Errores.CANTIDAD_INVALIDA_EXPLICITO);
                    mensaje = mensaje + Errores.CANTIDAD_INVALIDA_EXPLICITO.Replace(":campo", "Cantidad Mínima") + "\n";
                    valido = false;
                }
            }
            else if (!unidadVenta.pesable)
            {
                decimal cmin;
                string cminString;
                if (chkCantidadUnidadCompra.Checked)
                {
                    if (Decimal.TryParse(tbCantidadMin.Text, out cmin))
                    {
                        cminString = (cmin * articulo.relacionVenta).ToString("0.##");
                    }
                    else
                    {
                        cminString = tbCantidadMin.Text;
                    }
                }
                else
                {
                    cminString = tbCantidadMin.Text;
                }

                bool esEntero = Validador.esEnteroPositivo(cminString);
                bool esDecimal = Validador.esDecimalPositivo(cminString, true, 0, 1000000);
                Decimal decimalPart = -1;
                if (esDecimal)
                {
                    Decimal num = Convert.ToDecimal(cminString);
                    decimalPart = num % Convert.ToDecimal(1.0);
                }
                    
                if (!esEntero)
                {
                    if ((esDecimal && decimalPart != 0))
                    {
                        proveedorErrores.SetError(tbCantidadMin, Errores.UNIDAD_NO_PESABLE_DECIMAL);
                        mensaje = mensaje + Errores.UNIDAD_NO_PESABLE_DECIMAL.Replace(":campo", "Cantidad Mínima") + "\n";
                        valido = false;
                    }
                }
            }

            // Validando Cantidad Maxima
            if (String.IsNullOrEmpty(tbCantidadMax.Text.Trim()))
            {
                proveedorErrores.SetError(tbCantidadMax, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad Máxima") + "\n";
                valido = false;
            }
            else if (unidadVenta.pesable)
            {
                decimal cmax;
                string cmaxString;
                if (chkCantidadUnidadCompra.Checked)
                {
                    if (Decimal.TryParse(tbCantidadMin.Text, out cmax))
                    {
                        cmaxString = (cmax * articulo.relacionVenta).ToString("0.##");
                    }
                    else
                    {
                        cmaxString = tbCantidadMin.Text;
                    }
                }
                else
                {
                    cmaxString = tbCantidadMin.Text;
                }
                if (!Validador.esDecimalPositivo(cmaxString, true, 0, 1000000))
                {
                    proveedorErrores.SetError(tbCantidadMax, Errores.CANTIDAD_INVALIDA_EXPLICITO);
                    mensaje = mensaje + Errores.CANTIDAD_INVALIDA_EXPLICITO.Replace(":campo", "Cantidad Máxima") + "\n";
                    valido = false;
                }
            }
            else if (!unidadVenta.pesable)
            {
                decimal cmax;
                string cmaxString;
                if (chkCantidadUnidadCompra.Checked)
                {
                    if (Decimal.TryParse(tbCantidadMin.Text, out cmax))
                    {
                        cmaxString = (cmax * articulo.relacionVenta).ToString("0.##");
                    }
                    else
                    {
                        cmaxString = tbCantidadMin.Text;
                    }
                }
                else
                {
                    cmaxString = tbCantidadMin.Text;
                }
                bool esEntero = Validador.esEntero(cmaxString, true, 0, 1000000);
                bool esDecimal = Validador.esDecimal(cmaxString, true, 0, 1000000);
                Decimal decimalPart = -1;
                if (esDecimal)
                {
                    Decimal num = Convert.ToDecimal(cmaxString);
                    decimalPart = num % Convert.ToDecimal(1.0);
                }

                if (!esEntero)
                {
                    if ((esDecimal && decimalPart != 0))
                    {
                        proveedorErrores.SetError(tbCantidadMax, Errores.UNIDAD_NO_PESABLE_DECIMAL);
                        mensaje = mensaje + Errores.UNIDAD_NO_PESABLE_DECIMAL.Replace(":campo", "Cantidad Máxima") + "\n";
                        valido = false;
                    }
                }
            }

            // Validando Porcentaje Utilidad
            if (String.IsNullOrEmpty(tbPorcentajeUtilidad.Text.Trim()))
            {
                proveedorErrores.SetError(tbPorcentajeUtilidad, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Porcentaje Utilidad") + "\n";
                valido = false;
            }

            // Validando Fecha Inico
            if (String.IsNullOrEmpty(tbFechaInicio.Text.Trim()))
            {
                proveedorErrores.SetError(tbFechaInicio, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Fecha Inicio") + "\n";
                valido = false;
            }

            // Validando Fecha Fin
            if (String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                proveedorErrores.SetError(tbFechaFin, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Fecha Fin") + "\n";
                valido = false;
            }
            // Validando Fecha actual
            if (!String.IsNullOrEmpty(tbFechaInicio.Text.Trim()) && !String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                String sIni = tbFechaInicio.Text + " " + tbHoraInicio.Text;
                String sFin = tbFechaFin.Text + " " + tbHoraFin.Text;
                DateTime fIni = DateTime.ParseExact(sIni, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fFin = DateTime.ParseExact(sFin, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);                           
                Int32 dif = DateTime.Compare(fIni, fFin);
                if(dif >= 0)               
                {
                    mensaje = mensaje + "Fecha fin debe ser mayor a la fecha inicial" + "\n";
                    valido = false;
                }
            }
            if (cmbTipoOferta.SelectedIndex == 0)
            {
                mensaje += Errores.ELEGIR_OPCION_CAMPO.Replace(":campo", "Tipo Oferta") + "\n";
                proveedorErrores.SetError(cmbTipoOferta, Errores.ELEGIR_OPCION);
                valido = false;
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        void tbMargenUtilidad_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else if (tbMargenUtilidad.Text + e.KeyChar == "-")
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[/-]{0,1}[0-9]{1,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }
        void tbPrecioVenta_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
                Regex Val = new Regex(@"^([0-9]{1,8})?([.][0-9]{0,4})?$");
                if (Val.IsMatch(texto))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }
        void tbCantidadCambioPrecio_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
        }
        private void tbCantidadMax_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$");
                if (Val.IsMatch(tbCantidadMax.Text + e.KeyChar))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }
        private void tbPorcentajeUtilidad_KeyPress1(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$"); 
                if (Val.IsMatch(tbPorcentajeUtilidad.Text + e.KeyChar))
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }
        private void dgvOfertas_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                //aqui
                establecerHoraLimiteDefault();
                idArticuloOferta = Convert.ToInt32(dgvOfertas.Rows[e.RowIndex].Cells[0].Value.ToString());
                tbMargenUtilidad.Text = dgvOfertas.Rows[e.RowIndex].Cells[4].Value.ToString();
                tbPrecioVenta.Text = dgvOfertas.Rows[e.RowIndex].Cells[3].Value.ToString();
                tbCantidadMin.Text = dgvOfertas.Rows[e.RowIndex].Cells[5].Value.ToString();
                tbCantidadMax.Text = dgvOfertas.Rows[e.RowIndex].Cells[6].Value.ToString();
                cmbTipoOferta.SelectedValue = Convert.ToInt32(dgvOfertas.Rows[e.RowIndex].Cells[16].Value);
                DateTime fi = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[8].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                string fechaInicioString =fi.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fimax = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[9].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                string fechaFinString = fimax.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                if (tbFechaInicio.MinDate < fimax)
                {
                    tbFechaInicio.MaxDate = DateTime.ParseExact(fechaFinString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    tbFechaInicio.MinDate = DateTime.ParseExact(fechaInicioString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }
                else {
                    
                    tbFechaInicio.MinDate = DateTime.ParseExact(fechaInicioString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    tbFechaInicio.MaxDate = DateTime.ParseExact(fechaFinString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }
                
                string sfi = fi.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                tbFechaInicio.Text =sfi;
                DateTime ff = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[9].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                tbFechaFin.MinDate = DateTime.ParseExact(fechaInicioString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                string sff = ff.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                tbFechaFin.Text = sff;
                DateTime hfi = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[8].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                string shfi = hfi.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                tbHoraInicio.Text = shfi;
                DateTime hff = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[9].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                string shff = hff.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                tbHoraFin.Text = shff;
                editar = true;
                cmbTipoOferta.SelectedValue = Convert.ToInt32(dgvOfertas.Rows[e.RowIndex].Cells[16].Value);
                tbPrioridad.Text = dgvOfertas.Rows[e.RowIndex].Cells[2].Value.ToString();
                tbPorcentajeUtilidad.Text = dgvOfertas.Rows[e.RowIndex].Cells[7].Value.ToString();
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            //calculaPrioridadMaxima();
            tbPrioridad.Text = "";
            limpiarCampos();
            cmbTipoOferta.SelectedIndex = 0;
        }
        private void tbFechaInicio_ValueChanged(object sender, EventArgs e)
        {
            string s = tbFechaInicio.Text;
            DateTime c = DateTime.ParseExact(s, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            tbFechaFin.MinDate= Convert.ToDateTime(c);
            if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
            {
                establecerHoraLimiteFin();
                establecerHoraLimiteInicio();
            }
            else {
                establecerHoraLimiteDefault();
            }
        }
        private void tbFechaFin_ValueChanged(object sender, EventArgs e)
        {
            string s = tbFechaFin.Text;
            DateTime c = DateTime.ParseExact(s, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            tbFechaInicio.MaxDate = Convert.ToDateTime(c);
            if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
            {
                establecerHoraLimiteFin();
                establecerHoraLimiteInicio();
            }
            else {
                establecerHoraLimiteDefault();
            }
        }
        private void tbHoraInicio_ValueChanged(object sender, EventArgs e)
        {
            establecerHoraLimiteInicio();
        }
        private void tbHoraFin_ValueChanged(object sender, EventArgs e)
        {
            establecerHoraLimiteDefault();
        }
        private void establecerHoraLimiteFin() {
            string s = tbHoraFin.Text;
            DateTime c = DateTime.ParseExact(s, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
            {
                tbHoraInicio.MinDate = Convert.ToDateTime(c);
            }
            else {
                establecerHoraLimiteDefault();
            }
        }
        private void establecerHoraLimiteInicio() {
            string s = tbHoraInicio.Text;
            DateTime c = DateTime.ParseExact(s, "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            if (tbFechaInicio.Text.Equals(tbFechaFin.Text))
            {
                tbHoraFin.MinDate = Convert.ToDateTime(c);
            }
            else {
                establecerHoraLimiteDefault();
            }
        }
        private void establecerHoraLimiteDefault() { 
                tbHoraFin.MinDate = DateTime.ParseExact("00:00", "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                tbHoraInicio.MinDate = DateTime.ParseExact("00:00", "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                tbHoraFin.MaxDate = DateTime.ParseExact("23:59", "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                tbHoraInicio.MaxDate = DateTime.ParseExact("23:59", "HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        }

        private void WFArticuloOferta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.R)
            {
                btnLimpiar_Click(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                if (btnAgregar.Enabled)
                {
                    btnAgregar_Click(sender, e);
                }
            }
            else if (e.Control && e.KeyCode == Keys.E)
            {
                if (btnQuitar.Enabled)
                {
                    btnQuitar_Click(sender, e);
                }
            }
        }

        private void dgvOfertas_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            int noOrden = Convert.ToInt32(dgvOfertas.Rows[e.RowIndex].Cells[2].Value);
            Decimal margenUtilidad = Convert.ToDecimal(dgvOfertas.Rows[e.RowIndex].Cells[3].Value);
            Decimal precioVenta = Convert.ToDecimal(dgvOfertas.Rows[e.RowIndex].Cells[4].Value);
            Decimal cantidadMin = Convert.ToDecimal(dgvOfertas.Rows[e.RowIndex].Cells[5].Value);
            Decimal cantidadMax = Convert.ToDecimal(dgvOfertas.Rows[e.RowIndex].Cells[6].Value);
            Decimal porcentajeUtilidad = Convert.ToDecimal(dgvOfertas.Rows[e.RowIndex].Cells[7].Value);
            int tipo = Convert.ToInt32(dgvOfertas.Rows[e.RowIndex].Cells[16].Value);
            DateTime fechaIni = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[8].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            DateTime fechaFin = DateTime.ParseExact(dgvOfertas.Rows[e.RowIndex].Cells[9].Value.ToString(), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            artOferta = new ArticuloOferta(noOrden, margenUtilidad, precioVenta, cantidadMin, cantidadMax, porcentajeUtilidad, fechaIni, fechaFin, tipo);
            rn = new RNArticuloOferta(artOferta);
            bool valida = rn.validarOferta(dt);
            if (!valida)
            {
                dgvOfertas.Rows[e.RowIndex].Cells[1].Style.BackColor = Color.FromArgb(234, 85, 61);
                dgvOfertas.Rows[e.RowIndex].Cells[1].Style.ForeColor = System.Drawing.Color.White;
            }
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        private void controlLeave(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cmb = (ComboBox)sender;

                if (cmb.SelectedIndex == 0)
                {
                    proveedorErrores.SetError(cmb, Errores.ELEGIR_OPCION);
                }
                else
                {
                    proveedorErrores.SetError(cmb, "");
                }
            }
        }

        private void btnAgregarBanda_Click(object sender, EventArgs e)
        {
            WFOfertaBandaVolante bandaVolante = new WFOfertaBandaVolante(new DAOArticuloPrecio(), 1, idArticulo, iArticuloOferta, articulo, rn, relacion);
            bandaVolante.actualizarGrid += new WFOfertaBandaVolante.delegadoVacio(actualizarGrid1);
            bandaVolante.StartPosition = FormStartPosition.CenterScreen;
            bandaVolante.ShowDialog();
        }

        private void btnAgregarVol_Click(object sender, EventArgs e)
        {
            WFOfertaBandaVolante bandaVolante = new WFOfertaBandaVolante(new DAOArticuloPrecio(), 2, idArticulo, iArticuloOferta, articulo, rn, relacion);
            bandaVolante.actualizarGrid += new WFOfertaBandaVolante.delegadoVacio(actualizarGrid1);
            bandaVolante.StartPosition = FormStartPosition.CenterScreen;
            bandaVolante.ShowDialog();
        }
        private void actualizarGrid1()
        {
            cargarDgvOfertas();
            cargarListasOferta();
            //calculaPrioridadMaxima();
            tbPrioridad.Text = "";
        }

        private void cmbTipoOferta_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            editar = false;
            if (Convert.ToInt32(cmbTipoOferta.SelectedIndex) != 0)
            {
                proveedorErrores.SetError(cmbTipoOferta, "");
                calculaPrioridadMaxima();
                //limpiarCampos();
            }
            else {
                proveedorErrores.SetError(cmbTipoOferta, Errores.ELEGIR_OPCION);
                tbPrioridad.Text = "";
            }
        }

        private void chkCantidadesUnidadCompraChanged(object sender, EventArgs e)
        {
            cargarDgvOfertas();
        }
    }
}
