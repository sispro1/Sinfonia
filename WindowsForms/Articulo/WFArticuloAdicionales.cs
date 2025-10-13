using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Interfaces.Repositorio;
using Core.Modelos;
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
    public partial class WFArticuloAdicionales : WindowsFormMonitoreable
    {
        IArticuloAdicionalesABC iAdicionales;
        IArticuloSucursalMayoreoABC iMayoreo;
        ISucursal iSucursal;
        int idArticulo;
        List<Sucursal> sucursales = new List<Sucursal>();
        ArticuloAdicionales artAdicional;
        Dictionary<String,bool> errors = new Dictionary<string,bool>();
        bool editar = false;
        int idMayoreo = 0;
        public Decimal utilidadMinima;
        public WFArticuloAdicionales(IArticuloAdicionalesABC iAdicionales, IArticuloSucursalMayoreoABC iMayoreo, ISucursal iSucursal)
        {
            InitializeComponent();
            this.iAdicionales = iAdicionales;
            this.iMayoreo = iMayoreo;
            this.iSucursal = iSucursal;
        }

        private void WFArticuloAdicionales_Load(object sender, EventArgs e)
        {
            fldMargen.Leave += new EventHandler(validarPorcentaje);
            fldUtilidad.Leave += new EventHandler(validarPorcentaje);
            fldSAncho.Leave += new EventHandler(validarCantidad);
            fldSAlto.Leave += new EventHandler(validarCantidad);
            fldSLargo.Leave += new EventHandler(validarCantidad);
            fldSPeso.Leave += new EventHandler(validarCantidad);
            fldMAncho.Leave += new EventHandler(validarCantidad);
            fldMAlto.Leave += new EventHandler(validarCantidad);
            fldMLargo.Leave += new EventHandler(validarCantidad);
            fldMPeso.Leave += new EventHandler(validarCantidad);
            
            llenarSucursales();            
        }
        /// <summary>
        /// Se encarga de saber qué datos buscar, si el idArticulo es 0, obtiene los datos por default, de lo contrario, obtiene los datos del artículo solicitado
        /// </summary>
        /// <param name="idArticulo">Id del artículo consultado en la pantalla principal</param>
        public void llenarPorDefault(int idArticulo)
        {
            this.idArticulo = idArticulo;
            Result<ArticuloAdicionales> res = null;
            if (idArticulo == 0)
            {
                res = iAdicionales.consultaDefault();
            }
            else
            {
               res = iAdicionales.consultaPorIdArticulo(idArticulo);
            }

            if (res.isSuccess())
            {
                artAdicional = res.getResult();
                pintarAdicional(artAdicional);
                validarCampos(null);
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Adicionales"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        /// <summary>
        /// Busca en BD las sucursales disponibles y rellena el combobox cbSucursal con los datos obtenidos
        /// </summary>
        private void llenarSucursales()
        {
            Result<List<Sucursal>> res = iSucursal.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                sucursales = res.getResult();
                Dictionary<int, String> combo = new Dictionary<int, string>();
                combo.Add(0, "-- Seleccione --");
                foreach (var suc in sucursales)
                {
                    combo.Add(suc.IdSucursal, suc.Nombre);
                }

                cbSucursal.DataSource = new BindingSource(combo, null);
                cbSucursal.DisplayMember = "Value";
                cbSucursal.ValueMember = "Key";
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Sucursales"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Asigna el valor obtenido en consulta en los campos del formulario
        /// </summary>
        /// <param name="a">Son los datos de artículo adicionales que se mostraran en el formulario</param>
        private void pintarAdicional(ArticuloAdicionales a)
        {
            chkReceta.Checked = a.pideReceta;
            chkDescontinuado.Checked = a.descontinuado;
            chkExistencia.Checked = a.vendeSinExistencia;
            chkPedido.Checked = a.sobrePedido;
            chkEsRecarga.Checked = a.esRecarga;

            fldMargen.Text = a.precioSugerido + "";
            fldUtilidad.Text = a.utilidadMinima + "";
            fldSAncho.Text = a.cmSuperAncho + "";
            fldSLargo.Text = a.cmSuperLargo + "";
            fldSAlto.Text = a.cmSuperAlto + "";
            fldSPeso.Text = a.cmSuperPeso + "";
            fldMAncho.Text = a.cmMayoreoAncho + "";
            fldMLargo.Text = a.cmMayoreoLargo + "";
            fldMAlto.Text = a.cmMayoreoAlto + "";
            fldMPeso.Text = a.cmMayoreoPeso + "";

            utilidadMinima = a.utilidadMinima;

            errorAd.SetError(fldMargen, "");
            errorAd.SetError(fldSAncho, "");
            errorAd.SetError(fldUtilidad, "");
            errorAd.SetError(fldSLargo, "");
            errorAd.SetError(fldSAlto, "");
            errorAd.SetError(fldSPeso, "");
            errorAd.SetError(fldMLargo, "");
            errorAd.SetError(fldMAncho, "");
            errorAd.SetError(fldMAlto, "");
            errorAd.SetError(fldMPeso, "");

            errors = new Dictionary<String, bool>();

            if (a.idArticuloAdicionales == 1)
            {
                btnGuardar.Text = "Guardar";
                //btnGuardar.Enabled = false;
                editar = false;
            }
            else
            {
                btnGuardar.Text = "Actualizar";
                //btnGuardar.Enabled = true;
                editar = true;
            }
        }
        /// <summary>
        /// Función asociada al evento "Click" del boton "Cerrar"
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// Función asociada a eventos de campos que permite validar decimales, sólo si el dato es decimal permite escribir en los campos
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void validacionDecimal(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8|| char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,3}([.][0-9]{0,2})?$");
                if (Val.IsMatch(((TextBox)sender).Text + e.KeyChar))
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
        /// <summary>
        /// Función asociada al evento "Click" del boton "Limpiar"
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            pintarAdicional(artAdicional);
        }
        /// <summary>
        /// Función asociada al evento "KeyDown" de la pantalla principal. Se encarga de gestionar los shorcuts
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void WFArticuloAdicionales_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.KeyCode == Keys.N){
                e.SuppressKeyPress=true;
                btnLimpiar_Click(sender, e);
            }
             else if (e.Control && e.KeyCode == Keys.G)
            {
                e.SuppressKeyPress = true;
                    btnGuardar_Click(sender, e);
                
            } else if(e.Control && e.KeyCode == Keys.A){
                e.SuppressKeyPress = true;
                    btnAgregar_Click(sender,e);
               
            } else if(e.Control && e.KeyCode == Keys.E){
                if (btnEliminar.Enabled)
                {
                    btnEliminar_Click(sender, e);
                }
            }
        }
        /// <summary>
        /// Función asociada a eventos de campos que permite validar enteros, sólo si el dato es entero permite escribir en los campos
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void validarEntero(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (e.KeyChar == 8|| char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        /// <summary>
        /// Función asociada a eventos de campos que permite validar valores numéricos, sólo si el dato es valor numérico permite escribir en los campos
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void validarPorcentaje(object sender, EventArgs e)
        {
            TextBox temp = (TextBox) sender;
            String mensaje = "";
            if (string.IsNullOrWhiteSpace(temp.Text))
            {
                mensaje = Errores.NO_VACIO;
            }
            else if (!Validador.esNumerico(temp.Text))
            {
                errorAd.SetError(temp, Errores.NO_NUMERICO);
            }
            errorAd.SetError(temp, mensaje);
            if(errors.ContainsKey(temp.Name)){
                errors.Remove(temp.Name);
            }
            errors.Add(temp.Name,!mensaje.Equals(""));
            //habilitarGuardar();
        }

        private void validarCantidad(object sender, EventArgs e)
        {
            TextBox temp = (TextBox)sender;
            String mensaje = "";
            if (string.IsNullOrWhiteSpace(temp.Text))
            {
                temp.Text = 0 + "";
            }
            else if (!Validador.esEntero(temp.Text))
            {
                errorAd.SetError(temp, Errores.NO_NUMERICO);
            }
            errorAd.SetError(temp, mensaje);
            if(errors.ContainsKey(temp.Name)){
                errors.Remove(temp.Name);
            }
            errors.Add(temp.Name,!mensaje.Equals(""));
            //habilitarGuardar();
        }
        /// <summary>
        /// Habilita el botón "Guardar" siempre y cuando no exista errores
        /// </summary>
        private void habilitarGuardar(){
            foreach (var error in errors)
	        {
		        if(error.Value){
                    btnGuardar.Enabled = false;
                    return;
                }
	        }
            if (errors.Count == 10 && idArticulo > 0)
            {
                btnGuardar.Enabled = true;
            }            
        }
        /// <summary>
        /// Si el usuario tiene permiso y los datos son correctos, envia los datos al repositorio para guardar o actualizar
        /// </summary>
        /// <param name="tienePermiso"></param>
        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                bool vendeSinExistencia = chkExistencia.Checked;
                int cmSuperAncho = Convert.ToInt32(fldSAncho.Text);
                int cmSuperAlto = Convert.ToInt32(fldSAlto.Text);
                int cmSuperLargo = Convert.ToInt32(fldSLargo.Text);
                int cmSuperPeso = Convert.ToInt32(fldSPeso.Text);
                int cmMayoreoAncho = Convert.ToInt32(fldMAncho.Text);
                int cmMayoreoAlto = Convert.ToInt32(fldMAlto.Text);
                int cmMayoreoLargo = Convert.ToInt32(fldMLargo.Text);
                int cmMayoreoPeso = Convert.ToInt32(fldMPeso.Text);
                bool pideReceta = chkReceta.Checked;
                bool sobrePedido = chkPedido.Checked;
                bool descontinuado = chkDescontinuado.Checked;
                bool esRecarga = chkEsRecarga.Checked;
                bool esServicio = false;
                Decimal precioSugerido = Convert.ToDecimal(fldMargen.Text);
                Decimal utilidadMinima = Convert.ToDecimal(fldUtilidad.Text);

                ArticuloAdicionales temp = null;
                Result<int> res = null;
                if (!editar)
                {
                    temp = new ArticuloAdicionales(0, vendeSinExistencia, cmSuperAncho, cmSuperAlto, cmSuperLargo, cmSuperPeso, cmMayoreoAncho,
                                            cmMayoreoAlto, cmMayoreoLargo, cmMayoreoPeso, pideReceta, sobrePedido, descontinuado, precioSugerido, utilidadMinima, esRecarga, esServicio);
                    res = iAdicionales.guardar(temp, idArticulo);
                    if (res.isSuccess())
                    {
                        artAdicional = new ArticuloAdicionales(res.getResult(), vendeSinExistencia, cmSuperAncho, cmSuperAlto, cmSuperLargo, cmSuperPeso, cmMayoreoAncho,
                                                                cmMayoreoAlto, cmMayoreoLargo, cmMayoreoPeso, pideReceta, sobrePedido, descontinuado, precioSugerido, utilidadMinima, esRecarga, esServicio);
                        pintarAdicional(artAdicional);
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(res.getError()._message, "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                else
                {
                    temp = new ArticuloAdicionales(artAdicional.idArticuloAdicionales, vendeSinExistencia, cmSuperAncho, cmSuperAlto, cmSuperLargo, cmSuperPeso, cmMayoreoAncho,
                                                cmMayoreoAlto, cmMayoreoLargo, cmMayoreoPeso, pideReceta, sobrePedido, descontinuado, precioSugerido, utilidadMinima, esRecarga, esServicio);
                    res = iAdicionales.actualizar(temp);
                    if (res.isSuccess())
                    {
                        artAdicional = new ArticuloAdicionales(res.getResult(), vendeSinExistencia, cmSuperAncho, cmSuperAlto, cmSuperLargo, cmSuperPeso, cmMayoreoAncho,
                                                                cmMayoreoAlto, cmMayoreoLargo, cmMayoreoPeso, pideReceta, sobrePedido, descontinuado, precioSugerido, utilidadMinima, esRecarga, esServicio);
                        pintarAdicional(artAdicional);
                        MessageBox.Show("Actualizado exitoso.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(res.getError()._message, "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
            }
        }
        /// <summary>
        /// Función asociada al evento "Click" del botón "Guardar"
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.articuloAdicionales, EsquemaPermisos.edicion, "Autorizacion para editar");
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.articuloAdicionales, EsquemaPermisos.alta, "Autorizacion para guardar");
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
        }
        /// <summary>
        /// Consulta las sucursales en las cuales el artículo sólo se vende por mayoreo y rellena el combobox "cnSucursal" con los daots encontrados
        /// </summary>
        /// <param name="idArticulo"></param>
        public void llenarSucursalesMayoreo(int idArticulo)
        {
            Result<DataTable> res = iMayoreo.consultaPorArticulo(idArticulo);
            if (res.isSuccess())
            {
                dgvMayoreo.DataSource = res.getResult();
                dgvMayoreo.Columns["id_sucursal"].Visible = false;
                dgvMayoreo.Columns["id_articulo_sucursal_mayoreo"].Visible = false;

                Dictionary<int, String> combo = (Dictionary<int,String>)((BindingSource)cbSucursal.DataSource).DataSource;
                foreach (DataGridViewRow row in dgvMayoreo.Rows)
                {
                    combo.Remove(Convert.ToInt16(row.Cells["id_sucursal"].Value));
                }
                cbSucursal.DataSource = new BindingSource(combo,null);
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo","Sucursales Mayoreo"),"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Función asociada al evento "SelectedIndexChanged" del combobox "cbSucursal"
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void cbSucursal_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAgregar.Enabled = cbSucursal.SelectedIndex != 0 && idArticulo > 0;
        }
        /// <summary>
        /// Función asociada al evento "Click" del botón "Agregar"
        /// </summary>
        /// <param name="sender">Es el objeto que activó el evento</param>
        /// <param name="e"></param>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = control = new ControlAutorizacionesIU(EsquemaModulos.articuloSucursal, EsquemaPermisos.alta, "Autorizacion para agregar");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(agregar);
            control.verificaAutorizacion();
        }
        /// <summary>
        /// Si el usuario tiene permiso, agrega al grid de sucursales que venden por mayoreo, la sucursal seleccionada del combobox "cbSucursal"
        /// </summary>
        /// <param name="tienePermiso">Autorización para agregar sucursales</param>
        private void agregar(bool tienePermiso)
        {
            if (validarDatos())
            {
                if (tienePermiso)
                {
                    int idSucursal = ((KeyValuePair<int, String>)cbSucursal.SelectedItem).Key;
                    ArticuloSucursalMayoreo a = new ArticuloSucursalMayoreo(0, idArticulo, idSucursal);
                    Result<int> res = iMayoreo.guardar(a);
                    if (res.isSuccess())
                    {
                        llenarSucursalesMayoreo(idArticulo);
                        MessageBox.Show("Agregado exitoso", "Agregado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } 
            }             
        }

        private void dgvMayoreo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                idMayoreo = (int)dgvMayoreo.Rows[e.RowIndex].Cells["id_articulo_sucursal_mayoreo"].Value;
                btnEliminar.Enabled = true;
            }
            else
            {
                idMayoreo = 0;
                btnEliminar.Enabled = false;
            }
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            ControlAutorizacionesIU control = control = new ControlAutorizacionesIU(EsquemaModulos.articuloSucursal, EsquemaPermisos.eliminarArticulo, "Autorizacion para quitar");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(eliminar);
            control.verificaAutorizacion();
        }
        /// <summary>
        /// Si el usuario tiene permiso, elimina del grid de sucursales el registro seleccionado
        /// </summary>
        /// <param name="tienePermiso"></param>
        private void eliminar(bool tienePermiso)
        {
            if (tienePermiso)
            {
               //idMayoreo = Convert.ToInt32(dgvMayoreo.CurrentRow.Cells[1]);
                var obj = dgvMayoreo.CurrentRow.Cells[1];
                if (idMayoreo != 0)
                {
                    string mensaje = "¿Seguro que deseas eliminar la Sucursal de mayoreo?";                

                    DialogResult dRes = MessageBox.Show(mensaje, "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dRes == DialogResult.Yes)
                    {
                        ArticuloSucursalMayoreo a = new ArticuloSucursalMayoreo(idMayoreo, idArticulo, 0);
                        Result<bool> res = iMayoreo.eliminar(a);
                        if (res.isSuccess())
                        {
                            MessageBox.Show("Eliminado exitoso", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            llenarSucursales();
                            llenarSucursalesMayoreo(idArticulo);
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }                    
                }
                else
                {
                    MessageBox.Show(Errores.SIN_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// Valida los campos de texto del formulario
        /// </summary>
        /// <param name="e"></param>
        private void validarCampos(EventArgs e)
        {
            validarPorcentaje(fldMargen, e);
            validarPorcentaje(fldUtilidad, e);
            validarCantidad(fldSAlto, e);
            validarCantidad(fldSAncho, e);
            validarCantidad(fldSPeso, e);
            validarCantidad(fldSLargo, e);
            validarCantidad(fldMAlto, e);
            validarCantidad(fldMAncho, e);
            validarCantidad(fldMLargo, e);
            validarCantidad(fldMPeso, e);
        }
        /// <summary>
        /// Habilita el botón "Guardar" y carga los datos por default y las sucursales que venden el artículo por mayoreo
        /// </summary>
        /// <param name="idArticulo"></param>
        public void cargarDatos(int idArticulo)
        {
            btnGuardar.Enabled = true;
            llenarPorDefault(idArticulo);
            llenarSucursalesMayoreo(idArticulo);
        }
        /// <summary>
        /// Valida los campos del formulario al tratar de guardar o actualizar
        /// </summary>
        /// <returns></returns>
        private bool validarDatos() {
            bool valido = true;
            String mensaje = "";
            if (string.IsNullOrWhiteSpace(fldMargen.Text))
            {
                errorAd.SetError(fldMargen, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Margen Precio");
                valido = false;
            }
            else if (!Validador.esNumerico(fldMargen.Text))
            {
                mensaje += Errores.PORCENTAJE_0_A_100_CAMPO.Replace(":campo", "Margen Precio") + "\n";
                errorAd.SetError(fldMargen, Errores.PORCENTAJE_0_A_100);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldUtilidad.Text))
            {
                errorAd.SetError(fldUtilidad, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Utilidad");
                valido = false;
            }
            else if (!Validador.esNumerico(fldUtilidad.Text))
            {
                mensaje += Errores.PORCENTAJE_0_A_100_CAMPO.Replace(":campo", "Utilidad") + "\n";
                errorAd.SetError(fldUtilidad, Errores.PORCENTAJE_0_A_100);
                valido = false;
            }   
            if (string.IsNullOrWhiteSpace(fldSAncho.Text))
            {
                errorAd.SetError(fldSAncho, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Ancho Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldSAncho.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Ancho Súper") + "\n";
                errorAd.SetError(fldSAncho, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldSAlto.Text))
            {
                errorAd.SetError(fldSAlto, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Alto Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldSAlto.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Alto Súper") + "\n";
                errorAd.SetError(fldSAlto, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldSLargo.Text))
            {
                errorAd.SetError(fldSLargo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Largo Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldSLargo.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Largo Súper") + "\n";
                errorAd.SetError(fldSLargo, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldSPeso.Text))
            {
                errorAd.SetError(fldSPeso, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Peso Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldSPeso.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Peso Súper") + "\n";
                errorAd.SetError(fldSPeso, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldMAncho.Text))
            {
                errorAd.SetError(fldMAncho, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Ancho Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldMAncho.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Ancho Súper") + "\n";
                errorAd.SetError(fldMAncho, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldMAlto.Text))
            {
                errorAd.SetError(fldMAlto, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Alto Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldMAlto.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Alto Súper") + "\n";
                errorAd.SetError(fldMAlto, Errores.NO_ENTERO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldMLargo.Text))
            {
                errorAd.SetError(fldMLargo, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Largo Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldMLargo.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Largo Súper") + "\n";
                errorAd.SetError(fldMLargo, Errores.NO_ENTERO_POSITIVO_CAMPO);
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(fldMPeso.Text))
            {
                errorAd.SetError(fldMPeso, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Peso Súper");
                valido = false;
            }
            else if (!Validador.esEntero(fldMPeso.Text))
            {
                mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Peso Súper") + "\n";
                errorAd.SetError(fldMPeso, Errores.NO_ENTERO_POSITIVO_CAMPO);
                valido = false;
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
    }
}
