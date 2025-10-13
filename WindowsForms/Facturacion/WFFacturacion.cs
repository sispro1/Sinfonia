using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using Facturas;
using Repositorio.Catalogo;
using Repositorio.Facturas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Catalogo;
using WindowsForms.PuntoDeVenta;
using Core.Extensiones;
using WindowsForms.Auxiliares;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.Logger;
using GeneradorFormatos.MovimientosAlmacen;

namespace WindowsForms.Facturacion
{
    public partial class WFFacturacion : WindowsFormMonitoreable
    {
        WFBusquedaAvanzadaCatalogos busquedaAvanzada;
        DAOBusquedaAvanzadaCatalogos daoBusquedaAvanzada;
        public ICliente iCliente;
        public IDatosFacturacion iDatosFacturacion;
        public ICatalogosEstaticos iCatalogosEstaticos;
        public IFormaDePagoRepositorio iFPPV;
        public IFacturacionABC iFacturacion;
        private bool combosCargados = false;
        private int idCliente;
        private int descuento;
        private decimal iva=0;
        private decimal ieps=0;
        private decimal total=0;
        private decimal subTotal=0; 
        List<FacturacionTicket> lMC = new List<FacturacionTicket>();
        ControladorFacturas controlFacturas;
        int idFacturacion;
        Core.Modelos.Facturacion facturacion;
        WFProgresoProductos progreso;
        int porcentaje;
        String claveSAT;
        int idUsoCFDI;
        IVariablesConfiguracion ivc;
        String cp;
        ILoggerSinfonia iLogger = ServiceLocator.ServiceLocator.GetLoggerInstance();
        DatosFacturacion datosCliente;
        String tipoRedondeo;

