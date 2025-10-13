using Core.Auxiliares;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFArqueoCaja : WindowsFormMonitoreable
    {
        ICajaRepositorio iCR;
        IDenominacion iD;
        IGuardarMovimientoCaja iGMC;
        ISucursal iSucursal;
        ControlAutorizacionesIU control;
        List<ArqueoDesgloce> lMD = new List<ArqueoDesgloce>();
        decimal total = 0;
        int idCaja = 0;
        int idSucursal = Sesion.usuario.idSucursal;
        Caja c;
        Sucursal s; 
        bool edito=false;
        int idUsuarioAutorizo;
        public WFArqueoCaja(ICajaRepositorio _iCR, int _idCaja, IDenominacion _iD, IGuardarMovimientoCaja _iGMC, ISucursal _iSucursal)
        {
            InitializeComponent();
            this.iSucursal = _iSucursal;
            this.iGMC = _iGMC;
            this.iCR = _iCR;
            this.idCaja = _idCaja;
            this.iD = _iD;
            cargarDatos();
        }
        private void cargarDatos()
        {
            cargarCaja();
            lbCaja.Text = c.nombre;
            lbNoCaja.Text = c.noCaja.ToString();
            crearEncabezado();
            cargarSucursal();
        }
        private void cargarSucursal()
        {
            Result<Sucursal> res = iSucursal.consultarPorId(Sesion.usuario.idSucursal);
            if (res.isSuccess())
            {
                s = res.getResult();
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// segun la sesion se carga la caja
        /// </summary>
        private void cargarCaja()
        {
            Result<Caja> res = iCR.consultarPorId(idCaja);
            if (res.isSuccess())
            {
                c = res.getResult();
            }
            else
            {
                Error error = res.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// crea encabezado de tabla 
        /// </summary>
        private void crearEncabezado()
        {
            DGVDenominacion.Columns.Add("idDenominacion", "ID Denominación");
            DGVDenominacion.Columns.Add("denominacion", "Denominación");
            DGVDenominacion.Columns.Add("cantidad", "Cantidad");
            DGVDenominacion.Columns.Add("monto", "Monto");
            DGVDenominacion.Columns["idDenominacion"].Visible = false;
            DGVDenominacion.Columns["monto"].Visible = false;
            DGVDenominacion.Columns["denominacion"].ReadOnly = true;
            ((DataGridViewTextBoxColumn)DGVDenominacion.Columns["cantidad"]).MaxInputLength = 5;
            cargarTabla();
        }
        /// <summary>
        /// cargar tabla de denominaciones 
        /// </summary>
        private void cargarTabla()
        {
            Result<List<Denominacion>> res = iD.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                List<Denominacion> lDenominacion = res.getResult();
                DGVDenominacion.Rows.Clear();
                foreach (Denominacion d in lDenominacion)
                {
                    // DGVDenominacion.Rows.Add(d.idDenominacion, d.descripcion, 0, d.monto);
                    if (d.descripcion == "MORRALLA")
                    {
                        DGVDenominacion.Rows.Add(d.idDenominacion, d.descripcion, 0.0, d.monto);
                    }else{

                        DGVDenominacion.Rows.Add(d.idDenominacion, d.descripcion, 0, d.monto);
                    }
                }
            }
            foreach (DataGridViewRow row in DGVDenominacion.Rows)
                if ((string)row.Cells["denominacion"].Value.ToString() == "MORRALLA")
                {
                    row.Cells["Cantidad"].ValueType = typeof(String);
                }
                else {

                    row.Cells["cantidad"].ValueType = typeof(uint);
                }
        }
        /// <summary>
        /// evento que se dispara al ingresar un valor que no es aceptado 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DGVDenominacion_Error(object sender, System.Windows.Forms.DataGridViewDataErrorEventArgs e)
        {
            DGVDenominacion.CancelEdit();
            MessageBox.Show(Errores.GRID_CANTIDAD_ENTERO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        /// <summary>
        /// al terminar de editar el datagridview realizar la cuenta del total 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DGVDenominacion_End_Edit(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            edito = true;
            total = 0;
            if (DGVDenominacion != null)
            {
                if (DGVDenominacion.Rows.Count > 0)
                {
                    for (int x = 0; DGVDenominacion.Rows.Count > x; x++)
                    {
                        if (!DGVDenominacion.Rows[x].Cells[2].Value.ToString().Equals(""))
                        {
                            total = total + Convert.ToDecimal(DGVDenominacion.Rows[x].Cells[2].Value) * Convert.ToInt32(DGVDenominacion.Rows[x].Cells[3].Value);
                        }
                        else
                        {
                            DGVDenominacion.Rows[x].Cells[2].Value = 0;
                        }
                    }
                }
            }

            lbTotal.Text = "$"+total.ToString("N");
            habilitarBoton(btnAceptar, total > 0);
        }
        private void DGVDenominacion_Cell_Click(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            DGVDenominacion.CurrentCell = DGVDenominacion.Rows[DGVDenominacion.CurrentRow.Index].Cells[2];
        }
        /// <summary>
        /// evento al dar click en salir
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            cerrar();
        }
        /// <summary>
        /// si se ha modificado confirmacion para cerrar 
        /// </summary>
        private void cerrar()
        {
            if (edito)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else {
                this.Close();
            }
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            guardar();
        }
        /// <summary>
        /// pide autorizacion para realizar la accion de guardar
        /// </summary>
        private void guardar()
        {
            control = new ControlAutorizacionesIU(EsquemaModulos.arqueo, EsquemaPermisos.alta, "Arqueo");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(arqueo);
            control.verificaAutorizacion();
        }
        /// <summary>
        /// guardar arqueo 
        /// </summary>
        /// <param name="autorizado"></param>
        private void arqueo(bool autorizado)
        {
            if (autorizado)
            {
                idUsuarioAutorizo = control.obtenerIdUsuarioAutorizo();
                Result<decimal> conteo = iCR.conteo(idCaja, true);
                if (conteo.isSuccess())
                {
                    Arqueo arqueo;
                    arqueo = new Arqueo(idSucursal, idCaja, total, conteo.getResult(), Sesion.usuario.idUsuario, idUsuarioAutorizo);
                    crearListaMovimientoDesglose();
                    Result<int> res = iGMC.guardarArqueo(arqueo, lMD, null, null);
                    if (!res.isSuccess())
                    {
                        MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        Core.Modelos.MovimientoCaja mov = crearMovimientoCaja(EsquemaMovimientoCajaTipo.Arqueo, c);
                        MessageBox.Show("Realizado Correctamente. Monto: $"+total, "Arqueo", MessageBoxButtons.OK, MessageBoxIcon.None);
                        imprimirAjuste(mov);
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show(Errores.NO_CONTEO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        /// <summary>
        /// Crea la lista que se mandara a guardar por cada una de las denominaciones 
        /// </summary>
        public void crearListaMovimientoDesglose()
        {
            lMD.Clear();
            for (int x = 0; DGVDenominacion.Rows.Count > x; x++)
            {
                if (Convert.ToDecimal(DGVDenominacion.Rows[x].Cells[2].Value) != 0)
                {
                    ArqueoDesgloce md = new ArqueoDesgloce(Convert.ToInt32(DGVDenominacion.Rows[x].Cells[0].Value), Convert.ToDecimal(DGVDenominacion.Rows[x].Cells[2].Value));
                    lMD.Add(md);
                }
            }
        }
        private void dgvDenominacion_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (DGVDenominacion.CurrentCell.ColumnIndex == DGVDenominacion.Columns["cantidad"].Index && DGVDenominacion.CurrentRow.Cells[1].Value.ToString() != "MORRALLA")
            {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= textBox_KeyPress;
                    txt.KeyPress += textBox_KeyPress;
                }
            }
            else {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= textBox_KeyPress1;
                    txt.KeyPress += textBox_KeyPress1;
                }
            }
        }
        /// <summary>
        /// VALIDAR QUE LOS TEXTBOX SOLO ACEPTEN ENTEROS
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;
            bool validador = Validador.esEntero(texto);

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
                e.Handled = false;
            else
                e.Handled = true;
        }
        private void textBox_KeyPress1(object sender, KeyPressEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            int position = tb.SelectionStart;
            String texto = tb.Text;
            texto = texto.Insert(position, "" + e.KeyChar);
            bool valido = false;
            bool validador = Validador.esDecimal(texto, false, 0, 0);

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
                e.Handled = false;
            else
                e.Handled = true;
        }
        /// <summary>
        /// atajos para guardar y cerrar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                if (btnAceptar.Enabled)
                {
                    guardar();
                }                
            }
        }

        private void imprimirAjuste( Core.Modelos.MovimientoCaja movimiento)
        {
            GenerarPDF generar = new GenerarPDF();
            FormatoAjuste formato = crearFormatoAjuste(movimiento);
            String archivo = generar.generarFormato(formato);

            ControlImpresion impresion = new ControlImpresion(movimiento.folio, archivo, formato.descripcion, formato.modulo, true, true);
            impresion.imprimirDefault();
        }
        private Core.Modelos.MovimientoCaja crearMovimientoCaja(EsquemaMovimientoCajaTipo tipoMov, Caja caja)
        {
            int idSucursal = Sesion.usuario.idSucursal;
            int idCaja = caja.idCaja;
            int idMovimientoCajaTipo = (int)tipoMov;
            int idMovimientoCajaConcepto = (int)tipoMov;
            Decimal importeTotal = Convert.ToDecimal(total);
            String folio = "";//iFoliador.GetNextFolio();
            int idUsuarioLogueado = Sesion.usuario.idUsuario;
            String observaciones = null;
            if (string.IsNullOrWhiteSpace(tbObservaciones.Text))
            {
                observaciones = tbObservaciones.Text;
            }

            Core.Modelos.MovimientoCaja mov = new Core.Modelos.MovimientoCaja(idSucursal, idCaja, 0, idMovimientoCajaTipo, idMovimientoCajaConcepto, importeTotal, false, folio, idUsuarioLogueado, idUsuarioAutorizo, observaciones);

            return mov;
        }
        private FormatoAjuste crearFormatoAjuste(Core.Modelos.MovimientoCaja movimiento)
        {
            FormatoAjuste formato = new FormatoAjuste();

            formato.modulo = EsquemaModulos.arqueo;
            formato.tipoMov = movimiento.idMovimientoCajaTipo;
            formato.concepto = movimiento.idMovimientoCajaConcepto;
            formato.sucursal = s.Nombre;
            formato.cajero = c.nombre;
            formato.fecha = DateTime.Now;
            formato.caja = c.noCaja; ;
            formato.autorizo = "Supervisor";//obtener supervisor
            formato.folio = "";
            formato.descripcion = "Arqueo";
            formato.total = movimiento.importeTotal < 0 ? movimiento.importeTotal * -1 : movimiento.importeTotal;
            formato.observaciones = movimiento.observaciones;

            List<FormatoDesgloce> list = new List<FormatoDesgloce>();
            foreach (DataGridViewRow item in DGVDenominacion.Rows)
            {
                if (item.Cells["cantidad"].Value != null && !item.Cells["cantidad"].Value.ToString().Equals(""))
                {
                    Decimal cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value);
                    FormatoDesgloce desgloce = new FormatoDesgloce();
                    desgloce.denominacion = item.Cells["denominacion"].Value.ToString();
                    desgloce.cantidad = cantidad;
                    desgloce.total = Convert.ToDecimal(item.Cells["monto"].Value) * cantidad;

                    list.Add(desgloce);
                }
            }

            formato.desgloce = list;

            return formato;
        }

        private void habilitarBoton(Button btn, bool habilitar)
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
    }
}
