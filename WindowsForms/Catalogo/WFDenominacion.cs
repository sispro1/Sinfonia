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
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFDenominacion : WindowsFormMonitoreable
    {
        public IDenominacion iDenominacion;
        public bool editar;

        public WFDenominacion(IDenominacion iDenominacion)
        {
            this.iDenominacion = iDenominacion;
            InitializeComponent();
        }

        private void tbDescripcionDenominacion_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r') // Si presionan enter
            {
                consultarPorDescripcion();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
            if (e.KeyChar == 36)
            {
                e.Handled = false;
            }
            if (e.KeyChar == 44)
            {
                e.Handled = false;
            }
            if (e.KeyChar == 46)
            {
                e.Handled = false;
            }
        }

        private void consultarPorDescripcion()
        {
            string descripcion = tbDescripcionDenominacion.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                errorProvider1.SetError(tbDescripcionDenominacion, Errores.NO_VACIO);
            }
            else
            {
                errorProvider1.SetError(tbDescripcionDenominacion, "");
                Result<Denominacion> result = iDenominacion.consultarPorDescripcion(descripcion);
                if (result.isSuccess())
                {
                    Denominacion denominacion = result.getResult();
                    pintarDenominacion(denominacion);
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

        private void pintarDenominacion(Denominacion denominacion)
        {
            tbDescripcionDenominacion.Text = denominacion.descripcion;
            tbDescripcionDenominacion.Enabled = false;
            tbMontoDenominacion.Text = denominacion.monto.ToString();
            chkActivo.Checked = denominacion.activo;
            chkActivo.Enabled = true;
            editar = true;
            btnGuardar.Text = "Actualizar";
        }

        private void tbDescripcionDenominacion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionDenominacion.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.Denominaciones, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    descripcion); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorId); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorId(string ID)
        {
            Result<Denominacion> result = iDenominacion.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Denominacion denominacion = result.getResult();
                pintarDenominacion(denominacion);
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

        private void tbMontoDenominacion_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void guardar()
        {
            if (validarCampos())
            {
                if (editar)
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.denominacion, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.denominacion, EsquemaPermisos.alta, "Autorizacion para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";
            if (string.IsNullOrWhiteSpace(tbDescripcionDenominacion.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcionDenominacion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacioySignoPesos(tbDescripcionDenominacion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcionDenominacion, Errores.NO_ALFANUMERICO_CON_COMA_PUNTO_PESOS);
                }
            }
            if (string.IsNullOrWhiteSpace(tbMontoDenominacion.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Monto") + "\n";
                errorProvider1.SetError(tbMontoDenominacion, Errores.NO_VACIO);
            }
            else
            {
                int monto;
                if (int.TryParse(tbMontoDenominacion.Text, out monto))
                {
                    if (monto < 1)
                    {
                        alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Monto") + "\n";
                        errorProvider1.SetError(tbMontoDenominacion, Errores.SOLO_ENTERO_POSITIVO);
                    }
                }
                else
                {
                    alerta += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Monto") + "\n";
                    errorProvider1.SetError(tbMontoDenominacion, Errores.SOLO_ENTERO_POSITIVO);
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
                if (editar)
                {
                    string descripcion = tbDescripcionDenominacion.Text.TrimStart().TrimEnd().ToUpper();
                    int monto = Convert.ToInt32(tbMontoDenominacion.Text);
                    bool activo = chkActivo.Checked;
                    Denominacion denominacion = new Denominacion(descripcion, monto, activo);
                    Result<int> result = iDenominacion.actualizar(denominacion);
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
                    string descripcion = tbDescripcionDenominacion.Text.TrimStart().TrimEnd().ToUpper();
                    int monto = Convert.ToInt32(tbMontoDenominacion.Text);
                    Denominacion denominacion = new Denominacion(descripcion, monto, true);
                    Result<int> result = iDenominacion.guardar(denominacion);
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
            editar = false;
            tbDescripcionDenominacion.Text = "";
            tbDescripcionDenominacion.Enabled = true;
            tbMontoDenominacion.Text = "";
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            btnGuardar.Text = "Guardar";
            tbDescripcionDenominacion.Focus();
            errorProvider1.SetError(tbDescripcionDenominacion, "");
            errorProvider1.SetError(tbMontoDenominacion, "");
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

        private void tbDescripcionDenominacion_Leave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        private void tbMontoDenominacion_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbMontoDenominacion.Text))
            {
                errorProvider1.SetError(tbMontoDenominacion, ""); 
            }
            else
            {
                errorProvider1.SetError(tbMontoDenominacion, Errores.NO_VACIO);
            }
        }

        private void WFDenominaciones_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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
