using Core;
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
using Repositorio.Catalogo;
using Core.Auxiliares;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFFamilias : WindowsFormMonitoreable
    {
        public IFamilia iFamilias;
        private bool editar;
        private int idFamilia;
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;

        public WFFamilias(IFamilia iFamilias)
        {
            this.iFamilias = iFamilias;
            InitializeComponent();
            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
        }

        private void guardar(bool tienePermiso)
        {
            if (tienePermiso)
            {
                String _claveFamilia = tbClaveFamilia.Text.TrimStart().TrimEnd().ToUpper();
                String _descripcionFamilia = tbDescripcionFamilia.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                if (editar) // Si es nuevo, se guarda como activo por default
                {
                    Familia familia = new Familia(_claveFamilia, _descripcionFamilia, _activo);
                    Result<int> result = iFamilias.actualizar(familia, idFamilia);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Actualizado exitoso.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else // Si no es nuevo, se actualiza la bd
                {
                    Familia familia = new Familia(_claveFamilia, _descripcionFamilia, true);
                    Result<int> result = iFamilias.guardar(familia);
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

        private void limpiar()
        {
            idFamilia = 0;
            tbClaveFamilia.Text = "";
            tbClaveFamilia.Enabled = true;
            tbDescripcionFamilia.Text = "";
            tbDescripcionFamilia.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            btnGuardar.Text = "Guardar";

            editar = false;
            tbClaveFamilia.Focus();

            proveedorErrores.SetError(tbClaveFamilia, "");
            proveedorErrores.SetError(tbDescripcionFamilia, "");
        }

        private bool camposValidos() {
            bool valido = true;
            string mensaje = "";

            if (string.IsNullOrWhiteSpace(tbClaveFamilia.Text)) {
                proveedorErrores.SetError(tbClaveFamilia,Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave Familia") +"\n";
                valido = false;
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveFamilia.Text))
                {
                    mensaje += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave Familia") + "\n";
                    proveedorErrores.SetError(tbClaveFamilia, Errores.NO_ALFANUMERICO);
                    valido = false;
                }
            }

            /*if (string.IsNullOrWhiteSpace(tbDescripcionFamilia.Text)) {
                proveedorErrores.SetError(tbDescripcionFamilia, Errores.NO_VACIO);
                mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                valido = false;
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcionFamilia.Text))
                {
                    mensaje += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    proveedorErrores.SetError(tbDescripcionFamilia, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    valido = false;
                }
            }*/

            if(!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            return valido;
        }

        private void prepararAccionGuardar() {
            if (camposValidos())
            {
                ControlAutorizacionesIU control = null;
                if (editar)
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.edicion, "Autorizacion para editar");
                }
                else
                {
                    control = new ControlAutorizacionesIU(EsquemaModulos.sucursal, EsquemaPermisos.alta, "Autorizacion para guardar");
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(guardar);
                control.verificaAutorizacion();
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

        void tbClaveFamiliaKeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                buscarClave(sender,e);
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

        void tbClaveFamiliaKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string clave = tbClaveFamilia.Text.TrimStart().TrimEnd().ToUpper();
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Familias, clave);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                busquedaAvanzada.ShowDialog();
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Familia> result = iFamilias.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Familia fam = result.getResult();
                pintarFamilia(fam);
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

        void tbDescripcionFamiliaKeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r')
            {
                buscarDescripcion(sender,e);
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

        void tbDescripcionFamiliaKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcionFamilia.Text.TrimStart().TrimEnd().ToUpper();
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Familias, descripcion);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            prepararAccionGuardar();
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

        private void buscarClave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbClaveFamilia.Text))
            {
                proveedorErrores.SetError(tbClaveFamilia, "");
                Result<Familia> result = iFamilias.consultarPorClave(tbClaveFamilia.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Familia fam = result.getResult();
                    pintarFamilia(fam);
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
            else {
                proveedorErrores.SetError(tbClaveFamilia, Errores.NO_VACIO);
            }
            
        }

        private void buscarDescripcion(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbDescripcionFamilia.Text))
            {
                proveedorErrores.SetError(tbDescripcionFamilia, "");
                Result<Familia> result = iFamilias.consultarPorDescripcion(tbDescripcionFamilia.Text.TrimStart().TrimEnd().ToUpper());
                if (result.isSuccess())
                {
                    Familia fam = result.getResult();
                    pintarFamilia(fam);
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
            else {
                proveedorErrores.SetError(tbDescripcionFamilia, Errores.NO_VACIO);
            }
            
        }

        private void validarCampo(object sender, EventArgs e) {
            if (sender.GetType() == typeof(TextBox)) {
                TextBox tb = (TextBox)sender;
                if (tb.Text.Length == 0)
                {
                    proveedorErrores.SetError(tb, Errores.NO_VACIO);
                }
                else {
                    proveedorErrores.SetError(tb,"");
                }
            }
        }

        private void pintarFamilia(Familia fam)
        {
            idFamilia = fam.ID;
            proveedorErrores.SetError(tbClaveFamilia, "");
            proveedorErrores.SetError(tbDescripcionFamilia, "");
            tbClaveFamilia.Text = fam.Clave;
            tbClaveFamilia.Enabled = false;
            tbDescripcionFamilia.Text = fam.Descripcion;
            chkActivo.Checked = fam.Activo;
            chkActivo.Enabled = true;
            editar = true;
            btnGuardar.Text = "Actualizar";
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender,e);
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                prepararAccionGuardar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
        }
    }
}
