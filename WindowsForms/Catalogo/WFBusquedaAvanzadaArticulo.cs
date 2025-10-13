using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.Catalogo;
using Core.Interfaces.Configuraciones;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.Catalogo
{
    public partial class WFBusquedaAvanzadaArticulo : Form
    {
        IBusquedaAvanzadaArticulo iBusqueda;
        public delegate void delegadoBusqueda(string ID);
        public event delegadoBusqueda elementoSeleccionado;
        decimal relacionCompra;
        decimal margenSugerido;
        String unidadVenta;
        String unidadCompra;
        decimal relacionVenta;
        decimal ivaVenta;
        decimal iepsVenta;
        IVariablesConfiguracion iVariables;
        bool porProveedor = false;
        int idProveedor = 0;

        public WFBusquedaAvanzadaArticulo(IBusquedaAvanzadaArticulo iBusqueda, IVariablesConfiguracion iVariables, String entrada)
        {
            InitializeComponent();
            this.iBusqueda = iBusqueda;
            this.iVariables = iVariables;
            porProveedor = false;
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                tbConsulta.Text = entrada;
                buscarArticulo(null,null);
            }
        }

        public WFBusquedaAvanzadaArticulo(IBusquedaAvanzadaArticulo iBusqueda, IVariablesConfiguracion iVariables, String entrada, int idProveedor)
        {
            InitializeComponent();
            this.iBusqueda = iBusqueda;
            this.iVariables = iVariables;
            this.idProveedor = idProveedor;
            if (idProveedor != 0)
                porProveedor = true;
            else
                porProveedor = false;
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                tbConsulta.Text = entrada;
                buscarArticulo(null, null);
            }
        }

        private void entradaTexto(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;

            if (Validador.esAlfanumericoConEspacioySignoPesos(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
            }

            if (valido)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void validarTexto(object sender, EventArgs e)
        {
            habilitarBoton(btnBuscar,!string.IsNullOrWhiteSpace(tbConsulta.Text));
        }

        private void habilitarBoton(Button btn,bool habilitar)
        {
            btn.Enabled = habilitar;
            if (habilitar)
            {
                btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            }
            else
            {
                btn.BackColor = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void buscarArticulo(object sender, EventArgs e)
        {
            limpiar();
            if (!string.IsNullOrWhiteSpace(tbConsulta.Text))
            {
                Result<DataTable> res;
                if (porProveedor)
                {
                    res = iBusqueda.consultaPorClaveNombreCodigo(tbConsulta.Text, idProveedor);
                }
                else {
                    res = iBusqueda.consultaPorClaveNombreCodigo(tbConsulta.Text);
                }
                
                if (res.isSuccess())
                {
                    if (res.getResult().Rows.Count > 0)
                    {
                        cargarArticulos(res.getResult());
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }                    
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }
        }

        private void cargarArticulos(DataTable articulos)
        {
            lbTotalEncontrados.Text = "Artículos encontrados : " + articulos.Rows.Count.ToString();
            dgvArticulos.DataSource = articulos;

            dgvArticulos.Columns["id_articulo"].Visible            = false;
            dgvArticulos.Columns["margen_precio_sugerido"].Visible = false;
            dgvArticulos.Columns["relacion_compra"].Visible        = false;
            dgvArticulos.Columns["relacion_venta"].Visible         = false;
            dgvArticulos.Columns["unidad_compra"].Visible          = false;
            dgvArticulos.Columns["unidad_venta"].Visible           = false;
            dgvArticulos.Columns["desc_super"].Visible             = false;
            dgvArticulos.Columns["iva"].Visible                    = false;
            dgvArticulos.Columns["ieps"].Visible                   = false;
            
            dgvArticulos.Columns["clave"].HeaderText         = "ARTICULO";
            dgvArticulos.Columns["desc_mayoreo"].HeaderText  = "DESCRIPCIÓN";
            dgvArticulos.Columns["codigo_barras"].HeaderText = "CODIGO DE BARRAS";
            
            dgvArticulos.Columns["clave"].FillWeight         = 15;
            dgvArticulos.Columns["desc_mayoreo"].FillWeight  = 65;
            dgvArticulos.Columns["codigo_barras"].FillWeight = 30;

            dgvArticulos.Focus();
            
            //habilitarBoton(btnAceptar,dgvArticulos.Rows.Count > 0);
        }

        private void tbConsulta_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (btnBuscar.Enabled)
                {
                    buscarArticulo(sender, e);
                }                
            }
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvArticulos.SelectedRows[0];
                int idArticulo = (int)row.Cells["id_articulo"].Value;
                unidadVenta = row.Cells["unidad_venta"].Value.ToString();
                unidadCompra = row.Cells["unidad_compra"].Value.ToString();
                relacionCompra = (Decimal)row.Cells["relacion_compra"].Value;
                relacionVenta = (Decimal)row.Cells["relacion_venta"].Value;
                margenSugerido = (Decimal)row.Cells["margen_precio_sugerido"].Value;
                ivaVenta = (Decimal)row.Cells["iva"].Value;
                iepsVenta = (Decimal)row.Cells["ieps"].Value;  

                lbRelacionUnidades.Text = relacionCompra.ToString("N") + " " + unidadCompra + " / " + relacionVenta.ToString("N") + " " + unidadVenta;

                cargarExistencias(idArticulo);
                cargarPrecios(idArticulo);
                habilitarBoton(btnAceptar, true);
            }
            else
            {
                habilitarBoton(btnAceptar, false);
            }         
        }

        private void cargarExistencias(int idArticulo)
        {
            Result<VariableConfiguracion> var = iVariables.obtenerVariable(Sesion.usuario.idSucursal,Sesion.usuario.idCaja,"MOSTRAR_EXISTENCIA");
            if(var.isSuccess()){
                bool variable = Convert.ToBoolean(var.getResult().valor);
                gbExistencias.Visible = variable;
                if (variable)
                {                    
                    Result<DataTable> res = iBusqueda.consultaExistenciasPorSucursal(idArticulo, Sesion.usuario.idSucursal);
                    if (res.isSuccess())
                    {
                        dgvExistencia.DataSource = res.getResult();

                        if (dgvExistencia.Columns["existencia"] == null)
                        {
                            dgvExistencia.Columns.Add("existencia", "EXISTENCIA");
                            dgvExistencia.Columns.Add("apartado", "APARTADO");
                        }
                        dgvExistencia.Columns["nombre_almacen"].DisplayIndex = 1;
                        dgvExistencia.Columns["existencia"].DisplayIndex = 2;
                        dgvExistencia.Columns["ubicacion"].DisplayIndex = 3;
                        dgvExistencia.Columns["apartado"].DisplayIndex = 4;
                        dgvExistencia.Columns["nombre_almacen"].HeaderText = "ALMACEN";
                        dgvExistencia.Columns["existencia_actual"].Visible = false;
                        dgvExistencia.Columns["ubicacion"].HeaderText = "UBICACION";
                        dgvExistencia.Columns["id_almacen"].Visible = false;
                        dgvExistencia.Columns["clave_almacen"].Visible = false;
                        dgvExistencia.Columns["existencia_apartado"].Visible = false;

                        foreach (DataGridViewRow item in dgvExistencia.Rows)
                        {
                            Decimal valor = Convert.ToDecimal(item.Cells["existencia_actual"].Value);                            
                            int resto = Convert.ToInt32(Math.Floor(valor * relacionCompra / relacionVenta));                            
                            item.Cells["existencia"].Value = resto + unidadCompra + " " + Convert.ToInt32(valor - (resto * relacionVenta/relacionCompra)) + unidadVenta;
                            
                            Decimal apartado = Convert.ToDecimal(item.Cells["existencia_apartado"].Value);
                            int restoApartado = Convert.ToInt32(Math.Floor(apartado * relacionCompra / relacionVenta));                                
                            item.Cells["apartado"].Value = restoApartado + unidadCompra + " " + Convert.ToInt32(apartado - (restoApartado * relacionVenta / relacionCompra)) + unidadVenta;
                            
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show(var.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }                    
        }

        private void cargarPrecios(int idArticulo)
        {
            Result<DataTable> res = iBusqueda.consultaPreciosPorArticulo(idArticulo, ivaVenta, iepsVenta);
            if (res.isSuccess())
            {
                dgvPrecios.DataSource = res.getResult();
                dgvPrecios.Columns["id_articulo_precio"].Visible = false;
                dgvPrecios.Columns["precio_venta"].DefaultCellStyle.Format = "0.00";
                dgvPrecios.Columns["precio_cantidad"].DefaultCellStyle.Format = "0.00";
                dgvPrecios.Columns["cantidad"].DefaultCellStyle.Format = "0.00";
                dgvPrecios.Columns["no_orden"].HeaderText = "NUM";
                dgvPrecios.Columns["no_orden"].Width = 35;
                dgvPrecios.Columns["precio_venta"].HeaderText = "PRECIO";
                dgvPrecios.Columns["cantidad"].HeaderText = "CANTIDAD";
                dgvPrecios.Columns["precio_cantidad"].HeaderText = "PRECIO MíN.";
                dgvPrecios.Columns["precio_venta"].Width = 70;
                if (dgvPrecios.Columns["precio_compra"] == null)
                {
                    dgvPrecios.Columns.Add("precio_compra", "MAYOREO");
                    dgvPrecios.Columns["precio_compra"].Width = 90;
                }


                if(dgvPrecios.Rows.Count > 0){
                    int index = dgvPrecios.Rows.Count - 1;
                    decimal ultimoPrecio = (decimal)dgvPrecios.Rows[index].Cells["precio_venta"].Value;
                    decimal precioInicial = (decimal)dgvPrecios.Rows[0].Cells["precio_venta"].Value;

                    lbPrecioCompra.Text = (ultimoPrecio * relacionVenta).ToString("N") + " " + unidadCompra;
                    lbPrecioSugerido.Text = (precioInicial * (1 + margenSugerido/100)).ToString("N") + " " + unidadVenta;
                }                

                foreach (DataGridViewRow item in dgvPrecios.Rows)
                {
                    Decimal valor = Convert.ToDecimal(item.Cells["precio_venta"].Value);                            
                    item.Cells["precio_compra"].Value = (valor * relacionVenta).ToString("N");
                    
                        if ((Convert.ToDecimal(item.Cells["id_articulo_precio"].Value)) == 0)
                        {
                            item.DefaultCellStyle.BackColor = System.Drawing.Color.GreenYellow;
                        }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void WFBusquedaAvanzadaArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                if (btnAceptar.Enabled)
                {
                    enviarID();
                }                
            }
        }

        private void enviarID()
        {
            elementoSeleccionado(this.dgvArticulos.CurrentRow.Cells["id_articulo"].Value.ToString());
            this.Close();
        }

        private void dgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            enviarID();
        }

        private void dgvArticulos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                enviarID();
            }else if(e.Control && e.KeyCode == Keys.A){
                e.Handled = true;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            enviarID();
        }

        private void limpiar()
        {
            dgvArticulos.DataSource = null;
            dgvExistencia.DataSource = null;
            dgvPrecios.DataSource = null;
            lbPrecioCompra.Text = "00000.00 --";
            lbPrecioSugerido.Text = "00000.00 --";
            lbRelacionUnidades.Text = "0.00 BL / 0.00 KG";
        }
    }
}
