using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ConfiguradorIUPuntoVenta
    {
        public delegate void delegadoMovimientoPuntoVenta(EsquemaTipoVenta m);
        public event delegadoMovimientoPuntoVenta CambiaColorPuntoVenta;
        
        public void obtenerElementosVista(EsquemaTipoVenta movimiento, List<Control> lstControles, bool pagoVenta,int idTipoCaja)
        {
            if (CambiaColorPuntoVenta != null)
                CambiaColorPuntoVenta(movimiento);
            if (lstControles.Count > 0)
            { 
                List<Control> lstControlesEliminar = new List<Control>();
                switch (movimiento)
                { 
                   case EsquemaTipoVenta.VentaSuper:
                        if (pagoVenta)
                        {
                            foreach (Control control in lstControles)
                            {
                                switch (control.Name)
                                {
                                    case "label1":

                                        control.Text = idTipoCaja==6||idTipoCaja==7? "P.V. Súper Mascotas " : "P.V. Súper";
                                        break;
                                    case "gpVenta":
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7  ? "VENTA SUPER MASCOTAS": "VENTA SUPER";
                                        //control.BackColor = System.Drawing.SystemColors.Control;    
                                        //control.BackgroundImage = null;
                                        break;
                                    case "gpFormaPago":
                                    case "gpPago":
                                    case "btnGuardar":
                                        lstControlesEliminar.Add(control);
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        else
                        {
                            foreach (Control control in lstControles)
                            {
                                switch (control.Name)
                                {
                                    case "label1":
                                        // control.Text = "P.V. Súper";
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "P.V. Súper Mascotas" : "P.V. Súper ";
                                        break;
                                    case "gpVenta":
                                        //control.Text = "VENTA SÚPER";
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "VENTA SUPER MASCOTAS" : "VENTA SUPER";
                                        //control.BackColor = System.Drawing.SystemColors.Control;
                                        //control.BackgroundImage = null;
                                        break;
                                    case "gpPrecioSugerido":
                                    case "gpNombreProducto":
                                    case "btnGuardar":
                                        lstControlesEliminar.Add(control);
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        break;
                   case EsquemaTipoVenta.VentaMayoreo:
                        if (pagoVenta)
                        {
                            foreach (Control control in lstControles)
                            {
                                switch (control.Name)
                                {
                                    case "label1":
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "P.V. Mayoreo Mascotas": "P.V. Mayoreo";
                                        break;
                                    case "gpVenta":
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "VENTA MAYOREO MASCOTAS" : "VENTA MAYOREO";
                                        //control.BackColor = System.Drawing.SystemColors.ControlDarkDark;
                                        break;
                                    case "gpFormaPago":
                                    case "gpPago":
                                    case "btnGuardar":
                                        lstControlesEliminar.Add(control);
                                        break;
                                    default:
                                        break;
                                }
                            }
                            pagoVenta = true;
                        }
                        else
                        {
                            foreach (Control control in lstControles)
                            {
                                switch (control.Name)
                                {
                                    case "label1":
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "P.V. Mayoreo Mascotas" : "P.V. Mayoreo";
                                        break;
                                    case "gpVenta":
                                        //  control.Text = "VENTA MAYOREO";
                                        control.Text = idTipoCaja == 6 || idTipoCaja == 7 ? "VENTA MAYOREO MASCOTAS" : "VENTA MAYOREO";
                                        //control.BackColor = System.Drawing.SystemColors.ControlDarkDark;
                                        //control.BackgroundImage = WindowsForms.Properties.Resources.BeFunky_project;
                                        break;
                                    case "gpPrecioSugerido":
                                    case "gpNombreProducto":
                                    case "btnGuardar":
                                        lstControlesEliminar.Add(control);
                                        break;
                                    default:
                                        break;
                                }
                            }
                            pagoVenta = false;
                        }
                        break;
                   case EsquemaTipoVenta.Cotizacion:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "label1":
                                    control.Text = "Cotizaciones";
                                    break;
                                case "gpVenta":
                                    control.Text = "COTIZACIÓN";
                                    break;
                                case "gpFormaPago":
                                case "gpPago":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                }
                lstControlesEliminar.ToList().ForEach(x => lstControles.Remove(x));
                List<Control> ln = lstControles.OrderBy(x => x.TabIndex).ToList();
                lstControles.Clear();
                lstControles.AddRange(ln);
            }
        }
    }
}
