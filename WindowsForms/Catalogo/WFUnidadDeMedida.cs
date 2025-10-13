using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Core.Modelos;
using Core.Interfaces.Repositorio;
using Repositorio.Repositorio;
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFUnidadDeMedida : WindowsFormMonitoreable
    {
        public IUnidadesDeMedida iUnidadMedida;
        private bool editar;
        public WFUnidadDeMedida(IUnidadesDeMedida iUnidadMedida)
        {
            this.iUnidadMedida = iUnidadMedida;
            InitializeComponent();
        }

        void WFUnidadDeMedida_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.G) //GUARDAR
            {
                guardar();
            }
            if (e.Control && e.KeyCode == Keys.N) //LIMPIAR
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }

        private void limpiar()
        {            
            tbUnidad.Text = "";
            tbUnidad.Enabled = true;
            tbUnidadParaFacturacion.Text = "";
            tbUnidadParaFacturacion.Enabled = true;
            chkUnidadPesable.Checked = false;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            tbUnidad.Focus();
            errorProvider1.SetError(tbUnidad, "");
            errorProvider1.SetError(tbUnidadParaFacturacion, "");
            editar = false;
            btnGuardar.Text = "Guardar";
        }

        private void guardar()
        {
            if (validarCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.unidadMedida, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.unidadMedida, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbUnidad.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Unidad") + "\n";
                errorProvider1.SetError(tbUnidad, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbUnidad.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Unidad") + "\n";
                    errorProvider1.SetError(tbUnidad, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbUnidadParaFacturacion.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Unidad para Facturación Electrónica") + "\n";
                errorProvider1.SetError(tbUnidadParaFacturacion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbUnidadParaFacturacion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Unidad para Facturación Electrónica") + "\n";
                    errorProvider1.SetError(tbUnidadParaFacturacion, Errores.NO_ALFANUMERICO);
                }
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

        private void realizarAccionGuardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                string descripcion = tbUnidad.Text.TrimStart().TrimEnd().ToUpper();
                string claveSAT = tbUnidadParaFacturacion.Text.TrimStart().TrimEnd().ToUpper();
                bool pesable = chkUnidadPesable.Checked;
                bool activo = chkActivo.Checked;
                if (editar)
                {
                    UnidadDeMedida uMedida = new UnidadDeMedida(descripcion, pesable, claveSAT, activo);
                    Result<int> result = iUnidadMedida.actualizar(uMedida);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Actualización exitosa.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    UnidadDeMedida uMedida = new UnidadDeMedida(descripcion, pesable, claveSAT, true);
                    Result<int> result = iUnidadMedida.guardar(uMedida);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Guardado exitoso.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        void tbUnidad_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorUnidad();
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

        void tbUnidad_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbUnidad.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Unidades, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<UnidadDeMedida> result = iUnidadMedida.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                UnidadDeMedida uMedida = result.getResult();
                tbUnidad.Text = uMedida.descripcion;
                tbUnidad.Enabled = false;
                tbUnidadParaFacturacion.Text = uMedida.claveSAT;
                tbUnidadParaFacturacion.Enabled = false;
                chkActivo.Checked = uMedida.activo;
                chkUnidadPesable.Checked = uMedida.pesable;
                editar = true;
                btnGuardar.Text = "Actualizar";
                chkActivo.Enabled = true;
                errorProvider1.SetError(tbUnidad, "");
                errorProvider1.SetError(tbUnidadParaFacturacion, "");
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

        void tbUnidadParaFacturacion_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorClaveSAT();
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

        private void consultarPorClaveSAT()
        {
            string claveSAT = tbUnidadParaFacturacion.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(claveSAT))
            {
                string descripcion = tbUnidad.Text;
                errorProvider1.SetError(tbUnidadParaFacturacion, "");
                Result<UnidadDeMedida> result = iUnidadMedida.consultarPorClaveSAT(claveSAT);
                if (result.isSuccess())
                {
                    UnidadDeMedida uMedida = result.getResult();
                    tbUnidad.Text = uMedida.descripcion;
                    tbUnidad.Enabled = false;
                    tbUnidadParaFacturacion.Text = uMedida.claveSAT;
                    tbUnidadParaFacturacion.Enabled = false;
                    chkActivo.Checked = uMedida.activo;
                    chkUnidadPesable.Checked = uMedida.pesable;
                    chkActivo.Enabled = true;
                    errorProvider1.SetError(tbUnidad, "");
                    errorProvider1.SetError(tbUnidadParaFacturacion, "");
                    editar = true;
                    btnGuardar.Text = "Actualizar";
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
            else
            {
                errorProvider1.SetError(tbUnidadParaFacturacion, Errores.NO_VACIO);
            }
        }

        private void consultarPorUnidad()
        {
            string descripcion = tbUnidad.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                errorProvider1.SetError(tbUnidad, "");
                string claveSAT = tbUnidadParaFacturacion.Text;
                Result<UnidadDeMedida> result = iUnidadMedida.consultarPorDescripcion(descripcion);
                if (result.isSuccess())
                {
                    UnidadDeMedida uMedida = result.getResult();
                    tbUnidad.Text = uMedida.descripcion;
                    tbUnidad.Enabled = false;
                    tbUnidadParaFacturacion.Text = uMedida.claveSAT;
                    tbUnidadParaFacturacion.Enabled = false;
                    chkActivo.Checked = uMedida.activo;
                    chkActivo.Enabled = true;
                    chkUnidadPesable.Checked = uMedida.pesable;
                    errorProvider1.SetError(tbUnidad, "");
                    errorProvider1.SetError(tbUnidadParaFacturacion, "");
                    btnGuardar.Enabled = true;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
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
            else
            {
                errorProvider1.SetError(tbUnidad, Errores.NO_VACIO);
            }
        }

        void tbUnidadParaFacturacion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string claveSAT = tbUnidadParaFacturacion.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Unidades, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    claveSAT); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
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

        private void tbUnidadParaFacturacion_Leave(object sender, EventArgs e)
        {
            consultarPorClaveSAT();
        }

        private void tbUnidad_Leave(object sender, EventArgs e)
        {
            consultarPorUnidad();
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(tb, "");
            }
        }
    }
}
