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
    public partial class WFCatalogoImpuestos : WindowsFormMonitoreable
    {
        public bool editar;
        public  IImpuestoRespositorio iImpuestoRepositorio;
        private ControlAutorizacionesIU control;

        public WFCatalogoImpuestos(IImpuestoRespositorio iImpuestoRepositorio)
        {
            this.iImpuestoRepositorio = iImpuestoRepositorio;
            InitializeComponent();
        }

        private void tb_TextChanged(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider1.SetError(tb, "");
            }
            else
            {
                errorProvider1.SetError(tb, Errores.NO_VACIO);
            }
        }

        void WFCatalogoImpuestos_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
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

        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void limpiar()
        {            
            tbDescripcion.Text = "";
            tbDescripcion.Enabled = true;
            tbClaveSAT.Text = "";
            tbClaveSAT.Enabled = true;
            tbTasa.Text = "";
            chkActivo.Checked = true;
            chkActivo.Enabled = false;
            tbDescripcion.Focus();
            errorProvider1.SetError(tbDescripcion, "");
            errorProvider1.SetError(tbClaveSAT, "");
            errorProvider1.SetError(tbTasa, "");
            editar = false;
            btnGuardar.Text = "Guardar";
        }

        private void guardar()
        {
            if (validarCampos())
            {
                string mensaje;
                if (editar)
                {
                    mensaje = "Autorización Actualizar";
                    control = new ControlAutorizacionesIU(EsquemaModulos.impuesto, EsquemaPermisos.edicion, mensaje);//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                else
                {
                    mensaje = "Autorización Guardar";
                    control = new ControlAutorizacionesIU(EsquemaModulos.impuesto, EsquemaPermisos.alta, mensaje);//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                }
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
                control.verificaAutorizacion();
            }
        }

        private bool validarCampos()
        {
            String alerta = "";
            if (String.IsNullOrWhiteSpace(tbDescripcion.Text))
            {
                alerta = alerta + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                errorProvider1.SetError(tbDescripcion, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumericoConEspacio(tbDescripcion.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO.Replace(":campo", "Descripción") + "\n";
                    errorProvider1.SetError(tbDescripcion, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                }
            }
            if (String.IsNullOrWhiteSpace(tbClaveSAT.Text))
            {
                alerta = alerta + Errores.NO_VACIO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                errorProvider1.SetError(tbClaveSAT, Errores.NO_VACIO);
            }
            else
            {
                if (!Validador.esAlfanumerico(tbClaveSAT.Text))
                {
                    alerta += Errores.NO_ALFANUMERICO_CAMPO.Replace(":campo", "Clave SAT") + "\n";
                    errorProvider1.SetError(tbClaveSAT, Errores.NO_ALFANUMERICO);
                }
            }
            if (string.IsNullOrWhiteSpace(tbTasa.Text.Trim()))
            {
                alerta = alerta + Errores.NO_VACIO_CAMPO.Replace(":campo", "Tasa") + "\n";
                errorProvider1.SetError(tbTasa, Errores.NO_VACIO);
            }else{
                Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$");
                if (!Val.IsMatch(tbTasa.Text))
                {
                    alerta += Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Tasa") + "\n";
                    errorProvider1.SetError(tbTasa, Errores.NO_DECIMAL_POSITIVO);
                }
                else {
                    decimal _tasa = Convert.ToDecimal(tbTasa.Text);
                    if (_tasa > 100 || _tasa < 0)
                    {
                        alerta += Errores.PORCENTAJE_0_A_100.Replace(":campo", "Tasa") + "\n";
                        errorProvider1.SetError(tbTasa, Errores.PORCENTAJE_0_A_100.Replace(":campo ", ""));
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

        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                decimal _tasa = Convert.ToDecimal(tbTasa.Text);
                String _descripcion = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
                bool _activo = chkActivo.Checked;
                string _claveSAT = tbClaveSAT.Text;
                if (editar)
                {
                    Impuesto impuesto = new Impuesto(_descripcion, _tasa, _activo, _claveSAT);
                    Result<int> result = iImpuestoRepositorio.actualizar(impuesto);
                    if (result.isSuccess())
                    {                    
                        MessageBox.Show("Actualizado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Impuesto impuesto = new Impuesto(_descripcion, _tasa, _activo, _claveSAT);
                    Result<int> result = iImpuestoRepositorio.guardar(impuesto);
                    if (result.isSuccess())
                    {
                        MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        limpiar();
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cerrar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea limpiar?", "Limpiar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                limpiar();
            }
        }

        private void tbDescripcion_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
        }

        private void consultarPorDescripcion()
        {
            string descripcion = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                errorProvider1.SetError(tbDescripcion, "");
                Result<Impuesto> result = iImpuestoRepositorio.consultarPorDescripcion(descripcion);
                if (result.isSuccess())
                {
                    Impuesto impuesto = result.getResult();
                    tbDescripcion.Text = impuesto.Descripcion;
                    tbDescripcion.Enabled = false;
                    tbClaveSAT.Text = impuesto.ClaveSAT;
                    tbClaveSAT.Enabled = false;
                    tbTasa.Text = impuesto.Tasa.ToString();
                    chkActivo.Checked = impuesto.Activo;
                    editar = true;
                    btnGuardar.Text = "Actualizar";
                    chkActivo.Enabled = true;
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
            else
            {
                errorProvider1.SetError(tbDescripcion, Errores.NO_VACIO);
                chkActivo.Enabled = false;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        void tbDescripcion_KeyPress(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string descripcion = tbDescripcion.Text.TrimStart().TrimEnd().ToUpper();
                WFBusquedaAvanzadaCatalogos busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(
                    new DAOBusquedaAvanzadaCatalogos(), 
                    EsquemaBusquedaAvanzada.Impuestos,
                    descripcion);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID); //mostrarID es el nombre de la función que va a recibir el ID del elemento que seleccione el usuario
                busquedaAvanzada.ShowDialog();//Mostar la ventana
            }
        }

        private void consultarPorID(string ID)
        {
            Result<Impuesto> result = iImpuestoRepositorio.consultarPorId(Convert.ToInt32(ID));
            if (result.isSuccess())
            {
                Impuesto impuesto = result.getResult();
                tbDescripcion.Text = impuesto.Descripcion;
                tbDescripcion.Enabled = false;
                tbClaveSAT.Text = impuesto.ClaveSAT;
                tbClaveSAT.Enabled = false;
                tbTasa.Text = impuesto.Tasa.ToString();
                chkActivo.Checked = impuesto.Activo;
                editar = true;
                btnGuardar.Text = "Actualizar";
                chkActivo.Enabled = true;
                errorProvider1.SetError(tbDescripcion, "");
                errorProvider1.SetError(tbTasa, "");
                errorProvider1.SetError(tbClaveSAT, "");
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

        void tbDescripcion_LostFocus(object sender, System.EventArgs e)
        {
            consultarPorDescripcion();
        }

        void tbTasa_Leave(object sender, System.EventArgs e)
        {
            string tasa = tbTasa.Text;
            if (!string.IsNullOrWhiteSpace(tasa))
            {
                decimal _tasa;
                if (Decimal.TryParse(tbTasa.Text, out _tasa))
                {
                    if (_tasa > 100 || _tasa < 0)
                    {
                        errorProvider1.SetError(tbTasa, "Tasa tiene que ser un valor entre 0 y 100");
                    }
                    else
                    {
                        errorProvider1.SetError(tbTasa, "");
                    }
                }
                else {
                    errorProvider1.SetError(tbTasa,Errores.NO_DECIMAL_POSITIVO);
                }
                
            }
            else
            {
                errorProvider1.SetError(tbTasa, Errores.NO_VACIO);
            }
        }

        void tbTasa_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            Regex Val = new Regex(@"^[0-9]{1,8}([.][0-9]{0,4})?$");
            if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        void tbClaveSAT_Leave(object sender, System.EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbClaveSAT.Text))
            {
                errorProvider1.SetError(tbClaveSAT, "");
            }
            else
            {
                errorProvider1.SetError(tbClaveSAT, Errores.NO_VACIO);
            }
        }

        void tbClaveSAT_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
