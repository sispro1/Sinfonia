using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Core.Auxiliares;
using Repositorio.Catalogo;
using WindowsForms.Auxiliares;
using Negocio.Repositorio;
using Core.Interfaces.Articulo;

namespace WindowsForms.Catalogo
{
    public partial class WFPreciosAgrupador : WindowsFormMonitoreable
    {
        private IArticuloInfoGeneralABC iArticulo;
        private IArticuloPrecioABC iArticuloPrecio;
        private IPrecioAgrupador iPreciosAgrupador;
        private IAgrupadorArticulo iAgrupadorArticulo;
        private bool editar;
        private int idPrecioAgrupador = 0;
        private int idAgrupadorArticulo = 0;
        private int nivel = 0;

        public WFPreciosAgrupador(IPrecioAgrupador iPreciosAgrupador, IAgrupadorArticulo iAgrupadorArticulo, IArticuloInfoGeneralABC iArticulo, IArticuloPrecioABC iArticuloPrecio)
        {
            this.iArticulo = iArticulo;
            this.iArticuloPrecio = iArticuloPrecio;
            this.iPreciosAgrupador = iPreciosAgrupador;
            this.iAgrupadorArticulo = iAgrupadorArticulo;
            InitializeComponent();
        }

        void tbClaveAgrupadorArticulo_Leave(object sender, EventArgs e)
        {
            consultarPorClave();
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorPrecio.SetError(tb, "");
            }
            else
            {
                errorPrecio.SetError(tb, Errores.NO_VACIO);
            }
        }

        private void WFPreciosAgrupador_Load(object sender, EventArgs e)
        {
            cargarDgvPreciosAgrupador();
        }

