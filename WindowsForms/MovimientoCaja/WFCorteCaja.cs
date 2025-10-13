using Core.Auxiliares;
using Core.Interfaces.Logger;
using Core.Interfaces.MovimientoCaja;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Configuraciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using WindowsForms.PuntoDeVenta;

namespace WindowsForms.MovimientoCaja
{
    public partial class WFCorteCaja : WindowsFormMonitoreable
    {
        public bool errorCargar = false;
        bool hayCambios         = false;
        int idCaja              = 0;
        string noCaja           = "0";

        List<ResumenCorte> lstResumenesCorte = new List<ResumenCorte>();
        Cierre cierre                        = new Cierre();
        Caja caja;
        ControladorCajon ctlCajon;
        ICajaRepositorio iCaja;
        ILoggerSinfonia iLog;
        IGuardarMovimientoCaja iMovsCaja;
        ICorte iCorte;
        IGuardarMovimientoCaja iGMC;
        //Interfaces

        public WFCorteCaja(ICajaRepositorio _iCaja, ILoggerSinfonia _iLog, IGuardarMovimientoCaja _iMovsCaja, ICorte _iCorte, IGuardarMovimientoCaja _iGMC)
        {
            this.iCaja     = _iCaja;
            this.iLog      = _iLog;
            this.iMovsCaja = _iMovsCaja;
            this.iCorte    = _iCorte;
            this.iGMC      = _iGMC;
            ctlCajon       = new ControladorCajon(new DAOVariableConfiguracion());
            InitializeComponent();
            cargarCajas();
        }

