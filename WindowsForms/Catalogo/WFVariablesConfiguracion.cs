using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.Catalogo
{
    public partial class WFVariablesConfiguracion : WindowsFormMonitoreable
    {
        int idVariableConfiguracion;
        string valor;
        bool editar;
        ICajaRepositorio iCaja;
        IVariablesConfiguracion iVariables;

        public WFVariablesConfiguracion(ICajaRepositorio _iCaja, IVariablesConfiguracion _iVariables)
        {
            InitializeComponent();
            iCaja      = _iCaja;
            iVariables = _iVariables;
            crearEncabezado();
            cargarCombo();
        }

        public void cargarCombo()
        {
            Result<List<Caja>> res = iCaja.consultarCatalogoCompletoPorSucursal(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                List<Caja> cajas = res.getResult();
                List<Caja> lstAux = new List<Caja>(); 

                cmbCaja.Items.Clear();
                lstAux.Add(new Caja(0, "--Seleccione--"));
                lstAux.Add(new Caja(lstAux.Count - 1, "GLOBALES"));

                foreach (Caja c in cajas)
                {
                    lstAux.Add(new Caja(c.idCaja, c.noCaja + " - " + c.nombre));
                }
                cmbCaja.DataSource    = lstAux;
                cmbCaja.ValueMember   = "idCaja";
                cmbCaja.DisplayMember = "nombre";
                cmbCaja.SelectedIndex = 0;
            }
        }

        private void cmbCaja_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            cargarVariablesdeConfiguracion();

            if (cmbCaja.SelectedIndex == 0)
            {
                tbBuscador.Enabled = false;
            }
            else
            {
                tbBuscador.Enabled = true;
            }
        }

        /// <summary>
        /// carga variables y muestra en tabla segun la caja seleccionada
        /// </summary>
        private void cargarVariablesdeConfiguracion()
        {
            if (cmbCaja.SelectedIndex == 0)
            {
                dgvVariables.Rows.Clear();
            }
            else
            {
                dgvVariables.Rows.Clear();
                Result<List<VariableConfiguracion>> res;

                if (cmbCaja.SelectedIndex == 1)
                {
                    res = iVariables.obtenerVariablesGlobales(Sesion.usuario.idSucursal);
                }
                    
                else
                {
                    res = iVariables.obtenerVariablesPorCaja(Sesion.usuario.idSucursal, Convert.ToInt32(cmbCaja.SelectedValue));
                }
                    

                if (res.isSuccess())
                {
                    List<VariableConfiguracion> lp = res.getResult();

                    for (int x = 0; lp.Count > x; x++)
                    {
                        dgvVariables.Rows.Add(lp[x].idVariableConfiguracion, lp[x].idSucursal, lp[x].idCaja, lp[x].nombre, lp[x].tipo, lp[x].valor, lp[x].descripcion);
                    }
                }
                else
                {
                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void crearEncabezado()
        {
            dgvVariables.Columns.Add("idVariableConfiguracion", "ID Variable");
            dgvVariables.Columns.Add("idSucursal", "ID Sucursal");
            dgvVariables.Columns.Add("idCaja", "ID Caja");
            dgvVariables.Columns.Add("nombre", "Nombre");
            dgvVariables.Columns.Add("tipo", "Tipo");
            dgvVariables.Columns.Add("valor", "Valor");
            dgvVariables.Columns.Add("descripcion", "Descripción");

            dgvVariables.Columns["idVariableConfiguracion"].Visible = false;
            dgvVariables.Columns["idSucursal"].Visible              = false;
            dgvVariables.Columns["idCaja"].Visible                  = false;
            dgvVariables.Columns["nombre"].ReadOnly                 = true;
            dgvVariables.Columns["descripcion"].ReadOnly            = true;
            dgvVariables.Columns["tipo"].ReadOnly                   = true;

            dgvVariables.Columns["nombre"].FillWeight      = 2;
            dgvVariables.Columns["tipo"].FillWeight        = 1;
            dgvVariables.Columns["valor"].FillWeight       = 2;
            dgvVariables.Columns["descripcion"].FillWeight = 5;
        }

        /// <summary>
        /// Edicion si tiene autorizacion se guarda en base sino se cancela la edicion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvVariables_CellEndEdit(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (dgvVariables.CurrentRow.Cells[5].Value != null)
            {
                idVariableConfiguracion = Convert.ToInt32(dgvVariables.CurrentRow.Cells[0].Value.ToString());
                valor                   = dgvVariables.CurrentRow.Cells[5].Value.ToString();
                autorizacion();
            }
            else
            {
                cargarVariablesdeConfiguracion();
            }
        }

        private void realizarAccionGuardar(bool autorizado)
        {
            if (autorizado)
            {
                Result<int> result = iVariables.guardar(idVariableConfiguracion, valor);

                if (result.isSuccess())
                {
                    editar = true;
                    MessageBox.Show("Guardado con éxito.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    cargarVariablesdeConfiguracion();
                    MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                cargarVariablesdeConfiguracion();
            }
        }

        /// <summary>
        /// pide autorizacion a variables de configuracion y edicion
        /// </summary>
        private void autorizacion()
        {
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.variableConfiguracion, EsquemaPermisos.edicion, "Editar");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(realizarAccionGuardar);
            control.verificaAutorizacion();
        }

        private void dgvVariables_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            /*if (dgvVariables.CurrentCell.ColumnIndex == dgvVariables.Columns["valor"].Index)
            {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= textBox_KeyPress;
                    txt.KeyPress += textBox_KeyPress;
                }
            }*/
        }

        /// <summary>
        /// se establece segun el tipo de campo de l variable de conf, el valor que admite la celda 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb     = (TextBox)sender;
            int position   = tb.SelectionStart;
            String texto   = tb.Text;
            texto          = texto.Insert(position, "" + e.KeyChar);
            bool valido    = false;
            bool validador = false;

            if (dgvVariables.CurrentRow.Cells[4].Value.ToString().ToUpper().Equals("INT"))
            {
                validador = Validador.esEntero(texto);
            }
            else if (dgvVariables.CurrentRow.Cells[4].Value.ToString().ToUpper().Equals("BIT"))
            {
                validador = Validador.esBIT(texto);
            }
            else if (dgvVariables.CurrentRow.Cells[4].Value.ToString().ToUpper().Equals("STRING"))
            {
                validador = Validador.esAlfanumericoConEspacioCelda(texto);
            }
            else if (dgvVariables.CurrentRow.Cells[4].Value.ToString().ToUpper().Equals("BOOL"))
            {
                validador = Validador.esAlfanumerico(texto);
            }

            if (validador || Char.IsControl(e.KeyChar))
            {
                if (Char.IsControl(e.KeyChar) && e.KeyChar == 22)
                {
                    valido = false;
                }
                else
                {
                    valido = true;
                }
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

        /// <summary>
        /// se coloca en la columna valor al dar click o al cambiar la seleccion en el grid 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvVariables_Cell_Click(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            dgvVariables.CurrentCell = dgvVariables.Rows[dgvVariables.CurrentRow.Index].Cells[5];
        }

        private void dgvVariables_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVariables.SelectedCells.Count > 0)
            {
                DataGridViewRow row = dgvVariables.Rows[dgvVariables.CurrentCell.RowIndex];

                if (dgvVariables.Columns.Contains("valor"))
                {
                    dgvVariables.CurrentCell = row.Cells["valor"];
                }
            }
        }

        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || (e.Control && e.KeyCode == Keys.Q))
            {
                cerrar();
            }
        }

        private void cerrar()
        {
            if (editar)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea cerrar?", "Cerrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    accionCerrar();
                }
            }
            else
            {
                accionCerrar();
            }
        }

        private void accionCerrar()
        {
            this.Close();
        }

        private void buscarVarConf()
        {
            cargarVariablesdeConfiguracion();

            if (dgvVariables.Rows.Count > 0)
            {
                List<DataGridViewRow> lstVarsEncontradas = new List<DataGridViewRow>();
                DataGridViewRowCollection dgvRows        = dgvVariables.Rows;

                for (int i = 0; i < dgvRows.Count; i++)
                {
                    if (dgvRows[i].Cells[3].Value.ToString().Contains(tbBuscador.Text))
                    {
                        lstVarsEncontradas.Add(dgvRows[i]);
                    }
                }
                if (lstVarsEncontradas.Count > 0)
                {
                    dgvVariables.Rows.Clear();

                    foreach (DataGridViewRow dgvr in lstVarsEncontradas)
                    {
                        dgvVariables.Rows.Add(dgvr);
                    }
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }

        private void tbBuscador_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buscarVarConf();
            }
        }

        private void tbBuscador_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetterOrDigit(e.KeyChar) || e.KeyChar == (char)8 || e.KeyChar == (char)95)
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