        void tbClaveAgrupadorArticulo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                consultarPorClave();
            }
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }

        private void modoBusqueda() {
            tbClaveAgrupadorArticulo.Enabled = false;
            tbNombreAgrupadorArticulo.Enabled = false;
            tbNivelPrecio.Focus();
            limpiarErrores();
        }

        private void consultarPorClave()
        {
            if (!string.IsNullOrWhiteSpace(tbClaveAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper()))
            {
                errorPrecio.SetError(tbClaveAgrupadorArticulo, "");
                string clave = tbClaveAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorClave(clave);
                if (result.isSuccess())
                {
                    AgrupadorArticulo agrupadorArticulo = result.getResult();
                    tbClaveAgrupadorArticulo.Text = agrupadorArticulo.Clave;
                    tbNombreAgrupadorArticulo.Text = agrupadorArticulo.Descripcion;
                    tbNivelPrecio.Text = "";
                    tbCantidad.Text = "";
                    idAgrupadorArticulo = agrupadorArticulo.IdAgrupadorArticulo;
                    modoBusqueda();
                }
                else
                {
                    tbNombreAgrupadorArticulo.Text = "";
                    tbNivelPrecio.Text = "";
                    tbCantidad.Text = "";
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_EXISTE.Replace(":catalogo", "Agrupador Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                errorPrecio.SetError(tbClaveAgrupadorArticulo, Errores.NO_VACIO);
            }
        }

        void tbNombreAgrupadorArticulo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                consultarPorNombre();
            }
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void consultarPorNombre()
        {
            if (!string.IsNullOrWhiteSpace(tbNombreAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper()))
            {
                errorPrecio.SetError(tbNombreAgrupadorArticulo, "");
                editar = false;
                string nombre = tbNombreAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorDescripcion(nombre);
                if (result.isSuccess())
                {
                    AgrupadorArticulo agrupadorArticulo = result.getResult();
                    tbClaveAgrupadorArticulo.Text = agrupadorArticulo.Clave;
                    tbNombreAgrupadorArticulo.Text = agrupadorArticulo.Descripcion;
                    tbNivelPrecio.Text = "";
                    tbCantidad.Text = "";
                    idAgrupadorArticulo = agrupadorArticulo.IdAgrupadorArticulo;
                    modoBusqueda();
                }
                else
                {
                    tbClaveAgrupadorArticulo.Text = "";
                    tbNivelPrecio.Text = "";
                    tbCantidad.Text = "";
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_EXISTE.Replace(":catalogo", "Agrupador Artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                errorPrecio.SetError(tbNombreAgrupadorArticulo, Errores.NO_VACIO);
            }
        }

        void tbNivelPrecio_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                if (!string.IsNullOrWhiteSpace(tbNivelPrecio.Text.TrimStart().TrimEnd()))
                {
                    nivel = Convert.ToInt32(tbNivelPrecio.Text.TrimStart().TrimEnd());
                    Result<PrecioAgrupador> result = iPreciosAgrupador.consultarPorNivel(idAgrupadorArticulo, nivel);
                    if (result.isSuccess())
                    {
                        PrecioAgrupador precioAgrupador = result.getResult();
                        tbNivelPrecio.Text = nivel.ToString();
                        tbCantidad.Text = precioAgrupador.cantidad.ToString();
                        idPrecioAgrupador = precioAgrupador.idPrecioAgrupador;
                        editar = true;
                    }
                    else
                    {
                        tbCantidad.Text = "";
                        editar = false;
                        Error error = result.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        void tbCantidad_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveAgrupadorArticulo.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Agrupador") + "\n";
                errorPrecio.SetError(tbClaveAgrupadorArticulo, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbNombreAgrupadorArticulo.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Agrupador") + "\n";
                errorPrecio.SetError(tbNombreAgrupadorArticulo, Errores.NO_VACIO);
            }
            if (string.IsNullOrWhiteSpace(tbNivelPrecio.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nivel del Precio") + "\n";
                errorPrecio.SetError(tbNivelPrecio, Errores.NO_VACIO);
            }
            else
            {
                int nivel;
                if (Int32.TryParse(tbNivelPrecio.Text, out nivel))
                {
                    if (nivel < 1)
                    {
                        alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Nivel del Precio") + "\n";
                        errorPrecio.SetError(tbNivelPrecio, Errores.SOLO_ENTERO_POSITIVO);
                    }
                }
                else
                {
                    alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Nivel del Precio") + "\n";
                    errorPrecio.SetError(tbNivelPrecio, Errores.SOLO_ENTERO_POSITIVO);
                }

            }
            if (string.IsNullOrWhiteSpace(tbCantidad.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                errorPrecio.SetError(tbCantidad, Errores.NO_VACIO);
            }
            else
            {
                int nivel;
                if (Int32.TryParse(tbCantidad.Text, out nivel))
                {
                    if (nivel < 1)
                    {
                        alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        errorPrecio.SetError(tbCantidad, Errores.SOLO_ENTERO_POSITIVO);
                    }
                }
                else
                {
                    alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                    errorPrecio.SetError(tbCantidad, Errores.SOLO_ENTERO_POSITIVO);
                }
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                if (!nivelValido())
                {
                    alerta += Errores.NIVEL_PRECIO_AGRUPADOR_NO_VALIDO;
                }
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                if (!precioValido())
                {
                    alerta += Errores.PRECIO_AGRUPADOR_NO_VALIDO;
                }
            }

            if (string.IsNullOrWhiteSpace(alerta))
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.precioAgrupador, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.precioAgrupador, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool nivelValido()
        {
            bool valido = true;
            Result<List<int>> resA = iArticulo.consultaPorAgrupadorArticulo(idAgrupadorArticulo);
            if (resA.isSuccess())
            {
                foreach (int idA in resA.getResult())
                {
                    Result<List<ArticuloPrecio>> resAP = iArticuloPrecio.consultaPrecioPorArticulo(idA);
                    if (resAP.isSuccess())
                    {
                        ArticuloPrecio artP = resAP.getResult().Find(ap => ap.noOrden == nivel);
                        if (artP == null)
                        {
                            valido = false;
                            break;
                        }
                    }
                    else
                    {
                        valido = false;
                        break;
                    }
                }
            }
            else
            {
                valido = false;
            }
            return valido;
        }

        private bool precioValido() { 
            int nivel, cantidad;

            if (Int32.TryParse(tbNivelPrecio.Text.TrimStart().TrimEnd(), out nivel) && Int32.TryParse(tbCantidad.Text.TrimStart().TrimEnd(), out cantidad))
            {
                PrecioAgrupador precioAgrupador = new PrecioAgrupador(idAgrupadorArticulo, nivel, cantidad, true);
                Result<List<PrecioAgrupador>> result = iPreciosAgrupador.consultarCatalogoPorAgrupador(idAgrupadorArticulo);

                if (result.isSuccess())
                {
                    return RNPrecioAgrupador.precioAgrupadorValido(result.getResult(), precioAgrupador);
                }
                else
                {
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "los precios por agrupador"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else {
                return false;
            }
        }

        private void cargarDgvPreciosAgrupador()
        {
            Result<DataTable> result = iPreciosAgrupador.consultarCatalogoCompleto();
            if (result.isSuccess())
            {
                DataTable dt = result.getResult();
                dgvPreciosAgrupador.DataSource = dt;
                dgvPreciosAgrupador.Columns["idPrecio"].Visible = false;
                dgvPreciosAgrupador.Columns["idArticulo"].Visible = false;
                dgvPreciosAgrupador.Columns["fechaAlta"].Visible = false;
                dgvPreciosAgrupador.Columns["Activo"].Visible = false;
            }
        }

        private void dgvPreciosAgrupador_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                idAgrupadorArticulo = Convert.ToInt32(dgvPreciosAgrupador.Rows[e.RowIndex].Cells[1].Value.ToString());
                idPrecioAgrupador = Convert.ToInt32(dgvPreciosAgrupador.Rows[e.RowIndex].Cells[0].Value.ToString());
                nivel = Convert.ToInt32(dgvPreciosAgrupador.Rows[e.RowIndex].Cells[5].Value.ToString());
                tbClaveAgrupadorArticulo.Text = dgvPreciosAgrupador.Rows[e.RowIndex].Cells[2].Value.ToString();
                tbNombreAgrupadorArticulo.Text = dgvPreciosAgrupador.Rows[e.RowIndex].Cells[3].Value.ToString();
                tbNivelPrecio.Text = dgvPreciosAgrupador.Rows[e.RowIndex].Cells[4].Value.ToString();
                tbCantidad.Text = dgvPreciosAgrupador.Rows[e.RowIndex].Cells[5].Value.ToString();
                tbClaveAgrupadorArticulo.Enabled = false;
                tbNivelPrecio.Enabled = false;
                tbNombreAgrupadorArticulo.Enabled = false;
                tbCantidad.Focus();
                editar = true;
                limpiarErrores();
            }
        }

        private void dgvPreciosAgrupador_CellEnter(object sender, KeyEventArgs e)
        {
            //Si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;//Desactiva la función anterior asociada al evento
                int index = ((System.Windows.Forms.DataGridView)(sender)).CurrentRow.Index;
                idAgrupadorArticulo = Convert.ToInt32(dgvPreciosAgrupador.Rows[index].Cells[1].Value.ToString());
                idPrecioAgrupador = Convert.ToInt32(dgvPreciosAgrupador.Rows[index].Cells[0].Value.ToString());
                nivel = Convert.ToInt32(dgvPreciosAgrupador.Rows[index].Cells[5].Value.ToString());
                tbClaveAgrupadorArticulo.Text = dgvPreciosAgrupador.Rows[index].Cells[2].Value.ToString();
                tbNombreAgrupadorArticulo.Text = dgvPreciosAgrupador.Rows[index].Cells[3].Value.ToString();
                tbNivelPrecio.Text = dgvPreciosAgrupador.Rows[index].Cells[4].Value.ToString();
                tbNivelPrecio.Enabled = false;
                tbCantidad.Text = dgvPreciosAgrupador.Rows[index].Cells[5].Value.ToString();
                tbClaveAgrupadorArticulo.Enabled = false;
                tbNombreAgrupadorArticulo.Enabled = false;
                tbCantidad.Focus();
                editar = true;
                limpiarErrores();
            }
        }

        private void eliminar() {
            if (dgvPreciosAgrupador.CurrentRow != null)
            {
                int id;
                string mensaje = "¿Seguro que deseas eliminar :clave con nivel :nivel?";
                if (editar)
                {
                    id = idPrecioAgrupador;
                    mensaje = mensaje.Replace(":clave", tbClaveAgrupadorArticulo.Text).Replace(":nivel", tbNivelPrecio.Text);
                }
                else
                {
                    id = Convert.ToInt32(dgvPreciosAgrupador.CurrentRow.Cells[0].Value.ToString());
                    string clave = dgvPreciosAgrupador.CurrentRow.Cells[2].Value.ToString();
                    string nivel = dgvPreciosAgrupador.CurrentRow.Cells[4].Value.ToString();
                    mensaje = mensaje.Replace(":clave", clave).Replace(":nivel", nivel);
                }


                DialogResult dRes = MessageBox.Show(mensaje, "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    Result<int> result = iPreciosAgrupador.eliminar(id);
                    if (result.isSuccess())
                    {
                        limpiar();
                        editar = false;
                        dgvPreciosAgrupador.ClearSelection();
                        cargarDgvPreciosAgrupador();
                    }
                    else
                    {
                        Error error = result.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else {
                MessageBox.Show(Errores.SELECCIONAR_REGISTRO_ELIMINAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            eliminar();
        }

        private void tbClaveAgrupadorArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.KeyCode == Keys.B){
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.AgrupadoresArticulo, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    tbClaveAgrupadorArticulo.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        public void mostrarID(string ID)//ID es el id del elemento que el usuario seleccione, en esta funcion realizarían la busqueda por ID de sus interfaces
        {
            Result<AgrupadorArticulo> res = iAgrupadorArticulo.consultarPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                AgrupadorArticulo agrupadorArticulo = res.getResult();
                tbClaveAgrupadorArticulo.Text = agrupadorArticulo.Clave;
                tbNombreAgrupadorArticulo.Text = agrupadorArticulo.Descripcion;
                tbNivelPrecio.Text = "";
                tbCantidad.Text = "";
                idAgrupadorArticulo = agrupadorArticulo.IdAgrupadorArticulo;
                modoBusqueda();
            }
            else
            {
                if (res.getError()._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    tbClaveAgrupadorArticulo.Text = "";
                    tbNombreAgrupadorArticulo.Text = "";
                    tbNivelPrecio.Text = "";
                    tbCantidad.Text = "";
                }
            }
        }

        private void limpiarErrores()
        {
            errorPrecio.SetError(tbClaveAgrupadorArticulo, "");
            errorPrecio.SetError(tbNombreAgrupadorArticulo, "");
            errorPrecio.SetError(tbNivelPrecio, "");
            errorPrecio.SetError(tbCantidad, "");
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                int nivel = Convert.ToInt32(tbNivelPrecio.Text.TrimStart().TrimEnd());
                int cantidad = Convert.ToInt32(tbCantidad.Text.TrimStart().TrimEnd());
                PrecioAgrupador precioAgrupador = new PrecioAgrupador(idAgrupadorArticulo, nivel, cantidad, true);
                if (editar)
                {
                    Result<int> result = iPreciosAgrupador.actualizar(precioAgrupador);
                    if (result.isSuccess())
                    {
                        limpiar();
                        editar = true;
                        cargarDgvPreciosAgrupador();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Result<int> result = iPreciosAgrupador.guardar(precioAgrupador);
                    if (result.isSuccess())
                    {
                        limpiar();
                        editar = true;
                        cargarDgvPreciosAgrupador();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }         
        }

        void tbNombreAgrupadorArticulo_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.AgrupadoresArticulo, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    tbNombreAgrupadorArticulo.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();
            }
        }

        private void tbCantidad_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbCantidad.Text))
            {
                errorPrecio.SetError(tbCantidad, "");
            }
            else
            {
                errorPrecio.SetError(tbCantidad, Errores.NO_VACIO);
            }
        }

        private void tbNivelPrecio_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbNivelPrecio.Text.TrimStart().TrimEnd()))
            {
                if (Int32.TryParse(tbNivelPrecio.Text.TrimStart().TrimEnd(), out nivel))
                {
                    errorPrecio.SetError(tbNivelPrecio, "");
                    Result<PrecioAgrupador> result = iPreciosAgrupador.consultarPorNivel(idAgrupadorArticulo, nivel);
                    if (result.isSuccess())
                    {
                        PrecioAgrupador precioAgrupador = result.getResult();
                        tbNivelPrecio.Text = nivel.ToString();
                        tbNivelPrecio.Enabled = false;
                        tbCantidad.Text = precioAgrupador.cantidad.ToString();
                        idPrecioAgrupador = precioAgrupador.idPrecioAgrupador;
                        editar = true;
                    }
                    else
                    {
                        tbCantidad.Text = "";
                        editar = false;
                        Error error = result.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else {
                    errorPrecio.SetError(tbNivelPrecio, Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo","Nivel de Precio"));
                }
                
            }
            else
            {
                errorPrecio.SetError(tbNivelPrecio, Errores.NO_VACIO);
            }
        }

        private void tbNombreAgrupadorArticulo_Leave(object sender, EventArgs e)
        {
            consultarPorNombre();
        }

        private void btnLimpiarClick(object sender, EventArgs e)
        {
            limpiar();
        }

        private void limpiar() {
            tbClaveAgrupadorArticulo.Text = "";
            tbNombreAgrupadorArticulo.Text = "";
            tbNivelPrecio.Text = "";
            tbNivelPrecio.Enabled = true;
            tbCantidad.Text = "";
            tbClaveAgrupadorArticulo.Enabled = true;
            tbNombreAgrupadorArticulo.Enabled = true;
            tbNivelPrecio.Enabled = true;
            editar = false;
            tbClaveAgrupadorArticulo.Focus();
            limpiarErrores();
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.E)
            {
                eliminar();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                btnAgregar_Click(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.N) {
                limpiar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void btnCancelarClick(object sender, EventArgs e)
        {
            cerrar();
        }
    }
}
