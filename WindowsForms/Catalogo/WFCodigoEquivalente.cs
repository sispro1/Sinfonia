using Core.Auxiliares;
using Core.Interfaces.Articulo;
using Core.Modelos;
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
    public partial class WFCodigoEquivalente : WindowsFormMonitoreable
    {
        public IArticuloCodigoEquivalente iArticuloCodigoEquivalente;
        int idArticulo;
        int idCodigoEquivalente;
        bool editar = false;
        bool existeEnOtroArticulo = false;

        public WFCodigoEquivalente(IArticuloCodigoEquivalente iArticuloCodigoEquivalente)
        {
            this.iArticuloCodigoEquivalente = iArticuloCodigoEquivalente;
            InitializeComponent();
        }
        private void WFCodigoEquivalente_Load(object sender, EventArgs e)
        {
            tbNo.Enabled = false;
            cargarDgvCodigosEq();
        }
        private void cargarDgvCodigosEq()
        {
            Result<DataTable> result = iArticuloCodigoEquivalente.consultarPorIdArticulo(idArticulo);
            if (result.isSuccess())
            {
                DataTable dt = result.getResult();
                dgvCodigoEquivalentes.DataSource = dt;
                dgvCodigoEquivalentes.Columns["id_articulo_equivalente"].Visible = false;
                dgvCodigoEquivalentes.Columns["id_articulo"].Visible = false;
                dgvCodigoEquivalentes.Columns["fecha_alta"].Visible = false;
                dgvCodigoEquivalentes.Columns["activo"].Visible = false;
            }
        }
        public void cargarDatos(int idArt)
        {
            idArticulo = idArt;
            Result<DataTable> result = iArticuloCodigoEquivalente.consultarPorIdArticulo(idArticulo);
            if (result.isSuccess())
            {
                DataTable dt = result.getResult();
                dgvCodigoEquivalentes.DataSource = dt;
                dgvCodigoEquivalentes.Columns["id_articulo_equivalente"].Visible = false;
                dgvCodigoEquivalentes.Columns["id_articulo"].Visible = false;
                dgvCodigoEquivalentes.Columns["fecha_alta"].Visible = false;
                dgvCodigoEquivalentes.Columns["activo"].Visible = false;
            }
            limpiar();
        }
        private bool camposValidos()
        {
            string mensaje = string.Empty;
            if (string.IsNullOrWhiteSpace(tbCodigoEquivalente.Text))
            {
                proveedorErrores.SetError(tbCodigoEquivalente, Errores.NO_VACIO);
                mensaje = Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Equivalente") + "\n";
                //MessageBox.Show(Errores.NO_VACIO_CAMPO.Replace(":campo", "Código Equivalente"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //return false;
            }
            else
            {
                Regex Val = new Regex(@"^[0-9]{1,36}?$");
                if (!Val.IsMatch(tbCodigoEquivalente.Text)){
                    proveedorErrores.SetError(tbCodigoEquivalente, Errores.NO_NUMERICO);
                    mensaje += Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Código Equivalente \n");
                    //MessageBox.Show(Errores.NO_NUMERICO_CAMPO.Replace(":campo", "Código Equivalente. \n"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //return false;
                }else if(existeEnOtroArticulo)
                {
                    proveedorErrores.SetError(tbCodigoEquivalente, Errores.NO_DUPLICADO.Replace(":campo", "Código Equivalente"));
                    mensaje += Errores.NO_DUPLICADO.Replace(":campo", "Código Equivalente. \nEl código " + tbCodigoEquivalente.Text + " ya se registro como equivalente de otro artículo") + "\n";
                    //MessageBox.Show(Errores.NO_DUPLICADO.Replace(":campo", "Código Equivalente. \nEl código " + tbCodigoEquivalente.Text + " ya se registro como equivalente de otro artículo"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //return false;
                }else{
                    proveedorErrores.SetError(tbCodigoEquivalente, "");
                    //return true;
                } 
            }
            if (string.IsNullOrWhiteSpace(tbCantidadVenta.Text))
            {
                proveedorErrores.SetError(tbCantidadVenta, Errores.NO_VACIO);
                mensaje += Errores.NO_VACIO_CAMPO.Replace(":campo", "Cantidad A Venta");
            }
            else
                proveedorErrores.SetError(tbCantidadVenta, "");
            if (mensaje.Equals(string.Empty))
                return true;
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void agregarCodigoEquivalente()
        {
            ControlAutorizacionesIU controlAutorizacion;
            if (camposValidos()) {
                if (editar)
                {
                    controlAutorizacion = new ControlAutorizacionesIU(EsquemaModulos.articuloEquivalentes, EsquemaPermisos.edicion, "Autorizar");
                }
                else {
                    controlAutorizacion = new ControlAutorizacionesIU(EsquemaModulos.articuloEquivalentes, EsquemaPermisos.alta, "Autorizar");                    
                }
                controlAutorizacion.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizaAccionAgregarCodigo);
                controlAutorizacion.verificaAutorizacion();
            }
            
        }
        private void realizaAccionAgregarCodigo(bool tienePermiso)
        {
            if (tienePermiso)
            {
                string codigo = tbCodigoEquivalente.Text.TrimStart().TrimEnd().ToUpper();
                decimal cantidadVenta = Convert.ToDecimal(tbCantidadVenta.Text);
                ArticuloCodigoEquivalente articuloCodigoEq = new ArticuloCodigoEquivalente(idCodigoEquivalente, idArticulo, codigo, cantidadVenta);
                if (editar)
                {
                    Result<int> result = iArticuloCodigoEquivalente.actualizar(articuloCodigoEq);
                    if (result.isSuccess())
                    {
                        editar = true;
                        limpiar();
                        cargarDgvCodigosEq();
                        MessageBox.Show("Actualizado exitosamente", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_ACTUALIZAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Result<ArticuloCodigoEquivalente> resCE = iArticuloCodigoEquivalente.consultarPorCodigoEquivalente(tbCodigoEquivalente.Text);
                    if (resCE.isSuccess())
                    {
                        ArticuloCodigoEquivalente artCodEq = resCE.getResult();
                        MessageBox.Show(Errores.NO_DUPLICADO.Replace(":campo", "Código Equivalente"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (resCE.getError()._message == Errores.SIN_RESULTADOS)
                        {
                            Result<int> result = iArticuloCodigoEquivalente.guardar(articuloCodigoEq);
                            if (result.isSuccess())
                            {
                                //tbCodigoEquivalente.Text = "";
                                //tbCodigoEquivalente.Focus();
                                //proveedorErrores.SetError(tbCodigoEquivalente, "");
                                //tbCantidadVenta.Text = "";
                                //proveedorErrores.SetError(tbCantidadVenta, "");
                                //editar = false;
                                limpiar();
                                cargarDgvCodigosEq();
                                MessageBox.Show("Guardado exitosamente", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }                
        }
        private void quitarCodigoEquivalente()
        {
            int idCodigo;
            if (dgvCodigoEquivalentes.CurrentRow != null) {
                string mensaje = "¿Seguro que deseas eliminar el código :codigo?";
                if (editar)
                {
                    idCodigo = idCodigoEquivalente;
                    mensaje = mensaje.Replace(":codigo", tbCodigoEquivalente.Text);
                }
                else
                {
                    idCodigo = Convert.ToInt32(dgvCodigoEquivalentes.CurrentRow.Cells[1].Value.ToString());
                    mensaje = mensaje.Replace(":codigo", dgvCodigoEquivalentes.CurrentRow.Cells[3].Value.ToString());
                }
                DialogResult dRes = MessageBox.Show(mensaje, "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    Result<int> result = iArticuloCodigoEquivalente.eliminar(idCodigo);
                    if (result.isSuccess())
                    {
                        dgvCodigoEquivalentes.ClearSelection();
                        cargarDgvCodigosEq();
                        limpiar();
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
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            agregarCodigoEquivalente();
        }
        private void dgvCodigoEquivalentes_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                tbNo.Text = dgvCodigoEquivalentes.Rows[e.RowIndex].Cells[0].Value.ToString();
                idCodigoEquivalente = Convert.ToInt32(dgvCodigoEquivalentes.Rows[e.RowIndex].Cells[1].Value.ToString());
                tbCodigoEquivalente.Text = dgvCodigoEquivalentes.Rows[e.RowIndex].Cells[3].Value.ToString();
                tbCantidadVenta.Text = dgvCodigoEquivalentes.Rows[e.RowIndex].Cells[4].Value.ToString();
                editar = true;
                existeEnOtroArticulo = false;
                tbCodigoEquivalente.Enabled = false;
            }
        }
        private void dgvCodigoEquivalentes_CellEnter(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                int index = ((System.Windows.Forms.DataGridView)(sender)).CurrentRow.Index;
                tbNo.Text = dgvCodigoEquivalentes.Rows[index].Cells[0].Value.ToString();
                idCodigoEquivalente = Convert.ToInt32(dgvCodigoEquivalentes.Rows[index].Cells[1].Value.ToString());
                tbCodigoEquivalente.Text = dgvCodigoEquivalentes.Rows[index].Cells[3].Value.ToString();
                tbCantidadVenta.Text = dgvCodigoEquivalentes.Rows[index].Cells[4].Value.ToString();
                editar = true;
                existeEnOtroArticulo = false;
                tbCodigoEquivalente.Enabled = false;
            }
        }
        private void btnQuitar_Click_1(object sender, EventArgs e)
        {
            quitarCodigoEquivalente();
        }
        private void validaCampo(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(tbCodigoEquivalente.Text))
                proveedorErrores.SetError(tbCodigoEquivalente, Errores.NO_VACIO);
            else
                proveedorErrores.SetError(tbCodigoEquivalente,"");
        }
        void tbCodigoEquivalenteKeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buscarCodigoEquivalente(true);
            }
        }
        void tbCodigoEquivalenteLeave(object sender, System.EventArgs e)
        {
            if(!editar)
                buscarCodigoEquivalente(false);
        }
        private void buscarCodigoEquivalente(bool enter) {
            string codEq = tbCodigoEquivalente.Text.TrimStart().TrimEnd();
            if (!string.IsNullOrWhiteSpace(codEq))
            {
                proveedorErrores.SetError(tbCodigoEquivalente, "");
                Result<bool> resultExiste = iArticuloCodigoEquivalente.buscaCodigoEnArticulo(codEq);

                if (resultExiste.isSuccess())
                {
                    //Si el codigo de barras existe en el codigo 1 o 2 de algún artículo
                    if (resultExiste.getResult())
                    {
                        editar = false;
                        existeEnOtroArticulo = true;
                    }
                    else {
                        Result<ArticuloCodigoEquivalente> result = iArticuloCodigoEquivalente.consultarPorCodigoEquivalente(codEq);
                        if (result.isSuccess())
                        {
                            ArticuloCodigoEquivalente artCodEq = result.getResult();
                            if (artCodEq.idArticulo == idArticulo)
                            {
                                if (enter)
                                {
                                    tbNo.Text = artCodEq.numero.ToString();
                                    tbCodigoEquivalente.Text = artCodEq.codigoBarras;
                                    tbCantidadVenta.Text = artCodEq.cantidadVenta.ToString();
                                    idCodigoEquivalente = artCodEq.idArticuloEquivalente;
                                    editar = true;
                                    tbCodigoEquivalente.Enabled = false;
                                    existeEnOtroArticulo = false;
                                }
                                else { 
                                    DialogResult dRes = MessageBox.Show("Se econtró un registro con el código equivalente escrito, ¿deseo editarlo?", "Registro encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                    if (dRes == DialogResult.Yes)
                                    {
                                        tbNo.Text = artCodEq.numero.ToString();
                                        tbCodigoEquivalente.Text = artCodEq.codigoBarras;
                                        tbCantidadVenta.Text = artCodEq.cantidadVenta.ToString();
                                        idCodigoEquivalente = artCodEq.idArticuloEquivalente;
                                        editar = true;
                                        tbCodigoEquivalente.Enabled = false;
                                        existeEnOtroArticulo = false;
                                    }
                                    else {
                                        editar = false;
                                        existeEnOtroArticulo = true;
                                    }
                                }
                                
                            }
                            else
                            {
                                existeEnOtroArticulo = true;
                            }

                        }
                        else
                        {
                            editar = false;
                            existeEnOtroArticulo = false;
                        }
                    }
                }
                else {
                    editar = false;
                    existeEnOtroArticulo = false;
                }
            }
            else
            {
                proveedorErrores.SetError(tbCodigoEquivalente, Errores.NO_VACIO);
            }
        }
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A) {
                e.SuppressKeyPress = true;
                buscarCodigoEquivalente(false);
                agregarCodigoEquivalente();
            }
            if (e.Control && e.KeyCode == Keys.E) {
                e.SuppressKeyPress = true;
                quitarCodigoEquivalente();
            }
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                limpiar();
            }
                
        }
        private void tbCodigoEquivalente_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            Regex Val = new Regex(@"^[0-9]{1,36}?$");
            if (Val.IsMatch(texto) || Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }
        private void btnLimpiarClick(object sender, EventArgs e)
        {
            limpiar();
        }
        public void limpiar() {
            tbCodigoEquivalente.Enabled = true;
            tbCodigoEquivalente.Text = "";
            tbNo.Text = "";
            tbCantidadVenta.Text = "";
            existeEnOtroArticulo = false;
            proveedorErrores.SetError(tbCodigoEquivalente,"");
            proveedorErrores.SetError(tbCantidadVenta, "");
            tbCodigoEquivalente.Focus();
            editar = false;
        }
        private void tbCantidadVenta_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbCantidadVenta.Text))
                proveedorErrores.SetError(tbCantidadVenta, Errores.NO_VACIO);
            else
                proveedorErrores.SetError(tbCantidadVenta, "");
        }

        private void tbCantidadVenta_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
