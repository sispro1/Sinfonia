using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.MovimientoCaja;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFReimprimir : WindowsFormMonitoreable
    {
        int numFilas;
        IVariablesConfiguracion iVariables;
        IGuardarMovimientoCaja iMovimiento;
        EsquemaMovimientoCajaTipo tipoMovimiento;

        public WFReimprimir(IVariablesConfiguracion iVariables, IGuardarMovimientoCaja iMovimiento, EsquemaMovimientoCajaTipo tipoMovimiento)
        {
            InitializeComponent();
            this.iVariables     = iVariables;
            this.iMovimiento    = iMovimiento;
            this.tipoMovimiento = tipoMovimiento;
        }

        private void tbNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb   = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto        = texto.Insert(position, "" + e.KeyChar);
            bool valido  = false;

            if (Validador.esAlfanumerico(texto) || Char.IsControl(e.KeyChar))
            {
                valido = true;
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

        private void habilitarBoton(Button btn, bool habilitar)
        {
            btn.Enabled = habilitar;

            if (habilitar)
            {
                btn.BackColor = System.Drawing.SystemColors.HotTrack;
                btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            }
            else
            {
                btn.BackColor = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void tbFolio_TextChanged(object sender, EventArgs e)
        {
            habilitarBoton(btnReimprimir, !string.IsNullOrWhiteSpace(tbFolio.Text));
        }

        /// <summary>
        /// Obtener el numero de filas guardado en la variable de configuracion
        /// </summary>
        private void cargarNumeroFilas()
        {
            String variable = tipoMovimiento == EsquemaMovimientoCajaTipo.Retiro ? "NUM_RETIROS_REIM" : "NUM_INCREMENTOS_REIM";
            Result<VariableConfiguracion> res = iVariables.obtenerVariable(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, variable);

            if (res.isSuccess())
            {
                numFilas = Convert.ToInt32(res.getResult().valor);
            }
            else
            {
                numFilas = 0;
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WFReimprimir_Load(object sender, EventArgs e)
        {
            this.Text = tipoMovimiento.Equals(EsquemaMovimientoCajaTipo.Retiro) ? "Reimpresion de Retiros" : "Reimpresion de Incrementos";
            cargarNumeroFilas();
            cargarAjustes();
        }

        /// <summary>
        /// Llenar el grid de movimientos de caja
        /// </summary>
        private void cargarAjustes()
        {
            Result<DataTable> res = iMovimiento.consultarAjustesConLimite(Sesion.usuario.idSucursal,numFilas,(int)tipoMovimiento);
            if (res.isSuccess())
            {
                dgvAjustes.DataSource = res.getResult();
                dgvAjustes.Columns["id_movimiento_caja"].Visible = false;
                dgvAjustes.Columns["no_caja"].HeaderText = "CAJA";
                dgvAjustes.Columns["folio"].HeaderText = "FOLIO";
                dgvAjustes.Columns["fecha_registro"].HeaderText = "FECHA";
                dgvAjustes.Columns["importe_total"].HeaderText = "MONTO";
                dgvAjustes.Columns["no_caja"].Width = 45;
                dgvAjustes.Columns["importe_total"].Width = 50;
                dgvAjustes.Columns["fecha_registro"].Width = 100;
                dgvAjustes.Columns["fecha_registro"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                dgvAjustes.Columns["importe_total"].DefaultCellStyle.Format = "N";
                dgvAjustes.Columns["importe_total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else
            {
                MessageBox.Show("Error al cargar los movimientos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAjustes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataGridViewRow row = dgvAjustes.SelectedRows[0];
                imprimir(row.Cells["folio"].Value.ToString());
            }            
        }

        private void WFReimprimir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            imprimir(tbFolio.Text);
        }

        /// <summary>
        /// Funcionalidad de reimpresion del movimiento seleccionado
        /// </summary>
        /// <param name="folio"></param>
        private void imprimir(string folio)
        {
            FormatoAjuste formato = obtenerFormato(folio);

            if (formato != null)
            {
                GenerarPDF generar = new GenerarPDF();
                string archivo     = generar.generarFormato(formato);

                ControlImpresion impresion = new ControlImpresion(formato.folio, archivo, formato.descripcion, formato.modulo, true, true);

                

                impresion.imprimirDefault();
            }            
        }

        /// <summary>
        /// Obtener el modelo FormatoAjuste del movimiento seleccionado
        /// </summary>
        /// <param name="folio"></param>
        /// <returns></returns>
        private FormatoAjuste obtenerFormato(String folio)
        {
            FormatoAjuste formato = null;
            Result<FormatoAjuste> resAjuste = iMovimiento.consultaInfoFormatoAjuste(folio,tipoMovimiento);

            if (resAjuste.isSuccess())
            {
                formato = resAjuste.getResult();
                Result<List<FormatoDesgloce>> resDesgloce = iMovimiento.consultaInfoFormatoDesgloce(formato.idMovimientoCaja);

                if (resDesgloce.isSuccess())
                {
                    formato.desgloce = resDesgloce.getResult();
                }
                else
                {
                    formato = null;
                    MessageBox.Show(Errores.IMPRESION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                formato = null;
                MessageBox.Show("No se ha encontrado el folio indicado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return formato;
        }

        private void dgvAjustes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgvAjustes.SelectedRows[0];
            imprimir(row.Cells["folio"].Value.ToString());
        }
    }
}