        /// <summary>
        /// Método que se ejecuta al cargar Corte de Caja.
        /// Se autorrellena labels "No. Caja" y "Cajero"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFCorteCaja_Load(object sender, EventArgs e)
        {
            var bmp        = new Bitmap(WindowsForms.Properties.Resources.LogoSinfonia_95X95);
            this.Icon      = Icon.FromHandle(bmp.GetHicon());
            lblNoCaja.Text = "No. Caja: " + Sesion.usuario.caja;
            lblCajero.Text = "Cajero: " + Sesion.usuario.nombreUsuario;

            //Si tipo caja no es Sistemas se inhabilita combo cajas y se selecciona la caja configurada
            if (Sesion.usuario.idTipoCaja != 2 && Sesion.usuario.idTipoCaja != 1)
            {
                cmbCajas.SelectedValue = Sesion.usuario.idCaja;
                cmbCajas.Enabled       = false;
            }

            dgvResumenCorte.ColumnCount                           = 2;
            dgvResumenCorte.Columns[0].Name                       = "Concepto";
            dgvResumenCorte.Columns[0].SortMode                   = DataGridViewColumnSortMode.NotSortable;
            dgvResumenCorte.Columns[1].Name                       = "Importe";
            dgvResumenCorte.Columns[1].SortMode                   = DataGridViewColumnSortMode.NotSortable;
            dgvResumenCorte.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Cargar combo con las cajas de la sucursal configurada.
        /// </summary>
        private void cargarCajas()
        {
            iLog.LogMessage("Consultar lista cajas por sucursal #{Sesion.usuario.idSucursal}");
            Result<List<Caja>> res = iCaja.consultarPorSucursal(Sesion.usuario.idSucursal);

            if (res.isSuccess())
            {
                List<Caja> lstCajas = new List<Caja>();
                lstCajas.Add(new Caja(0, "-- Seleccione --"));
                lstCajas.AddRange(res.getResult());

                cmbCajas.DataSource            = lstCajas;
                cmbCajas.DisplayMember         = "nombre";
                cmbCajas.ValueMember           = "idCaja";
                cmbCajas.SelectedValue         = 0;
                cmbCajas.SelectedIndexChanged += cmbCajas_SelectedIndexChanged;
            }
            else
            {
                iLog.LogMessage("Error al consultar lista cajas por sucursal #{Sesion.usuario.idSucursal}. Mensaje: {res.getError()._message}");
                errorCargar = true;
                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Cajas"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Evento que se ejecuta cuando se cambia la selección de caja.
        /// Se revisa si la caja seleccionada está habiltada.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbCajas_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTotalEfectivo.Text = "";

            lstResumenesCorte.Clear();

            hayCambios = true;
            idCaja     = (int)cmbCajas.SelectedValue;
            noCaja     = cmbCajas.Text;

            iLog.LogMessage("Revisar si caja está #{idCaja} habilitada.");

            if (idCaja == 0)
            {
                inhabilitarBotones();
                dgvResumenCorte.Rows.Clear();
            }
            else
            {
                Result<bool> resC = iCaja.estaHabilitada(idCaja);

                if (resC.isSuccess())
                {
                    if (!resC.getResult())
                    {
                        inhabilitarBotones();
                        dgvResumenCorte.Rows.Clear();
                        MessageBox.Show(Errores.CAJA_INHABILITADA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //if (Sesion.usuario.idTipoCaja != 2)
                        //    this.Close();
                    }
                    else
                    {
                        btnReimprimir.Enabled            = true;
                        Result<List<ResumenCorte>> resMC = iMovsCaja.consultarCorte(idCaja);

                        if (resMC.isSuccess())
                        {
                            btnCorteTotal.Enabled = true;
                            btnChequeo.Enabled    = true;
                            btnCorteCeros.Enabled = false;
                            lstResumenesCorte     = resMC.getResult();
                        }
                        else
                        {
                            if (resMC.getError()._message.Equals(Errores.SIN_RESULTADOS))
                            {
                                btnCorteTotal.Enabled = false;
                                btnChequeo.Enabled    = false;
                                btnCorteCeros.Enabled = true;
                            }
                            else
                            {
                                inhabilitarBotones();
                                iLog.LogMessage("Error al consultar movimientos caja de la caja #{idCaja}. Mensaje: {resMC.getError()._message}");
                                MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Movimientos de Caja"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else
                {
                    inhabilitarBotones();
                    dgvResumenCorte.Rows.Clear();
                    iLog.LogMessage("Error al consultar si la caja #{idCaja} está habilitada. Mensaje: {res.getError()._message}");
                    MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Caja habilitada"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Enabled false botones.
        /// </summary>
        private void inhabilitarBotones()
        {
            btnCorteTotal.Enabled = false;
            btnChequeo.Enabled    = false;
            btnCorteCeros.Enabled = false;
            //btnReimprimir.Enabled = false;
        }

        /// <summary>
        /// Evento que se ejecuta al dar clic sobre el botón Cancelar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            salir();
        }

        /// <summary>
        /// Método para cerrar la ventana.
        /// Si hay cambios se preguntara si desea salir.
        /// </summary>
        private void salir()
        {
            if (hayCambios)
            {
                DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }

        /// <summary>
        /// Capturar la entrada del teclado para los shortcuts.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void WFCorteCaja_KeyDown(object sender, KeyEventArgs e)
        {
            //Shortcut salir (Ctrl + Q)
            if ((e.Control && e.KeyCode == Keys.Q) || e.KeyCode == Keys.Escape)
            {
                salir();
            }
        }

        /// <summary>
        /// Evento que se ejectuta cuando se da clic a "Realizar Corte Total".
        /// Carga resúmenes en el grid.
        /// Pregunta si desea imprimir.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCorteTotal_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Recuerda tambien cerrar el LOTE en la Terminal Bancaria", "ATENCIÓN", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult opt = MessageBox.Show("¿Realizar el corte de la caja "+Sesion.usuario.noCaja+ "?", "Confirmación De Corte", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (opt == DialogResult.OK)
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.corte, EsquemaPermisos.alta, "Realizar Corte de Caja");
                control.autorizacionBuscada    += controlAutorizacionBuscadaAlta;
                control.verificaAutorizacion();
            }
        }

        /// <summary>
        /// Permiso para grealizar corte de caja
        /// </summary>
        /// <param name="tienePermiso"></param>
        private void controlAutorizacionBuscadaAlta(bool tienePermiso)
        {
            if (tienePermiso)
            {
                progressBar1.Visible       = true;
                progressBar1.Style         = ProgressBarStyle.Marquee;
                lblRealizandoCorte.Visible = true;
                int idCaja                 = (int)cmbCajas.SelectedValue;
                cierre.idSucursal          = Sesion.usuario.idSucursal;
                cierre.idCaja              = idCaja;
                cierre.idUsuarioLogueado   = Sesion.usuario.idUsuario;
                cierre.idUsuarioAutorizo   = Sesion.usuario.idUsuario;
                btnCorteTotal.Enabled      = false;
                btnChequeo.Enabled         = false;
                BackgroundWorker bw        = new BackgroundWorker();

                bw.DoWork += bw_DoWork;
                bw.RunWorkerAsync();
                bw.RunWorkerCompleted += bw_RunWorkerCompleted;
            }
        }

        /// <summary>
        /// Al completar el corte de caja en base de datos, pregunta si desea imprimir.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Result<bool> res = (Result<bool>)e.Result;

            if (res.isSuccess())
            {
                progressBar1.Visible       = false;
                lblRealizandoCorte.Visible = false;

                pintarResumenes();

                Result<bool> resC = iCaja.inhabilitarCaja(idCaja);

                if (!resC.isSuccess())
                {
                    MessageBox.Show(Errores.INHABILITAR_CAJA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                if (Sesion.usuario.idCaja == idCaja)
                {
                    ctlCajon.abrirCajon(false);
                }

                mensajeImprimir();
            }
            else
            {
                progressBar1.Visible       = false;
                lblRealizandoCorte.Visible = false;
                string mensaje             = Errores.CORTE_CAJA + "\n¿Desea forzar cierre?";
                DialogResult dRes          = MessageBox.Show(mensaje, "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dRes == DialogResult.Yes)
                {
                    Result<bool> resIC = iCaja.inhabilitarCaja(idCaja);

                    if (!resIC.isSuccess())
                    {
                        MessageBox.Show(Errores.INHABILITAR_CAJA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Ejecuta las reglas para el corte de caja en base de datos.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            llenarCierre();

            Result<bool> res = iCorte.realizarCorteTotal(cierre, iGMC, iCaja);
            e.Result         = res;
        }

        /// <summary>
        /// Evento que se ejectuta cuando se da clic a "Realizar Chequeo".
        /// Carga resúmenes en el grid.
        /// Pregunta si desea imprimir.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnChequeo_Click(object sender, EventArgs e)
        {
            //ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.corte, EsquemaPermisos.consultar, "Consultar Corte de Caja");
            //control.autorizacionBuscada    += controlAutorizacionBuscadaConsulta;
            //control.verificaAutorizacion();

            ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.chequeo, EsquemaPermisos.consultar, "Consultar Chequeo");
            control.autorizacionBuscada += controlAutorizacionBuscadaConsulta;
            control.verificaAutorizacion();
        }

        /// <summary>
        /// Permiso para consultar
        /// </summary>
        /// <param name="tienePermiso"></param>
        void controlAutorizacionBuscadaConsulta(bool tienePermiso)
        {
            if (tienePermiso)
            {
                pintarResumenes();
                mensajeImprimir();
            }
        }

        /// <summary>
        /// Mensaje para imprimir Corte de Caja.
        /// </summary>
        private void mensajeImprimir(bool esReimpresion = false)
        {
            DialogResult dRes = MessageBox.Show("¿Desea imprimir?", "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dRes == DialogResult.Yes)
            {
                imprimir(esReimpresion);
            }
        }

        private void cargarCaja()
        {
            Result<Caja> res = iCaja.consultarPorId(Sesion.usuario.idCaja);

            if (res.isSuccess())
            {
                caja = res.getResult();
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Imprimir Corte de Caja.
        /// </summary>
        private void imprimir(bool esReimpresion = false)
        {
            try
            {
                cargarCaja();

                if (lstResumenesCorte.Count == 0)
                {
                    cargarUltimoCorte(idCaja);
                }

                FormatoCorteCaja formatoCC = new FormatoCorteCaja(Sesion.usuario.sucursal, noCaja, Sesion.usuario.nombreUsuario, "", lstResumenesCorte, esReimpresion);
                GenerarPDF generar         = new GenerarPDF();
                String archivo             = generar.generarFormato(formatoCC);
                ControlImpresion impresion = new ControlImpresion(archivo, false, true, EsquemaModulos.corte, "el corte de caja");

                if (esReimpresion)
                {
                    impresion.imprimirCorte(esReimpresion, 1);
                }
                else
                {
                    impresion.imprimirCorte(esReimpresion, 2);
                }

                /*impresion.imprimirDefault();

                if (!esReimpresion)
                {
                    impresion.imprimirDefault();
                }*/
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Cargar lista de resúmenes del último corte de caja, de la caja seleccionada.
        /// </summary>
        /// <param name="idCaja"></param>
        private void cargarUltimoCorte(int idCaja)
        {
            Result<List<ResumenCorte>> resMC = iMovsCaja.consultarUltimoCorte(idCaja);

            if (resMC.isSuccess())
            {
                lstResumenesCorte = resMC.getResult();
                llenarCierre();
            }
        }

        /// <summary>
        /// Se carga en el grid el resumen de cada forma de pago.
        /// </summary>
        private void pintarResumenes()
        {
            try
            {
                dgvResumenCorte.Rows.Clear();

                int numFilas   = 0;
                //string mensaje = "";

                decimal comision = (from a in lstResumenesCorte
                                    select a.comision).Sum();

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Formas de Pago")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;

                        if (rC.idFormaPago == 1)
                        {
                            decimal subInc = rC.dotacionInicial + rC.incrementos + rC.retInc;

                            dgvResumenCorte.Rows.Add("+Dotación Inicial", moneda(rC.dotacionInicial.ToString()));
                            dgvResumenCorte.Rows.Add("+Incrementos", moneda(rC.incrementos.ToString()));
                            dgvResumenCorte.Rows.Add("-Retiros Incremento", moneda((rC.retInc * -1).ToString()));
                            dgvResumenCorte.Rows.Add("=Subtotal Incrementos", moneda(subInc.ToString()));
                            dgvResumenCorte.Rows.Add("+Recibido", moneda(rC.recibido.ToString()));
                            dgvResumenCorte.Rows.Add("-Cambio", moneda((rC.cambio * -1).ToString()));
                            dgvResumenCorte.Rows.Add("=Subtotal Ventas", moneda(rC.subtotal.ToString()));
                            dgvResumenCorte.Rows.Add("-Retiros Venta", moneda((rC.retVen * -1).ToString()));
                            dgvResumenCorte.Rows.Add("-Gastos", moneda((rC.gastos * -1).ToString()));
                            dgvResumenCorte.Rows.Add("-Cashback", moneda((rC.cashback * -1).ToString()));
                            dgvResumenCorte.Rows.Add("-Comision", moneda((comision).ToString()));

                            //lblTotalEfectivo.Text   = "Total Efectivo Caja: " + rC.total.ToString("C");
                            cierre.dotacionInicial  = rC.dotacionInicial;
                            cierre.totalIncrementos = rC.incrementos;
                            cierre.totalRetiros     = rC.retVen;
                            cierre.totalCambio      = rC.cambio;
                            cierre.totalGastos      = rC.gastos;
                            cierre.totalEfecCaja    = rC.total;
                            cierre.totalCashback = rC.cashback;
                            cierre.totalComision = rC.comision;
                        }
                        else
                        {
                            dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));

                            if (rC.idFormaPago != 99)
                            {
                                cierre.totalOtrasFormasPago += rC.total;
                            }

                            if (rC.nombreFormaPago == "DIFERENCIA EN CORTE")
                            {
                                lblTotalEfectivo.Text = "Diferencia En Corte: " + moneda(rC.total.ToString());
                            }
                        }
                    }
                }

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Impuestos")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                        dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));
                    }
                }

                int cont = 0;
                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    
                    if (rC.descripcionResumen == "Ventas")
                    {
                        if(cont==0)
                        dgvResumenCorte.Rows.Add("Primer Venta:");
                        else
                        dgvResumenCorte.Rows.Add("Ultima Venta:");

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                        dgvResumenCorte.Rows.Add("=Folio", rC.nombreFormaPago.ToString());
                        cont++;
                    }
                }

                foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    if (rC.descripcionResumen == "Ventas Eliminadas")
                    {
                        dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());

                        numFilas = dgvResumenCorte.Rows.Count;

                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                        dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                        dgvResumenCorte.Rows.Add("=Total", moneda(rC.total.ToString()));
                    }
                }

                /*foreach (ResumenCorte rC in lstResumenesCorte)
                {
                    switch (rC.descripcionResumen)
                    {
                        case "Formas de Pago":
                            if (!rC.nombreFormaPago.Equals("Total Disponible"))
                            {
                                dgvResumenCorte.Rows.Add(rC.nombreFormaPago.ToUpper());
                                numFilas = dgvResumenCorte.Rows.Count;
                                dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.Gray;
                                dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;

                                if (rC.idFormaPago == 1)
                                {
                                    /*if (rC.dotacionInicial != 0)
                                    {
                                        dgvResumenCorte.Rows.Add("+Dotación Inicial", rC.dotacionInicial.ToString("C"));
                                    }

                                    if (rC.incrementos != 0)
                                    {
                                        dgvResumenCorte.Rows.Add("+Incrementos", rC.incrementos.ToString("C"));
                                    }

                                    if (rC.retVen != 0)
                                    {
                                        dgvResumenCorte.Rows.Add("-Retiros", (rC.retVen * -1).ToString("C"));
                                    }

                                    if (rC.cambio != 0)
                                    {
                                        dgvResumenCorte.Rows.Add("-Cambio", (rC.cambio * -1).ToString("C"));
                                    }

                                    if (rC.gastos != 0)
                                    {
                                        dgvResumenCorte.Rows.Add("-Gastos", (rC.gastos * -1).ToString("C"));
                                    }*/


                /*dgvResumenCorte.Rows.Add("+Dotación Inicial", rC.dotacionInicial.ToString("C"));
                dgvResumenCorte.Rows.Add("+Incrementos", rC.incrementos.ToString("C"));
                dgvResumenCorte.Rows.Add("-Retiros Incremento", (rC.retInc * -1).ToString("C"));
                dgvResumenCorte.Rows.Add("+Recibido", rC.recibido.ToString("C"));
                dgvResumenCorte.Rows.Add("-Cambio", (rC.cambio * -1).ToString("C"));
                dgvResumenCorte.Rows.Add("=Subtotal", rC.subtotal.ToString("C"));
                dgvResumenCorte.Rows.Add("-Retiros Venta", (rC.retVen * -1).ToString("C"));
                dgvResumenCorte.Rows.Add("-Gastos", (rC.gastos * -1).ToString("C"));

                lblTotalEfectivo.Text = "Total Efectivo Caja: " + rC.total.ToString("C");
                cierre.dotacionInicial = rC.dotacionInicial;
                cierre.totalIncrementos = rC.incrementos;
                cierre.totalRetiros = rC.retVen;
                cierre.totalCambio = rC.cambio;
                cierre.totalGastos = rC.gastos;
                cierre.totalEfecCaja = rC.total;
            }
            else
            {
                /*if (rC.incrementos != 0)
                {
                    dgvResumenCorte.Rows.Add("+Ingresos", rC.incrementos.ToString("C"));
                }
                if (rC.retVen != 0)
                {
                    dgvResumenCorte.Rows.Add("-Egresos", (rC.retVen * -1).ToString("C"));
                }

                //cierre.totalIncrementos += rC.incrementos;
                //cierre.totalRetiros += rC.retiros;
                //if (!rC.nombreFormaPago.Equals("Total Disponible"))*/

                /* dgvResumenCorte.Rows.Add("Total", rC.total.ToString("C"));
                 cierre.totalOtrasFormasPago += rC.total;
             }
         }
         break;


     /*case "VtaDev":
         if (rC.nombreFormaPago.Equals("Ventas"))
         {
             dgvResumenCorte.Rows.Add("+" + rC.nombreFormaPago, rC.total.ToString("C"));
             cierre.totalVenta = rC.total;
         }
         else if (rC.nombreFormaPago.Equals("Devoluciones"))
         {
             dgvResumenCorte.Rows.Add("-" + rC.nombreFormaPago, rC.total.ToString("C"));
             cierre.totalDevoluciones = rC.total;
         }
         else
         {
             dgvResumenCorte.Rows.Add(rC.nombreFormaPago, rC.total.ToString("C"));
         }
         numFilas = dgvResumenCorte.Rows.Count;
         //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.DarkGreen;
         //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
         break;

     case "Canceladas":
         if (rC.nombreFormaPago.Equals("Artículos Cancelados"))
         {
             dgvResumenCorte.Rows.Add(rC.nombreFormaPago, rC.total.ToString());
         }
         else
         {
             dgvResumenCorte.Rows.Add(rC.nombreFormaPago, rC.total.ToString("C"));
         }
         //numFilas = dgvResumenCorte.Rows.Count;
         //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.DarkMagenta;
         //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
         break;*/

                /*case "Impuestos":
                    dgvResumenCorte.Rows.Add(rC.nombreFormaPago, rC.total.ToString("C"));
                    numFilas = dgvResumenCorte.Rows.Count;
                    //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.BackColor = Color.DarkOrange;
                    //dgvResumenCorte.Rows[numFilas - 1].DefaultCellStyle.ForeColor = Color.White;
                    break;

                //case "Existencia Negativa":
                //    mensaje += "#" + rC.total.ToString("#") + " artículos que tienen " + rC.descripcionResumen + ".\n";
                //    break;
                default:
                    break;
            }*/
                /*}

                if (!mensaje.Equals(""))
                {
                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }*/
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCorteCeros_Click(object sender, EventArgs e)
        {
            Result<bool> res = iCaja.inhabilitarCaja(idCaja);

            if (res.isSuccess())
            {
                MessageBox.Show("Caja Inhabilitada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
            }
            else
            {
                MessageBox.Show(Errores.INHABILITAR_CAJA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            mensajeImprimir(true);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvResumenCorte.Rows.Clear();
            lblTotalEfectivo.Text = "";
        }

        private void llenarCierre()
        {
            foreach (ResumenCorte rC in lstResumenesCorte)
            {
                switch (rC.descripcionResumen)
                {
                    case "Formas de Pago":
                        if (rC.idFormaPago == 1)
                        {
                            cierre.dotacionInicial  = rC.dotacionInicial;
                            cierre.totalIncrementos = rC.incrementos;
                            cierre.totalRetiros     = rC.retVen;
                            cierre.totalCambio      = rC.cambio;
                            cierre.totalGastos      = rC.gastos;
                            cierre.totalEfecCaja    = rC.total;
                            cierre.totalCashback = rC.cashback;
                        }
                        else
                        {
                            if (!rC.nombreFormaPago.Equals("Total Disponible"))
                            {
                                cierre.totalOtrasFormasPago += rC.total;
                            }
                        }
                        break;

                    case "VtaDev":
                        if (rC.nombreFormaPago.Equals("Ventas"))
                        {
                            cierre.totalVenta = rC.total;
                        }
                        else if (rC.nombreFormaPago.Equals("Devoluciones"))
                        {
                            cierre.totalDevoluciones = rC.total;
                        }
                        break;

                    default:
                        break;
                }
            }
        }

        private string moneda(string numero)
        {
            CultureInfo culture = CultureInfo.CreateSpecificCulture("en-US");
            culture.NumberFormat.CurrencyNegativePattern = 1;
            return String.Format(culture, "{0:C}", Decimal.Parse(numero));
        }
    }
}