        public WFFacturacion(ICliente _iCliente, IDatosFacturacion _iDatosFacturacion, ICatalogosEstaticos _iCatalogosEstaticos, IFacturacionABC _iFacturacion,  IFormaDePagoRepositorio _iFPPV, IVariablesConfiguracion ivc)
        {
            InitializeComponent();
            this.iCliente = _iCliente;
            this.iDatosFacturacion = _iDatosFacturacion;
            this.iCatalogosEstaticos = _iCatalogosEstaticos;
            this.iFacturacion = _iFacturacion;
            this.iFPPV = _iFPPV;
            this.ivc = ivc;
            daoBusquedaAvanzada = new DAOBusquedaAvanzadaCatalogos();
            InitializeBackgroundWorker();
            controlFacturas = new ControladorFacturas(new DAOConfiguracionFacturacion());
            controlFacturas.errorRespuesta += new ControladorFacturas.delegadoRespuesta(resultadoError);
            controlFacturas.exitoso += new ControladorFacturas.delegadoRespuesta(resultadoExitoso);
            cargarCodigoPostal();
            formatoLetraGrid();
            cargarTipoFormato();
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

        private void WFFacturacion_Load(object sender, EventArgs e)
        {
            if (cp != null)
            {
                if (!controlFacturas.optimo)
                {
                    MessageBox.Show(Errores.CONFIGURACION_FACTURACION, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
                else
                {
                    Result<List<CFDI>> resultC = iCatalogosEstaticos.consultarCatalogoCFDI();
                    if (resultC.isSuccess())
                    {
                        List<CFDI> lstCFDIs = resultC.getResult();
                        // Elemento Seleccione
                        lstCFDIs.Insert(0, new CFDI(0, false, "-- Seleccione --", ""));
                        cmbCFDI.DataSource = lstCFDIs;
                        cmbCFDI.ValueMember = "idCFDI";
                        cmbCFDI.DisplayMember = "descripcion";
                        cmbCFDI.SelectedValue = 0;
                    }
                    else
                    {
                        MessageBox.Show(Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "CFDI's"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    combosCargados = true;
                    crearEncabezadoTabla();
                }
            }
            else
            {
                this.Close();
            }       
            
        }
        private void abrirBusquedaAvanzada(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.B)
            {
                string texto = ((TextBox)sender).Text.Trim().ToUpper();
                busquedaAvanzada = new WFBusquedaAvanzadaCatalogos(daoBusquedaAvanzada, EsquemaBusquedaAvanzada.Cliente, texto);
                busquedaAvanzada.elementoSeleccionado += new WFBusquedaAvanzadaCatalogos.delegadoBusqueda(consultarPorID);
                busquedaAvanzada.ShowDialog();
            }
        }
        private void tbRazonSocial_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaRazonSocial();
            }
            if (char.IsSymbol(e.KeyChar) || (char.IsPunctuation(e.KeyChar) && e.KeyChar != 46))
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }
        private void tbTicket_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (char.IsSymbol(e.KeyChar) || (char.IsPunctuation(e.KeyChar)))
            {
                e.Handled = true;
            }
        }
        private void consultarPorID(string idFactIdCliente)
        {
            int idFacturacion = Convert.ToInt32((idFactIdCliente.Split(','))[0]);
            Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorId(idFacturacion);
            if (resultP.isSuccess())
            {
                DatosFacturacion datosFac = resultP.getResult();
                Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                if (resultD.isSuccess())
                {
                    Cliente cliente = resultD.getResult();
                    cargarInformacion(cliente, datosFac);
                }
            }
        }
        private void tbRFC_Press(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                busquedaRFC();
            }
            if (char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar) || e.KeyChar == 32)
            {
                e.Handled = true;
            }
            if (e.KeyChar == 38)
            {
                e.Handled = false;
            }
        }
        private void busquedaRFC()
        {
            string clave = tbRFC.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(clave))
            {
                errorCliente.SetError(tbRFC, Errores.NO_VACIO);
            }
            else
            {
                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRFC(clave);
                if (resultP.isSuccess())
                {
                    DatosFacturacion datosFac = resultP.getResult();
                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        Cliente cliente = resultD.getResult();
                        cargarInformacion(cliente, datosFac);
                    }
                    else
                    {
                        Error error = resultD.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Error error = resultP.getError();
                    tbRFC.Text = "";
                    tbRazonSocial.Text = "";
                    tbResidencia.Text = "";
                    cmbCFDI.SelectedIndex = 0;
                        MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        public void cargarInformacion(Cliente cliente, DatosFacturacion datosFacturacion)
        {
            datosCliente = datosFacturacion;
            string residencia; 
            tbRFC.Text = datosFacturacion.rfc;
            tbRazonSocial.Text = datosFacturacion.razonSocial;
            residencia= datosFacturacion.calle + ' ' + datosFacturacion.numExt.ToString() + ' ' + (datosFacturacion.numInt.Equals("0") ? "" : datosFacturacion.numInt);
            idCliente = cliente.idCliente;
            tbRazonSocial.Enabled = false;
            tbRFC.Enabled = false;

            Result<CodigoPostal> resultCP = iCatalogosEstaticos.consultarCodigoPostalporIdTexto(datosFacturacion.idCP);
            if (resultCP.isSuccess())
            {
                CodigoPostal cp = resultCP.getResult();
                residencia += cp.Estado + ' ' +cp.Municipio+' '+cp.nombre;
                tbResidencia.Text = residencia;
                errorCliente.SetError(tbRazonSocial, "");
                errorCliente.SetError(tbRFC, "");
            }
            else
            {
                MessageBox.Show(Errores.SIN_CONSULTA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbCFDI.SelectedValue = datosFacturacion.idUsoCfdi;
        }
        private void verificarCampoLeave(object sender, System.EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (String.IsNullOrWhiteSpace(tb.Text))
                    errorCliente.SetError(tb, Errores.NO_VACIO);
                else
                    errorCliente.SetError(tb, "");
            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if ((int)(cb).SelectedValue == 0)
                    errorCliente.SetError(cb, Errores.NO_VACIO);
                else
                    errorCliente.SetError(cb, "");
            }
            if (sender == tbRFC)
            {
                string rfc = ((TextBox)sender).Text.Trim();
                if (rfc.Length >= 13)
                    busquedaRFC();
            }

            if (sender == tbRazonSocial)
                busquedaRazonSocial();
            
        }
        private void busquedaRazonSocial()
        {
            string razonSocial = tbRazonSocial.Text.TrimStart().TrimEnd().ToUpper();
            if (string.IsNullOrWhiteSpace(razonSocial))
            {
                errorCliente.SetError(tbRazonSocial, Errores.NO_VACIO);
            }
            else
            {
                Result<DatosFacturacion> resultP = iDatosFacturacion.buscarPorRazonSocial(razonSocial);
                if (resultP.isSuccess())
                {
                    DatosFacturacion datosFac = resultP.getResult();
                    Result<Cliente> resultD = iCliente.consultarPorIdFacturacion(datosFac.idDatosFacturacion);
                    if (resultD.isSuccess())
                    {
                        Cliente cliente = resultD.getResult();
                        cargarInformacion(cliente, datosFac);
                    }
                    else
                    {
                        Error error = resultD.getError();
                        if (error._message != Errores.SIN_RESULTADOS)
                        {
                            MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    Error error = resultP.getError();
                    tbRFC.Text = "";
                    tbRazonSocial.Text = "";
                    tbResidencia.Text = "";
                    cmbCFDI.SelectedIndex = 0;
                        MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void validaCampo(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(TextBox))
            {
                TextBox tb = (TextBox)sender;
                if (tb == tbRFC)
                {
                    string rfc = tb.Text.Trim();
                    if (rfc.Length < 12)
                    {
                        errorCliente.SetError(tb, Errores.RFC_LONGITUD_NO_VALIDA);
                    }
                    else
                    {
                        if (!Validador.esAlfanumerico(tb.Text))
                        {
                            errorCliente.SetError(tb, Errores.NO_ALFANUMERICO);
                            return;
                        }
                        else
                        {
                            errorCliente.SetError(tb, "");
                        }
                    }
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(tb.Text))
                        errorCliente.SetError(tb, Errores.NO_VACIO);
                    else
                        if (!Validador.esAlfanumerico(tb.Text))
                        {
                            errorCliente.SetError(tb, Errores.NO_ALFANUMERICO);
                            return;
                        }
                        else
                        {
                            errorCliente.SetError(tb, "");
                        }
                }

            }
            if (sender.GetType() == typeof(ComboBox))
            {
                ComboBox cb = (ComboBox)sender;
                if (combosCargados)
                    if ((int)(cb).SelectedValue == 0)
                        errorCliente.SetError(cb, Errores.NO_VACIO);
                    else
                        errorCliente.SetError(cb, "");
            }
        }
        private void cb_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rows = DGVTicket.Rows.Count;

            if (rows >= 2)
            {
                MessageBox.Show("Por seguridad de facturación, no puede agregar mas de 2 tickets en una misma factura.", "Advertencia De Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Result<FacturacionTicket> resultC = iFacturacion.consultaFolio(tbTicket.Text);

                if (resultC.isSuccess())
                {
                    FacturacionTicket folio = resultC.getResult();

                    if (folio.folio.Equals("Consolidado"))
                    {
                        MessageBox.Show(Errores.TICKET_CONSOLIDADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbTicket.Text = "";
                    }
                    else if (folio.folio.Equals("Facturado"))
                    {
                        MessageBox.Show(Errores.TICKET_FACTURADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbTicket.Text = "";
                    }
                    else if (folio.folio.Equals("Devuelto"))
                    {
                        MessageBox.Show(Errores.TICKET_DEVUELTO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbTicket.Text = "";
                    }
                    else if (folio.folio.Equals("NoExiste"))
                    {
                        MessageBox.Show(Errores.TICKET_NO_EXISTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tbTicket.Text = "";
                    }
                    else
                    {
                        int entra = 0;

                        if (lMC.Count == 0)
                        {
                            tbTicket.Text = "";

                            lMC.Add(folio);

                            descuento        = descuento + folio.descuento;
                            subTotal         = subTotal + folio.subtotal + descuento;
                            total            = total + folio.total;
                            iva              = iva + folio.iva;
                            ieps             = ieps + folio.ieps;
                            lbDescuento.Text = descuento.ToString("C2");
                            lbSubtotal.Text  = subTotal.ToString("C2");
                            lbImporte.Text   = total.ToString("C2");
                            lbIva.Text       = iva.ToString("C2");
                            lbIeps.Text      = ieps.ToString("C2");

                            DGVTicket.Rows.Add(folio.folio, folio.fecha, folio.total.ToString("C2"), folio.articulos);
                        }
                        else
                        {
                            foreach (FacturacionTicket f in lMC)
                            {
                                entra = entra + 1;

                                if (folio.folio == f.folio)
                                {
                                    MessageBox.Show(Errores.TICKET_YA_AGREGADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    break;
                                }
                                else if (entra == (lMC.Count))
                                {
                                    tbTicket.Text = "";

                                    lMC.Add(folio);

                                    descuento        = descuento + folio.descuento;
                                    subTotal         = subTotal + folio.subtotal + descuento;
                                    total            = total + folio.total;
                                    iva              = iva + folio.iva;
                                    ieps             = ieps + folio.ieps;
                                    lbDescuento.Text = descuento.ToString("C2");
                                    lbSubtotal.Text  = subTotal.ToString("C2");
                                    lbImporte.Text   = total.ToString("C2");
                                    lbIva.Text       = iva.ToString("C2");
                                    lbIeps.Text      = ieps.ToString("C2");

                                    DGVTicket.Rows.Add(folio.folio, folio.fecha, folio.total.ToString("C2"), folio.articulos);
                                    break;
                                }
                            }
                        }

                    }
                }
                else
                {
                    MessageBox.Show(Errores.SIN_RESULTADOS, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void crearEncabezadoTabla()
        {
            DGVTicket.Columns.Add("folio", "Folio");
            DGVTicket.Columns.Add("fecha", "Fecha");
            DGVTicket.Columns.Add("total", "Total");
            DGVTicket.Columns.Add("totalArt", "NoArtículos");

            DGVTicket.Columns["total"].DefaultCellStyle.Format = "C2";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            limpiarTicket();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            nuevoCliente();
        }
        private void nuevoCliente()
        {
            WFCliente cliente = new WFCliente(iCliente, iDatosFacturacion, iCatalogosEstaticos, iFPPV);
            cliente.StartPosition = FormStartPosition.CenterScreen;
            cliente.clienteGuardado += clienteGuardado;
            cliente.ShowDialog();
        }
        private void clienteGuardado(string idFactCliente)
        {
            consultarPorID(idFactCliente);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tbRFC.Enabled = true;
            tbRazonSocial.Enabled = true;
            tbRFC.Text = "";
            tbRazonSocial.Text = "";
            tbResidencia.Text = "";
            cmbCFDI.SelectedIndex = 0;
            errorCliente.SetError(tbRFC, "");
            errorCliente.SetError(tbRazonSocial, "");
            errorCliente.SetError(tbResidencia, "");
        }

        private void mostrarError(String mensaje)
        {
            MessageBox.Show("Error Facturacion: " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);           
        }
        private void limpiarCliente() {
            tbRFC.Enabled = true;
            tbRazonSocial.Enabled = true;
            tbRFC.Text = "";
            tbRazonSocial.Text = "";
            tbResidencia.Text = "";
            cmbCFDI.SelectedIndex = 0;
            errorCliente.SetError(tbRFC, "");
            errorCliente.SetError(tbRazonSocial, "");
            errorCliente.SetError(tbResidencia, "");           
        }

        private void limpiarTicket(){
            lMC.Clear();
            DGVTicket.Rows.Clear();
            descuento = 0;
            iva = 0;
            ieps = 0;
            total = 0;
            subTotal = 0;
            lbSubtotal.Text = "--";
            lbDescuento.Text = "--";
            lbIeps.Text = "--";
            lbIva.Text = "--";
            lbImporte.Text = "--";
        }

        private void cerrar() {
            DialogResult dRes = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dRes == DialogResult.Yes)
            {
                this.Close();
            }
        }       

        private void button2_Click(object sender, EventArgs e)
        {
            validaParaFactura();
        }

        private void validaParaFactura()
        {
            string mensaje = "";
            if (String.IsNullOrWhiteSpace(tbResidencia.Text))
            {
                mensaje = Errores.SIN_CLIENTE + "\n";
            }
            if (DGVTicket.RowCount == 0)
            {
                mensaje += Errores.SIN_TICKET;
            }
            if (mensaje != "")
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(EsquemaModulos.facturacion, EsquemaPermisos.alta, "Autorizacion para facturar");
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(autorizacion =>
                {
                    if (autorizacion)
                    {
                        progreso = new WFProgresoProductos("Facturando ...", "marquee");
                        claveSAT = ((CFDI)cmbCFDI.SelectedItem).claveSAT;
                        idUsoCFDI = ((CFDI)cmbCFDI.SelectedItem).idCFDI;
                        bwFacturacion.RunWorkerAsync();
                        progreso.StartPosition = FormStartPosition.CenterScreen;
                        progreso.ShowDialog();
                    }
                });
                control.verificaAutorizacion();
                //int idUsuario = control.obtenerIdUsuarioAutorizo();
                
            }
        }

        void WFPromocion_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
    {
            if (e.Control && e.KeyCode == Keys.Q) //CERRAR
            {
                cerrar();
            }
            if (e.KeyCode == Keys.Escape) //CERRAR
            {
                cerrar();
            }
            if (e.Control && e.KeyCode == Keys.N) //GUARDAR
            {
                limpiarCliente();
            }
            if (e.Control && e.KeyCode == Keys.G) //Facturar
            {
                validaParaFactura();
            }
            if (e.Control && e.KeyCode == Keys.R) //GUARDAR
            {
                limpiarTicket();
            }
            if (e.Control && e.KeyCode == Keys.A) //LIMPIAR
            {
                nuevoCliente();
            }
        }
        

        private void facturar(BackgroundWorker worker)
        {
            Result<List<FormatoFacturaConcepto>> resFF = null;
            Result<String> resFP = null;
            Result<int> resFact = null;
            worker.ReportProgress(10);

            if(controlFacturas.optimo){              

                List<String> folios = lMC.Select(ticket => ticket.folio).ToList();                
                resFF = iFacturacion.consultaArticulosFacturacion(folios);
                if (resFF.isSuccess())
                {
                    resFP = iFacturacion.consultaFormaPagoMaxima(folios);
                    if (resFP.isSuccess())
                    {
                        facturacion = new Core.Modelos.Facturacion(iva, ieps, descuento, subTotal, total, idCliente, Sesion.usuario.idUsuario, idUsoCFDI);//checar si se guardara el idAutorizador
                        resFact = iFacturacion.guardarTransaccional(facturacion, folios, 0, Sesion.usuario.idCaja);

                        if (resFact.isSuccess())
                        {
                            FormatoFactura formato = new FormatoFactura(tipoRedondeo);
                            List<FormatoFacturaConcepto> conceptos = new List<FormatoFacturaConcepto>();

                            idFacturacion = resFact.getResult();
                            facturacion.setIdFacturacion(idFacturacion);
                            conceptos = resFF.getResult();

                            formato.conceptos = conceptos;
                            formato.descuento = conceptos.Sum(concepto => concepto.descuento);
                            formato.subTotal = conceptos.Sum(concepto => concepto.subtotal).redondear();
                            
                            formato.usoCFDI = claveSAT;
                            formato.folio = String.Join(",", lMC.Select(ticket => ticket.folio));
                            formato.fecha = DateTime.Now;
                            formato.moneda = "MXN";
                            formato.rfc = tbRFC.Text;
                            formato.nombre = tbRazonSocial.Text;
                            formato.totalTraslados = conceptos.Sum(concepto => concepto.impuesto.Sum(imp => imp.importe.manejoRedondeo(tipoRedondeo)));//lMC.Sum(ticket => ticket.iva + ticket.ieps);
                            formato.total = formato.subTotal + formato.totalTraslados - formato.descuento;

                            List<FormatoFacturaTraslado> traslados = FormatoFacturaTraslado.clonar(conceptos.SelectMany(concepto => concepto.impuesto).ToList());
                            traslados = traslados.GroupBy(item => item.tasa).Select(group =>
                            {
                                FormatoFacturaTraslado temp = group.First();
                                temp.importe = group.Sum(item => item.importe.manejoRedondeo(tipoRedondeo));
                                return temp;
                            }).ToList();
                            //traslados = traslados.Distinct(new FormatoFacturaTraslado.Comparer()).ToList();
                            formato.traslados = traslados;

                            formato.formaPago = resFP.getResult();
                            formato.metodoPago = "PUE";
                            //formato.residenciaFiscal = "";
                            formato.tipoComprobante = "I";
                            formato.cpExpedicion = cp;
                            //formato.condicionesPago = "";
                            //formato.serie = "CV001";
                            string error = string.Empty;

                            //VAlidar Internet 
                            if (AccesoInternet())
                            {                                
                                controlFacturas.crearXML(formato.ToString(), error, datosCliente.email);
                                //MessageBox.Show(formato.ToString(), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                resultadoError(Errores.CONEXION_INTERNET, "");
                            }                            
                        }
                        else
                        {                            
                            MessageBox.Show("Facturacion: " + resFact.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
            }else{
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
            Result<int> res = iFacturacion.actualizar(facturacion, Sesion.usuario.idCaja);
            if (!res.isSuccess())
            {
                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MessageBox.Show("Timbrado exitoso.\n" + mensajeCorreo, "Exito", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            GenerarPDF generador = new GenerarPDF();            
            ControlImpresion impresion = new ControlImpresion(generador.generarFormato(controlFacturas.cf.rutaGuardado + folioFiscal + ".xml"), true, false, EsquemaModulos.facturacion, "la factura");
            impresion.imprimirDefault();
            //bwFacturacion.ReportProgress(100);
            //imprimir
            
        }

        /// <summary>
        /// Inicializa los eventos asociados al BackgroundWorker de la carga de productos
        /// </summary>
        private void InitializeBackgroundWorker()
        {
            //bwFacturacion = new System.ComponentModel.BackgroundWorker();
            //bwFacturacion.WorkerReportsProgress = true;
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
            facturar(worker);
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
                limpiarTicket();
            }
        }
        private void formatoLetraGrid()
        {
            System.Windows.Forms.DataGridViewCellStyle style = new System.Windows.Forms.DataGridViewCellStyle();
            style.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            style.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            style.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            style.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight;
            style.ForeColor = System.Drawing.SystemColors.ControlText;
            this.DGVTicket.DefaultCellStyle = style;
            this.DGVTicket.AlternatingRowsDefaultCellStyle = style;
        }
        private bool AccesoInternet()
        {
            try
            {
                System.Net.IPHostEntry host = System.Net.Dns.GetHostEntry("www.google.com");
                return true;
            }
            catch (Exception ex)
            {
                iLogger.LogException("Facturacion acceso internet",ex);
                return false;
            }
        }
    }
}
