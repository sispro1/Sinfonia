using Core;
using Core.Auxiliares;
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

namespace WindowsForms.Catalogo
{
    public partial class WFFormasPago : WindowsFormMonitoreable
    {
        bool editar;
        IFormaDePagoRepositorio iFormaPago;

        public WFFormasPago(IFormaDePagoRepositorio iFormaPago)
        {
            this.iFormaPago = iFormaPago;
            this.editar = false;
            InitializeComponent();
        }

        private void fldDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            /*if (e.KeyChar == '\r') // Si presionan enter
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
            }*/
        }

        private void consultarPorDescripcion()
        {
            if (!string.IsNullOrWhiteSpace(fldDescripcion.Text))
            {
                errorProvider1.SetError(fldDescripcion, "");
                String descripcion = fldDescripcion.Text;
                Result<FormaDePago> res = iFormaPago.consultarPorDescripcion(descripcion);
                if (res.isSuccess())
                {
                    FormaDePago fdp = (FormaDePago)res.getResult();
                    activarEdicion(fdp);
                }
                else
                {
                    if (res.getError()._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                errorProvider1.SetError(fldDescripcion, Errores.NO_VACIO);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                desactivarEdicion();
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

        private void chkDebito_change(object sender, EventArgs e)
        {
            fldComisionDebito.Enabled = chkDebito.Checked;
            if (!chkDebito.Checked)
            {
                fldComisionDebito.Text = "";
                errorProvider1.SetError(fldComisionDebito, "");
            }
            else
            {
                chkCredito.Checked = false;
            }
            
        }

        private void chkCredito_change(object sender, EventArgs e)
        {
            fldComisionCredito.Enabled = chkCredito.Checked;
            if (!chkCredito.Checked)
            {
                fldComisionCredito.Text = "";
                errorProvider1.SetError(fldComisionCredito, "");
            }
            else
            {
                chkDebito.Checked = false;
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
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.formaPago, EsquemaPermisos.edicion, "Autorización para editar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
                else
                {
                    ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.formaPago, EsquemaPermisos.alta, "Autorización para guardar.");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                    control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                    control.verificaAutorizacion();
                }
            }
        }

        private bool validarCampos()
        {
            string alerta = "";

            /*if (string.IsNullOrWhiteSpace(fldDescripcion.Text))
            {
                alerta = Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(fldDescripcion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(fldDescripcion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(fldDescripcion, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }*/

            if (string.IsNullOrWhiteSpace(fldClave.Text))
            {
                alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                errorProvider1.SetError(fldClave, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(fldClave.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                    errorProvider1.SetError(fldClave, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (chkDebito.Checked)
            {
                if (string.IsNullOrWhiteSpace(fldComisionDebito.Text))
                {
                    alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Comisión Débito") + "\n";
                    errorProvider1.SetError(fldComisionDebito, Errores.NO_VACIO);
                }
                else
                {
                    decimal comision = Convert.ToDecimal(fldComisionDebito.Text);
                    if (comision < 0 || comision > 100)
                    {
                        alerta += "Comisión Débito debe de ser entre 0 y 100\n";
                        errorProvider1.SetError(fldComisionDebito, Errores.PORCENTAJE_0_A_100);
                    }
                }
            }
            if (chkCredito.Checked)
            {
                if (string.IsNullOrWhiteSpace(fldComisionCredito.Text))
                {
                    alerta += Errores.NO_VACIO_CAMPO.Replace(":campo", "Comisión Crédito") + "\n";
                    errorProvider1.SetError(fldComisionCredito, Errores.NO_VACIO);
                }
                else
                {
                    decimal comision = Convert.ToDecimal(fldComisionCredito.Text);
                    if (comision < 0 || comision > 100)
                    {
                        alerta += "Comisión Crédito debe de ser entre 0 y 100\n";
                        errorProvider1.SetError(fldComisionCredito, Errores.PORCENTAJE_0_A_100);
                    }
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
                String descripcion = fldDescripcion.Text.Trim();
                String clave = fldClave.Text.Trim();
                bool activo = chkActivo.Checked;
                bool referencia = chkReferencia.Checked;
                bool cambio = chkCambio.Checked;
                bool cambioForma = chkCambioFormas.Checked;
                bool credito = chkCredito.Checked;
                bool debito = chkDebito.Checked;
                bool repetir = chkRepetir.Checked;
                bool banco = chkNombreBanco.Checked;
                bool punto = chkUsoPunto.Checked;
                bool enlace = chkEnlace.Checked;
                bool abreCajon = chkAbreCajon.Checked;
                decimal comision = fldComisionCredito.Text.Length != 0 ? Decimal.Parse(fldComisionCredito.Text) : fldComisionDebito.Text.Length != 0 ? Decimal.Parse(fldComisionDebito.Text) : 0;
                FormaDePago fdp = new FormaDePago(0, descripcion, referencia, cambio, cambioForma, repetir, punto, banco, debito, credito, enlace, comision, clave, DateTime.Now, activo, abreCajon);
                Result<int> res = null;
                if (!editar)
                {
                    res = iFormaPago.guardar(fdp);
                    if (res.isSuccess())
                    {
                        MessageBox.Show("Guardado con exito", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        desactivarEdicion();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    res = iFormaPago.actualizar(fdp);
                    if (res.isSuccess())
                    {
                        MessageBox.Show("Actualizado con exito", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        desactivarEdicion();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void fldDescripcion_keyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), //Implementación de la busqueda
                    EsquemaBusquedaAvanzada.FormasPago, //El catalogo en cuestion, basta con buscar su catalogo dentro de EsquemaCatalogos
                    fldDescripcion.Text); //La captura inicial que haga el usuario
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(mostrarID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }            
        }

        public void mostrarID(string ID)//ID es el id del elemento que el usuario seleccione, en esta funcion realizarían la busqueda por ID de sus interfaces
        {
            Result<FormaDePago> res = iFormaPago.consultarPorId(Convert.ToInt16(ID));
            if (res.isSuccess())
            {
                activarEdicion(res.getResult());
            }
            else
            {
                MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void activarEdicion(FormaDePago fdp)
        {
            fldDescripcion.Text = fdp.descripcion;
            fldClave.Text = fdp.claveSAT;
            fldClave.Enabled = false;
            fldDescripcion.Enabled = false;
            chkActivo.Checked = fdp.activo;
            chkActivo.Enabled = true;

            chkReferencia.Checked = fdp.referencia;
            chkCambio.Checked = fdp.daCambio;
            chkCambioFormas.Checked = fdp.daCambioCualquierFp;
            chkUsoPunto.Checked = fdp.usadaEnPuntoVenta;
            chkNombreBanco.Checked = fdp.pideBanco;
            chkDebito.Checked = fdp.esTarjeta;
            chkCredito.Checked = fdp.esCredito;
            chkEnlace.Checked = fdp.enlaceBanco;
            chkRepetir.Checked = fdp.repetirForma;
            chkAbreCajon.Checked = fdp.abreCajon;

            if (chkCredito.Checked)
            {
                fldComisionCredito.Text = fdp.porcentajeCargo.ToString();
                fldComisionCredito.Enabled = true;
                fldComisionDebito.Enabled = false;
            }
            else if (chkDebito.Checked)
            {
                fldComisionDebito.Text = fdp.porcentajeCargo.ToString();
                fldComisionCredito.Enabled = false;
                fldComisionDebito.Enabled = true;
            }

            editar = true;
            btnGuardar.Text = "Actualizar";
        }

        public void desactivarEdicion()
        {            
            fldDescripcion.Text = "";
            fldClave.Text = "";
            fldComisionCredito.Text = "";
            fldComisionDebito.Text = "";
            fldDescripcion.Enabled = true;
            fldClave.Enabled = true;

            fldDescripcion.Focus();

            errorProvider1.SetError(fldDescripcion, "");
            errorProvider1.SetError(fldClave, "");
            errorProvider1.SetError(fldComisionDebito, "");
            errorProvider1.SetError(fldComisionCredito, "");

            chkActivo.Checked = true;
            chkCambio.Checked = false;
            chkCambioFormas.Checked = false;
            chkCredito.Checked = false;
            chkDebito.Checked = false;
            chkEnlace.Checked = false;
            chkNombreBanco.Checked = false;
            chkReferencia.Checked = false;
            chkRepetir.Checked = false;
            chkUsoPunto.Checked = false;
            chkAbreCajon.Checked = false;

            chkActivo.Enabled = false;
            chkCredito.Enabled = true;
            chkDebito.Enabled = true;

            btnGuardar.Text = "Guardar";
            editar = false;
        }

        void WFFormaDePago1_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
         {
            if (e.Control && e.KeyCode == Keys.Q) 
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                btnLimpiar_Click(sender,e);
            } 
            if (e.Control && e.KeyCode == Keys.G) 
            {
                guardar();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
         }

        private void fldDescripcion_Leave(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        private void fldClave_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(fldClave.Text))
            {
                errorProvider1.SetError(fldClave, "");
            }
            else
            {
                errorProvider1.SetError(fldClave, Errores.NO_VACIO);
            }
        }

        private void fldComisionCredito_KeyPress(object sender, KeyPressEventArgs e)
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
                Regex Val = new Regex(@"^[0-9]{1,2}([.][0-9]{0,2})?$");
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

        private void fldComisionDebito_KeyPress(object sender, KeyPressEventArgs e)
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
                Regex Val = new Regex(@"^[0-9]{1,2}([.][0-9]{0,2})?$");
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

        private void fldComisionCredito_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(fldComisionCredito.Text))
            {
                errorProvider1.SetError(fldComisionCredito, "");
            }
            else
            {
                errorProvider1.SetError(fldComisionCredito, Errores.NO_VACIO);
            }
        }

        private void fldComisionDebito_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(fldComisionDebito.Text))
            {
                errorProvider1.SetError(fldComisionDebito, "");
            }
            else
            {
                errorProvider1.SetError(fldComisionDebito, Errores.NO_VACIO);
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
                if (tb == fldComisionDebito || tb == fldComisionCredito)
                {
                    decimal comision;
                    bool esDecimal = decimal.TryParse(tb.Text, out comision);
                    if (esDecimal)
                    {
                        if (!(comision < 100))
                        {
                            tb.Text = "99.99";
                        }
                        else if (comision < 0)
                        {
                            tb.Text = "0";
                        }
                    }
                    else
                    {
                        tb.Text = "";
                    }
                }
            }
        }

        private void fldClave_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }
    }
}
