using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Repositorio.Repositorio;
using Core;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms
{
    public partial class WFAgrupadorArticulo : WindowsFormMonitoreable
    {
        public IAgrupadorArticulo iAgrupadorArticulo;
        public IFamilia iFamilia;
        public bool editar;
        public bool errorCarga;
        private int idAgrupador =0;

        public WFAgrupadorArticulo(IAgrupadorArticulo iAgrupadorArticulo, IFamilia iFamilia)
        {
            this.iFamilia = iFamilia;
            this.iAgrupadorArticulo = iAgrupadorArticulo;
            InitializeComponent();
            cargarFamilias();
        }

        private void cargarFamilias()
        {
            Result<List<Familia>> result = iFamilia.consultarCatalogoCompleto();
            if (result.isSuccess())
            {
                List<Familia> lstFamilias = result.getResult();
                lstFamilias.Insert(0, new Familia(0, "-- Seleccione --"));
                cmbFamilia.DataSource = lstFamilias;
                cmbFamilia.ValueMember = "ID";
                cmbFamilia.DisplayMember = "Descripcion";
                this.cmbFamilia.SelectedIndexChanged += validarEleccion;
                errorCarga = false;
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Familia"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorCarga = true;
            }
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorAgrup.SetError(tb, "");
            }
            else
            {
                errorAgrup.SetError(tb, Errores.NO_VACIO);
            }
        }

        void tbClaveAgrupadorArticulo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaPorClave(sender, e);
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }

        void tbClaveAgrupadorArticulo_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClaveAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.AgrupadoresArticulo, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    clave); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorId); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorId(string ID)
        {
            Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                AgrupadorArticulo agrupadorArticulo = result.getResult();
                pintarAgrupador(agrupadorArticulo);
            }
            else
            {
                Error error = result.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void tbDescripcionAgrupadorArticulo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r')
            {
                busquedaPorDescripcion(sender,e);
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }*/
        }

        void tbDescripcionAgrupadorArticulo_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.AgrupadoresArticulo, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorId); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (validarCampos())
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.agrupadorArticulo, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.agrupadorArticulo, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbClaveAgrupadorArticulo.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Agrupador") + "\n";
                errorAgrup.SetError(tbClaveAgrupadorArticulo, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveAgrupadorArticulo.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Agrupador") + "\n";
                    errorAgrup.SetError(tbClaveAgrupadorArticulo, Errores.NO_ALFANUMERICO);
                }
            }

            /*if (string.IsNullOrWhiteSpace(tbDescripcionAgrupadorArticulo.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorAgrup.SetError(tbDescripcionAgrupadorArticulo, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionAgrupadorArticulo.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorAgrup.SetError(tbDescripcionAgrupadorArticulo, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }*/

            if (Convert.ToInt32(cmbFamilia.SelectedValue) == 0)
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Familia") + "\n";
                errorAgrup.SetError(cmbFamilia, Errores.ELEGIR_OPCION);
            }
            if (string.IsNullOrWhiteSpace(alerta))
            {
                return true;
            }
            else
            {
                MessageBox.Show(alerta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void limpiar()
        {
            tbClaveAgrupadorArticulo.Text = "";
            tbClaveAgrupadorArticulo.Enabled = true;
            tbDescripcionAgrupadorArticulo.Text = "";
            tbDescripcionAgrupadorArticulo.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            cmbFamilia.SelectedIndex = 0;
            editar = false;
            btnGuardar.Text = "Guardar";

            tbClaveAgrupadorArticulo.Focus();

            errorAgrup.SetError(tbClaveAgrupadorArticulo, "");
            errorAgrup.SetError(tbDescripcionAgrupadorArticulo, "");
            errorAgrup.SetError(cmbFamilia, "");
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void WFAgrupadorArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                btnGuardar_Click(sender, e);             
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void busquedaPorClave(Object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbClaveAgrupadorArticulo.Text))
            {
                errorAgrup.SetError(tbClaveAgrupadorArticulo, Errores.NO_VACIO);
            }
            else
            {
                errorAgrup.SetError(tbClaveAgrupadorArticulo, "");
                Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorClave(tbClaveAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    AgrupadorArticulo agrupadorArticulo = result.getResult();
                    pintarAgrupador(agrupadorArticulo);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void busquedaPorDescripcion(Object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDescripcionAgrupadorArticulo.Text))
            {
                errorAgrup.SetError(tbDescripcionAgrupadorArticulo, Errores.NO_VACIO);
            }
            else
            {
                errorAgrup.SetError(tbDescripcionAgrupadorArticulo, "");

                Result<AgrupadorArticulo> result = iAgrupadorArticulo.consultarPorDescripcion(tbDescripcionAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    AgrupadorArticulo agrupadorArticulo = result.getResult();
                    pintarAgrupador(agrupadorArticulo);
                }
                else
                {
                    Error error = result.getError();
                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void pintarAgrupador(AgrupadorArticulo agrupadorArticulo)
        {
            idAgrupador = agrupadorArticulo.IdAgrupadorArticulo;
            tbClaveAgrupadorArticulo.Text = agrupadorArticulo.Clave;
            tbDescripcionAgrupadorArticulo.Text = agrupadorArticulo.Descripcion;
            tbClaveAgrupadorArticulo.Enabled = false;
            chkActivo.Checked = agrupadorArticulo.Alta;
            chkActivo.Enabled = true;
            cmbFamilia.SelectedValue = agrupadorArticulo.IdFamilia;
            editar = true;
            btnGuardar.Text = "Actualizar";

            errorAgrup.SetError(tbClaveAgrupadorArticulo,"");
            errorAgrup.SetError(tbDescripcionAgrupadorArticulo, "");
            errorAgrup.SetError(cmbFamilia, "");
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                String _clave = tbClaveAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcion = tbDescripcionAgrupadorArticulo.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                int _idFamilia = (int)cmbFamilia.SelectedValue;
                if (editar)
                {
                    AgrupadorArticulo agrupadorArticulo = new AgrupadorArticulo(_idFamilia, _clave, _descripcion, _activo);
                    Result<int> result = iAgrupadorArticulo.actualizar(agrupadorArticulo, idAgrupador);
                    if (result.isSuccess())
                    {
                        //pintarAgrupador(agrupadorArticulo);
                        limpiar();
                        MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    AgrupadorArticulo agrupadorArticulo = new AgrupadorArticulo(_idFamilia, _clave, _descripcion, _activo);
                    Result<int> result = iAgrupadorArticulo.guardar(agrupadorArticulo);
                    if (result.isSuccess())
                    {
                        //pintarAgrupador(agrupadorArticulo);
                        limpiar();
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void validarEleccion(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbFamilia.SelectedValue) == 0)
            {
                errorAgrup.SetError(cmbFamilia, Errores.ELEGIR_OPCION);
            }
            else
            {
                errorAgrup.SetError(cmbFamilia, "");
            }
        }
    }
}
