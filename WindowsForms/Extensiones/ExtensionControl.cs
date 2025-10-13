using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Extensiones
{
    public static class ExtensionControl
    {
        public static string ValidaCampoVacio(this Control control, ErrorProvider proveedorErrores) {
            switch(control.GetType().Name){
                case "TextBox":
                    TextBox tb = (TextBox)control;
                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        proveedorErrores.SetError(tb, Errores.NO_VACIO);
                        return Errores.NO_VACIO_CAMPO;
                    }
                    else {
                        proveedorErrores.SetError(tb, "");
                        return "";
                    }
                case "ComboBox":
                    ComboBox cb = (ComboBox)control;
                    if (cb.SelectedIndex == 0|| cb.SelectedIndex <0)
                    {
                        proveedorErrores.SetError(cb, Errores.NO_VACIO);
                        return Errores.NO_VACIO_CAMPO;
                    }
                    else {
                        proveedorErrores.SetError(cb, "");
                        return "";
                    }
                default:
                    return "";
            }
        }
        public static string ValidaAlfanumerico(this Control control, ErrorProvider proveedorErrores)
        {
            if (control.GetType().Equals(typeof(TextBox)))
            {
                if (!Validador.esAlfanumerico(control.Text))
                {
                    proveedorErrores.SetError(control, Errores.NO_ALFANUMERICO);
                    return Errores.NO_ALFANUMERICO_CAMPO;
                }
                else
                {
                    proveedorErrores.SetError(control, "");
                    return "";
                }
            }
            else
            {
                return "";
            }
        }
        public static string ValidaAlfanumericoConEspacio(this Control control, ErrorProvider proveedorErrores)
        {
            if (control.GetType().Equals(typeof(TextBox)))
            {
                if (!Validador.esAlfanumericoConEspacio(control.Text))
                {
                    proveedorErrores.SetError(control, Errores.NO_ALFANUMERICO_CON_ESPACIO);
                    return Errores.NO_ALFANUMERICO_CON_ESPACIO_CAMPO;
                }
                else
                {
                    proveedorErrores.SetError(control, "");
                    return "";
                }
            }
            else
            {
                return "";
            }
        }
        public static string ValidaAlfanumericoConComa(this Control control, ErrorProvider proveedorErrores)
        {
            if (control.GetType().Equals(typeof(TextBox)))
            {
                if (!Validador.esAlfanumericoConComa(control.Text))
                {
                    proveedorErrores.SetError(control, Errores.NO_ALFANUMERICO_CON_COMA);
                    return Errores.NO_ALFANUMERICO_CON_COMA_CAMPO;
                }
                else
                {
                    proveedorErrores.SetError(control, "");
                    return "";
                }
            }
            else
            {
                return "";
            }
        }
    }
}
