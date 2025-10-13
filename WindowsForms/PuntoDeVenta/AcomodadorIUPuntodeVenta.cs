using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.PuntoDeVenta
{
    public class AcomodadorIUPuntodeVenta
    {
        public static bool acomodarElementos(List<Control> controles, EsquemaTipoVenta movimiento, bool pagoVenta, int idSwitch, TableLayoutPanel tp)
        {
            foreach (Control c in controles) {
                if (movimiento == EsquemaTipoVenta.Cotizacion) {
                    Screen screen = Screen.PrimaryScreen;
                    int width = screen.Bounds.Width;
                    if (c.Name.Equals("label10"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (17 * width) / 100 / 233);
                    }
                    if (c.Name.Equals("label15"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("label17"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("lbPrecioVenta"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lbPrecioSugerido"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lblTotalArticulos"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 158);
                    }
                    if (c.Name.Equals("label14"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 171);
                    }
                    if (c.Name.Equals("lblTotal"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (22 * width) / 100 / 294);
                    }
                    if (c.Name.Equals("label22"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("label23"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarTexto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblAPagar"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPagado"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarMonto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("pbGaleriaPromocion"))
                    {
                        c.Size = new Size(c.Size.Width, 295);
                    }

                    if (c.Name.Equals("gpNombreProducto"))
                    {
                        tp.Controls.Add(c, 12, 8);
                        c.Location = new Point(c.Location.X, 337);
                    }
                    if (c.Name.Equals("gpPrecioSugerido"))
                    {
                        tp.Controls.Add(c, 12, 13);
                        c.Location = new Point(c.Location.X, 521);
                    }
                    if (c.Name.Equals("btnGuardar")) {
                        tp.Controls.Add(c, 12, 15);
                        c.Location = new Point(c.Location.X, 640);
                    }
                    if (c.Name.Equals("labelAtajos"))
                    {
                        tp.Controls.Add(c, 0, 17);
                        tp.SetColumnSpan(c, 18);
                        c.Text = TextoAtajos.COTIZACION;
                        Label l =(Label)c;
                        l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                        //c.Location = new Point(960, 326);
                    }
                }
                else if (movimiento == EsquemaTipoVenta.VentaMayoreo) {
                    Screen screen = Screen.PrimaryScreen;
                    int width = screen.Bounds.Width;
                    if (c.Name.Equals("label10"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (17 * width) / 100 / 233);
                    }
                    if (c.Name.Equals("label15"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("label17"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("lbPrecioVenta"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lbPrecioSugerido"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lblTotalArticulos"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 158);
                    }
                    if (c.Name.Equals("label14"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 171);
                    }
                    if (c.Name.Equals("lblTotal"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (22 * width) / 100 / 294);
                    }
                    if (c.Name.Equals("label22"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("label23"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarTexto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblAPagar"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPagado"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarMonto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("cmbAlmacen"))
                    {
                        c.Enabled = false;
                    }
                    if (c.Name.Equals("labelAtajos"))
                    {
                        tp.Controls.Add(c, 0, 17);
                        tp.SetColumnSpan(c, 18);
                        c.Text = TextoAtajos.MAYOREO;
                        Label l = (Label)c;
                        l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                        //c.Location = new Point(960, 326);
                    }
                    if (!pagoVenta)
                    {
                        if (idSwitch != 1)
                        {
                            if (c.Name.Equals("pbGaleriaPromocion"))
                            {
                                tp.SetColumnSpan(c, 6);
                                tp.SetRowSpan(c, 4);
                                c.Size = new Size(c.Size.Width, 295);
                            }
                        }
                        if (c.Name.Equals("gpFormaPago"))
                        {
                            tp.Controls.Add(c, 12, 7);
                            tp.SetRowSpan(c, 6);
                            c.Location = new Point(960, 326);
                        }
                        if (c.Name.Equals("gpPago"))
                        {
                            tp.Controls.Add(c, 12, 14);
                            tp.SetRowSpan(c, 2);
                            c.Location = new Point(965, 566);
                        }
                    }
                    else
                    {
                        if (idSwitch != 1)
                        {
                            if (c.Name.Equals("pbGaleriaPromocion"))
                            {
                                tp.SetColumnSpan(c, 6);
                                tp.SetRowSpan(c, 6);
                                c.Size = new Size(c.Size.Width, c.Size.Height + 49);
                            }
                        }
                    }
                }
                else if (movimiento == EsquemaTipoVenta.VentaSuper)
                {
                    Screen screen = Screen.PrimaryScreen;
                    int width = screen.Bounds.Width;

                    if (c.Name.Equals("label10"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 *  (17*width)/100 / 233);
                    }
                    if (c.Name.Equals("label15"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("label17"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 200);
                    }
                    if (c.Name.Equals("lbPrecioVenta"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lbPrecioSugerido"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 20 * (9 * width) / 100 / 130);
                    }
                    if (c.Name.Equals("lblTotalArticulos"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 158);
                    }
                    if (c.Name.Equals("label14"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (12 * width) / 100 / 171);
                    }
                    if (c.Name.Equals("lblTotal"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 36 * (22 * width) / 100 / 294);
                    }
                    if (c.Name.Equals("label22"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("label23"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarTexto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblAPagar"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPagado"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("lblPorPagarMonto"))
                    {
                        c.Font = new Font(c.Font.FontFamily, 12 * (14 * width) / 100 / 179);
                    }
                    if (c.Name.Equals("cmbAlmacen"))
                    {
                        c.Enabled = false;
                    }
                    if (c.Name.Equals("labelAtajos"))
                    {
                        tp.Controls.Add(c, 0, 17);
                        tp.SetColumnSpan(c, 18);
                        c.Text = TextoAtajos.SUPER;
                        Label l = (Label)c;
                        l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                        //c.Location = new Point(960, 326);
                    }
                    if (!pagoVenta)
                    {
                        if (idSwitch != 1)
                        {
                            if (c.Name.Equals("pbGaleriaPromocion"))
                            {
                                tp.SetColumnSpan(c, 6);
                                tp.SetRowSpan(c, 4);
                                c.Size = new Size(c.Size.Width, 295);
                            }
                        }
                        if (c.Name.Equals("gpFormaPago"))
                        {
                            tp.Controls.Add(c, 12, 7);
                            c.Size = new Size(c.Size.Width, 240);
                            tp.SetRowSpan(c, 6);
                            //c.Location = new Point(960, 326);
                        }
                        if (c.Name.Equals("gpPago"))
                        {
                            tp.Controls.Add(c, 12, 14);
                            tp.SetRowSpan(c, 2);
                            c.Size = new Size(c.Size.Width, 114);
                            //c.Location = new Point(960, 568);
                        }
                    }
                    else {
                        if (idSwitch != 1)
                        {
                            if (c.Name.Equals("pbGaleriaPromocion"))
                            {
                                tp.SetColumnSpan(c, 6);
                                tp.SetRowSpan(c, 6);
                                c.Size = new Size(c.Size.Width, c.Size.Height + 49);
                            }
                        }
                    }
                }
            }
            return true;
        }
    }
}
