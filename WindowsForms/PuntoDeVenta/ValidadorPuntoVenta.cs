using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ValidadorPuntoVenta
    {
        TextBox tbRZCliente;
        TextBox tbRFCCliente;
        TextBox tbCodigoArticulo;
        TextBox tbNombreArticulo;
        TextBox tbCant;
        TextBox tbReferencia;
        TextBox tbImporte;
        ComboBox cmbTipoPago;
        ErrorProvider er;

        public ValidadorPuntoVenta(TextBox _tbCodigoArticulo, TextBox _tbNombreArticulo, TextBox _tbCant, ErrorProvider _er, TextBox _tbReferencia, TextBox _tbImporte, ComboBox _cmbTipoPago, TextBox _tbRZCliente, TextBox _tbRFCCliente)
        {
            this.er               = _er;
            this.tbRZCliente      = _tbRZCliente;
            this.tbRFCCliente     = _tbRFCCliente;
            this.tbCodigoArticulo = _tbCodigoArticulo;
            this.tbNombreArticulo = _tbNombreArticulo;
            this.tbCant           = _tbCant;
            this.tbReferencia     = _tbReferencia;
            this.tbImporte        = _tbImporte;
            this.cmbTipoPago      = _cmbTipoPago;

            this.tbRZCliente.Leave            += new System.EventHandler(this.validarCampo);
            this.tbRZCliente.TextChanged      += new System.EventHandler(this.validarCampo);
            this.tbRFCCliente.Leave           += new System.EventHandler(this.validarCampo);
            this.tbRFCCliente.TextChanged     += new System.EventHandler(this.validarCampo);
            this.tbCodigoArticulo.Leave       += new System.EventHandler(this.validarCampo);
            this.tbCodigoArticulo.TextChanged += new System.EventHandler(this.validarCampo);
            this.tbCant.Leave                 += new System.EventHandler(this.validarCampo);
            this.tbCant.TextChanged           += new System.EventHandler(this.validarCampo);
            this.tbCant.KeyPress              += new System.Windows.Forms.KeyPressEventHandler(this.textBoxKeyPress);
            this.tbReferencia.Leave           += new System.EventHandler(this.validarCampo);
            this.tbReferencia.TextChanged     += new System.EventHandler(this.validarCampo);
            this.tbImporte.Leave              += new System.EventHandler(this.validarCampo);
            this.cmbTipoPago.Leave            += new System.EventHandler(this.controlLeave);
            this.cmbTipoPago.TextChanged      += new System.EventHandler(this.controlLeave);
            //this.tbImporte.TextChanged += new System.EventHandler(this.validarCampo);
        }

        public  bool validarSeccionArticulo()
        {
            try
            {
                bool valido    = true;
                string mensaje = "";

                if (string.IsNullOrWhiteSpace(tbCodigoArticulo.Text))
                {
                    er.SetError(tbCodigoArticulo, Errores.NO_VACIO);
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Artículo") + "\n";
                    valido  = false;
                }

                if (string.IsNullOrWhiteSpace(tbNombreArticulo.Text))
                {
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Descripcion Artículo") + "\n";
                    valido  = false;
                }

                if (!tbCant.Text.Trim().Equals(""))
                    if (!Validador.esNumerico(tbCant.Text))
                    {
                        mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad Compra") + "\n";
                        er.SetError(tbCant, Errores.NO_NUMERICO);
                        valido = false;
                    }
                if (!valido)
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return valido;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en validarSeccionArticulo y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool validarAgregarPago(bool pideReferencia)
        {
            try
            {
                bool valido    = true;
                string mensaje = "";

                if (pideReferencia && string.IsNullOrWhiteSpace(tbReferencia.Text) && tbReferencia.Visible)
                {
                    er.SetError(tbReferencia, Errores.NO_VACIO);
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Referencia") + "\n";
                    valido  = false;
                }

                if (string.IsNullOrWhiteSpace(tbImporte.Text) &&tbImporte.Enabled==true)
                {
                    er.SetError(tbImporte, Errores.NO_VACIO);
                    mensaje = mensaje + Errores.NO_VACIO_CAMPO.Replace(":campo", "Importe") + "\n";
                    valido  = false;
                }
                else if (!Validador.esNumerico(tbImporte.Text) &&tbImporte.Enabled==true)
                {
                    mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Importe") + "\n";
                    er.SetError(tbCant, Errores.NO_NUMERICO);
                    valido = false;
                }

                if (!valido)
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return valido;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en validarAgregarPago y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void validarCampo(object sender, EventArgs e)
        {
            try
            {
                if (sender.GetType() == typeof(TextBox))
                {
                    TextBox tb = (TextBox)sender;

                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        if (!tb.Name.Equals("tbCant"))
                            er.SetError(tb, Errores.NO_VACIO);
                        else
                            er.SetError(tb, "");
                    }
                    else
                    {
                        er.SetError(tb, "");

                        if (tb.Name.Equals("tbCodigoArticulo") || tb.Name.Equals("tbReferencia") || tb.Name.Equals("tbRFCCliente"))
                        {
                            if (!Validador.esAlfanumerico(tb.Text))
                            {
                                er.SetError(tb, Errores.NO_ALFANUMERICO);
                                return;
                            }
                            else
                            {
                                er.SetError(tb, "");
                            }
                        }

                        if (tb.Name.Equals("tbRZCliente"))
                        {
                            if (!Validador.esAlfanumericoConEspacio(tb.Text))
                            {
                                er.SetError(tb, Errores.NO_ALFANUMERICO);
                                return;
                            }
                            else
                            {
                                er.SetError(tb, "");
                            }
                        }

                        if (tb.Name.Equals("tbCant") || tb.Name.Equals("tbImporte"))
                        {
                            if (!Validador.esNumerico(tb.Text))
                            {
                                er.SetError(tb, Errores.NO_NUMERICO);
                                return;
                            }
                            else
                            {
                                er.SetError(tb, "");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en validarCampo y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void controlLeave(object sender, EventArgs e)
        {
            try
            {
                if (sender.GetType() == typeof(ComboBox))
                {
                    ComboBox cmb = (ComboBox)sender;

                    if (!cmb.Name.Equals("cmbTipoDePago"))
                    {
                        if (cmb.SelectedIndex == 0)
                        {
                            er.SetError(cmb, Errores.ELEGIR_OPCION);
                        }
                        else
                        {
                            er.SetError(cmb, "");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en controlLeave y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxKeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                TextBox tb   = (TextBox)sender;
                int position = tb.SelectionStart;
                String texto = tb.Text;
                texto        = texto.Insert(position, "" + e.KeyChar);
                bool valido  = false;

                switch (tb.Name)
                {
                    case "tbCant":
                        Regex val = new Regex(@"^[0-9]{0,4}([.][0-9]{0,2})?$");
                        if (val.IsMatch(texto) || Char.IsControl(e.KeyChar))
                        {
                            valido = true;
                        }
                        break;

                    default:
                        valido = false;
                        break;
                }

                if (valido)
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en textBoxKeyPress y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool camposArticuloValidos(bool unidadPesable, bool esRecarga,bool esServicio, bool esEdicion)
        {
            try
            {
                string mensaje   = "";
                decimal cantidad = 0;

                if (decimal.TryParse(tbCant.Text, out cantidad))
                {
                    if ((esEdicion && cantidad < 0) || (!esEdicion && cantidad <= 0))
                    {
                        if (unidadPesable)
                        {
                            mensaje += Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        }
                        else
                        {
                            mensaje += Errores.NO_ENTERO_POSITIVO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                        }
                    }
                    else
                    {
                        if (esRecarga && cantidad != 1)
                        {
                            mensaje += Errores.RECARGA_SOLO_CANTIDAD_1 + "\n";
                        }

                        if(esServicio && cantidad != 1)
                        {
                            mensaje += "Solo puedes pagar un servicio por ticket \n";
                        }
                    }
                }
                else
                {
                    mensaje = Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Cantidad") + "\n";
                }

                if (tbCodigoArticulo.Text.Equals(""))
                {
                    mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Artículo") + "\n";
                }

                if (tbNombreArticulo.Text.Equals(""))
                {
                    mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Nombre Artículo") + "\n";
                }

                if (mensaje.Equals(""))
                {
                    return true;
                }
                else
                {
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en camposArticuloValidos y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void limpiarErrorProvider()
        {
            er.SetError(tbRZCliente, "");
            er.SetError(tbRFCCliente, "");
            er.SetError(tbCodigoArticulo, "");
            er.SetError(tbNombreArticulo, "");
            er.SetError(tbCant, "");
            er.SetError(tbReferencia, "");
            er.SetError(tbImporte, "");
            er.SetError(cmbTipoPago, "");
        }
    }
}