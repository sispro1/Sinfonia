using Core.Auxiliares;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Configuraciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFHabilitarCaja : WindowsFormMonitoreable
    {
        ICajaRepositorio iCR;
        IDenominacion iD;
        IGuardarMovimientoCaja iGMC;
        ControlAutorizacionesIU control;
        ControladorCajon ctlCajon;
        List<MovimientoDesgloce> lMD = new List<MovimientoDesgloce>();
        IUsuario iUsuario;

        int idCaja=0;
        int idSucursal = Sesion.usuario.idSucursal;
        Caja c;
        int total = 0;
        public WFHabilitarCaja(ICajaRepositorio _iCR, int _idCaja, IDenominacion _iD, IGuardarMovimientoCaja _iGMC, IUsuario iUsuario){
            InitializeComponent();
            this.iGMC = _iGMC;
            this.iCR = _iCR;
            this.idCaja = _idCaja;
            this.iD = _iD;
            this.iUsuario = iUsuario;
            ctlCajon = new ControladorCajon(new DAOVariableConfiguracion());
            cargarDatos();
        }
        private void cargarDatos(){
            cargarCaja();
            lbCaja.Text = c.nombre;
            lbNoCaja.Text = c.noCaja.ToString();
            crearEncabezado();
        }
        private void cargarCaja() {
            Result<Caja> res = iCR.consultarPorId(idCaja);
            if (res.isSuccess())
            {
                c = res.getResult();
            }
            else {
                Error error = res.getError();
                if (error._message != Errores.SIN_RESULTADOS)
                {
                    MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void crearEncabezado() {
            DGVDenominacion.Columns.Add("idDenominacion", "ID Denominación");
            DGVDenominacion.Columns.Add("denominacion", "Denominación");
            DGVDenominacion.Columns.Add("cantidad", "Cantidad");
            DGVDenominacion.Columns.Add("monto", "Monto");
            DGVDenominacion.Columns["idDenominacion"].Visible = false;
            DGVDenominacion.Columns["monto"].Visible = false;
            DGVDenominacion.Columns["denominacion"].ReadOnly = true;
            DGVDenominacion.Columns["cantidad"].ValueType = typeof(uint);

            cargarTabla(chkMorralla.Checked);
        }
        private void cargarTabla(bool morralla) {
            Result<List<Denominacion>> res = iD.consultarCatalogoCompleto();
            if (res.isSuccess())
            {
                List<Denominacion> lDenominacion = res.getResult();
                DGVDenominacion.Rows.Clear();
                foreach (Denominacion d in lDenominacion)
                {
                    if (morralla)
                    {
                        if (d.descripcion.Equals("MORRALLA"))
                        {
                            DGVDenominacion.Rows.Add(d.idDenominacion, d.descripcion, 0, d.monto);
                        }
                    }
                    else {
                        if (!d.descripcion.Equals("MORRALLA"))
                        {
                            DGVDenominacion.Rows.Add(d.idDenominacion, d.descripcion, 0, d.monto);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Muestra error y cancela edición cuando captura un tipo de dato no valido en las celdas de denominacion 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DGVDenominacion_Error(object sender, System.Windows.Forms.DataGridViewDataErrorEventArgs e)
        {
            DGVDenominacion.CancelEdit();
            MessageBox.Show(Errores.GRID_CANTIDAD_ENTERO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        /// <summary>
        /// Se calcula el valor del total al terminar la edición de una celda 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DGVDenominacion_End_Edit(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            total = 0;
            if (DGVDenominacion != null) {
                if (DGVDenominacion.Rows.Count > 0) {
                    for (int x = 0; DGVDenominacion.Rows.Count > x; x++)
                    {
                        if (!DGVDenominacion.Rows[x].Cells[2].Value.ToString().Equals(""))
                        {
                            total = total + Convert.ToInt32(DGVDenominacion.Rows[x].Cells[2].Value) * Convert.ToInt32(DGVDenominacion.Rows[x].Cells[3].Value);
                        }
                        else {
                            DGVDenominacion.Rows[x].Cells[2].Value = 0;
                        }
                    }
                }
            }
            lbTotal.Text = "$"+total.ToString("N");
            habilitarBoton(btnHabilitar, total >= 0);
        }
        private void DGVDenominacion_Cell_Click(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            DGVDenominacion.CurrentCell = DGVDenominacion.Rows[DGVDenominacion.CurrentRow.Index].Cells[2];
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            lbTotal.Text = "0.00";
            cargarTabla(chkMorralla.Checked);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            cerrar();
        }
        private void cerrar() {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void btnHabilitar_Click(object sender, EventArgs e)
        {
            autorizar();
        }
        private void autorizar() {
            control = new ControlAutorizacionesIU(EsquemaModulos.habilitar, EsquemaPermisos.alta, "Habilitar caja");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(habilitar);
            control.verificaAutorizacion();
        }
        /// <summary>
        /// Si se autoriza se crean los objetos para guardar segun el tipo concepto ya sea por morralla o por billetes
        /// </summary>
        /// <param name="autorizado"></param>
        private void habilitar(bool autorizado)
        {
            if (autorizado)
            {

                //if (total >= 100)
                //{
                    Result<int> resConsolida = iGMC.consolida(idCaja);

                if (resConsolida.isSuccess())
                {
                   
                
                  int puedeAbrir=  resConsolida.getResult();

                    if (Convert.ToBoolean(puedeAbrir)){

                        int idUsuarioAutorizo = control.obtenerIdUsuarioAutorizo();
                        Core.Modelos.MovimientoCaja mc;
                        if (chkMorralla.Checked)
                        {
                            mc = new Core.Modelos.MovimientoCaja(idSucursal, idCaja, 1, 1, 2, total, true, "Folio1", Sesion.usuario.idUsuario, idUsuarioAutorizo, tbObservaciones.Text);
                            crearListaMovimientoDesglose();

                        }
                        else
                        {
                            mc = new Core.Modelos.MovimientoCaja(idSucursal, idCaja, 1, 1, 1, total, true, "Folio1", Sesion.usuario.idUsuario, idUsuarioAutorizo, tbObservaciones.Text);
                            crearListaMovimientoDesglose();
                        }
                        Result<Tuple<int, string>> res = iGMC.guardar(mc, lMD, iCR, null, null);
                        if (!res.isSuccess())
                        {
                            MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            Result<int> resHabilitar = iGMC.habilitarCaja(idCaja);
                            if (resHabilitar.isSuccess())
                            {
                                MessageBox.Show("Folio:" + res.getResult().Item2, "Habilitar Caja", MessageBoxButtons.OK, MessageBoxIcon.None);
                                if (mc.importeTotal > 0)
                                    ctlCajon.abrirCajon(true);

                                imprimirAjuste(res.getResult().Item2, mc, idUsuarioAutorizo);
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show(Errores.SIN_GUARDAR, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("No se realizó la consolidación del dia anterior", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
            }
                //}
                //else
                //{
                //    MessageBox.Show("El monto mínimo para habilitar es de $100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}
            }
        }
        /// <summary>
        /// Crea la lista de desgloce según las denominaciones
        /// </summary>
        public void crearListaMovimientoDesglose() {
            lMD.Clear();
            for(int x=0; DGVDenominacion.Rows.Count>x ; x++ ){
                MovimientoDesgloce md = new MovimientoDesgloce(Convert.ToInt32(DGVDenominacion.Rows[x].Cells[0].Value),Convert.ToInt32(DGVDenominacion.Rows[x].Cells[2].Value));
                lMD.Add (md);
            }
        }
        /// <summary>
        /// atajos de la ventana
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Q || e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                if(btnHabilitar.Enabled){
                    autorizar();
                }                
            }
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

        private void imprimirAjuste(String folio, Core.Modelos.MovimientoCaja movimiento, int idUsuarioAutorizador)
        {
            Usuario usuario = obtenerAutorizador(idUsuarioAutorizador);
            if (usuario != null)
            {
                GenerarPDF generar = new GenerarPDF();
                FormatoAjuste formato = crearFormatoAjuste(folio, movimiento, usuario);
                String archivo = generar.generarFormato(formato);
                ControlImpresion impresion = new ControlImpresion(movimiento.folio, archivo, formato.descripcion, formato.modulo, true, true);
                impresion.imprimirDefault();
            }
        }

        private FormatoAjuste crearFormatoAjuste(String folio, Core.Modelos.MovimientoCaja movimiento, Usuario usuario)
        {
            FormatoAjuste formato = new FormatoAjuste();

            formato.modulo = EsquemaModulos.habilitar;
            formato.tipoMov = movimiento.idMovimientoCajaTipo;
            formato.concepto = movimiento.idMovimientoCajaConcepto;
            formato.sucursal = Sesion.usuario.sucursal;
            formato.cajero = c.nombre;
            formato.fecha = DateTime.Now;
            formato.caja = c.noCaja;
            formato.autorizo = usuario.nombre;
            formato.folio = folio;
            formato.descripcion = "Habilitar Caja";
            formato.total = movimiento.importeTotal < 0 ? movimiento.importeTotal * -1 : movimiento.importeTotal;
            formato.observaciones = movimiento.observaciones;

            List<FormatoDesgloce> list = new List<FormatoDesgloce>();
            foreach (DataGridViewRow item in DGVDenominacion.Rows)
            {
                if (item.Cells["cantidad"].Value != null && !item.Cells["cantidad"].Value.ToString().Equals(""))
                {
                    Decimal cantidad = Convert.ToDecimal(item.Cells["cantidad"].Value);
                    if (cantidad > 0)
                    {
                        FormatoDesgloce desgloce = new FormatoDesgloce();
                        desgloce.denominacion = item.Cells["denominacion"].Value.ToString();
                        desgloce.cantidad = cantidad;
                        desgloce.total = Convert.ToDecimal(item.Cells["monto"].Value) * cantidad;

                        list.Add(desgloce);
                    }
                }
            }

            formato.desgloce = list;

            return formato;
        }

        private Usuario obtenerAutorizador(int idUsuario)
        {
            Result<Usuario> res = iUsuario.consultarPorId(idUsuario);
            if (res.isSuccess())
            {
                return res.getResult();
            }
            else
            {
                return null;
            }
        }
    }
}
