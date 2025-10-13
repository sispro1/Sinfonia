using Core.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Facturas;
using Repositorio.Facturas;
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
using WindowsForms.PuntoDeVenta;
using Core.Extensiones;
using Core.Interfaces.Consolidacion;
using GeneradorFormatos.MovimientosAlmacen;

namespace WindowsForms.Facturacion
{
    public partial class WFFacturacionPendiente : Form
    {
        public IFacturacionABC iFacturacion;
        public IConsolidacion iConsolidacion;
        WFProgresoProductos progreso;
        Core.Modelos.Facturacion facturacion;
        ControladorFacturas controlFacturas;
        int porcentaje;
        String claveSAT;
        IVariablesConfiguracion ivc;
        String cp;
        int idFacturacion;
        IDatosFacturacion _iDatosFacturacion;
        public delegate void actualizarGrid();
        String tipoRedondeo;

        public WFFacturacionPendiente(IFacturacionABC _iFacturacion, IVariablesConfiguracion ivc, IDatosFacturacion iDatosFacturacion, IConsolidacion iConsolidacion)
        {
            InitializeComponent();
            this.iFacturacion = _iFacturacion;
            this.ivc = ivc;
            this._iDatosFacturacion = iDatosFacturacion;
            this.iConsolidacion = iConsolidacion;
            controlFacturas = new ControladorFacturas(new DAOConfiguracionFacturacion());
            controlFacturas.errorRespuesta += new ControladorFacturas.delegadoRespuesta(resultadoError);
            controlFacturas.exitoso += new ControladorFacturas.delegadoRespuesta(resultadoExitoso);
            cargarCodigoPostal();
            cargarTipoFormato();
            InitializeBackgroundWorker();
        }

