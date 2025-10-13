using Core.Auxiliares;
using Core.Interfaces.Consolidacion;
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
using Core.Extensiones;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Monitoreo;

namespace WindowsForms.Loader
{
    public partial class WFLoaderConsolidar : Form
    {
        public delegate void delegadoRetorno(List<Core.Modelos.Consolidacion> lConsolidado);
        public event delegadoRetorno respuestaConsolidar;

        BackgroundWorker hCodigo;
        IConsolidacion iConsolidacion;
        IEvMon iEvMon;
        List<Core.Modelos.Consolidacion> listaAConsolidar;
        Result<List<Core.Modelos.Consolidacion>> res;
        int idSucursal;
        int idUsuario;
        bool xdia;
        ControladorFacturas controlFacturas;
        Core.Modelos.Facturacion facturacion;
        IFacturacionABC iFacturacion;
        int idFacturacion;
        int consolidados;
        int exitosos;
        int totalConsolidaciones;
        String mensajeError;
        public delegate void actualizarContadores();
        String tipoRedondeo;
        IVariablesConfiguracion ivc;
        bool fallo = false;

        public WFLoaderConsolidar(IConsolidacion _iConsolidacion, List<Core.Modelos.Consolidacion> _listaAConsolidar, int _idSucursal, int _idUsuario, bool _xdia, IFacturacionABC iFacturacion, ControladorFacturas controlFacturas, IVariablesConfiguracion ivc, IEvMon _iEvMon)
        {
            InitializeComponent();
            iConsolidacion = _iConsolidacion;
            listaAConsolidar = _listaAConsolidar;
            idSucursal = _idSucursal;
            idUsuario = _idUsuario;
            xdia = _xdia;
            this.iFacturacion = iFacturacion;
            this.controlFacturas = controlFacturas;
            this.ivc = ivc;
            this.iEvMon = _iEvMon;
            controlFacturas.errorRespuesta += new ControladorFacturas.delegadoRespuesta(resultadoError);
            controlFacturas.exitoso += new ControladorFacturas.delegadoRespuesta(resultadoExitoso);
            exitosos = 0;
            consolidados = 0;
            totalConsolidaciones = 0;
            cargarTipoFormato();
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

        private void WFLoaderConsolidar_Load(object sender, EventArgs e)
        {
            if (xdia)
            {
                progressBar1.Maximum = listaAConsolidar.Count() - 1 + 1;
            }
            else
            {
                progressBar1.Maximum = 1 + 2;
            }
            progressBar1.Step = 1;
            progressBar1.Value = 0;
            crearHilo();          
        }

        private void crearHilo( ) 
        {
            hCodigo = new BackgroundWorker();
            hCodigo.DoWork += new DoWorkEventHandler(consolidarWork);            
            hCodigo.ProgressChanged += new ProgressChangedEventHandler(hCodigo_ProgressChanged);
            hCodigo.RunWorkerCompleted += new RunWorkerCompletedEventHandler(hCodigo_RunWorkerCompleted);            
            hCodigo.WorkerReportsProgress = true;
            hCodigo.RunWorkerAsync();
        }

        private void consolidarWork(object sender, DoWorkEventArgs e)
        {
            res = iConsolidacion.Consolidar(listaAConsolidar, idSucursal, idUsuario, hCodigo);
            if (res.isSuccess())
            {
                consolidados = 0;
                totalConsolidaciones = res.getResult().Count;
                hCodigo.ReportProgress(1);

                List<Core.Modelos.Consolidacion> consolidaciones = res.getResult();
                e.Result = consolidaciones;

                foreach (Core.Modelos.Consolidacion item in consolidaciones)
                {
                    consolidar(item.id_consolidacion);
                    consolidados++;
                    hCodigo.ReportProgress(consolidados + 1);
                }
                eliminarMonitoreos();
            }
            else
            {
                this.fallo = true;
            }            
        }
        private void hCodigo_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;

            if (e.ProgressPercentage == 1)
            {
                lbTotal1.Text = totalConsolidaciones.ToString();
                lbTotal2.Text = totalConsolidaciones.ToString();
            }
            
            actualizarConteo();
        }
        void hCodigo_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (this.fallo)
            {
                DialogResult dRes = MessageBox.Show(Errores.NO_REALIZO_CONSOLIDACION, "Consolidación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (dRes == DialogResult.OK)
                {
                    this.Close();
                }
            }
            else
            {
                if (exitosos == totalConsolidaciones)
                {
                    lbProceso.Text = "Consolidación Exitosa";
                }
                else
                {
                    lbProceso.Text = "Proceso terminado con errores";
                }

                habilitarBoton(btnAceptar, true);
                progressBar1.MarqueeAnimationSpeed = 0;

                if (!string.IsNullOrWhiteSpace(mensajeError))
                {
                    MessageBox.Show(mensajeError);
                }
                respuestaConsolidar((List<Core.Modelos.Consolidacion>)e.Result);
            }
        }        

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void consolidar(int idConsolidacion)
        {
            Result<List<FormatoFacturaConcepto>> resFF = null;
            Result<String> resFP = null;
            Result<int> resFact = null;

            if (controlFacturas.optimo)
            {

                resFF = iConsolidacion.consultaDatosArticuloConsolidacion(idConsolidacion, false);
                if (resFF.isSuccess())
                {
                    resFP = iConsolidacion.consultaFormaPagoMaxima(idConsolidacion);
                    if (resFP.isSuccess())
                    {
                        List<FormatoFacturaConcepto> conceptos = new List<FormatoFacturaConcepto>();
                        conceptos = resFF.getResult();
                        decimal iva = conceptos.Sum(concepto => concepto.iva);
                        decimal ieps = conceptos.Sum(concepto => concepto.ieps);
                        decimal descuento = conceptos.Sum(concepto => concepto.descuento);
                        decimal subTotal = conceptos.Sum(concepto => concepto.subtotal).redondear();

                        FormatoFactura formato = new FormatoFactura(tipoRedondeo);                       

                        formato.conceptos = conceptos;
                        formato.descuento = conceptos.Sum(concepto => concepto.descuento);
                        formato.subTotal = subTotal;
                        formato.usoCFDI = controlFacturas.cf.usoCFDIGlobal;
                        formato.fecha = DateTime.Now;
                        formato.moneda = "MXN";
                        formato.rfc = controlFacturas.cf.rfcGlobal;
                        formato.nombre = controlFacturas.cf.razonGlobal;

                        List<FormatoFacturaTraslado> traslados = FormatoFacturaTraslado.clonar(conceptos.SelectMany(concepto => concepto.impuesto).ToList());
                        traslados = traslados.GroupBy(item => item.tasa).Select(group =>
                        {
                            FormatoFacturaTraslado temp = group.First();
                            temp.importe = group.Sum(item => item.importe.manejoRedondeo(tipoRedondeo));
                            return temp;
                        }).ToList();

                        formato.traslados = traslados;
                        formato.totalTraslados = traslados.Sum(t => t.importe.manejoRedondeo(tipoRedondeo));
                        formato.total = formato.subTotal + formato.totalTraslados - formato.descuento;

                        formato.formaPago = resFP.getResult();
                        formato.metodoPago = "PUE";
                        formato.residenciaFiscal = "";
                        formato.tipoComprobante = "I";
                        formato.cpExpedicion = "54030";
                        formato.condicionesPago = "";
                        formato.serie = "CV001";
                        
                        int idCliente = controlFacturas.cf.idClienteGlobal;
                        facturacion = new Core.Modelos.Facturacion(iva, ieps, descuento, subTotal, formato.total, idCliente, Sesion.usuario.idUsuario, controlFacturas.cf.idUsoCFDI);
                        resFact = iFacturacion.guardarTransaccional(facturacion, null, idConsolidacion, Sesion.usuario.idCaja);

                        idFacturacion = resFact.getResult();
                        facturacion.setIdFacturacion(idFacturacion);

                        if (resFact.isSuccess())
                        {
                            
                            string error = string.Empty;

                            if (AccesoInternet())
                            {
                                mensajeError = "";
                                controlFacturas.crearXML(formato.ToString(), error, controlFacturas.cf.correo);
                            }
                            else
                            {
                                resultadoError(Errores.CONEXION_INTERNET, "");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Facturacion: " + resFact.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Formas de pago: " + resFP.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                else
                {
                    MessageBox.Show("Formato facturacion concepto: " + resFF.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
            else
            {
                MessageBox.Show("Configuración de facturación no ha sido cargada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            mensajeError += error + "\n";
        }

        private void resultadoExitoso(String folioFiscal, String mensajeCorreo)
        {
            facturacion.setFolioFiscal(folioFiscal);
            Result<int> res = iFacturacion.actualizar(facturacion, Sesion.usuario.idCaja);
            if (!res.isSuccess())
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ++exitosos;
            }
            if (!string.IsNullOrWhiteSpace(mensajeError))
            {
                mensajeError += folioFiscal + ": " + mensajeCorreo;
            }

            this.Invoke(new actualizarContadores(actualizarConteo));
        }

        private void eliminarMonitoreos() {
            Result<bool> res = iEvMon.eliminarMonitoreosPorMaxDias(Sesion.usuario.idSucursal, "consolidacion");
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

        private void habilitarBoton(Button btn, bool habilitar)
        {
            btn.Enabled = habilitar;
            if (habilitar)
            {
                this.btnAceptar.BackColor = System.Drawing.SystemColors.HotTrack;
                this.btnAceptar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            }
            else
            {
                btn.BackColor = System.Drawing.SystemColors.ControlLight;
                btn.FlatAppearance.BorderColor = System.Drawing.SystemColors.ScrollBar;
            }
        }

        private void actualizarConteo()
        {
            lbConsolidando.Text = consolidados.ToString();
            lbExitosos.Text = exitosos.ToString();
        }

    }
}
