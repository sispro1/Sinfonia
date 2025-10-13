using Core.Auxiliares;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.PuntoDeVenta;
using Core.Modelos;
using FabricaEnlaceBanco.Controladores;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Configuraciones;
using Repositorio.EnlaceBanco;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsForms.Auxiliares;

namespace WindowsForms.MovimientosAlmacen
{
    public partial class WFTransaccionesBanco : Form
    {
        List<TransaccionBanco> transacciones;
        string folio = string.Empty;
        string fechaInicio = string.Empty;
        string fechaFin = string.Empty;

        const int FOLIO_VENTA = 0;
        const int NO_AUTORIZACION = 1;
        const int REFERENCIA = 2;
        const int FECHA = 3;
        const int IMPORTE = 4;
        const int BANCO = 5;
        const int ID_TRANSACCION = 6;
        const int OPERACION = 7;
        string operacionActual = "";
        string referenciaActual = "";
        int idTransaccionBancoActual = 0;
        
        
        string tipoTransaccion = "";
        const string BANCOMER = "BANCOMER";
        const string SANTANDER = "SANTANDER";
        const string TPV = "TPV";

        ITransaccionBanco iTransaccion;
        ITicketBancomer iTicketBancomer;

        ControladorEnlaces ctlEnlaces;

        bool deMovimientoAlmacen = false;
        /// <summary>
        /// Constructor que configura la ventana para poder visualizar sólo las transacciones de cierta venta, se ocupa en movimientos de almacen.
        /// </summary>
        /// <param name="_folioVenta"></param>
        public WFTransaccionesBanco(string _folioVenta, ITransaccionBanco _iTransaccion, ITicketBancomer _iTicketBancomer)
        {
            iTransaccion = _iTransaccion;
            iTicketBancomer = _iTicketBancomer;
            deMovimientoAlmacen = true;
            folio = _folioVenta;
            InitializeComponent();
            configuracionInicial();
        }
        /// <summary>
        /// Constructor que configura la venta para poder realizar busquedas de transacciones de diferentes ventas y fechas.
        /// </summary>
        public WFTransaccionesBanco(ITransaccionBanco _iTransaccion, ITicketBancomer _iTicketBancomer)
        {
            iTransaccion = _iTransaccion;
            iTicketBancomer = _iTicketBancomer;
            deMovimientoAlmacen = false;
            InitializeComponent();
            configuracionInicial();
        }
        /// <summary>
        /// Valida que los campos sean correctos para una busqueda, asigna el valor a variables globales para realizar la busqueda.
        /// </summary>
        /// <returns></returns>
        private bool camposValidos(){
            if(deMovimientoAlmacen){
                fechaInicio = "";
                fechaFin = "";
                return true;
            }else{
                string mensajeError = "";
                fechaInicio = tbFechaInicio.Text;
                fechaFin = tbFechaFin.Text;
                folio = tbFolio.Text;
                if((fechaInicio != "" && fechaFin == "") || (fechaInicio == "" && fechaFin != "")){
                    mensajeError += Errores.SELECCIONAR_AMBAS_FECHAS + "\n";
                }
                if(fechaInicio == "" && fechaFin == "" && folio == ""){
                    mensajeError += Errores.CAMPOS_VACIOS_TRANSACCIONES_BANCO  + "\n";
                }
                if(mensajeError != ""){
                    MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }else{
                    return true;
                }
            }
            
        }
        private void configuracionInicial(){
            crearEncabezadoTabla();
            if (deMovimientoAlmacen)
            {
                tbFolio.Text = folio;
                tbFolio.Enabled = false;
                tbFechaInicio.Enabled = false;
                tbFechaFin.Enabled = false;
            }
            else {
                tbFolio.Enabled = true;
                tbFechaInicio.Enabled = true;
                tbFechaFin.Enabled = true;
                DateTime hoy = DateTime.Today;
                tbFechaInicio.MaxDate = hoy;
                tbFechaFin.MaxDate = hoy;
            }
            
            buscarTransacciones();
        }
        private void buscarTransacciones(){
            if (true)
            {
                folio = tbFolio.Text;
                fechaInicio = tbFechaInicio.Text;
                fechaFin = tbFechaFin.Text;
                Result<List<TransaccionBanco>> res = iTransaccion.consultarTransaccionBancoPorFechaFolio(folio, fechaInicio, fechaFin);
                if (res.isSuccess())
                {
                    transacciones = res.getResult();
                    llenarGrid();
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void crearEncabezadoTabla()
        {
            if (dgvTransacciones.ColumnCount == 0) {
                dgvTransacciones.Columns.Add("folioVenta", "Folio Venta");
                dgvTransacciones.Columns.Add("noAutorizacion", "No Autorización");
                dgvTransacciones.Columns.Add("referencia", "Ref Financiera");
                dgvTransacciones.Columns.Add("fecha", "Fecha Transacción");
                dgvTransacciones.Columns.Add("importe", "Importe");
                dgvTransacciones.Columns.Add("banco", "Banco");
                dgvTransacciones.Columns.Add("idTransaccion", "ID");
                dgvTransacciones.Columns.Add("operacion", "Operacion");

                dgvTransacciones.Columns["folioVenta"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["folioVenta"].FillWeight = 4;
                dgvTransacciones.Columns["noAutorizacion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["noAutorizacion"].FillWeight = 4;
                dgvTransacciones.Columns["referencia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["referencia"].FillWeight = 4;
                dgvTransacciones.Columns["fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["fecha"].FillWeight = 4;
                dgvTransacciones.Columns["importe"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["importe"].FillWeight = 4;
                dgvTransacciones.Columns["banco"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTransacciones.Columns["banco"].FillWeight = 4;
                dgvTransacciones.Columns["idTransaccion"].Visible = false;
                dgvTransacciones.Columns["operacion"].Visible = false;
            }
        }
        private void llenarGrid() {
            dgvTransacciones.Rows.Clear();
            foreach (TransaccionBanco t in transacciones) {
                dgvTransacciones.Rows.Add(t.folioTicket, t.numeroAutorizacion, t.referencia, t.fechaRegistro, t.importe, t.banco, t.idTransaccion, t.numeroOperacion);
            }
        }

        private void dgvTickets_CurrentCellChanged(object sender, EventArgs e)
        {
            DataGridViewRow r = dgvTransacciones.CurrentRow;
            if(r != null){
                operacionActual = r.Cells[OPERACION].Value.ToString();
                referenciaActual = r.Cells[REFERENCIA].Value.ToString();
                idTransaccionBancoActual = Int32.Parse(r.Cells[ID_TRANSACCION].Value.ToString());
                tipoTransaccion = r.Cells[BANCO].Value.ToString();
                string fecha = r.Cells[FECHA].Value.ToString();
                string importe = r.Cells[IMPORTE].Value.ToString();
                lblSeleccionado.Text = "Reimprimir ticket con referencia " + referenciaActual + " del día " + fecha + " e importe " + importe;
                manejarBloqueoBotonImpresion(tipoTransaccion);
            }
            
        }

        private void manejarBloqueoBotonImpresion(string tipoTransaccion) {
            switch (tipoTransaccion) { 
                case BANCOMER:
                    btnReimprimir.Enabled = true;
                    break;
                case SANTANDER:
                    btnReimprimir.Enabled = true;
                    break;
                default:
                    btnReimprimir.Enabled = false;
                    break;
            }
        }

        private void dgvTickets_KeyDown(object sender, KeyEventArgs e)
        {
            DataGridViewRow r = dgvTransacciones.CurrentRow;
            if (e.KeyCode == Keys.Enter) {
                if (r != null)
                {
                    operacionActual = r.Cells[OPERACION].Value.ToString();
                    referenciaActual = r.Cells[REFERENCIA].Value.ToString();
                    idTransaccionBancoActual = Int32.Parse(r.Cells[ID_TRANSACCION].Value.ToString());
                    tipoTransaccion = r.Cells[BANCO].Value.ToString();
                    reimprimir();
                }
                e.SuppressKeyPress = true;
            }
        }

        private void reimprimir() {
            if (idTransaccionBancoActual.Equals(""))
            {
                switch (tipoTransaccion)
                {
                    case BANCOMER:
                        reimprimirBancomer();
                        break;
                    case SANTANDER:
                        reimprimirSantander();
                        break;
                }
            }
            else
            {
                MessageBox.Show(Errores.ERROR_TICKET_NO_SELECCIONADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reimprimirBancomer() {
            Result<FormatoTicketBancomer> res = iTicketBancomer.consultarPorIdTransaccion(idTransaccionBancoActual);
            if (res.isSuccess())
            {
                FormatoTicketBancomer ticketImprimir = res.getResult();
                ticketImprimir.tipoCopia = "REIMPRESION COMERCIO";
                ControlImpresion controlImp = new ControlImpresion(ticketImprimir, new GenerarPDF());
                controlImp.imprimirTicketBancomer();
            }
            else {
                MessageBox.Show(Errores.ERROR_BUSQUEDA_TICKET, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reimprimirSantander() {
            if (ctlEnlaces != null)
            {
                ctlEnlaces = new ControladorEnlaces(null, new DAOTransaccionBanco(), new DAOUsuarioSantander(), new DAOVariableConfiguracion(), BancosEnlace.Santander);
                Result<bool> resEB = ctlEnlaces.realizaEnlanceBanco();
                if (resEB.isSuccess())
                {
                    ctlEnlaces.reimprimirVoucher(operacionActual);
                }
                else {
                    ctlEnlaces = null;
                    MessageBox.Show(resEB.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else {
                ctlEnlaces.reimprimirVoucher(operacionActual);
            }
        }

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            reimprimir();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            buscarTransacciones();
        }

        private void WFTransaccionesBanco_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || (e.Control && e.KeyCode == Keys.Q))
            {
                this.Close();
            }
            else if (e.Control && e.KeyCode == Keys.G)
            {
                //Aceptar
            }
        }

        private void tbFolio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsLetter(e.KeyChar) || Char.IsNumber(e.KeyChar) || Char.IsControl(e.KeyChar))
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