        private void cargarCodigoPostal()
        {
            Result<VariableConfiguracion> res = ivc.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");

            if (res.isSuccess())
            {
                cp = res.getResult().valor;
            }
            else
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cargarTipoFormato()
        {
            Result<VariableConfiguracion> res = ivc.obtenerVariableSN(Sesion.usuario.idSucursal, "TIPO_RECORTE_2_DECIMALES_PV");
            if (res.isSuccess())
            {
                tipoRedondeo = res.getResult().valor;
            }
            else
            {
                tipoRedondeo = "redondear";
            }
        }

        private void WFFacturacionPendiente_Load(object sender, EventArgs e)
        {
            crearEncabezadoTabla();
            cargarFacturasPendientes();
        }
        private void crearEncabezadoTabla()
        {
            DGVFacturacion.Columns.Add("idFacturacion", "Facturacion");
            DGVFacturacion.Columns.Add("idConsolidacion", "Consolidacion");
            DGVFacturacion.Columns.Add("fecha", "Fecha");
            DGVFacturacion.Columns.Add("venta", "Venta");
            DGVFacturacion.Columns.Add("subtotal", "SubTotal");
            DGVFacturacion.Columns.Add("impuestos", "Impuestos");
            DGVFacturacion.Columns.Add("descuento", "Descuento");
            DGVFacturacion.Columns.Add("total", "Total");
            DGVFacturacion.Columns.Add("detalle", "Detalle Error");
            DGVFacturacion.Columns.Add("idCliente", "Cliente");
            DGVFacturacion.Columns.Add("Cliente", "Cliente");
            DGVFacturacion.Columns.Add("usoCFDI", "uso");
            DGVFacturacion.Columns.Add("idUsoCFDI", "idUsoCFDI");

            DGVFacturacion.Columns["subtotal"].DefaultCellStyle.Format = "C2";
            DGVFacturacion.Columns["impuestos"].DefaultCellStyle.Format = "C2";
            DGVFacturacion.Columns["total"].DefaultCellStyle.Format = "C2";
            DGVFacturacion.Columns["descuento"].DefaultCellStyle.Format = "C2";

            DGVFacturacion.Columns["idFacturacion"].Visible = false;
            DGVFacturacion.Columns["idConsolidacion"].Visible = false;
            DGVFacturacion.Columns["idCliente"].Visible = false;

            DGVFacturacion.Columns["fecha"].FillWeight = 2;
            DGVFacturacion.Columns["venta"].FillWeight = 1;
            DGVFacturacion.Columns["subtotal"].FillWeight = 1;
            DGVFacturacion.Columns["impuestos"].FillWeight = 1;
            DGVFacturacion.Columns["descuento"].FillWeight = 1;
            DGVFacturacion.Columns["total"].FillWeight = 1;
            DGVFacturacion.Columns["detalle"].FillWeight = 2;
            DGVFacturacion.Columns["Cliente"].FillWeight = 2;

            DGVFacturacion.Columns["usoCFDI"].Visible = false;
            DGVFacturacion.Columns["idUsoCFDI"].Visible = false;
        }
        private void cargarFacturasPendientes() {
            DGVFacturacion.Rows.Clear();
            Result<List<FacturacionPendiente>> resultP = iFacturacion.buscarFacturasPendientes();
            if (resultP.isSuccess())
            {
                List<FacturacionPendiente> lfp = resultP.getResult();
                foreach (FacturacionPendiente f in lfp) {
                    DGVFacturacion.Rows.Add(f.id_facturacion, f.id_consolidacion, f.fecha_generado, f.venta, f.subtotal, f.impuestos, f.descuento, f.total, f.detalleError, f.idCliente, f.nombre, f.usoCFDI, f.idUsoCFDI);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (camposValidos()) {
                DGVFacturacion.Rows.Clear();
                buscarFacturas();
            }
        }
        private void buscarFacturas() {
            String sIni = tbFechaIni.Text;
            String sFin = tbFechaFin.Text;
            DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            fechaIni = fechaIni.Date.AddDays(0).AddTicks(1);
            fechaFin = fechaFin.Date.AddDays(1).AddTicks(-1);

            Result<List<FacturacionPendiente>> resultP = iFacturacion.buscarFacturasPendientesFecha(fechaIni, fechaFin);
            if (resultP.isSuccess())
            {
                List<FacturacionPendiente> lfp = resultP.getResult();
                foreach (FacturacionPendiente f in lfp)
                {
                    DGVFacturacion.Rows.Add(f.id_facturacion, f.id_consolidacion, f.fecha_generado, f.venta, f.subtotal, f.impuestos, f.descuento, f.total, f.detalleError, f.idCliente, f.nombre,f.usoCFDI, f.idUsoCFDI);
                }
            }

        }
        private bool camposValidos()
        {
            bool valido = true;
            string mensaje = "";
            if (!String.IsNullOrEmpty(tbFechaIni.Text.Trim()) && !String.IsNullOrEmpty(tbFechaFin.Text.Trim()))
            {
                String sIni = tbFechaIni.Text;
                String sFin = tbFechaFin.Text;
                DateTime fechaIni = DateTime.ParseExact(tbFechaIni.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                DateTime fechaFin = DateTime.ParseExact(tbFechaFin.Text, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                Int32 dif = DateTime.Compare(fechaIni, fechaFin);
                if (dif > 0)
                {
                    mensaje = mensaje + "la fecha fin debe ser mayor a la fecha inicial" + "\n";
                    valido = false;
                }
            }
            if (!valido)
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            return valido;
        }
        private void DGVFacturacions_CellDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridView dgv = (DataGridView)sender;

                DataGridViewRow row = dgv.SelectedRows[0];
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.facturacion, EsquemaPermisos.alta, "Autorizacion para facturar");
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
                {
                    if (autorizacion)
                    {
                        progreso = new WFProgresoProductos("Facturando ...", "marquee");
                        bwFacturacion.RunWorkerAsync(row);
                        progreso.StartPosition = FormStartPosition.CenterScreen;
                        progreso.ShowDialog();
                    }
                });
                control.verificaAutorizacion();
            }
        }

        private void accionAtajos(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.Q)
                cerrar();
        }
        private void cerrar()
        {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void facturar(BackgroundWorker worker, DataGridViewRow row)
        {
            Result<List<FormatoFacturaConcepto>> resFF = null;
            Result<String> resFP = null;
            Result<DatosFacturacion> resDatos = null;
            String sFolios = row.Cells["venta"].Value.ToString();
            int idConsolidacion = Convert.ToInt32(row.Cells["idConsolidacion"].Value);
            List<String> folios = sFolios.Split(',').ToList();
            worker.ReportProgress(10);

            if (controlFacturas.optimo)
            {
                resFF = idConsolidacion > 0 ? iConsolidacion.consultaDatosArticuloConsolidacion(idConsolidacion,true) : iFacturacion.consultaArticulosFacturacionPendiente(folios);
                if (resFF.isSuccess())
                {
                    resFP = idConsolidacion > 0 ? iConsolidacion.consultaFormaPagoMaxima(idConsolidacion) : iFacturacion.consultaFormaPagoMaxima(folios);
                    if (resFP.isSuccess())
                    {
                        resDatos = _iDatosFacturacion.buscarPorIdCliente((int)row.Cells["idCliente"].Value);

                        if (resDatos.isSuccess())
                        {
                            FormatoFactura formato = new FormatoFactura(tipoRedondeo);
                            List<FormatoFacturaConcepto> conceptos = new List<FormatoFacturaConcepto>();
                            DatosFacturacion datos = resDatos.getResult();

                            idFacturacion = (int)row.Cells["idFacturacion"].Value;
                            facturacion = new Core.Modelos.Facturacion(idFacturacion);
                            conceptos = resFF.getResult();

                            formato.conceptos = conceptos;
                            formato.descuento = conceptos.Sum(concepto => concepto.descuento);
                            formato.subTotal = conceptos.Sum(concepto => concepto.subtotal).redondear();

                            formato.usoCFDI = row.Cells["usoCFDI"].Value.ToString();
                            formato.folio = sFolios;
                            formato.fecha = DateTime.Now;
                            formato.moneda = "MXN";
                            formato.rfc = datos.rfc;
                            formato.nombre = datos.razonSocial;
                            formato.totalTraslados = conceptos.Sum(concepto => concepto.impuesto.Sum(imp => imp.importe.manejoRedondeo(tipoRedondeo))); //Convert.ToDecimal(row.Cells["impuestos"].Value);//conceptos.Sum(concepto => concepto.impuesto.Sum(imp => imp.importe.redondear())).formatoDecimal();//lMC.Sum(ticket => ticket.iva + ticket.ieps);
                            formato.total = formato.subTotal + formato.totalTraslados - formato.descuento;

                            List<FormatoFacturaTraslado> traslados = FormatoFacturaTraslado.clonar(conceptos.SelectMany(concepto => concepto.impuesto).ToList());
                            traslados = traslados.GroupBy(item => item.tasa).Select(group =>
                            {
                                FormatoFacturaTraslado temp = group.First();
                                temp.importe = group.Sum(item => item.importe.manejoRedondeo(tipoRedondeo));
                                return temp;
                            }).ToList();
                            formato.traslados = traslados;

                            formato.formaPago = resFP.getResult();
                            formato.metodoPago = "PUE";
                            //formato.residenciaFiscal = "";
                            formato.tipoComprobante = "I";
                            formato.cpExpedicion = cp;
                            //formato.condicionesPago = "";
                            //formato.serie = "CV001";
                            string error = string.Empty;

                            if (AccesoInternet())
                            {
                                controlFacturas.crearXML(formato.ToString(), error, datos.email);
                                //MessageBox.Show(formato.ToValid(), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                resultadoError(Errores.CONEXION_INTERNET, "");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Facturacion: " + resDatos.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            worker.ReportProgress(100);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Formas de pago: " + resFP.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        worker.ReportProgress(100);
                    }
                }
                else
                {
                    MessageBox.Show("Formato facturacion concepto: " + resFF.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    worker.ReportProgress(100);
                }
            }
            else
            {
                MessageBox.Show(Errores.CONFIGURACION_FACTURACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                worker.ReportProgress(100);
            }
        }

        private void resultadoError(String error, String mensajeCorreo)
        {
            facturacion.setError(error);
            Result<int> res = iFacturacion.actualizar(facturacion, Sesion.usuario.idCaja);
            if (!res.isSuccess())
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            bwFacturacion.ReportProgress(100);
        }

        private void resultadoExitoso(String folioFiscal, String mensajeCorreo)
        {
            facturacion.setFolioFiscal(folioFiscal);
            facturacion.setError("");
            Result<int> res = iFacturacion.actualizar(facturacion, Sesion.usuario.idCaja);
            if (!res.isSuccess())
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MessageBox.Show("Timbrado exitoso.\n" + mensajeCorreo, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            GenerarPDF generador = new GenerarPDF();
            ControlImpresion impresion = new ControlImpresion(generador.generarFormato(controlFacturas.cf.rutaGuardado + folioFiscal + ".xml"), true, false, EsquemaModulos.facturacion, "la factura");
            impresion.imprimirDefault();
            DGVFacturacion.Invoke(new actualizarGrid(cargarFacturasPendientes));
        }

        private bool AccesoInternet()
        {
            try
            {
                System.Net.IPHostEntry host = System.Net.Dns.GetHostEntry("www.google.com");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Inicializa los eventos asociados al BackgroundWorker de la carga de productos
        /// </summary>
        private void InitializeBackgroundWorker()
        {
            bwFacturacion.DoWork += new DoWorkEventHandler(bwFacturacion_DoWork);
            bwFacturacion.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwFacturacion_RunWorkerCompleted);
            bwFacturacion.ProgressChanged += new ProgressChangedEventHandler(bwFacturacion_ProgressChanged);
        }

        /// <summary>
        /// Asocia la tarea a realizar al Worker
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bwFacturacion_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            facturar(worker, (DataGridViewRow)e.Argument);
        }

        /// <summary>
        /// Funcionalidad asociada al progreso del worker
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bwFacturacion_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            porcentaje = e.ProgressPercentage;
            progreso.actualizar(porcentaje);
        }


        /// <summary>
        /// Funcionalidad asociada al termino del Worker de carga de productos
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bwFacturacion_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            // First, handle the case where an exception was thrown.
            if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message);
            }
            else
            {
                // Finally, handle the case where the operation 
                // succeeded.                
                if (Application.OpenForms["WFProgresoProductos"] != null)
                {
                    progreso.Visible = false;
                }
                progreso.Close();
            }
        }
    }
}
