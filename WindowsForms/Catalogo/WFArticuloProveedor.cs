using Core.Auxiliares;
using Core.Interfaces.Articulo;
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
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Negocio.Articulo;

namespace WindowsForms.Catalogo
{
    public partial class WFArticuloProveedor : WindowsFormMonitoreable
    {
        public IArticuloProveedorABC iArticuloProveedor;
        public IProveedorRepositorio iProveedorRepositorio;
        int idArticulo;
        int idArticuloProveedor;
        int prioridadMaxima; 
        bool editar = false;
        decimal ultimoCosto = 0;

        public WFArticuloProveedor(IArticuloProveedorABC iArticuloProveedor, IProveedorRepositorio iProveedorRepositorio)
        {
            this.iProveedorRepositorio = iProveedorRepositorio;
            this.iArticuloProveedor = iArticuloProveedor;
            InitializeComponent();
        }
        private int checarLista(Proveedor proveedor)
        {
            int index=0; 
            foreach (DataGridViewRow row in dgvArticuloProveedor.Rows)
            {
                if ((int)row.Cells[5].Value == proveedor.idProveedor) {
                    return index;
                }
               index++;
            }
            return -1;
        }
        private void calculaPrioridadMaxima() {
            Result<int> result = iArticuloProveedor.consultaPrioridadMaxima(idArticulo);
            prioridadMaxima = result.getResult()+1;
            tbPrioridad.Text = prioridadMaxima.ToString();
        }
        private void cargarDgvProveedorArticulo()
        {
            Result<DataTable> result = iArticuloProveedor.consultaPorArticuloDataTable(idArticulo);
            if (result.isSuccess())
            {
                DataTable dt = result.getResult();
                dgvArticuloProveedor.DataSource = dt;
                dgvArticuloProveedor.Columns["Id Articulo Proveedor"].Visible = false;
                dgvArticuloProveedor.Columns["Proveedor"].Visible = false;
                dgvArticuloProveedor.Columns["Costo"].DefaultCellStyle.Format = "0.00##";
                if(dgvArticuloProveedor.Rows.Count > 0)
                    ultimoCosto = Decimal.Parse(dgvArticuloProveedor.Rows[0].Cells[4].Value.ToString());
            }
            else {
                ultimoCosto = 0;
            }
        }
        private void WFArticuloProveedor_Load(object sender, EventArgs e)
        {
            tbClaveArticuloProveedor.Focus();
            tbPrioridad.Enabled = false;
            cargarDgvProveedorArticulo();
        }
        public void cargarDatosEdicionDesdeBusqueda(Proveedor proveedor, int index)
        {
            tbClaveArticuloProveedor.Text = proveedor.clave;
            tbClaveArticuloProveedor.Enabled = false;
            tbNombreProveedor.Text = proveedor.nombre;
            tbNombreProveedor.Enabled = false;

            if (index != -1)
            {
                editar = true;
                idArticuloProveedor = Convert.ToInt32(dgvArticuloProveedor.Rows[index].Cells[0].Value.ToString());
                tbCosto.Text = ((decimal)dgvArticuloProveedor.Rows[index].Cells[4].Value).ToString("0.00##");
                tbPrioridad.Text = dgvArticuloProveedor.Rows[index].Cells[1].Value.ToString();
            }
            else
            {
                editar = false;
                calculaPrioridadMaxima();
                if (ultimoCosto > 0)
                    tbCosto.Text = ultimoCosto.ToString("0.00##");
                else
                    tbCosto.Text = "";
            }

            //btnQuitar.Enabled = true;
            tbCosto.Focus();
        }
        private void cargarDatosEdicionDesdeGrid(int index)
        {
            idArticuloProveedor = Convert.ToInt32(dgvArticuloProveedor.Rows[index].Cells[0].Value.ToString());
            tbPrioridad.Text = dgvArticuloProveedor.Rows[index].Cells[1].Value.ToString();
            tbClaveArticuloProveedor.Text = dgvArticuloProveedor.Rows[index].Cells[2].Value.ToString();
            tbClaveArticuloProveedor.Enabled = false;
            tbNombreProveedor.Text = dgvArticuloProveedor.Rows[index].Cells[3].Value.ToString();
            tbNombreProveedor.Enabled = false;
            tbCosto.Text = ((decimal)dgvArticuloProveedor.Rows[index].Cells[4].Value).ToString("0.00##");
            editar = true;
            tbCosto.Focus();
        }
        public void agregarProveedor() {
            if (camposValidos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.articuloProveedor, EsquemaPermisos.edicion, "Autorizar");
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizaAccionAgregarProveedor);
                    control.verificaAutorizacion();
                }
                else {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.articuloProveedor, EsquemaPermisos.alta, "Autorizar");
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizaAccionAgregarProveedor);
                    control.verificaAutorizacion();
                }
                

            }
        }
        private void realizaAccionAgregarProveedor(bool autorizado) {
            if (autorizado) {
                string claveProveedor = tbClaveArticuloProveedor.Text.TrimStart().TrimEnd().ToUpper();
                string nombreProveedor = tbNombreProveedor.Text.TrimStart().TrimEnd().ToUpper();
                Decimal costo = Convert.ToDecimal(tbCosto.Text);
                if (editar)
                {
                    ArticuloProveedor ap = new ArticuloProveedor(idArticuloProveedor, costo);
                    Result<int> result = iArticuloProveedor.actualizar(ap);
                    if (result.isSuccess())
                    {
                        editar = true;
                        cargarDgvProveedorArticulo();
                        limpiar();
                        MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Result<Proveedor> respuesta = iProveedorRepositorio.consultarPorNombre(tbClaveArticuloProveedor.Text.Trim().ToUpper());
                    if (respuesta.isSuccess())
                    {
                        Proveedor proveedor = respuesta.getResult();
                        ArticuloProveedor ap = new ArticuloProveedor(idArticulo, proveedor.idProveedor, prioridadMaxima, costo);
                        Result<int> result = iArticuloProveedor.guardar(ap);
                        if (result.isSuccess())
                        {
                            editar = true;
                            cargarDgvProveedorArticulo();
                            idArticuloProveedor = result.getResult();
                            limpiar();
                            ultimoCosto = costo;
                            MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            editar = false;
                            MessageBox.Show(Errores.PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbNombreProveedor.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void quitarProveedor()
        {
            if (dgvArticuloProveedor.CurrentRow != null)
            {
                ArticuloProveedor ap;
                string mensaje = "¿Seguro que deseas eliminar :proveedor?";
                if (editar)
                {
                    ap = new ArticuloProveedor(idArticuloProveedor);
                    mensaje = mensaje.Replace(":proveedor", tbNombreProveedor.Text);
                }
                else
                {
                    ap = obtenerProveedorCeldaActual();
                    mensaje = mensaje.Replace(":proveedor", ap.nombre);
                }


                DialogResult dRes = MessageBox.Show(mensaje, "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    Result<bool> result = iArticuloProveedor.eliminar(ap);
                    if (result.isSuccess())
                    {
                        editar = false;
                        dgvArticuloProveedor.ClearSelection();
                        //btnQuitar.Enabled = false;
                        cambiarPrioridades();
                        calculaPrioridadMaxima();
                        cargarDgvProveedorArticulo();
                        limpiar();
                    }
                    else
                    {
                        Error error = result.getError();
                        if (error._message != "No se encontraron registros.")
                        {
                            MessageBox.Show(Errores.SIN_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private ArticuloProveedor obtenerProveedorCeldaActual() {
            ArticuloProveedor a = new ArticuloProveedor(
                   Convert.ToInt32(dgvArticuloProveedor.CurrentRow.Cells[0].Value.ToString()),
                   dgvArticuloProveedor.CurrentRow.Cells[3].Value.ToString()
                );
            return a;
        }
        private void busquedaClave() {
            if (!string.IsNullOrWhiteSpace(tbClaveArticuloProveedor.Text))
            {
                Result<Proveedor> respuesta = iProveedorRepositorio.consultarPorClave(tbClaveArticuloProveedor.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Proveedor proveedor = respuesta.getResult();
                    //checa en lista
                    int index = checarLista(proveedor);
                    cargarDatosEdicionDesdeBusqueda(proveedor, index);
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        editar = false;
                        tbNombreProveedor.Text = "";
                        tbCosto.Text = "";
                        MessageBox.Show(Errores.PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbClaveArticuloProveedor.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void busquedaNombre() {
            if (!string.IsNullOrWhiteSpace(tbNombreProveedor.Text))
            {
                Result<Proveedor> respuesta = iProveedorRepositorio.consultarPorNombre(tbNombreProveedor.Text.Trim().ToUpper());
                if (respuesta.isSuccess())
                {
                    Proveedor proveedor = respuesta.getResult();
                    //checa en lista
                    int index = checarLista(proveedor);
                    cargarDatosEdicionDesdeBusqueda(proveedor, index);
                }
                else
                {
                    if (respuesta.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        editar = false;
                        tbClaveArticuloProveedor.Text = "";
                        tbCosto.Text = "";
                        MessageBox.Show(Errores.PROVEEDOR_NO_EXISTE.Replace(":proveedor", tbNombreProveedor.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        public void consultarPorID(string id)
        {
            Result<Proveedor> resultP = iProveedorRepositorio.consultarPorId(Convert.ToInt32(id));
            if (resultP.isSuccess())
            {
                Proveedor proveedor = resultP.getResult();
                //checa en lista
                int index = checarLista(proveedor);
                cargarDatosEdicionDesdeBusqueda(proveedor, index);
                proveedorErrores.SetError(tbClaveArticuloProveedor,"");
                proveedorErrores.SetError(tbNombreProveedor, "");
                proveedorErrores.SetError(tbCosto, "");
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
        public void cargarDatos(int idArt)
        {
            idArticulo = idArt;
            Result<DataTable> result = iArticuloProveedor.consultaPorArticuloDataTable(idArticulo);
            if (result.isSuccess())
            {
                DataTable dt = result.getResult();
                dgvArticuloProveedor.DataSource = dt;
                dgvArticuloProveedor.Columns["Id Articulo Proveedor"].Visible = false;
                dgvArticuloProveedor.Columns["Proveedor"].Visible = false;
                if (dgvArticuloProveedor.Rows.Count > 0)
                    ultimoCosto = Decimal.Parse(dgvArticuloProveedor.Rows[dgvArticuloProveedor.Rows.Count - 1].Cells[4].Value.ToString());
                else
                    ultimoCosto = 0;
            }
            else
            {
                ultimoCosto = 0;
            }
            limpiar();
        }
        private void limpiar() {
            tbPrioridad.Text = "";
            tbClaveArticuloProveedor.Text = "";
            tbClaveArticuloProveedor.Enabled = true;
            tbNombreProveedor.Text = "";
            tbNombreProveedor.Enabled = true;
            tbCosto.Text = "";
            tbClaveArticuloProveedor.Focus();
            proveedorErrores.SetError(tbClaveArticuloProveedor,"");
            proveedorErrores.SetError(tbNombreProveedor, "");
            proveedorErrores.SetError(tbCosto, "");
            editar = false;
        }
        private void cambiarPrioridades() {
            Result<List<ArticuloProveedor>> result = iArticuloProveedor.consultaPorArticulo(idArticulo);
            List<ArticuloProveedor> articuloProveedores;
            if (result.isSuccess())
            {
                articuloProveedores = RNArticuloProveedor.organizarPrioridades(result.getResult());
                foreach (ArticuloProveedor ap in articuloProveedores)
                {
                    iArticuloProveedor.actualizarPrioridad(ap);
                }
            }
            else {
            }
        }
        /*********************EVENTOS*******************/
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregarProveedor();
        }
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            quitarProveedor();
        }
        private void dgvArticuloProveedor_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                cargarDatosEdicionDesdeGrid(e.RowIndex);
            }
        }
        private void dgvArticuloProveedor_CellEnter(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                int index = ((System.Windows.Forms.DataGridView)(sender)).CurrentRow.Index;
                cargarDatosEdicionDesdeGrid(index);
            }
        }
        private void tbCostoKeyPress(object sender, KeyPressEventArgs e) {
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
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
        }
        private void tbClaveArticuloProveedor_keyPress(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClaveArticuloProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Proveedores, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }
        private void tbNombreArticuloProveedor_keyPress(object sender, KeyEventArgs e) {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string nombre = tbClaveArticuloProveedor.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(),
                    EsquemaBusquedaAvanzada.Proveedores,
                    nombre);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                busquedaAvanzada.ShowDialog();
            }
        }
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                e.SuppressKeyPress = true;
                agregarProveedor();
            }
            if (e.Control && e.KeyCode == Keys.E)
            {
                e.SuppressKeyPress = true;
                quitarProveedor();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                limpiar();
            }
            if (e.Control && e.KeyCode == Keys.G)
            {
                e.SuppressKeyPress = true;
            }
        }
        private void validarCampo(object sender, EventArgs e)
        {
            decimal d;
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (((TextBox)sender).Text.Length == 0)
                {
                    proveedorErrores.SetError((TextBox)sender, Errores.NO_VACIO);
                }
                else {
                    proveedorErrores.SetError((TextBox)sender, "");

                    if (tb == tbCosto && !decimal.TryParse(tb.Text, out d)) {
                        tb.Text = "";
                        
                    }
                }
                    
            }
        }
        private bool camposValidos() {
            bool valido = true;
            string mensaje = "";

            if (string.IsNullOrWhiteSpace(tbClaveArticuloProveedor.Text))
            {
                valido = false;
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Proveedor") + "\n";
                proveedorErrores.SetError(tbClaveArticuloProveedor, Errores.NO_VACIO);
            }
            else if (!Validador.esAlfaNumericoUbicacion(tbClaveArticuloProveedor.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Proveedor") + "\n";
                proveedorErrores.SetError(tbClaveArticuloProveedor, Errores.NO_ALFANUMERICO);
                valido = false;
            }

            /*if (string.IsNullOrWhiteSpace(tbNombreProveedor.Text))
            {
                valido = false;
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Proveedor") + "\n";
                proveedorErrores.SetError(tbNombreProveedor, Errores.NO_VACIO);
            }
            else if (!Validador.esAlfanumericoProveedor(tbNombreProveedor.Text))
            {
                mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Nombre Proveedor") + "\n";
                proveedorErrores.SetError(tbNombreProveedor, Errores.NO_ALFANUMERICO);
                valido = false;
            }*/

            if (string.IsNullOrWhiteSpace(tbCosto.Text))
            {
                valido = false;
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Costo") + "\n";
                proveedorErrores.SetError(tbCosto, Errores.NO_VACIO);
            }
            else if (!Validador.esNumerico(tbCosto.Text))
            {
                mensaje += Errores.NO_NUMERICO.Replace(":campo", "Costo") + "\n";
                proveedorErrores.SetError(tbCosto, Errores.NO_NUMERICO);
                valido = false;
            }
            if(!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        private void tbClaveLeave(object sender, EventArgs e) {
            if (String.IsNullOrWhiteSpace(tbClaveArticuloProveedor.Text))
            {
                proveedorErrores.SetError(tbClaveArticuloProveedor, Errores.NO_VACIO);
            }
            else {
                proveedorErrores.SetError(tbClaveArticuloProveedor, "");
                busquedaClave();
                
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
        private void tbNombreLeave(object sender, EventArgs e) {
            if (String.IsNullOrWhiteSpace(tbNombreProveedor.Text))
            {
                proveedorErrores.SetError(tbNombreProveedor, Errores.NO_VACIO);
                
            }
            else
            {
                proveedorErrores.SetError(tbNombreProveedor, "");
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
        private void btnLimpiarClick(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
                limpiar();
        }
    }
}
