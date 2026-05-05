using Core.Auxiliares;
using Core.Extensiones;
using Core.Interfaces.Articulo;
using Core.Interfaces.Configuraciones;
using Core.Interfaces.EnlaceBanco;
using Core.Interfaces.GeneradorFormatos;
using Core.Interfaces.MovimientoAlmacen;
using Core.Interfaces.PuntoDeVenta;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using FabricaEnlaceBanco.Interfaces;
using Negocio.PuntoDeVenta;
using Repositorio.EnlaceBanco;
using Repositorio.PuntoDeVenta;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;
using RestSharp;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Runtime.Serialization.Json;
using TestEMV_NET;
using System.Net.Sockets;
using System.Data.Entity.Infrastructure;
using System.Web.Services.Description;
using Core.Interfaces.Autorizaciones;
using DocumentFormat.OpenXml.Drawing.Diagrams;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorPagoPuntoVenta
    {
        public delegate void delegadoVacio();
        public event delegadoVacio ventaPagada;
        public delegate void delegadoComisionTotal(decimal comision, decimal pagado, bool formaPagoAgregada);
        public event delegadoComisionTotal cambioEnComisiones;
        public delegate void delegadoImprimirValeDevTran(decimal importe, List<ListaIDs> listaIds, bool canceladaPorUsuario);
        public event delegadoImprimirValeDevTran imprimirVale;
        public event delegadoVacio hacerSwitch;
        public delegate void delegadoImprimirAnticipo(int idAnticipo);
        public event delegadoImprimirAnticipo ImprimirAnticipo;

        List<FormaPagoPuntoVenta> lsFPV = new List<FormaPagoPuntoVenta>();
        ComboBox cmbTipoDePago;
        TextBox tbImporte;
        TextBox tbReferencia;
        Label lblAPagar, lblPagado, lblPorPagarMonto, lblPorPagarTexto, lblReferencia, lblOportunidades;
        DataGridView DGVFormaDePago;
        IFormaDePagoRepositorio iFPPV;
        decimal aPagar = 0, pagado = 0, porPagar = 0;
        ValidadorPuntoVenta vPV;
        int idBanco = 0;
        Item transaccionClip;
        IEnlaceBanco iEnlaceBanco;
        public bool errorCargar = false;
        public string mensajeError = "";
        IValeDevolucion iValeDev;
        int idValeDevolucion = 0;
        int idValeEfectivo = 0;
        TotalesPV totales;
        WFAvisoPV wfAviso;
        IGeneradorFormatos generador;
        IVariablesConfiguracion iVariableConfig;
        List<ListaIDs> lstIDsTransaccion = new List<ListaIDs>();
        int idTransaccion = 0;
        string referenciaClip = "";
        IValeDevolucionTransaccion iValeDevTran;
        ErrorProvider er;
        bool cambioPorSistema = false;
        bool completarImporte = false;
        decimal totalSinComisionActual = 0;
        List<ArticuloPuntoVenta> lstSuperInicial, lstMayoreoInicial,lstCombosInicial;
        List<ListaIDs> lstIDsTPV;
        IMensajesEnPuntoVenta listenerWF;
        IArticuloExistenciaABC iArtEx;
        public String resultado;
        ControladorEncabezadoPuntoVenta CtlEPV;
        ParametrosSantander transSantander;
        ParametrosBanamex transBanamex;
        int idCliente = 0;
        bool guardoCredito =false;
        bool cobrando = false;

        #region SANTANDER
        private string VComercio;
        private string VCliente;
        //private frmXML frmxml = new frmXML();
        private string XML = "";
        private string cvvAmex = "";
        private string numeroOperacion = "";
        private bool _activarToken = true;
        private String messageToken = "";

        String nombreTDC = "";
        String numeroTDC = "";

        private string descripcionMoneda = "";
        #endregion

        Cliente cli;

        bool permisoEliminarFormaPago = false;
        bool esAnticipo = false;
        bool esCredito = false;
        bool agregoPago = false;
        EsquemaTipoVenta tipoVenta;
        decimal totalDeuda = 0;

        public bool cobroTerminalExitoso = false;

        public ControladorPagoPuntoVenta(ComboBox _cmbTipoDePago, TextBox _tbImporte, TextBox _tbReferencia, DataGridView _DGVFormaDePago, IFormaDePagoRepositorio _iFPPV, Label _lblAPagar, Label _lblPagado, Label _lblPorPagarMonto, Label _lblPorPagarTexto, Label _lblReferencia, ValidadorPuntoVenta _vPV, IEnlaceBanco _iEnlaceBanco, IValeDevolucion _iValeDev, TotalesPV _totales, WFAvisoPV _wfAviso, IGeneradorFormatos generador, IVariablesConfiguracion _iVariableConfig, IValeDevolucionTransaccion _iValeDevTran, ErrorProvider _er, IMensajesEnPuntoVenta _listenerWF, bool filtrarEnlaceBanco, EsquemaTipoVenta _tipoVenta, IArticuloExistenciaABC _iArtEx, ControladorEncabezadoPuntoVenta _CtlEPV, Label _lblOportunidades)
        {
            this.CtlEPV = _CtlEPV;
            this.tipoVenta = _tipoVenta;
            this.listenerWF = _listenerWF;
            this.iArtEx = _iArtEx;
            this.er = _er;
            this.iFPPV = _iFPPV;
            this.cmbTipoDePago = _cmbTipoDePago;
            cmbTipoDePago.SelectedIndexChanged += new EventHandler(cmbTipoDePagoSelectedIndexChanged);
            cmbTipoDePago.KeyDown += (o, e) =>
            {
                if (e.KeyCode == Keys.F4)
                    e.Handled = true;

            };
            this.tbImporte = _tbImporte;
            tbImporte.KeyDown += new KeyEventHandler(tbKeyDown);
            this.tbImporte.TextChanged += new System.EventHandler(importeTextChanged);
            this.tbReferencia = _tbReferencia;
            tbReferencia.KeyDown += new KeyEventHandler(tbKeyDown);
            this.DGVFormaDePago = _DGVFormaDePago;
            this.lblAPagar = _lblAPagar;
            this.lblPagado = _lblPagado;
            this.lblPorPagarMonto = _lblPorPagarMonto;
            this.lblPorPagarTexto = _lblPorPagarTexto;
            this.lblReferencia = _lblReferencia;
            this.lblOportunidades = _lblOportunidades;
            this.vPV = _vPV;
            this.iEnlaceBanco = _iEnlaceBanco;
            this.iValeDev = _iValeDev;
            this.totales = _totales;
            this.wfAviso = _wfAviso;
            this.generador = generador;
            this.iVariableConfig = _iVariableConfig;
            this.iValeDevTran = _iValeDevTran;
            visibilidadTbReferencia(false);
            lstIDsTPV = new List<ListaIDs>();
            agregarEventosGrid();
            llenarComboFormaPago(filtrarEnlaceBanco);
            crearEncabezadoTabla();
        }

        private void agregarEventosGrid()
        {
            DGVFormaDePago.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DGVFormaDePago_KeyDown);
        }

        private void DGVFormaDePago_KeyDown(object sender, KeyEventArgs e)
        {
            if (DGVFormaDePago.CurrentRow != null)
            {
                int index = ((DataGridView)sender).CurrentRow.Index;
                if (e.Control && e.KeyCode == Keys.Delete)
                {
                    eliminarTodasFormasPago();
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    eliminarDelGrid(index);
                }
            }
            if ((e.Control && e.KeyCode == Keys.A) || (e.Control && e.KeyCode == Keys.Delete))
            {
                e.SuppressKeyPress = true;
            }
        }

        public void llenarComboFormaPago(bool filtrarEnlaceBanco)
        {
            Result<List<FormaDePago>> formaDePago = iFPPV.consultarCatalogoCompleto();
            List<FormaDePago> listaFPValidos = new List<FormaDePago>();
            if (formaDePago.isSuccess())
            {
                List<FormaDePago> lstFormadePago = formaDePago.getResult();
                foreach (FormaDePago f in lstFormadePago)
                {
                    if (f.activo && f.usadaEnPuntoVenta)
                    {
                        if (filtrarEnlaceBanco)
                        {
                            if (!f.enlaceBanco)
                                listaFPValidos.Add(f);
                        }
                        else
                            listaFPValidos.Add(f);
                    }
                }
                cmbTipoDePago.DataSource = listaFPValidos;
                cmbTipoDePago.ValueMember = "id";
                cmbTipoDePago.DisplayMember = "descripcion";
                cmbTipoDePago.SelectedValue = 1;
            }
            else
            {
                mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Formas de pago") + "\n";
                errorCargar = true;
            }
        }
        public void actualizarListasIniciales(List<ArticuloPuntoVenta> super, List<ArticuloPuntoVenta> mayoreo, List<ArticuloPuntoVenta> combos)
        {
            lstSuperInicial = new List<ArticuloPuntoVenta>(super);
            lstMayoreoInicial = new List<ArticuloPuntoVenta>(mayoreo);

            lstCombosInicial = new List<ArticuloPuntoVenta>(combos);
        }


        public void  desbloquearCamposCobro()
        {
            cmbTipoDePago.Enabled = true;
            tbImporte.Enabled = true;
        }

        //agrega al grid forma de pago
        public async Task agregarAlGridAsync()
        
        {

            if (!cobrando)
            {
                cobrando = true;
                cmbTipoDePago.Enabled = false;
                tbImporte.Enabled = false;


                FormaDePago formaPago = (FormaDePago)cmbTipoDePago.SelectedItem;
                bool agregar = false;
                decimal importe = 0;


                try
                {
                    if (Decimal.TryParse(tbImporte.Text, out importe))
                    {

                        if (formaPago.descripcion.Equals("EFECTIVO")&& importe>100000)
                        {

                           
                            MessageBox.Show("No se puede pagar mas de $100,000 en efectivo, comunicate con el área de contabilidad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            agregar = false;
                            cobrando = false; desbloquearCamposCobro();
                            return;
                        }
                        


                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Importe"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        cobrando = false; desbloquearCamposCobro();
                    }

                    }
                catch (Exception ex)
                {

                }



                //pago venta
                
                if (!(lstSuperInicial.Count == 0 && lstMayoreoInicial.Count == 0 && lstCombosInicial.Count==0 ) || (!esAnticipo && esCredito))
                {

                    //Verifica que el Importe sea un numero
                    if (Decimal.TryParse(tbImporte.Text, out importe))
                    {
                        //Calcula la comisión. Creo que en general no se usa. pero carga los datos de la definición de la forma de pago
                        decimal comisionCalculada = (importe * formaPago.porcentajeCargo / (100 + formaPago.porcentajeCargo));
                        //De la forma de pago si se puede volver a usar en la misma venta
                        if (formaPago.repetirForma)
                        {
                            agregar = true;
                            agregoPago = true;
                        }
                        //Determina si la forma de pago ya está en el grid. El else asegura que al menos entre 1 vez a la forma de pago aunque no se repíta.
                        else if (existeEnLista())
                        {
                            agregar = false;
                            agregoPago = false;
                            MessageBox.Show(Errores.FORMA_DE_PAGO_REPETIDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            agregar = true;
                            agregoPago = true;
                        }
                        //Algunas condiciones las cuales no deberían ocurrir para que no se cobre de más al cliente.
                        if (agregar)

                            if ((aPagar - pagado) <= 0)
                            {
                                agregar = false;
                                agregoPago = false;
                                MessageBox.Show(Errores.TOTAL_IMPORTE_CUBIERTO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        if (agregar)
                            if (((pagado + importe) > aPagar) && formaPago.esTarjeta)
                            {
                                agregar = false;
                                agregoPago = false;
                                MessageBox.Show(Errores.TARJETA_NO_CAMBIO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        if (agregar)
                            if (((pagado + importe) > aPagar) && !sePuedeDarCambio())
                            {
                                agregar = false;
                                agregoPago = false;
                                MessageBox.Show(Errores.NO_CAMBIO_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        if (agregar)
                        {
                            //Es un poco redeundante ponerlo así bastaría solo poner por descripción a menos la forma 6 no siempre sea vales por devolcion y viceversa
                            if (formaPago.id == 6 || formaPago.descripcion.Equals("VALES POR DEVOLUCION"))
                            {
                                bool sinResultados = false;
                                RNValeDevolucion.respuestaValidarValeDev resValidarVale = RNValeDevolucion.respuestaValidarValeDev.MONTO_INSUFICIENTE;
                                Result<ValeDevolucion> res = iValeDev.consultaPorFolio(tbReferencia.Text);
                                if (res.isSuccess())
                                {
                                    ValeDevolucion vale = res.getResult();
                                    idValeDevolucion = vale.idValeDevolucion;
                                    resValidarVale = RNValeDevolucion.validarValeDevolcion(Convert.ToDecimal(tbImporte.Text), vale: vale);
                                    foreach (FormaPagoPuntoVenta fp in lsFPV)
                                    {
                                        if (fp.formaPago.id == 6 || fp.formaPago.descripcion.Equals("VALES POR DEVOLUCION"))
                                        {
                                            if (fp.referencia.ToUpper().Equals(tbReferencia.Text.ToUpper()))
                                            {
                                                resValidarVale = RNValeDevolucion.respuestaValidarValeDev.YA_AGREGADO;
                                                break;
                                            }
                                        }
                                    }
                                    if (resValidarVale.Equals(RNValeDevolucion.respuestaValidarValeDev.VALIDO))
                                    {
                                        Result<bool> resVD = iValeDev.actualizarAplicar(tbReferencia.Text, true);
                                        if (!resVD.isSuccess())
                                            resValidarVale = RNValeDevolucion.respuestaValidarValeDev.ERROR;
                                    }
                                }
                                else
                                {
                                    Result<ValeDevolucionTransaccion> resTrans = iValeDevTran.consultaPorFolio(tbReferencia.Text);
                                    if (resTrans.isSuccess())
                                    {
                                        ValeDevolucionTransaccion valeTrans = resTrans.getResult();
                                        idValeDevolucion = valeTrans.idValeDevolucionTransaccion;
                                        resValidarVale = RNValeDevolucion.validarValeDevolcion(Convert.ToDecimal(tbImporte.Text), valeTrans: valeTrans);
                                        foreach (FormaPagoPuntoVenta fp in lsFPV)
                                        {
                                            if (fp.formaPago.id == 6 || fp.formaPago.descripcion.Equals("VALES POR DEVOLUCION"))
                                            {
                                                if (fp.referencia.ToUpper().Equals(tbReferencia.Text.ToUpper()))
                                                {
                                                    resValidarVale = RNValeDevolucion.respuestaValidarValeDev.YA_AGREGADO;
                                                    break;
                                                }
                                            }
                                        }
                                        if (resValidarVale.Equals(RNValeDevolucion.respuestaValidarValeDev.VALIDO))
                                        {
                                            Result<bool> resVDT = iValeDevTran.actualizarAplicar(tbReferencia.Text, true);
                                            if (!resVDT.isSuccess())
                                                resValidarVale = RNValeDevolucion.respuestaValidarValeDev.ERROR;
                                        }
                                    }
                                    else
                                    {
                                        sinResultados = true;
                                    }
                                }

                                if (sinResultados)
                                {
                                    idValeDevolucion = 0;
                                    agregar = false;
                                    agregoPago = false;
                                    MessageBox.Show(Errores.VALE_DEV_NO_EXISTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    switch (resValidarVale)
                                    {
                                        case RNValeDevolucion.respuestaValidarValeDev.NO_SUCURSAL:
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(Errores.VALE_DEV_NO_SUCURSAL, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            idValeDevolucion = 0;
                                            break;
                                        case RNValeDevolucion.respuestaValidarValeDev.MONTO_INSUFICIENTE:
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(Errores.VALE_DEV_MONTO_INSUFICIENTE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            idValeDevolucion = 0;
                                            break;
                                        case RNValeDevolucion.respuestaValidarValeDev.YA_USADO:
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(Errores.VALE_DEV_USADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            idValeDevolucion = 0;
                                            break;
                                        case RNValeDevolucion.respuestaValidarValeDev.YA_AGREGADO:
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(Errores.VALE_DEV_AGREGADO, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            idValeDevolucion = 0;
                                            break;
                                        case RNValeDevolucion.respuestaValidarValeDev.VALIDO:
                                            agregar = true;
                                            agregoPago = true;
                                            break;
                                        case RNValeDevolucion.respuestaValidarValeDev.ERROR:
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(Errores.APLICAR_VALE_DEV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            idValeDevolucion = 0;
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                idValeDevolucion = 0;
                            }



                        }
                        //Todo este agregar contempla formas de pago convecionales
                        if (agregar)
                        {
                            //Segun yo nunca entra a esta parte
                            if (formaPago.pideBanco)
                            {
                                WFBancoPV wfBanco = new WFBancoPV(new DAOBanco());
                                wfBanco.bancoSeleccionado += bancoSeleccionado;
                                bool inicializadoExistoso = wfBanco.inicializarDatos();
                                if (inicializadoExistoso)
                                {
                                    wfBanco.ShowDialog();
                                }
                                else
                                {
                                    wfBanco = null;
                                    idBanco = -1;
                                }
                            }
                            if (idBanco != -1)
                            {
                                if (formaPago.enlaceBanco)
                                {
                                    Result<ResultBancos> resultEnlaceBanco = iEnlaceBanco.realizaTransaccion(formaPago, importe, importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)));
                                    if (resultEnlaceBanco.isSuccess())
                                    {
                                        agregar = true;
                                        agregoPago = true;
                                        idTransaccion = resultEnlaceBanco.getResult().transaccionBanco.idTransaccion;
                                        //MessageBox.Show(Errores.FORMA_PAGO_NO_DISPONIBLE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                    else
                                    {
                                        agregar = false;
                                        agregoPago = false;
                                        MessageBox.Show(resultEnlaceBanco.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }

                                    //IMPRESION TICKET BANCOMER
                                    if (resultEnlaceBanco.getResult() != null)
                                    {
                                        ResultBancos resBanco = resultEnlaceBanco.getResult();
                                        if (resBanco.imprimirTicket)
                                        {
                                            FormatoTicketBancomer ticket = resultEnlaceBanco.getResult().formatoImpresion;
                                            String domicilio = "";

                                            Result<VariableConfiguracion> res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                                            if (res.isSuccess())
                                            {
                                                domicilio = res.getResult().valor;
                                            }
                                            else
                                            {
                                                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }

                                            res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                                            if (res.isSuccess())
                                            {
                                                domicilio = domicilio + " CP " + res.getResult().valor;
                                            }
                                            else
                                            {
                                                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }

                                            ticket.domicilioComercio = domicilio;
                                            ticket.tipoCopia = "COMERCIO";
                                            ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                                            ControlImpresion control = new ControlImpresion(ticket, generador);
                                            control.imprimirTicketBancomer();
                                            ticket.tipoCopia = "CLIENTE";
                                            control = new ControlImpresion(ticket, generador);
                                            control.imprimirTicketBancomer();
                                            List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                                            int idTransaccion = 0;
                                            foreach (ListaIDs id in lst)
                                            {
                                                idTransaccion = id.id;
                                            }
                                            ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                                            ticket.fechaVencimiento = "";
                                            ticket.ticket = "";
                                            ticket.tienda = "";
                                            iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                                        }

                                    }
                                }
                                else
                                {
                                    //forma de pago tarjeta
                                    if (formaPago.esTarjeta)
                                    {

                                        /*
                                        if (formaPago.descripcion.Contains("VALES DESPENSA"))
                                        {

                                            string usuario = "";
                                            string referenciaMensaje = obtenerReferenciaUnico();
                                            Result<VariableConfiguracion> res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "USUARIO_CLIP");
                                            if (res.isSuccess())
                                            {
                                                usuario = res.getResult().valor;
                                            }
                                            else
                                            {
                                                MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            }

                                            ParametrosClip param = new ParametrosClip(importe, usuario, referenciaMensaje, "Caja:" + Sesion.usuario.noCaja + " - " + DateTime.Now.ToShortTimeString());


                                            RespuestaEnviarClip respuesta = enviarAClip(param);

                                            if (respuesta != null)
                                            {

                                                DialogResult dr = MessageBox.Show("¿Ya se realizo la transacción?", "Title", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);

                                                if (dr == DialogResult.Yes)
                                                {
                                                    transaccionClip = null;
                                                    WFClipPV obj = new WFClipPV(referenciaMensaje);

                                                    referenciaClip = referenciaMensaje;
                                                    obj.transaccionConsultada += transaccionConsultada;
                                                    //WFClipPV obj = new WFClipPV(respuesta.payment_request_code);
                                                    obj.StartPosition = FormStartPosition.CenterScreen;
                                                    obj.ShowDialog();

                                                    if (transaccionClip != null)
                                                    {
                                                        ITransaccionBanco iTrans = new DAOTransaccionBanco();
                                                        ////////////////////////////////////////////////
                                                        ///




                                                        TransaccionBanco transaccion = new TransaccionBanco(
                                            Sesion.usuario.idSucursal,
                                            Sesion.usuario.idCaja,
                                            importe,
                                            importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                            "TPV",
                                            transaccionClip.merchant_invoice,
                                            "",
                                            transaccionClip.receipt_no,
                                            Sesion.usuario.idUsuario,
                                            0, 0
                                            );



                                                        Result<int> resp = iTrans.guardar(transaccion);
                                                        if (resp.isSuccess())
                                                        {
                                                            idTransaccion = resp.getResult();
                                                            lstIDsTPV.Add(new ListaIDs(idTransaccion));


                                                            Result<int> respT = iTrans.guardarClip(transaccionClip, idTransaccion);


                                                        }


                                                        ////////////////////////////////////////////////


                                                    }
                                                    else
                                                    {
                                                        agregar = false;
                                                        agregoPago = false;
                                                    }
                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                }


                                            }
                                            else
                                            {
                                                MessageBox.Show("No se Puede conectar con la terminal Clip", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                agregar = false;
                                                agregoPago = false;
                                            }


                                        }
                                        */

                                        if (formaPago.descripcion.Equals("SANTANDER"))
                                        {


                                            var resultRestReader = await Terminal.cpIntegraEMV.dbgSetReader();

                                            
                                            if (resultRestReader)
                                            {

                                                tbReferencia.Visible = false;

                                                cobroTerminalExitoso = false;
                                                transSantander = new ParametrosSantander();

                                                LeeTarjeta(importe);

                                                
                                                if (transSantander.response == "approved")
                                                {

                                                    ITransaccionBanco iTrans = new DAOTransaccionBanco();
                                                    //Terminal.amountCashback = "100";
                                                    //Terminal.CostoServicio = 2;

                                                    TransaccionBanco transaccion = new TransaccionBanco(
                                                    Sesion.usuario.idSucursal,
                                                    Sesion.usuario.idCaja,
                                                    importe,
                                                    importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                    "TPV",
                                                    transSantander.referencia,
                                                    transSantander.NOperacion,
                                                    transSantander.NAutorizacion,
                                                    Sesion.usuario.idUsuario,
                                                    Terminal.amountCashback == "" ? 0 : Convert.ToDecimal(Terminal.amountCashback),
                                                    Terminal.CostoServicio,
                                                    1);

                                                    //Sí se coloca monto que retirar.
                                                    if ((Terminal.amountCashback == "" ? 0 : Convert.ToDecimal(Terminal.amountCashback)) > 0)
                                                    {
                                                        VariablesGlobales.cobroCashback = true;
                                                        VariablesGlobales.montoCashback = Convert.ToDecimal(Terminal.amountCashback);
                                                        VariablesGlobales.costoServicio = Terminal.CostoServicio;
                                                        VariablesGlobales.cashbackBanco = "SANTANDER";
                                                    }
                                                    //else
                                                    //{
                                                        
                                                    //    VariablesGlobales.cobroCashback = true;
                                                    //    VariablesGlobales.montoCashback = Convert.ToDecimal(Terminal.amountCashback);
                                                    //    VariablesGlobales.costoServicio = Terminal.CostoServicio;
                                                    //}


                                          


                                                    //CASHBACK

                                                    Result<int> resp = iTrans.guardar(transaccion);
                                                    if (resp.isSuccess())
                                                    {
                                                        idTransaccion = resp.getResult();
                                                        lstIDsTPV.Add(new ListaIDs(idTransaccion));


                                                        Result<int> respT = iTrans.guardarSantander(transSantander, idTransaccion);


                                                        if (respT.isSuccess())
                                                        {
                                                            agregar = true;
                                                            if (esCredito)
                                                            {
                                                                agregoPago = true;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            agregar = false;
                                                            agregoPago = false;
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                }
                                            }
                                            else
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                                MessageBox.Show("No hay ninguna terminal Conectada");
                                                cobrando = false; desbloquearCamposCobro();
                                            }

                                        }
                                        else
                                        if (formaPago.descripcion.Equals("BANAMEX"))
                                        {
                                            //busca configuraciones de la terminal
                                            #region configuracion terminal banamex
                                            int meses = 0;
                                            try
                                            {
                                                

                                                Conexion.SqlServer bd = new Conexion.SqlServer();

                                                string sql = "select usuario,contrasenia,timeoutPOS,meses from banamexConfig";

                                                bd.Conectar();

                                                SqlDataReader dr = bd.consulta_sql(sql);

                                                while (dr.Read())
                                                {
                                                    Banamex.User = dr[0].ToString();
                                                    Banamex.Pass = dr[1].ToString();
                                                    Banamex.Timeout = Convert.ToInt32(dr[2].ToString());
                                                    meses = Convert.ToInt32(dr[3].ToString());

                                                    //emisor.Rfc = dr[0].ToString();
                                                    //emisor.Nombre = dr[1].ToString();
                                                    //emisor.RegimenFiscal = dr[2].ToString();
                                                    //emisor.Credencial = dr[3].ToString();
                                                    //emisor.Contrasena = dr[4].ToString();
                                                    //emisor.RutaCer = dr[5].ToString();
                                                    //emisor.RutaKey = dr[6].ToString();
                                                    //emisor.RutaGuardado = dr[7].ToString();
                                                    //emisor.PwdKey = dr[8].ToString();
                                                }

                                                bd.Cerrar();
                                            }
                                            catch (Exception)
                                            {

                                                throw;
                                            }
                                            #endregion


                                            //busca si la terminal cuenta con meses sin interes
                                            //Considero que es una falta de eficiencia como está. Primero debe comparar sí el monto entra dentro del mínimo para después ir a buscar la configuración
                                            #region configuracion meses_sin_intereses
                                            bool mesesActivo = false;

                                            Result<VariableConfiguracion> resu = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "MESSES_SIN_INTERESES");
                                            if (resu.isSuccess())
                                            {
                                                mesesActivo = Convert.ToBoolean(resu.getResult().valor);
                                            }


                                            
                                            if (mesesActivo)
                                            {
                                                mesesActivo = importe < 3500 ? false:true;


                                                if (!mesesActivo)
                                                {
                                                    MessageBox.Show(
                                                         "El monto mínimo para Meses Sin Intereses es de $3500.",
                                                         "Información", // Título de la ventana
                                                         MessageBoxButtons.OK, // Botón que se mostrará
                                                         MessageBoxIcon.Information // Icono del cuadro de mensaje
                                                     );
                                                }

                                                else
                                                {
                                                    if (VariablesGlobales.excluido)
                                                    {
                                                        mesesActivo = false;

                                                        MessageBox.Show(
                                                             "No puedes Pagar a Meses Sin Intereses si compras Huevo, Cigarros, o Azucar.",
                                                             "Información", // Título de la ventana
                                                             MessageBoxButtons.OK, // Botón que se mostrará
                                                             MessageBoxIcon.Information // Icono del cuadro de mensaje
                                                         );
                                                    }
                                                }

                                            }
                                            #endregion


                                            bool eligioMeses = false;
                                            Banamex.amount = importe.ToString();

                                            string Trama = "";
                                            if (mesesActivo)
                                            {
                                                DialogResult result = MessageBox.Show("¿Quieres pagar a "+ meses + " meses SIN INTERESES?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                                // Evaluar la respuesta del usuario
                                                if (result == DialogResult.Yes)
                                                {
                                                    eligioMeses = true;
                                                }
                                                else if (result == DialogResult.No)
                                                {
                                                    eligioMeses = false;
                                                }
                                            }
                                            //Por como está la estructura al parecer no permite elegir meses sin interes y aparte retirar.
                                            if (eligioMeses)
                                            {
                                                int numeroMeses = meses;
                                                Trama = obtenerTrama(numeroMeses);
                                            }
                                            else
                                            {
                                                //Revisa si esta activo el retiro de efectivo
                                                #region configura retiro
                                                bool activarCashback;

                                                Result<VariableConfiguracion> resc = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CASHBACK_ACTIVO");
                                                if (resc.isSuccess())
                                                {
                                                    activarCashback = Convert.ToBoolean(resc.getResult().valor);
                                                }
                                                else
                                                {
                                                    activarCashback = false;
                                                }
                                                #endregion

                                                //Abre un monton de ventanas para lo del cashback
                                                if (activarCashback) 
                                                { 

                                                    preCashBack pre = new preCashBack();
                                                    Banamex.cashBackApplied = false;
                                                    //Banamex.amountCashback = 0;

                                                    pre.ShowDialog();

                                                    if (Banamex.aplicaCashBack)
                                                    {
                                                        //Obtenemos Cashback

                                                        Cashback form2 = new Cashback();
                                                        form2.signo = "$";
                                                        form2.currency = descripcionMoneda; //txtCurrency.Text;
                                                        form2.ShowDialog();

                                                        //si se seleccionó un monto para retirar
                                                        if (Banamex.cashBackApplied)
                                                        {

                                                            CashBackConfirmacion form3 = new CashBackConfirmacion();
                                                            form3.signoMoneda = "$";
                                                            form3.currency = "MXN";
                                                            form3.amount = importe.ToString();
                                                            form3.ShowDialog();



                                                            if (Banamex.cashBackApplied)
                                                            {
                                                                // Cobro con cashback

                                                                Trama = obtenerTrama(Banamex.cashBackApplied);
                                                            }
                                                            else
                                                            {
                                                                Trama = obtenerTrama(Banamex.cashBackApplied);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            Trama = obtenerTrama(Banamex.cashBackApplied);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Trama = obtenerTrama(Banamex.cashBackApplied);
                                                    }

                                                }
                                                
                                                else
                                                {
                                                    Trama = obtenerTrama(false);
                                                }
                                            }                                            
                                            System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
                                            //Envia la informacion al banco que raro que no tenga try
                                            string response = StartClient(Trama, "127.0.0.1", 11000);

                                            /*---------------------------------------------------------------------------------------------*/
                                            response = response.Replace("|Respuesta=", "").Replace("|dcs_form=T060S000|", "");

                                            string[] lstRespuesta = response.Split('&');

                                            if (lstRespuesta.Length > 0)
                                            {
                                                if (lstRespuesta[0].Contains("trn_internal_respcode"))
                                                {
                                                    string[] res = lstRespuesta[0].Split('=');

                                                    //Considero que aquí debería haber un try

                                                    if (res[1] == "-1")
                                                    {

                                                        transBanamex = ObtenerDatosBanamexResponse(lstRespuesta);

                                                        ITransaccionBanco iTrans = new DAOTransaccionBanco();

                                                        TransaccionBanco transaccion = new TransaccionBanco(
                                                        Sesion.usuario.idSucursal,
                                                        Sesion.usuario.idCaja,
                                                        importe,
                                                        importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                        "TPV",
                                                        transBanamex.referencia,
                                                        transBanamex.IdMultipay,
                                                        transBanamex.NAutorizacion,
                                                        Sesion.usuario.idUsuario,
                                                        transBanamex.CashbackMonto,
                                                        0,
                                                        transBanamex.meses);


                                                        if(transBanamex.CashbackMonto> 0){
                                                            VariablesGlobales.cobroCashback = true;
                                                            VariablesGlobales.montoCashback = transBanamex.CashbackMonto;
                                                            VariablesGlobales.costoServicio = 0;
                                                            VariablesGlobales.cashbackBanco = "BANAMEX";

                                                        }
                                                                                           //falta cashback y comision
                                                        //Guarda la transaccion
                                                        Result<int> resp = iTrans.guardar(transaccion);
                                                        if (resp.isSuccess())
                                                        {
                                                            idTransaccion = resp.getResult();
                                                            lstIDsTPV.Add(new ListaIDs(idTransaccion));

                                                            //Me sorprende que el try no tenga catch y aunque esté comentado no había nada.
                                                            try
                                                            {
                                                                Result<int> respT = iTrans.guardarBanamex(transBanamex, idTransaccion);

                                                            }
                                                            catch( Exception ex)
                                                            {
                                                                
                                                                //MessageBox.Show("No fue posible continuar con la transaccion comunicarse con contabilidad si ya fue cobrado el monto");
                                                                //throw;
                                                            }
                                                            /*if (respT.isSuccess())
                                                            {
                                                                agregar = true;
                                                                if (esCredito)
                                                                {
                                                                    agregoPago = true;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                agregar = false;
                                                                agregoPago = false;
                                                            }*/
                                                            agregar = true;

                                                        }


                                                        try
                                                        {
                                                            ParametrosBanamex ticket = transBanamex;
                                                            String domicilio = "";

                                                            Result<VariableConfiguracion> res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                                                            if (res1.isSuccess())
                                                            {
                                                                domicilio = res1.getResult().valor;
                                                            }
                                                            else
                                                            {
                                                                MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            }

                                                            res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                                                            if (res1.isSuccess())
                                                            {
                                                                domicilio = domicilio + " CP " + res1.getResult().valor;
                                                            }
                                                            else
                                                            {
                                                                MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            }

                                                            //ticket.domicilioComercio = domicilio;
                                                            //ticket.tipoCopia = "COMERCIO";
                                                            //ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                                                            ControlImpresion control = new ControlImpresion(ticket, generador);
                                                            control.imprimirTicketBanamex();
                                                            //ticket.tipoCopia = "CLIENTE";
                                                            control = new ControlImpresion(ticket, generador);
                                                            control.imprimirTicketBanamex();
                                                            //List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                                                            //int idTransaccion = 0;
                                                            //foreach (ListaIDs id in lst)
                                                            //{
                                                            //    idTransaccion = id.id;
                                                            //}
                                                            //ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                                                            //ticket.fechaVencimiento = "";
                                                            //ticket.ticket = "";
                                                            //ticket.tienda = "";
                                                            //iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                                                        }
                                                        catch (Exception)
                                                        {

                                                            throw;
                                                        }


                                                    }
                                                    else
                                                    {
                                                        MessageBox.Show("Error al Cobrar con Tarjeta: "+ response, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        agregar = false;
                                                        agregoPago = false;
                                                    }


                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                }
                                            }
                                            else
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                            }


                                            System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                                            /*---------------------------------------------------------------------------------------------*/



                                            //agregar = false;


                                        }
                                        else
                                        {

                                            TransaccionBanco transaccion = new TransaccionBanco(
                                                Sesion.usuario.idSucursal,
                                                Sesion.usuario.idCaja,
                                                importe,
                                                importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                "TPV",
                                                "",
                                                "",
                                                tbReferencia.Text,
                                                Sesion.usuario.idUsuario, 0, 0,1
                                                );
                                            ITransaccionBanco iTrans = new DAOTransaccionBanco();
                                            Result<int> res = iTrans.guardar(transaccion);
                                            if (res.isSuccess())
                                            {
                                                idTransaccion = res.getResult();
                                                lstIDsTPV.Add(new ListaIDs(idTransaccion));

                                            }
                                            cobrando = false; desbloquearCamposCobro();
                                        }
                                    }

                                    else if (formaPago.id == 3)
                                    {
                                        //bool existeReferencia = ValidarReferencia(tbReferencia.Text, tbImporte.Text);
                                        try
                                        {
                                            RespuestaTransferencia res = enviarReferenciaBanco(tbReferencia.Text, Convert.ToDecimal(tbImporte.Text));

                                            if (res != null)
                                            {

                                                bool existe = res.status;

                                                if (!existe)
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                    MessageBox.Show(res.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                    cobrando = false; desbloquearCamposCobro();
                                                }


                                            }
                                            else
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                                MessageBox.Show("Error al verificar la transferencia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                cobrando = false; desbloquearCamposCobro();
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show("Error al verificar la transferencia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            cobrando = false; desbloquearCamposCobro();

                                        }

                                    }

                                    else if (formaPago.descripcion == "VALE ESPECIAL")
                                    {
                                        //bool existeReferencia = ValidarReferencia(tbReferencia.Text, tbImporte.Text);
                                        DatosVale res = null;
                                        try
                                        {
                                            if (VariablesGlobales.idClienteCRM != 0)
                                            {

                                                res = buscarVale(tbReferencia.Text);

                                                if (res.referencia != null)
                                                {



                                                    if (res.usado)
                                                    {
                                                        agregar = false;
                                                        agregoPago = false;
                                                        MessageBox.Show("Este vale ya ha sido usado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        cobrando = false; desbloquearCamposCobro();
                                                        VariablesGlobales.referenciaVale = "";
                                                    }
                                                    else
                                                    {
                                                        if (importe > res.monto)
                                                        {
                                                            agregar = false;
                                                            agregoPago = false;
                                                            MessageBox.Show("El vale es de solo $" + res.monto.ToString("0.00"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            cobrando = false; desbloquearCamposCobro();
                                                            VariablesGlobales.referenciaVale = "";
                                                        }

                                                    }


                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                    MessageBox.Show("No existe el el vale", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                    cobrando = false; desbloquearCamposCobro();
                                                    VariablesGlobales.referenciaVale = "";
                                                }

                                            }
                                            else
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                                MessageBox.Show("Debes seleccionar a un Cliente para usar el vale", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                cobrando = false; desbloquearCamposCobro();
                                                VariablesGlobales.referenciaVale = "";
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show("Error al verificar el vale", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            cobrando = false; desbloquearCamposCobro();
                                            VariablesGlobales.referenciaVale = "";

                                        }

                                        if (agregar)
                                        {
                                            VariablesGlobales.referenciaVale = res.referencia;
                                        }

                                    }

                                    else if (formaPago.descripcion == "CREDITO")
                                    {
                                        //bool existeReferencia = ValidarReferencia(tbReferencia.Text, tbImporte.Text);
                                        try
                                        {

                                            Cliente clie = CtlEPV.obtenerClienteActual();

                                            if (clie != null && clie.idCliente != 0)
                                            {
                                                idCliente = clie.idCliente;
                                            }


                                            if (idCliente != 0)
                                            {

                                                //RespuestaTransferencia res = enviarReferenciaBanco(tbReferencia.Text, Convert.ToDecimal(tbImporte.Text));

                                                //if (res != null)
                                                //{

                                                //    bool existe = res.status;

                                                    //if (!existe)
                                                    //{
                                                        //agregar = false;
                                                        //agregoPago = false;
                                                        ////cobrando = false; desbloquearCamposCobro();
                                                        //MessageBox.Show(res.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        //cobrando = false; desbloquearCamposCobro();
                                                    //}


                                                //}
                                                //else
                                                //{
                                                //    agregar = false;
                                                //    agregoPago = false;
                                                //    //cobrando = false; desbloquearCamposCobro();
                                                //    MessageBox.Show("Error al verificar la clave del CREDITO", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                //    cobrando = false; desbloquearCamposCobro();
                                                //}
                                            }
                                            else
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                                //cobrando = false; desbloquearCamposCobro();
                                                MessageBox.Show("Debes Seleccionar un cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                cobrando = false; desbloquearCamposCobro();
                                            }


                                        }
                                        catch (Exception ex)
                                        {
                                            agregar = false;
                                            agregoPago = false;
                                            //cobrando = false; desbloquearCamposCobro();
                                            MessageBox.Show("Error al verificar la clave del CREDITO" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            cobrando = false; desbloquearCamposCobro();

                                        }

                                    }

                                    if (formaPago.descripcion == "MONEDERO")
                                    {                                        
                                        if (VariablesGlobales.idClienteCRM > 0 && activoMonedero())
                                        {
                                            decimal saldo = consultarSaldo(VariablesGlobales.idClienteCRM);
                                            if (saldo > 0m)
                                            {
                                                //MessageBox.Show("Usted cuenta con un saldo de $"+saldo+" ¿Desea utilizarlo?");
                                                DialogResult dRes = MessageBox.Show("Usted cuenta con un saldo de $"+saldo+" ¿Desea utilizarlo?", "Saldo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                                                if(dRes == DialogResult.Yes)
                                                {
                                                    tbImporte.Text = saldo.ToString();
                                                    actualizarPuntos(saldo, VariablesGlobales.idClienteCRM);
                                                }
                                                else
                                                {
                                                    agregar = false;
                                                }

                                            }
                                            else
                                            {
                                                MessageBox.Show("Usted no cuenta con saldo suficiente. Utilice otra forma de pago");
                                                agregar = false;
                                                agregoPago = false;
                                            }

                                        }
                                        else
                                        {
                                            MessageBox.Show("Para utilizar los puntos debe registrarse como cliente GanaGana y tener saldo suficiente.");
                                            agregar = false;
                                            agregoPago = false;
                                        }

                                    }



                                    
                                    
                                }


                            }
                            else
                            {
                                agregar = false;
                                agregoPago = false;
                                MessageBox.Show(Errores.SIN_BANCOS_REGISTRADOS_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                cobrando = false; desbloquearCamposCobro();
                            }
                        }
                        else
                        {
                            cobrando = false; 
                            desbloquearCamposCobro();
                            //desbloquearCamposCobro();
                        }

                        //Si la ejecucon entra a alguna forma de pago inmediatamente debe llegar hasta aquí porque solo puede haber una forma de pago por corrida. 

                        if (agregar)
                        {
                            agregar = true;
                            agregoPago = true;
                            //Sí la lista de forma de pago está en 0
                            if (lsFPV.Count == 0)
                            {
                                Result<string> resAES = null;
                                string artsSinExtS = string.Empty;
                                string artsSinExtM = string.Empty;
                                //Hace una revisón de los articulos donde sí tienen existencia                                
                                if (lstSuperInicial.Count > 0)
                                {
                                    List<ListaIDsCantidad> lstArtsCantSuper = new List<ListaIDsCantidad>();
                                    foreach (ArticuloPuntoVenta artPV in lstSuperInicial)
                                    {
                                        lstArtsCantSuper.Add(new ListaIDsCantidad(artPV.idArticulo, artPV.cantidad));
                                    }
                                    resAES = iArtEx.validarExistencias(lstArtsCantSuper, lstSuperInicial[0].idAlmacen);
                                    if (resAES.isSuccess())
                                        artsSinExtS = resAES.getResult();
                                    else
                                    {
                                        agregar = false;
                                        agregoPago = false;
                                        cobrando = false; desbloquearCamposCobro();
                                    }
                                }
                                if (lstMayoreoInicial.Count > 0)
                                {
                                    List<ListaIDsCantidad> lstArtsCantMayoreo = new List<ListaIDsCantidad>();
                                    foreach (ArticuloPuntoVenta artPV in lstMayoreoInicial)
                                    {
                                        lstArtsCantMayoreo.Add(new ListaIDsCantidad(artPV.idArticulo, artPV.cantidad * artPV.relacionVenta));
                                    }
                                    resAES = iArtEx.validarExistencias(lstArtsCantMayoreo, lstMayoreoInicial[0].idAlmacen);
                                    if (resAES.isSuccess())
                                        artsSinExtM = resAES.getResult();
                                    else
                                    {
                                        agregar = false;
                                        agregoPago = false;
                                        cobrando = false; desbloquearCamposCobro();
                                    }
                                }
                                if (!string.IsNullOrEmpty(artsSinExtS) || !string.IsNullOrEmpty(artsSinExtM) || !agregar)
                                {
                                    agregar = false;
                                    agregoPago = false;
                                    string mensaje = Errores.SIN_EXISTENCIA_SUFICIENTE;
                                    if (!string.IsNullOrEmpty(artsSinExtS))
                                        mensaje += "\nSuper: " + artsSinExtS;
                                    if (!string.IsNullOrEmpty(artsSinExtM))
                                        mensaje += "\nMayoreo: " + artsSinExtM;
                                    MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    cobrando = false; desbloquearCamposCobro();
                                }

                            }

                            if (agregar)
                            {
                                //Revisa si la forma de pago son vales casa vargas
                                if (cmbTipoDePago.SelectedValue.ToString() == "7")
                                {
                                    if (ValFolioACV(tbReferencia.Text.Trim()) > 0)
                                    {
                                        MessageBox.Show("EL folio del vale ya se utilizó anteriormente", "Error De Duplicidad De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        cobrando = false; desbloquearCamposCobro();
                                    }
                                    else
                                    {
                                        int band = 0;

                                        foreach (FormaPagoPuntoVenta item in lsFPV)
                                        {
                                            if (tbReferencia.Text.Trim() == item.referencia.ToString().Trim())
                                            {
                                                band = band + 1;
                                            }
                                        }

                                        if (band == 0)
                                        {
                                            FormaPagoPuntoVenta fppv = new FormaPagoPuntoVenta((FormaDePago)cmbTipoDePago.SelectedItem, tbReferencia.Text, Convert.ToDecimal(tbImporte.Text), idBanco, idValeDevolucion, cmbTipoDePago.SelectedText, idTransaccion, comisionCalculada);
                                            lsFPV.Add(fppv);
                                            DGVFormaDePago.Rows.Add(cmbTipoDePago.SelectedValue, cmbTipoDePago.Text, Convert.ToDecimal(tbImporte.Text));
                                            limpiarCampos();
                                            cambioEnComisiones(obtenerTotalComision(), pagado, true);
                                            actualizarMontos(aPagar, false);
                                            cobrando = false; desbloquearCamposCobro();
                                            
                                        }
                                        else
                                        {
                                            MessageBox.Show("EL folio del vale ya se ingreso en esta venta", "Error De Duplicidad De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            cobrando = false; desbloquearCamposCobro();
                        
                                        }
                                    }
                                }
                                else
                                {
                                    if (referenciaClip != "")
                                    {
                                        tbReferencia.Text = referenciaClip;
                                    }
                                    //Coloca la forma de en el grid una vez que ya se cobro
                                    FormaPagoPuntoVenta fppv = new FormaPagoPuntoVenta((FormaDePago)cmbTipoDePago.SelectedItem, tbReferencia.Text, Convert.ToDecimal(tbImporte.Text), idBanco, idValeDevolucion, cmbTipoDePago.SelectedText, idTransaccion, comisionCalculada);
                                    lsFPV.Add(fppv);
                                    /*if (VariablesGlobales.cobroCashback)
                                    {
                                        fppv = new FormaPagoPuntoVenta((FormaDePago)cmbTipoDePago.SelectedItem, tbReferencia.Text, Convert.ToDecimal(VariablesGlobales.montoCashback), idBanco, idValeDevolucion, "Cashback", idTransaccion, VariablesGlobales.costoServicio);
                                        lsFPV.Add(fppv);
                                    }*/
                                    DGVFormaDePago.Rows.Add(cmbTipoDePago.SelectedValue, cmbTipoDePago.Text, Convert.ToDecimal(tbImporte.Text));
                                    limpiarCampos();
                                    cambioEnComisiones(obtenerTotalComision(), pagado, true);
                                    actualizarMontos(aPagar, false);
                                    cobrando = false; 
                                    desbloquearCamposCobro();
                                }
                            }
                            else
                            {
                                cobrando = false; desbloquearCamposCobro();
                            }
                        }
                        else
                        {
                            cambioEnComisiones(obtenerTotalComision(), pagado, true);
                            actualizarMontos(aPagar, false);
                            agregoPago = false;
                            cobrando = false; desbloquearCamposCobro();
                        }


                        idBanco = 0;
                        idTransaccion = 0;
                        referenciaClip = "";

                        List<Core.Modelos.MovimientoCaja> lista = obtenerListaMovimientosCaja();
                        LimpiaCashback();
                        cobrando = false; desbloquearCamposCobro();

                    }
                    //Si no se puede convertir marca error.
                    else
                    {
                        MessageBox.Show(Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Importe"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        cobrando = false; desbloquearCamposCobro();
                    }
                }
                else if (esAnticipo)
                {


                    VariablesGlobales.anticipo = true;
                    DialogResult dRes = MessageBox.Show("¿Desea Guardar el anticipo?", "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dRes == DialogResult.Yes || dRes == DialogResult.OK)
                    {
                        ////////////////////////////////////////////    cli = CtlEPV.obtenerClienteActual();
                        ////////////////////////////////////////////    Anticipo anticipo = new Anticipo();
                        ////////////////////////////////////////////    anticipo.idCliente = cli.idCliente;
                        ////////////////////////////////////////////    anticipo.monto = Convert.ToDecimal(tbImporte.Text);
                        ////////////////////////////////////////////    anticipo.idUsuario = Sesion.usuario.idUsuario;
                        ////////////////////////////////////////////    ITransaccionBanco iTrans = new DAOTransaccionBanco();
                        ////////////////////////////////////////////    Result<int> respT = iTrans.guardarAnticipo(anticipo);

                        ////////////////////////////////////////////    ImprimirAnticipo(respT.getResult());

                        ////////////////////////////////////////////}
                        ////////////////////////////////////////////cobrando = false; desbloquearCamposCobro();
                        //}



                        /***********************************************************************************************************************************************************************/







                        if (Decimal.TryParse(tbImporte.Text, out importe))
                        {
                            decimal comisionCalculada = (importe * formaPago.porcentajeCargo / (100 + formaPago.porcentajeCargo));

                            if (formaPago.repetirForma)
                            {
                                agregar = true;
                                agregoPago = true;
                            }
                            else
                                if (existeEnLista())
                            {
                                agregar = false;
                                agregoPago = false;
                                MessageBox.Show(Errores.FORMA_DE_PAGO_REPETIDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                agregar = true;
                                agregoPago = true;
                            }

                         


                            if (agregar)
                            {
                                if (formaPago.id == 6 || formaPago.descripcion.Equals("VALES POR DEVOLUCION"))
                                {



                                    agregar = false;
                                    agregoPago = false;
                                    MessageBox.Show("No se permiten vales de devolucion para un anticipo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    idValeDevolucion = 0;



                                }
                                else
                                {
                                    idValeDevolucion = 0;
                                }



                            }

                            if (agregar)
                            {
                                if (formaPago.pideBanco)
                                {
                                    WFBancoPV wfBanco = new WFBancoPV(new DAOBanco());
                                    wfBanco.bancoSeleccionado += bancoSeleccionado;
                                    bool inicializadoExistoso = wfBanco.inicializarDatos();
                                    if (inicializadoExistoso)
                                    {
                                        wfBanco.ShowDialog();
                                    }
                                    else
                                    {
                                        wfBanco = null;
                                        idBanco = -1;
                                    }
                                }
                                if (idBanco != -1)
                                {
                                    if (formaPago.enlaceBanco)
                                    {
                                        Result<ResultBancos> resultEnlaceBanco = iEnlaceBanco.realizaTransaccion(formaPago, importe, importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)));
                                        if (resultEnlaceBanco.isSuccess())
                                        {
                                            agregar = true;
                                            agregoPago = true;
                                            idTransaccion = resultEnlaceBanco.getResult().transaccionBanco.idTransaccion;
                                            //MessageBox.Show(Errores.FORMA_PAGO_NO_DISPONIBLE, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                        {
                                            agregar = false;
                                            agregoPago = false;
                                            MessageBox.Show(resultEnlaceBanco.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }

                                        //IMPRESION TICKET BANCOMER
                                        if (resultEnlaceBanco.getResult() != null)
                                        {
                                            ResultBancos resBanco = resultEnlaceBanco.getResult();
                                            if (resBanco.imprimirTicket)
                                            {
                                                FormatoTicketBancomer ticket = resultEnlaceBanco.getResult().formatoImpresion;
                                                String domicilio = "";

                                                Result<VariableConfiguracion> res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                                                if (res.isSuccess())
                                                {
                                                    domicilio = res.getResult().valor;
                                                }
                                                else
                                                {
                                                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                }

                                                res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                                                if (res.isSuccess())
                                                {
                                                    domicilio = domicilio + " CP " + res.getResult().valor;
                                                }
                                                else
                                                {
                                                    MessageBox.Show(res.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                }

                                                ticket.domicilioComercio = domicilio;
                                                ticket.tipoCopia = "COMERCIO";
                                                ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                                                ControlImpresion control = new ControlImpresion(ticket, generador);
                                                control.imprimirTicketBancomer();
                                                ticket.tipoCopia = "CLIENTE";
                                                control = new ControlImpresion(ticket, generador);
                                                control.imprimirTicketBancomer();
                                                List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                                                int idTransaccion = 0;
                                                foreach (ListaIDs id in lst)
                                                {
                                                    idTransaccion = id.id;
                                                }
                                                ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                                                ticket.fechaVencimiento = "";
                                                ticket.ticket = "";
                                                ticket.tienda = "";
                                                iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                                            }

                                        }
                                    }
                                    else
                                    {
                                        if (formaPago.esTarjeta)
                                        {



                                            if (formaPago.descripcion.Equals("SANTANDER"))
                                            {


                                                var resultRestReader = await Terminal.cpIntegraEMV.dbgSetReader();

                                                if (resultRestReader)
                                                {

                                                    tbReferencia.Visible = false;

                                                    cobroTerminalExitoso = false;
                                                    transSantander = new ParametrosSantander();

                                                    LeeTarjeta(importe);


                                                    if (transSantander.response == "approved")
                                                    {

                                                        ITransaccionBanco iTrans = new DAOTransaccionBanco();

                                                        TransaccionBanco transaccion = new TransaccionBanco(
                                                        Sesion.usuario.idSucursal,
                                                        Sesion.usuario.idCaja,
                                                        importe,
                                                        importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                        "TPV",
                                                        transSantander.referencia,
                                                        transSantander.NOperacion,
                                                        transSantander.NAutorizacion,
                                                        Sesion.usuario.idUsuario,
                                                        Terminal.amountCashback == "" ? 0 : Convert.ToDecimal(Terminal.amountCashback),
                                                        Terminal.CostoServicio,1);
                                                        //CASHBACK

                                                        Result<int> resp = iTrans.guardar(transaccion);
                                                        if (resp.isSuccess())
                                                        {
                                                            idTransaccion = resp.getResult();
                                                            lstIDsTPV.Add(new ListaIDs(idTransaccion));


                                                            Result<int> respT = iTrans.guardarSantander(transSantander, idTransaccion);


                                                            if (respT.isSuccess())
                                                            {
                                                                agregar = true;
                                                                if (esCredito)
                                                                {
                                                                    agregoPago = true;
                                                                }
                                                            }
                                                            else
                                                            {
                                                                agregar = false;
                                                                agregoPago = false;
                                                            }

                                                        }
                                                    }
                                                    else
                                                    {
                                                        agregar = false;
                                                        agregoPago = false;
                                                    }
                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                    MessageBox.Show("No hay ninguna terminal Conectada");
                                                    cobrando = false; desbloquearCamposCobro();
                                                }

                                            }
                                            else
                                           if (formaPago.descripcion.Equals("BANAMEX"))
                                            {


                                                try
                                                {

                                                    Conexion.SqlServer bd = new Conexion.SqlServer();

                                                    string sql = "select usuario,contrasenia,timeoutPOS from banamexConfig";

                                                    bd.Conectar();

                                                    SqlDataReader dr = bd.consulta_sql(sql);

                                                    while (dr.Read())
                                                    {
                                                        Banamex.User = dr[0].ToString();
                                                        Banamex.Pass = dr[1].ToString();
                                                        Banamex.Timeout = Convert.ToInt32(dr[2].ToString());

                                                        //emisor.Rfc = dr[0].ToString();
                                                        //emisor.Nombre = dr[1].ToString();
                                                        //emisor.RegimenFiscal = dr[2].ToString();
                                                        //emisor.Credencial = dr[3].ToString();
                                                        //emisor.Contrasena = dr[4].ToString();
                                                        //emisor.RutaCer = dr[5].ToString();
                                                        //emisor.RutaKey = dr[6].ToString();
                                                        //emisor.RutaGuardado = dr[7].ToString();
                                                        //emisor.PwdKey = dr[8].ToString();
                                                    }

                                                    bd.Cerrar();
                                                }
                                                catch (Exception)
                                                {

                                                    throw;
                                                }


                                                Banamex.amount = importe.ToString();
                                                preCashBack pre = new preCashBack();
                                                Banamex.cashBackApplied = false;
                                                //Banamex.amountCashback = 0;

                                                pre.ShowDialog();

                                                string Trama = "";

                                                if (Banamex.aplicaCashBack)
                                                {
                                                    //Obtenemos Cashback

                                                    Cashback form2 = new Cashback();
                                                    form2.signo = "$";
                                                    form2.currency = descripcionMoneda; //txtCurrency.Text;
                                                    form2.ShowDialog();

                                                    //si se seleccionó un monto para retirar
                                                    if (Banamex.cashBackApplied)
                                                    {

                                                        CashBackConfirmacion form3 = new CashBackConfirmacion();
                                                        form3.signoMoneda = "$";
                                                        form3.currency = "MXN";
                                                        form3.amount = importe.ToString();
                                                        form3.ShowDialog();



                                                        if (Banamex.cashBackApplied)
                                                        {
                                                            // Cobro con cashback

                                                            Trama = obtenerTrama(Banamex.cashBackApplied);
                                                        }
                                                        else
                                                        {
                                                            Trama = obtenerTrama(Banamex.cashBackApplied);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Trama = obtenerTrama(Banamex.cashBackApplied);
                                                    }
                                                }
                                                else
                                                {
                                                    Trama = obtenerTrama(Banamex.cashBackApplied);
                                                }

                                                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

                                                string response = StartClient(Trama, "127.0.0.1", 11000);




                                                /*---------------------------------------------------------------------------------------------*/
                                                response = response.Replace("|Respuesta=", "").Replace("|dcs_form=T060S000|", "");

                                                string[] lstRespuesta = response.Split('&');

                                                if (lstRespuesta.Length > 0)
                                                {
                                                    if (lstRespuesta[0].Contains("trn_internal_respcode"))
                                                    {
                                                        string[] res = lstRespuesta[0].Split('=');

                                                        if (res[1] == "-1")
                                                        {

                                                            transBanamex = ObtenerDatosBanamexResponse(lstRespuesta);

                                                            ITransaccionBanco iTrans = new DAOTransaccionBanco();

                                                            TransaccionBanco transaccion = new TransaccionBanco(
                                                            Sesion.usuario.idSucursal,
                                                            Sesion.usuario.idCaja,
                                                            importe,
                                                            importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                            "TPV",
                                                            transBanamex.referencia,
                                                            transBanamex.IdMultipay,
                                                            transBanamex.NAutorizacion,
                                                            Sesion.usuario.idUsuario);


                                                            Result<int> resp = iTrans.guardar(transaccion);
                                                            if (resp.isSuccess())
                                                            {
                                                                idTransaccion = resp.getResult();
                                                                lstIDsTPV.Add(new ListaIDs(idTransaccion));


                                                                //      Result<int> respT = iTrans.guardarBanamex(transBanamex, idTransaccion);


                                                                //if (respT.isSuccess())
                                                                //{
                                                                //    agregar = true;
                                                                //    if (esCredito)
                                                                //    {
                                                                //        agregoPago = true;
                                                                //    }
                                                                //}
                                                                //else
                                                                //{
                                                                //    agregar = false;
                                                                //    agregoPago = false;
                                                                //}
                                                                agregar = true;

                                                            }


                                                            try
                                                            {
                                                                ParametrosBanamex ticket = transBanamex;
                                                                String domicilio = "";

                                                                Result<VariableConfiguracion> res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "DIRECCION_SUCURSAL");
                                                                if (res1.isSuccess())
                                                                {
                                                                    domicilio = res1.getResult().valor;
                                                                }
                                                                else
                                                                {
                                                                    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                }

                                                                res1 = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CP_SUCURSAL");
                                                                if (res1.isSuccess())
                                                                {
                                                                    domicilio = domicilio + " CP " + res1.getResult().valor;
                                                                }
                                                                else
                                                                {
                                                                    MessageBox.Show(res1.getError()._message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                                }

                                                                //ticket.domicilioComercio = domicilio;
                                                                //ticket.tipoCopia = "COMERCIO";
                                                                //ticket.vendedor = "CAJERO: " + Sesion.usuario.nombreUsuario;

                                                                ControlImpresion control = new ControlImpresion(ticket, generador);
                                                                control.imprimirTicketBanamex();
                                                                //ticket.tipoCopia = "CLIENTE";
                                                                control = new ControlImpresion(ticket, generador);
                                                                control.imprimirTicketBanamex();
                                                                //List<ListaIDs> lst = iEnlaceBanco.obtenerIDsTransacciones();
                                                                //int idTransaccion = 0;
                                                                //foreach (ListaIDs id in lst)
                                                                //{
                                                                //    idTransaccion = id.id;
                                                                //}
                                                                //ITicketBancomer iTicketBancomer = new DAOTicketBancomer();
                                                                //ticket.fechaVencimiento = "";
                                                                //ticket.ticket = "";
                                                                //ticket.tienda = "";
                                                                //iTicketBancomer.guardarTicketBancomer(0, 0, 0, idTransaccion, ticket);
                                                            }
                                                            catch (Exception)
                                                            {

                                                                throw;
                                                            }


                                                        }
                                                        else
                                                        {
                                                            MessageBox.Show("Error al Cobrar con Tarjeta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                            agregar = false;
                                                            agregoPago = false;
                                                        }


                                                    }
                                                    else
                                                    {
                                                        agregar = false;
                                                        agregoPago = false;
                                                    }
                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                }


                                                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                                                /*---------------------------------------------------------------------------------------------*/



                                                //agregar = false;


                                            }
                                            else
                                            {

                                                TransaccionBanco transaccion = new TransaccionBanco(
                                                    Sesion.usuario.idSucursal,
                                                    Sesion.usuario.idCaja,
                                                    importe,
                                                    importe - ((importe * 100) / (100 + formaPago.porcentajeCargo)),
                                                    "TPV",
                                                    "",
                                                    "",
                                                    tbReferencia.Text,
                                                    Sesion.usuario.idUsuario, 0, 0,1
                                                    );
                                                ITransaccionBanco iTrans = new DAOTransaccionBanco();
                                                Result<int> res = iTrans.guardar(transaccion);
                                                if (res.isSuccess())
                                                {
                                                    idTransaccion = res.getResult();
                                                    lstIDsTPV.Add(new ListaIDs(idTransaccion));

                                                }
                                                cobrando = false; desbloquearCamposCobro();
                                            }
                                        }
                                        else if (formaPago.id == 3)
                                        {
                                            //bool existeReferencia = ValidarReferencia(tbReferencia.Text, tbImporte.Text);
                                            try
                                            {
                                                RespuestaTransferencia res = enviarReferenciaBanco(tbReferencia.Text, Convert.ToDecimal(tbImporte.Text));

                                                if (res != null)
                                                {

                                                    bool existe = res.status;

                                                    if (!existe)
                                                    {
                                                        agregar = false;
                                                        agregoPago = false;
                                                        MessageBox.Show(res.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                        cobrando = false; desbloquearCamposCobro();
                                                    }


                                                }
                                                else
                                                {
                                                    agregar = false;
                                                    agregoPago = false;
                                                    MessageBox.Show("Error al verificar la transferencia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                    cobrando = false; desbloquearCamposCobro();
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                agregar = false;
                                                agregoPago = false;
                                                MessageBox.Show("Error al verificar la transferencia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                                cobrando = false; desbloquearCamposCobro();

                                            }

                                        }
                                        else if (formaPago.descripcion == "CREDITO")
                                        {
                                            //bool existeReferencia = ValidarReferencia(tbReferencia.Text, tbImporte.Text);


                                            agregar = false;
                                            agregoPago = false;
                                            //cobrando = false; desbloquearCamposCobro();
                                            MessageBox.Show("No puedes agregar anticipo con CREDITO", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            cobrando = false; desbloquearCamposCobro();



                                        }
                                    }
                                }
                                else
                                {
                                    agregar = false;
                                    agregoPago = false;
                                    MessageBox.Show(Errores.SIN_BANCOS_REGISTRADOS_PV, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    cobrando = false; desbloquearCamposCobro();
                                }
                            }
                            else
                            {
                                cobrando = false; desbloquearCamposCobro();
                                //desbloquearCamposCobro();
                            }

                            if (agregar)
                            {
                                agregar = true;
                                agregoPago = true;
                                //if (lsFPV.Count == 0)
                                //{
                                //    Result<string> resAES = null;
                                //    string artsSinExtS = string.Empty;
                                //    string artsSinExtM = string.Empty;
                                //    if (lstSuperInicial.Count > 0)
                                //    {
                                //        List<ListaIDsCantidad> lstArtsCantSuper = new List<ListaIDsCantidad>();
                                //        foreach (ArticuloPuntoVenta artPV in lstSuperInicial)
                                //        {
                                //            lstArtsCantSuper.Add(new ListaIDsCantidad(artPV.idArticulo, artPV.cantidad));
                                //        }
                                //        resAES = iArtEx.validarExistencias(lstArtsCantSuper, lstSuperInicial[0].idAlmacen);
                                //        if (resAES.isSuccess())
                                //            artsSinExtS = resAES.getResult();
                                //        else
                                //        {
                                //            agregar = false;
                                //            agregoPago = false;
                                //            cobrando = false; desbloquearCamposCobro();
                                //        }
                                //    }
                                //    if (lstMayoreoInicial.Count > 0)
                                //    {
                                //        List<ListaIDsCantidad> lstArtsCantMayoreo = new List<ListaIDsCantidad>();
                                //        foreach (ArticuloPuntoVenta artPV in lstMayoreoInicial)
                                //        {
                                //            lstArtsCantMayoreo.Add(new ListaIDsCantidad(artPV.idArticulo, artPV.cantidad * artPV.relacionVenta));
                                //        }
                                //        resAES = iArtEx.validarExistencias(lstArtsCantMayoreo, lstMayoreoInicial[0].idAlmacen);
                                //        if (resAES.isSuccess())
                                //            artsSinExtM = resAES.getResult();
                                //        else
                                //        {
                                //            agregar = false;
                                //            agregoPago = false;
                                //            cobrando = false; desbloquearCamposCobro();
                                //        }
                                //    }
                                //    if (!string.IsNullOrEmpty(artsSinExtS) || !string.IsNullOrEmpty(artsSinExtM) || !agregar)
                                //    {
                                //        agregar = false;
                                //        agregoPago = false;
                                //        string mensaje = Errores.SIN_EXISTENCIA_SUFICIENTE;
                                //        if (!string.IsNullOrEmpty(artsSinExtS))
                                //            mensaje += "\nSuper: " + artsSinExtS;
                                //        if (!string.IsNullOrEmpty(artsSinExtM))
                                //            mensaje += "\nMayoreo: " + artsSinExtM;
                                //        MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                //        cobrando = false; desbloquearCamposCobro();
                                //    }

                                //}

                                if (agregar)
                                {

                                    if (referenciaClip != "")
                                    {
                                        tbReferencia.Text = referenciaClip;
                                    }

                                    decimal importeAgregado = Convert.ToDecimal(tbImporte.Text);
                                    FormaPagoPuntoVenta fppv = new FormaPagoPuntoVenta((FormaDePago)cmbTipoDePago.SelectedItem, tbReferencia.Text, Convert.ToDecimal(tbImporte.Text), idBanco, idValeDevolucion, cmbTipoDePago.SelectedText, idTransaccion, comisionCalculada);
                                    lsFPV.Add(fppv);
                                    //if (Terminal.cashBackApplied)
                                    //{
                                    //    fppv = new FormaPagoPuntoVenta((FormaDePago)cmbTipoDePago.SelectedItem, tbReferencia.Text, Convert.ToDecimal(Terminal.amountCashback), idBanco, idValeDevolucion, "Cashback", idTransaccion, Terminal.CostoServicio);
                                    //    lsFPV.Add(fppv);
                                    //}
                                    DGVFormaDePago.Rows.Add(cmbTipoDePago.SelectedValue, cmbTipoDePago.Text, Convert.ToDecimal(tbImporte.Text));
                                    limpiarCampos();


                                        cli = CtlEPV.obtenerClienteActual();
                                        Anticipo anticipo = new Anticipo();
                                        anticipo.idCliente = cli.idCliente;
                                        anticipo.monto = importeAgregado;
                                        anticipo.idUsuario = Sesion.usuario.idUsuario;
                                        ITransaccionBanco iTrans = new DAOTransaccionBanco();
                                        Result<int> respT = iTrans.guardarAnticipo(anticipo);

                                        ImprimirAnticipo(respT.getResult());

                                        VariablesGlobales.idAnticipo=respT.getResult(); ;




                                    //cambioEnComisiones(obtenerTotalComision(), pagado, true);
                                    //actualizarMontos(aPagar, false);
                                   // ventaPagada();
                                    cobrando = false; desbloquearCamposCobro();

                                }
                                else
                                {
                                    cobrando = false; desbloquearCamposCobro();
                                }
                            }
                            else
                            {
                                //cambioEnComisiones(obtenerTotalComision(), pagado, true);
                                //actualizarMontos(aPagar, false);
                                agregoPago = false;
                                cobrando = false; desbloquearCamposCobro();
                            }

                        }


                        idBanco = 0;
                        idTransaccion = 0;
                        referenciaClip = "";

                        List<Core.Modelos.MovimientoCaja> lista = obtenerListaMovimientosCaja();
                        LimpiaCashback();
                        cobrando = false; desbloquearCamposCobro();

                    }
                    else
                    {
                        MessageBox.Show(Errores.NO_DECIMAL__POSITIVO_CAMPO.Replace(":campo", "Importe"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        cobrando = false; desbloquearCamposCobro();
                    }






                    /****************************************************************************************************************************************************************************/








                }
            }
            else
            {
                MessageBox.Show("Espera un momento, aun esta activo el proceso de cobro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DatosVale buscarVale(string referencia)
        {
            DatosVale datos=new DatosVale();



            
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT referencia,monto,usado FROM  valeEspecial WHERE referencia='" + referencia+"'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    datos.referencia = dr[0].ToString();
                    datos.monto = Convert.ToDecimal(dr[1].ToString());
                    datos.usado = Convert.ToBoolean(dr[2].ToString());
                }

                bd.Cerrar();

               
            }
            catch (Exception)
            {
                MessageBox.Show("No se valido el folio del vale", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return datos;
            }



            return datos;
        }

        private ParametrosBanamex ObtenerDatosBanamexResponse(string[] lstRespuesta)
        {
            ParametrosBanamex banamex=new ParametrosBanamex();
            try
            {

                foreach (string item in lstRespuesta)
                {
                    string[] res = item.Split('=');
                    switch (res[0])
                    {
                        case "trn_id":
                            banamex.IdMultipay = res[1];
                            break;
                        case "trn_internal_ter_id":
                            banamex.idTermInter = res[1];
                            break;
                        case "trn_external_mer_id":
                            banamex.numAfiliacion = res[1];
                            break;
                        case "trn_external_ter_id":
                            banamex.idTerminal = res[1];
                            break;
                        case "trn_amount":
                            banamex.Monto = Convert.ToDecimal(res[1]);
                            break;
                        case "trn_cashback_amount":
                            banamex.CashbackMonto = res[1] == "" ? 0 : Convert.ToDecimal(res[1]);
                            break;
                        case "trn_auth_code":
                            banamex.NAutorizacion = res[1];
                            break;
                        case "trn_aco_id":
                            banamex.NumTdc = res[1];
                            break;
                        case "trn_pro_name":
                            banamex.IdTarjetaNombre = res[1];
                            break;
                        case "trn_cardholder_name":
                            banamex.NomTdc = res[1];
                            break;
                        case "trn_host_date":
                            banamex.Fecha = res[1];
                            break;
                        case "trn_host_hour":
                            banamex.Hora = res[1];
                            break;
                        case "trn_qty_pay":
                            banamex.meses = Convert.ToInt32(res[1]);
                            break;
                        case "trn_fechaTrans":
                            banamex.FechaHora = res[1];
                            break;
                        case "trn_input_mode":
                            banamex.modoCobro = Convert.ToInt32(res[1]);
                            break;
                        case "trn_pre_type":
                            banamex.tipoTarjeta = Convert.ToInt32(res[1]);
                            break;
                        case "trn_label":
                            banamex.nombreTipoTarjeta = res[1];
                            break;
                        case "trn_emv_cryptogram":
                            banamex.arqc = res[1];
                            break;
                        case "trn_aprnam":
                            banamex.NombreChipTarjeta = res[1];
                            break;
                        case "trn_fe":
                            banamex.UsoNip = res[1] == "1" ? true:false;
                            break;
                        case "trn_AID":
                            banamex.Aid = res[1];
                            break;
                        case "trn_fii":
                            string a = "";
                            banamex.FII = res[1];
                            break;
                        case "mer_legend1":
                            //string a = "";
                            banamex.dir1 = res[1];
                            break;
                        case "mer_legend2":
                            //string a = "";
                            banamex.dir2 = res[1];
                            break;
                        case "mer_legend3":
                            //string a = "";
                            banamex.dir3 = res[1];
                            break;

                    }

                }
            }
            catch(Exception ex)
            {
                string error = "";

                error=ex.Message;
            }

            return banamex;
        }

        public static string StartClient(string data, string ipHost, int portHost)
        {
            byte[] bytes = new byte[1024];
            string response = string.Empty;
            data = (data.Length + 4).ToString("0000") + data;
            try
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(ipHost), portHost);
                Socket sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                
                try
                {
                    sender.ReceiveTimeout = Banamex.Timeout;
                    sender.Connect(remoteEP);
                    byte[] msg = Encoding.ASCII.GetBytes(data);
                    int bytesSent = sender.Send(msg);
                    int bytesRec = sender.Receive(bytes);
                    response = Encoding.ASCII.GetString(bytes, 0, bytesRec);
                    sender.Shutdown(SocketShutdown.Both);
                    sender.Close();
                    return response;
                }
                catch (Exception e)
                {
                    MessageBox.Show("Se terminó el tiempo de espera antes de recibir una respuesta, Revisar si se completó la transacción");
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return string.Empty;
            }
        }


        private string obtenerTrama(bool esCashback)
        {            
            string trama = "";
            int contadorCaracteres = 0;
            //if (tipo == TipoTrama.VENTA)
            //{
            if (!esCashback)
            {
                trama = "|dcs_form=T060S000|trn_cur_id1=484|trn_amount=@monto|trn_usr_id=@usr|trn_password=@pwd";
            }
            else
            {
                trama = "|dcs_form=T060S000|trn_cur_id1=484|trn_amount=@monto|trn_cashback_amount=@Cashbackmonto|trn_usr_id=@usr|trn_password=@pwd";
                decimal comision = 0;

                comision = VariablesGlobales.esEmpleado ? 3 : 10;

                Banamex.amount = (Convert.ToDecimal(Banamex.amount) + comision).ToString();
            }
            //}
            //else if (tipo == TipoTrama.CANCELACION)
            //{
            //    trama = "|dcs_form=T120S000|trn_cur_id1=484|trn_orig_id=10035547|trn_usr_id=@usr|trn_password=@pwd";
            //}
            //else if (tipo == TipoTrama.IMPRESION)
            //{
            //    trama = "|dcs_form=PRINT|trn_cur_id1=484|trn_orig_id=10035547|trn_usr_id=@usr|trn_password=@pwd";
            //}

            // return trama.Replace("@monto", Banamex.amount).Replace("@usr", Banamex.User).Replace("@pwd", Banamex.Pass).Replace("@montoCashback", Banamex.amountCashback);
            if (esCashback)
            {
                //return trama.Replace("@monto", Banamex.amount).Replace("@usr", "qa00cv01-02").Replace("@pwd", "rojo2012").Replace("@Cashbackmonto", Convert.ToDecimal(Banamex.amountCashback).ToString());
                return trama.Replace("@monto", Banamex.amount).Replace("@usr", Banamex.User).Replace("@pwd", Banamex.Pass).Replace("@Cashbackmonto", Convert.ToDecimal(Banamex.amountCashback).ToString());
            }

            else
            {
                //return trama.Replace("@monto", Banamex.amount).Replace("@usr", "qa00cv01-02").Replace("@pwd", "rojo2012");
                return trama.Replace("@monto", Banamex.amount).Replace("@usr", Banamex.User).Replace("@pwd", Banamex.Pass);
            }
        }

        private string obtenerTrama(int numeroMeses)
        {


            string trama = "";
            int contadorCaracteres = 0;

            Banamex.amount = (Convert.ToDecimal(Banamex.amount)).ToString();



            trama = "|dcs_form=T060S000|trn_cur_id1=484|trn_amount=@monto|trn_qty_pay=@numeroMeses|trn_usr_id=@usr|trn_password=@pwd";

            return trama.Replace("@monto", Banamex.amount).Replace("@usr", Banamex.User).Replace("@pwd", Banamex.Pass).Replace("@numeroMeses",numeroMeses.ToString());
            
        }




        private async void LeeTarjeta(decimal importe)
        {

            string merchant;
            LimpiaCashback();
         

            Terminal.cpIntegraEMV.dbgSetUrl(Terminal.Url);


            //se oculta el popup de la moneda
            Terminal.cpIntegraEMV.dbgHidePopUp(Terminal.HidePPMoneda);

            //llena el tipo de moneda con el que se puede pagar
            if (!Terminal.HidePPMoneda)
                Terminal.cpIntegraEMV.EstableceTipoMoneda(Terminal.cpIntegraEMV.ObtieneMonedaVtaPropiaBanda());
            else
                Terminal.cpIntegraEMV.dbgSetCurrency("MXN");


            await Terminal.cpIntegraEMV.dbgStartTxEMV(importe.ToString());

            try
            { 
                if (Terminal.cpIntegraEMV.chkPp_CdError() == "")
                {
                    transSantander.NumTdc = Terminal.cpIntegraEMV.chkCc_Number();
                    transSantander.NomTdc = Terminal.cpIntegraEMV.chkCc_Name();
                    transSantander.Mes = Terminal.cpIntegraEMV.chkCc_ExpMonth();
                    transSantander.Anio = Terminal.cpIntegraEMV.chkCc_ExpYear();

                    merchant = await Terminal.cpIntegraEMV.dbgGetMerchantBanda(DatosSantander.OPERATION_TYPE);



                    if (merchant == "")
                    {
                        MessageBox.Show("No existen afiliaciones configuradas para el comercio");
                        return;
                    }
                    transSantander.merchant = merchant;
                    transSantander.referencia = obtenerReferenciaUnico();
                    transSantander.monto = importe;

                    LecturaCorrecta(merchant);
                }
                else
                {
                    string a = " DescError = " + Terminal.cpIntegraEMV.chkPp_CdError() + " CodError =  " + Terminal.cpIntegraEMV.chkPp_DsError();
                    LecturaNoCorrecta(a);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error en la lectura de la terminal.");
            }
        }

        private void LimpiaCashback()
        {
            Terminal.amountCashback = "";
            Terminal.aplicaCashBack = false;
            Terminal.cashBackApplied = false;
            Terminal.amountTotalCashback = "";
            Terminal.CostoServicio = 0;
            //cobrando = false; desbloquearCamposCobro(); 
            //nombreTDC = "";
            //numeroTDC = "";
        }

        private void LecturaNoCorrecta(string a)
        {
            MessageBox.Show(a);
        }

        private void LecturaCorrecta(string merchant)
        {
            try
            {
                VComercio = "";
                VCliente = "";

                if (Terminal.HidePPMoneda)
                {
                    descripcionMoneda = "MXN";
                }
                else
                {
                    if (Terminal.cpIntegraEMV.GetTipoMoneda() != "")
                        descripcionMoneda = Terminal.cpIntegraEMV.GetTipoMoneda();
                    else
                        descripcionMoneda = "MXN";
                }


                //EjecutaCobroBanda();

                EjecutaCobroBandaCashback();



                lblOportunidades.Text = Terminal.cpIntegraEMV.dbgGetDisplay();

                //Valida si la TRX aplica DCC
                //if (Terminal.cpIntegraEMV.aplicaDCC())
                //{
                //    tmrDisplay.Enabled = true;

                //    //Se obtienen datos para realizar DCC
                //    Terminal.infoDCC = Terminal.cpIntegraEMV.ObtieneDatosDCC();

                //    //se invoca el form que mostrará los datos para aplicar DCC
                //    frmDCC formDCC = new frmDCC();
                //    formDCC.ShowDialog();

                //    //Setea si aplica el cobro en moneda local o extranjera
                //    Terminal.cpIntegraEMV.SetTipoDCC(Terminal.TypeDCC);

                //    //lee de nuevo la tarjeta
                //    Terminal.cpIntegraEMV.dbgStartTxEMV_DCC(Terminal.TxAmount, true);

                //    //se cobra
                //    switch (Terminal.tabSelected)
                //    {
                //        case "Venta Banda":
                //            EjecutaCobroBanda();
                //            break;
                //        case "Checkin Banda":
                //            EjecutaCheckInBanda();
                //            break;
                //        case "Consumo":
                //            EjecutaPreventaPropina();
                //            break;
                //        default:
                //            break;
                //    }

                //}


                lblOportunidades.Text = Terminal.cpIntegraEMV.dbgGetDisplay();

                messageToken = "";

                switch (Terminal.cpIntegraEMV.getRspDsResponse())
                {
                    case "approved":  //Transacción Aprobada



                        transSantander.response = Terminal.cpIntegraEMV.getRspDsResponse();
                        transSantander.NOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                        transSantander.NAutorizacion = Terminal.cpIntegraEMV.getRspAuth();
                        transSantander.CDResp = Terminal.cpIntegraEMV.getRspCdResponse();
                        transSantander.Ref = Terminal.cpIntegraEMV.getTx_Reference();
                        transSantander.Arqc = Terminal.cpIntegraEMV.getRspArqc();
                        transSantander.Aid = Terminal.cpIntegraEMV.getRspAppid();
                        transSantander.AidLabel = Terminal.cpIntegraEMV.getRspAppidlabel();
                        transSantander.getRspDsOperationType = Terminal.cpIntegraEMV.getRspDsOperationType();

                        bool existeNAut = revisarNoAutorizacion(transSantander.NOperacion, transSantander.NAutorizacion);
                        if (!existeNAut) 
                        { 
                            if (Terminal.cashBackApplied)
                            {
                                decimal tempValue = 0;
                                //TxtParametros.Text += "\r\nMonto Total:\t$ " + Terminal.amountTotalCashback + " " + txtCurrency.Text;


                                decimal.TryParse(Terminal.amountTotalCashback, out tempValue);
                                //TxtParametros.Text += "\r\nVenta:\t\t$ " + tempValue.ToString("N2") + " " + txtCurrency.Text;
                                transSantander.MontoTotal = tempValue;
                                tempValue = 0;
                                decimal.TryParse(Terminal.amountCashback, out tempValue);
                                //TxtParametros.Text += "\r\nRetiro:\t\t$ " + tempValue.ToString("N2") + " " + txtCurrency.Text;
                                transSantander.MontoCashback = tempValue;

                                tempValue = 0;
                                decimal.TryParse(Terminal.cpIntegraEMV.dbgGetCostServiceCashBack(), out tempValue);
                                //  TxtParametros.Text += "\r\nCosto servicio:\t$ " + tempValue.ToString("N2") + " " + txtCurrency.Text;
                                transSantander.CostoServicio = tempValue;
                            }



                            if (Terminal.cpIntegraEMV.getRspVoucherCliente() != "")
                            {
                                VComercio = Terminal.cpIntegraEMV.getRspVoucherComercio();
                                VCliente = Terminal.cpIntegraEMV.getRspVoucherCliente() + Terminal.cpIntegraEMV.getRspFeTxLeyenda(); //(Este parametro se usa solamente si se requiere factura electronica)
                            }

                            imprVoucher(); //descomentar
                            CobroExitoso();

                            //******************************************************************************************
                            //Se solicita la Firma en Panel
                            StringBuilder textoAgua = new StringBuilder();
                            textoAgua.Append("Folio: " + Terminal.cpIntegraEMV.getRspOperationNumber());
                            textoAgua.Append("\nAuth: " + Terminal.cpIntegraEMV.getRspAuth());
                            textoAgua.Append("\nImporte: " + Terminal.cpIntegraEMV.getTx_Amount());
                            textoAgua.Append("\nFecha: " + Terminal.cpIntegraEMV.getRspDate());
                            textoAgua.Append("\nMerchant: " + Terminal.cpIntegraEMV.getRspDsMerchant());
                            textoAgua.Append("\n ");
                            textoAgua.Append("\n___________________");
                            textoAgua.Append("\nFIRMA DIGITALIZADA:");

                            bool IsChipAndPin = false;
                            bool esQPS = false;
                            string cadenaHexFirma = string.Empty;
                            string strHexFirmaPanel = string.Empty;
                            string ipFirmaPanel = Terminal.Url; ;

                            if (Terminal.cpIntegraEMV.chkCc_IsPin().Equals("01"))
                                IsChipAndPin = true;

                            if (Terminal.cpIntegraEMV.getRspVoucher().Contains("@cnn Autorizado sin Firma ") && !IsChipAndPin)
                                esQPS = true;


                            //Se detecta el dispositivo desde donde se ejecuta PcPay
                            if (Terminal.cpIntegraEMV.EsTouch())
                            {
                                //Se llama el Form para la firma
                                Terminal.cpIntegraEMV.ObtieneFirmaPanel(textoAgua.ToString());

                                //Se valida si hay error
                                //Si no hay error, se obtiene la cadena string de la firma digital
                                if (string.IsNullOrEmpty(Terminal.cpIntegraEMV.Error()))
                                {
                                    strHexFirmaPanel = Terminal.cpIntegraEMV.TextoHEXFirmaPanel();

                                    //Se guarda la firma en base de datos
                                    numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                                    if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                                    {
                                        //txtMail.Visible = true;
                                        //lblMail.Visible = true;
                                        //btnMail.Visible = true;
                                        //this.chbMailAutomatico.Visible = false;

                                    }
                                    else
                                        MessageBox.Show("No se pudo guardar la firma correctamente");
                                }
                                else
                                    MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());


                            }
                            else
                            {
                                if (Terminal.cpIntegraEMV.getRspSoportaFirmaPanel())
                                {

                                    //se pide la firma en la PinPad
                                    strHexFirmaPanel = Terminal.cpIntegraEMV.sndObtieneFirmaPanel(false, textoAgua.ToString(), Terminal.cpIntegraEMV.getRspVoucher(),
                                                                                                 IsChipAndPin, Terminal.cpIntegraEMV.chkPp_Trademark(), 1, esQPS);

                                    //Se valida si hay error
                                    //Si no hay error, se obtiene la cadena string de la firma digital
                                    if (!strHexFirmaPanel.Contains("Error"))
                                    {
                                        //Se guarda la firma en base de datos
                                        numeroOperacion = Terminal.cpIntegraEMV.getRspOperationNumber();
                                        if (Terminal.cpIntegraEMV.sndGuardaFirmaPanel(strHexFirmaPanel, ipFirmaPanel, numeroOperacion, Terminal.cpIntegraEMV.chkPp_Serial()))
                                        {
                                            //txtMail.Visible = true;
                                            //lblMail.Visible = true;
                                            //btnMail.Visible = true;
                                            //chbMailAutomatico.Visible = true;

                                        }
                                        else
                                            MessageBox.Show("No se pudo guardar la firma correctamente");
                                    }
                                    else
                                        MessageBox.Show("No se pudo obtener la firma desde el dispositivo" + Terminal.cpIntegraEMV.Error());
                                }
                                else
                                {
                                    // MessageBox.Show("El dispositivo NO soporta firma en panel");
                                }

                            }
                        }
                        else
                        {
                            string b = "se recibe un numero de autorización duplicado, revisa con contabilidad si se aplico el cobro al cliente";
                            string b1 = "No se pudo detenerminar el numero de autirizacion,revisa con contabilidad si se aplico el cobro al cliente";
                                    transSantander.response = "error";
                            LecturaNoCorrecta(b1);
                        }


                    break;

                    case "denied":
                        string a = Terminal.cpIntegraEMV.getRspDsResponse() + " NOperacion = " + Terminal.cpIntegraEMV.getRspOperationNumber() +
                        " CDResp = " + Terminal.cpIntegraEMV.getRspCdResponse() +
                        " Ref = " + Terminal.cpIntegraEMV.getTx_Reference() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();
                        LecturaNoCorrecta(a);
                        break;

                    case "error":
                        a = Terminal.cpIntegraEMV.getRspDsResponse() + " DescError = " + Terminal.cpIntegraEMV.getRspDsError() +
                        " CodError =  " + Terminal.cpIntegraEMV.getRspCdError() + "\r\n" + Terminal.cpIntegraEMV.getRspFriendlyResponse();

                        LecturaNoCorrecta(a);
                        break;

                    default:

                        a = "Ocurrio un problema de conexion" + Terminal.cpIntegraEMV.getRspDsError();
                        LecturaNoCorrecta(a);
                        break;
                }

                XML = Terminal.cpIntegraEMV.getRspXML();
                //tmrDisplay.Enabled = false;
                Terminal.cpIntegraEMV.dbgEndOperation();

                //lblMontoRetiro.Visible = false;
                //txtMontoRetiro.Text = "0";
                //txtMontoRetiro.Visible = false;

                //se limpia la transacción DCC
                Terminal.cpIntegraEMV.dbgClearDCC();
            }
            catch
            {
                Terminal.cpIntegraEMV.dbgEndOperation();
                Terminal.cpIntegraEMV.dbgCancelOperation();
            }


        }

        private bool revisarNoAutorizacion(string nOperacion, string nAutorizacion)
        {
            bool existe = false;

            int meses = 0;
            try
            {


                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "select count(*) from transaccionSantander where NOperacion='"+nOperacion+"' and NAutorizacion='"+nAutorizacion+"'";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    
                    int cont = Convert.ToInt32(dr[0].ToString());

                    if (cont > 0)
                    {
                        existe = true;
                    }
                }

                bd.Cerrar();
            }
            catch (Exception)
            {

                throw;
            }

            return existe;
        }

        private void CobroExitoso()
        {
            cobroTerminalExitoso = true;
        }
        private void imprVoucher()
        {
            if (Terminal.cpIntegraEMV.chkPp_Printer() == "1")
            {
                string voucher = Terminal.cpIntegraEMV.getRspVoucher();
                Terminal.cpIntegraEMV.dbgPrintVoucher(voucher);
            }
            else
            {
                if (VCliente != "")
                {
                    MessageBox.Show(VComercio);
                    MessageBox.Show(VCliente);
                }
                else
                {
                    MessageBox.Show(Terminal.cpIntegraEMV.getRspVoucher());
                }
            }
        }


        private async void EjecutaCobroBanda()
        {


            if (!Terminal.cpIntegraEMV.dbgGetActivateToken())
                await Terminal.cpIntegraEMV.sndVtaDirectaEMV(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, DatosSantander.CBXTYPE, transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);
            //else
            //    await Terminal.cpIntegraEMV.sndVtaDirectaEMV_Token(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, cbxType.Text, txtMerchant.Text, txtRef.Text, txtOperType.Text, descripcionMoneda, cvvAmex, _activarToken, txtIdToken.Text);
        }

        private async void EjecutaCobroBandaCashback()
        {
            bool activarCashback;

            Result<VariableConfiguracion> res = iVariableConfig.obtenerVariableSN(Sesion.usuario.idSucursal, "CASHBACK_ACTIVO");
            if (res.isSuccess())
            {
                activarCashback = Convert.ToBoolean(res.getResult().valor);
            }
            else
            {
               activarCashback=false;
            }


            if   (Terminal.cpIntegraEMV.dbgGetApplyCashBack(transSantander.merchant) && activarCashback) // (Terminal.cpIntegraEMV.dbgGetApplyCashBack("7987655")) // 
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;

            vtaRetail_Cash:

                Terminal.amountCashback = "";

                //Formulario para saber si se quiere realizar una operación de Cashback
                formCashback form1 = new formCashback();
                form1.ShowDialog();

                //Se valida si se realiza o no, una operación de Cashback
                if (Terminal.aplicaCashBack)
                {
                vtaRetail_Cash2:

                    //monto a retirar
                    formCashback2 form2 = new formCashback2();
                    form2.signo = "$";
                    form2.currency = descripcionMoneda; //txtCurrency.Text;
                    form2.ShowDialog();

                    //si se seleccionó un monto para retirar
                    if (Terminal.cashBackApplied)
                    {
                        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;

                        //pantalla de confirmación del monto
                        formCashback3 form3 = new formCashback3();
                        form3.signoMoneda = "$";
                        form3.currency = "MXN"; 
                        form3.amount = transSantander.monto.ToString();
                        form3.ShowDialog();

                        System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;


                        transSantander.NumTdc = Terminal.cpIntegraEMV.chkCc_Number();
                        transSantander.NomTdc = Terminal.cpIntegraEMV.chkCc_Name();
                        transSantander.Mes = Terminal.cpIntegraEMV.chkCc_ExpMonth();
                        transSantander.Anio = Terminal.cpIntegraEMV.chkCc_ExpYear();

                        if (Terminal.cashBackApplied)
                        {
                            RealizaOperacionCashBack();

                            if (string.IsNullOrWhiteSpace(Terminal.cpIntegraEMV.chkPp_CdError()) && !string.IsNullOrWhiteSpace(Terminal.cpIntegraEMV.chkCc_Number()))
                            {
                               // MessageBox.Show("transSantander.NumTdc:"+ transSantander.NumTdc+ "; numeroTDC:"+ numeroTDC+ "; transSantander.NomTdc:"+ transSantander.NomTdc+ "; nombreTDC:"+ nombreTDC);


                                if ((transSantander.NumTdc.Trim() == numeroTDC.Trim()) && (transSantander.NomTdc.Trim() == nombreTDC.Trim()))
                                {
                                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

                                    //await Terminal.cpIntegraEMV.sndVtaDirectaEMV(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, DatosSantander.CBXTYPE, transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);
                                    await Terminal.cpIntegraEMV.sndVtaCashback(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, "", transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);
                                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                                }
                                else
                                {
                                    Terminal.cpIntegraEMV.dbgCancelOperation();
                                    MessageBox.Show("Se está intentando realizar la operación con una tarjeta diferente.");
                                    //TxtParametros.Text = "Se está intentando realizar la operación con una tarjeta diferente.";
                                    //LecturaNoCorrecta();
                                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                                    return;
                                }
                            }

                        }
                        else
                        {
                            Terminal.aplicaCashBack = false;
                            goto vtaRetail_Cash2;
                        }

                    }
                    else
                    {
                        Terminal.aplicaCashBack = false;
                        goto vtaRetail_Cash;
                    }

                }
                else
                {
                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

                    //Aqui se cobra la venta normal, al no querer retirar dinero
                    //await Terminal.cpIntegraEMV.sndVtaDirectaEMV(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, DatosSantander.CBXTYPE, transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);
                    await Terminal.cpIntegraEMV.sndVtaDirectaEMV(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, "", transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);

                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                }
            }
            else
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

                //Aqui se cobra el flujo normal, sin cashback 
                await Terminal.cpIntegraEMV.sndVtaDirectaEMV(Terminal.User, Terminal.Pass, Terminal.UsrTrx, Terminal.Company, Terminal.Branch, Terminal.Country, "", transSantander.merchant, transSantander.referencia, DatosSantander.OPERATION_TYPE, descripcionMoneda, cvvAmex);

                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
            }



        }

        private async void RealizaOperacionCashBack()
        {

            try
            {

                decimal comision = 0;

                comision = VariablesGlobales.esEmpleado ? 1 : 8;

                Terminal.cpIntegraEMV.EndOperationEMV();
                Terminal.cpIntegraEMV.dbgClearDLL();

                Terminal.cpIntegraEMV.dbgSetUrl(Terminal.Url);

                //se oculta el popup de la moneda
                Terminal.cpIntegraEMV.dbgHidePopUp(true);
                Terminal.cpIntegraEMV.dbgSetCurrency(descripcionMoneda);
                Terminal.CostoServicio = 0;
                Terminal.CostoServicio = Convert.ToDecimal(Terminal.cpIntegraEMV.dbgGetCostServiceCashBack());

                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;

                //Terminal.cpIntegraEMV.dbgStartTxEMV(Terminal.amountTotalCashback.Replace(",", ""), true);
                await Terminal.cpIntegraEMV.dbgStartTxEMV((transSantander.monto + comision).ToString(), Terminal.amountCashback, Terminal.cpIntegraEMV.dbgGetCostServiceCashBack(), true);
                //tmrDisplay.Enabled = true;

                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;

                if (string.IsNullOrWhiteSpace(Terminal.cpIntegraEMV.chkPp_CdError()) && !string.IsNullOrWhiteSpace(Terminal.cpIntegraEMV.chkCc_Number()))
                {
                    Terminal.cpIntegraEMV.dbgHidePopUp(false);
                    nombreTDC = Terminal.cpIntegraEMV.chkCc_Name();
                    numeroTDC = Terminal.cpIntegraEMV.chkCc_Number();
                }
                else
                {
                    Terminal.cpIntegraEMV.dbgHidePopUp(false);
                    string a = " DescError = " + Terminal.cpIntegraEMV.chkPp_CdError() + " CodError =  " + Terminal.cpIntegraEMV.chkPp_DsError();
                    LecturaNoCorrecta(a);
                }
            }
            catch
            {
                LecturaNoCorrecta("No se pudo realizar la operacionCashback");
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                Terminal.cpIntegraEMV.dbgHidePopUp(false);
            }

        }




        public void setCliente(Cliente objCliente)
        {
            cli = objCliente;
        }

        private string obtenerReferenciaUnico()
        {
            string result = "";

            var randomNumber = new Random().Next(1000, 9999);





              result = Sesion.usuario.idSucursal.ToString() + Sesion.usuario.noCaja.ToString() + Sesion.usuario.idUsuario.ToString() + Convert.ToInt32(randomNumber) + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;


            //result = Sesion.usuario.idSucursal.ToString() + Sesion.usuario.noCaja.ToString() + Sesion.usuario.idUsuario.ToString() + DateTime.Now.Year + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute;

            return result;
        }

        private RespuestaEnviarClip enviarAClip(ParametrosClip parametros)
        {
            RespuestaEnviarClip respuesta = null;
            //string monto = "1";
            //string usuario = "sflores@casavargas.com.mx";
            //string referencia = "Test2";
            //string mensaje = "Prueba test2";

            string strReques = "https://api-gw.payclip.com/paymentrequest?amount=@monto&assigned_user=@usuario&reference=@referencia&message=@mensaje";

            strReques = strReques.Replace("@monto", parametros.monto.ToString()).Replace("@usuario", parametros.usuario).Replace("@referencia", parametros.referencia).Replace("@mensaje", parametros.mensaje);

            var client = new RestClient(strReques);

            var request = new RestRequest("", Method.Post);


            request.AddHeader("content-type", "application/json; charset=UTF-8");
            request.AddHeader("x-api-key", "Basic MmMwMjljNjgtMDc3MS00MjUyLWFlOTEtNzQxZTYzYmMwMTBkOjc4NDEwOTM2LTQwMjQtNDQ2My04NDRiLTEyMDk3M2QyZWRhNg==");
            request.AddHeader("Cookie", "incap_ses_1363_2822146=fh2yQjqtoE9E21Jhx1nqEjY3ZWMAAAAA+ivTuLIlJirdGQwgR3pVKA==; nlbi_2822146=2e+iCZcQQHcRMMdQl4R6bwAAAABAK11zBhPTPcXuy1lE1m99; visid_incap_2822146=/SfRBVpESDGNtGkMk/b64wUPZGMAAAAAQUIPAAAAAAAJzU7hAZ/VP0piHqBQDAkt");
            var response = client.Execute(request);


            if (response.IsSuccessStatusCode)
            {

                respuesta = JsonConvert.DeserializeObject<RespuestaEnviarClip>(response.Content);
            }

            return respuesta;

        }



        private int ValFolioACV(string folio)
        {
            int count = 0;
            try
            {
                Conexion.SqlServer bd = new Conexion.SqlServer();

                string sql = "SELECT dbo.fnContUsoValeACV('" + folio + "');";

                bd.Conectar();

                SqlDataReader dr = bd.consulta_sql(sql);

                while (dr.Read())
                {
                    count = Convert.ToInt32(dr[0].ToString());
                }

                bd.Cerrar();

                return count;
            }
            catch (Exception)
            {
                MessageBox.Show("No se valido el folio del vale", "Error De Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return count;
            }
        }

        private bool sePuedeDarCambio()
        {
            decimal cambioDisponible = 0;
            decimal importeActual = Convert.ToDecimal(tbImporte.Text);
            foreach (FormaPagoPuntoVenta p in lsFPV)
            {
                if (p.formaPago.daCambio)
                {
                    cambioDisponible += p.cantidad;
                }
            }
            FormaDePago pagoActual = ((FormaDePago)cmbTipoDePago.SelectedItem);
            if (pagoActual.daCambio)
            {
                cambioDisponible += importeActual;
            }
            if ((cambioDisponible + (porPagar - importeActual)) < 0)
                return false;
            else
                return true;
        }
        private bool existeEnLista()
        {
            for (int x = 0; lsFPV.Count > x; x++)
            {
                if (lsFPV[x].formaPago.id.Equals(cmbTipoDePago.SelectedValue))
                {
                    return true;
                }
            }
            return false;
        }
        //private void actualizarLista()
        //{
        //    for (int x = 0; lsFPV.Count > x; x++)
        //    {
        //        if (lsFPV[x].idFormadePago.Equals(cmbTipoDePago.SelectedValue))
        //        {
        //            FormaPagoPuntoVenta fppv = new FormaPagoPuntoVenta((int)cmbTipoDePago.SelectedValue, tbReferencia.Text, Convert.ToDecimal(tbImporte.Text));
        //            lsFPV.RemoveAt(x);
        //            lsFPV.Add(fppv);
        //            DGVFormaDePago.Rows.RemoveAt(x);
        //            DGVFormaDePago.Rows.Add(cmbTipoDePago.SelectedValue, cmbTipoDePago.Text, Convert.ToDecimal(tbImporte.Text));

        //        }

        //    }
        //}

        private void crearEncabezadoTabla()
        {
            DGVFormaDePago.Columns.Add("idtipoPago", "TIPO PAGO");
            DGVFormaDePago.Columns.Add("tipoPago", "TIPO PAGO");
            DGVFormaDePago.Columns.Add("importe", " IMPORTE");

            DGVFormaDePago.Columns["idtipoPago"].Visible = false;
        }
        public void eliminarDelGrid(int index)
        {
            if (DGVFormaDePago != null)
            {
                EsquemaModulos mod;
                if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
                {
                    mod = EsquemaModulos.pvSuper;
                }
                else
                {
                    mod = EsquemaModulos.pvMayoreo;
                }
                ControlAutorizacionesIU control = new ControlAutorizacionesIU(mod, EsquemaPermisos.eliminar_forma_pago, "Cancelar Pago");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
                control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(verificarPermisoFormaPago);
                control.verificaAutorizacion();

                if (permisoEliminarFormaPago)
                {
                    decimal importe = lsFPV[index].cantidad;
                    int idTrans = lsFPV[index].idTransaccion;
                    bool esTarjeta = lsFPV[index].formaPago.esTarjeta;

                    lsFPV.RemoveAt(index);
                    DGVFormaDePago.Rows.RemoveAt(index);
                    if (esTarjeta)
                    {
                        List<ListaIDs> ids = new List<ListaIDs>();
                        ids.Add(new ListaIDs(idTrans));
                        imprimirVale(importe, ids, true);
                    }
                    try
                    {
                        pagado = pagado - importe;
                        completarImporte = true;
                        cambioEnComisiones(obtenerTotalComision(), pagado, false);
                    }
                    catch (Exception)
                    {

                    }
                    actualizarMontos(aPagar, false);
                    cambiarDeFormasDePago();
                }
            }
        }
        public void eliminarTodasFormasPago()
        {
            EsquemaModulos mod;
            if (tipoVenta.Equals(EsquemaTipoVenta.VentaSuper))
            {
                mod = EsquemaModulos.pvSuper;
            }
            else
            {
                mod = EsquemaModulos.pvMayoreo;
            }
            ControlAutorizacionesIU control = new ControlAutorizacionesIU(mod, EsquemaPermisos.eliminar_forma_pago, "Cancelar Pago");//Instanciar objeto con el Modulo y Permiso requerido y el titulo de la pantalla de autorizacion en caso de que sea necesaria
            control.autorizacionBuscada += new ControlAutorizacionesIU.delegadoAutorizacion(verificarPermisoFormaPago);
            control.verificaAutorizacion();

            if (permisoEliminarFormaPago)
            {
                List<ListaIDs> lista = obtenerIDsTransacciones();
                decimal importe = obtenerImporteValeDev();
                lsFPV.Clear();
                DGVFormaDePago.Rows.Clear();
                imprimirVale(importe, lista, true);
                try
                {
                    completarImporte = true;
                    pagado = 0;
                    cambioEnComisiones(obtenerTotalComision(), pagado, false);
                }
                catch (Exception)
                {

                }
                actualizarMontos(aPagar, false);
                cambiarDeFormasDePago();
            }
        }

        private decimal obtenerImporteValeDev()
        {
            decimal importe = 0;
            foreach (FormaPagoPuntoVenta fp in lsFPV)
            {
                if (fp.formaPago.esTarjeta)
                    importe += fp.cantidad;
            }
            return importe;
        }

        private void cambiarDeFormasDePago()
        {
            if (lsFPV.Count == 0)
            {
                hacerSwitch();
            }
        }

        private void tbKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bool valido = true;
                if (((FormaDePago)cmbTipoDePago.SelectedItem).descripcion == "VALE EFECTIVO")
                {
                    valido = validarValeMorralla();
                }

                //if (((FormaDePago)cmbTipoDePago.SelectedItem).descripcion == "EFECTIVO")
                //{

                //    decimal imp = 0;
                //    if (Decimal.TryParse(tbImporte.Text, out imp))
                //    {
                //        if (imp > Convert.ToDecimal(99999.00))
                //        {
                //            valido = false;

                //            MessageBox.Show("No puede Pagar Más de $99999.00 en efectivo");
                //        }

                //    }

                //}

                if (vPV.validarAgregarPago(((FormaDePago)cmbTipoDePago.SelectedItem).referencia) && valido)
                {
                    
                    
                    if (!cobrando)
                    {
                        agregarAlGridAsync();
                    }
                }
                if(agregoPago)
                {
                    e.Handled = true;
                    cmbTipoDePago.Focus();
                }
            }

        }

        private bool validarValeMorralla()
        {
            bool valido = false;
            if (((FormaDePago)cmbTipoDePago.SelectedItem).descripcion == "VALE EFECTIVO")
            {

                RNValeDevolucion.respuestaValidarValeDev resValidarVale = RNValeDevolucion.respuestaValidarValeDev.MONTO_INSUFICIENTE;
                Result<ValeDevolucion> res = iValeDev.consultaPorFolioEfectivo(tbReferencia.Text);
                if (res.isSuccess())
                {
                    ValeDevolucion vale = res.getResult();
                    idValeEfectivo = vale.idValeDevolucion;
                    resValidarVale = RNValeDevolucion.respuestaValidarValeDev.VALIDO;
                    foreach (FormaPagoPuntoVenta fp in lsFPV)
                    {
                        if (fp.formaPago.descripcion.Equals("VALE EFECTIVO"))
                        {
                            if (fp.referencia.ToUpper().Equals(tbReferencia.Text.ToUpper()))
                            {
                                resValidarVale = RNValeDevolucion.respuestaValidarValeDev.YA_AGREGADO;
                                break;
                            }
                        }
                    }
                    if (resValidarVale.Equals(RNValeDevolucion.respuestaValidarValeDev.VALIDO))
                    {
                        //Result<bool> resVD = iValeDev.actualizarAplicar(tbReferencia.Text, true);
                        //if (!resVD.isSuccess())
                        //    resValidarVale = RNValeDevolucion.respuestaValidarValeDev.ERROR;
                        tbImporte.Text = vale.monto.ToString();
                        valido = true;
                    }
                    else if (resValidarVale.Equals(RNValeDevolucion.respuestaValidarValeDev.YA_AGREGADO))
                    {
                        tbImporte.Text = 0.ToString();
                        MessageBox.Show("Este ticket ya fue agregado");
                        valido = false;
                    }
                }
                else
                {
                    tbImporte.Text = 0.ToString();
                    MessageBox.Show("No se encontro información de este vale");
                    valido = false;
                }
            }
            return valido;
        }

        private void cmbTipoDePagoSelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            try {
                cambioEnComisiones(0, pagado, false);
            }catch(Exception ex){
            }
            */

            FormaDePago fp = (FormaDePago)cmbTipoDePago.SelectedItem;
            visibilidadTbReferencia(fp.referencia);
            if (fp.esTarjeta && !fp.enlaceBanco)
            {
                lblReferencia.Text = "No. Autorizacón";
            }
            else
            {
                lblReferencia.Text = "Referencia";
            }
            try
            {
                completarImporte = true;
                cambioEnComisiones(obtenerTotalComision(), pagado, false);
            }
            catch (Exception ex)
            {

            }

            if (fp.esTarjeta && fp.descripcion.Contains("CLIP"))
            {
                visibilidadTbReferenciaTerminal();
            }
            if (fp.esTarjeta && (fp.descripcion.Equals("SANTANDER") || fp.descripcion.Equals("BANAMEX")))
            {
                visibilidadTbReferenciaTerminal();
            }

            if (fp.descripcion == "VALE EFECTIVO")
            {
                tbImporte.Text = "";
                tbImporte.Enabled = false;
            }
            else
            {
                tbImporte.Enabled = true;
            }

        }
        public void calcuarImporte()
        {
            FormaDePago fp = (FormaDePago)cmbTipoDePago.SelectedItem;
            if (fp != null)
            {
                visibilidadTbReferencia(fp.referencia);
                if (fp.esTarjeta && !fp.enlaceBanco)
                {
                    lblReferencia.Text = "No. Autorizacón";
                }
                else
                {
                    lblReferencia.Text = "Referencia";
                }
                try
                {
                    completarImporte = true;
                    cambioEnComisiones(obtenerTotalComision(), pagado, false);
                }
                catch (Exception)
                {

                }
            }
        }

        public void actualizarPuntos(decimal saldo, int idcCRM)
        {
            saldo = 0m;
            Ejecuta("UPDATE clientesCRM SET saldo = "+saldo+" WHERE idClienteCRM = "+idcCRM+"");
        }

        private bool activoMonedero()
        {
            bool res = false;
            SqlDataReader tb = Tabla("SELECT valor FROM variable_config WHERE nombre = 'MONEDERO'");
            if (tb.Read())
            {
                res = Convert.ToBoolean(tb.GetValue(0));
            }
            return res;
        }

        public decimal consultarSaldo(int idcCRM)
        {
            Conexion.SqlServer bd = new Conexion.SqlServer();
            decimal saldo = 0m;
            try
            {
                SqlDataReader tb = Tabla("SELECT saldo FROM clientesCRM WHERE idClienteCRM = " + idcCRM + "");
                if (tb.Read())
                {
                    saldo = tb.GetDecimal(0);
                }
            }
            catch (Exception ex)
            {
                saldo = -1m;
                MessageBox.Show(ex.Message);
            }
            
            return saldo;
            
        }

        public void Ejecuta(string Consulta, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);
            Comando.CommandTimeout = TO;
            Comando.ExecuteNonQuery();
            Conecta.Close();
        }

        public SqlDataReader Tabla(string Consulta, bool Leer = false, bool Suc = false, Int32 TO = 0)
        {
            SqlConnection Conecta = new SqlConnection(Core.Auxiliares.CadenaConexionBD.obtenerCadenaConexion());
            Conecta.Open();
            SqlCommand Comando = new SqlCommand(Consulta, Conecta);

            Comando.CommandTimeout = TO;
            if (Leer)
            {
                SqlDataReader Regis = Comando.ExecuteReader(CommandBehavior.CloseConnection);
                Regis.Read();
                return Regis;
            }
            else
            {
                return Comando.ExecuteReader(CommandBehavior.CloseConnection);
            }
        }

        //Ni idea porque tendría que venir de prorateo
        public void actualizarMontos(decimal _aPagar, bool vieneDeProrrateo)
        {
            //Del total a pagar con todo y ajustes salva 2 decimales
            aPagar = Herramientas.formatoDecimal(_aPagar);
            //Varaible donde coloca lo que ya se pago por si se llega a utilizar más de una forma de pago
            pagado = 0;
            foreach (FormaPagoPuntoVenta p in lsFPV)
            {
                if(p.nombreFormaPago!="Cashback")
                pagado += p.cantidad;
            }
            porPagar = aPagar - pagado;
            if (!vieneDeProrrateo) totalSinComisionActual = porPagar;
            
            totales.cambio = porPagar;
            totales.pagado = pagado;

            lblAPagar.Text = "$ " + aPagar.ToString("0.00");
            lblPagado.Text = "$ " + pagado.ToString("0.00");

            if (porPagar >= 0)
            {
                lblPorPagarTexto.Text = "POR PAGAR";
                lblPorPagarMonto.Text = "$ " + porPagar.ToString("0.00");
                //Se me hace raro que comparen aPagar creo que es un hecho que siempre es mayor a 0
                if (porPagar == 0 && aPagar > 0)
                {
                    if (!vieneDeProrrateo)
                    {
                        ventaPagada();
                        agregoPago = false;
                    }
                }
                if (completarImporte)
                {
                    cambioPorSistema = true;
                    tbImporte.Text = porPagar.ToString("0.00");
                }

            }
            else
            {
                if (aPagar > 0)
                {
                    lblPorPagarTexto.Text = "CAMBIO";
                    lblPorPagarMonto.Text = "$ " + (porPagar * -1).ToString("0.00");
                    if (!vieneDeProrrateo)
                    {
                        ventaPagada();
                        agregoPago = false;
                    }
                }
            }


            if (esCredito)
            {
                if (agregoPago)
                {
                    ventaPagada();
                    agregoPago = false;
                }
            }


            

        }
        public void limpiarCampos()
        {
            tbImporte.Text = "";
            tbReferencia.Text = "";
            cmbTipoDePago.SelectedValue = 1;
            cmbTipoDePago.Focus();
        }
        private void visibilidadTbReferencia(bool visible)
        {
            if (visible)
            {
                tbReferencia.Visible = true;
                lblReferencia.Visible = true;
                tbReferencia.Enabled = true;
                DGVFormaDePago.Location = new System.Drawing.Point(13, 111);
                DGVFormaDePago.Size = new System.Drawing.Size(365, 106);
            }
            else
            {
                tbReferencia.Visible = false;
                lblReferencia.Visible = false;
                tbReferencia.Enabled = false;
                DGVFormaDePago.Location = new System.Drawing.Point(13, 70);
                DGVFormaDePago.Size = new System.Drawing.Size(365, 147);
            }
        }
        private void bancoSeleccionado(int _idBanco)
        {
            idBanco = _idBanco;
        }

        private void transaccionConsultada(Item _transaccion)
        {
            transaccionClip = _transaccion;
        }
        public List<Core.Modelos.MovimientoCaja> obtenerListaMovimientosCaja()
        {
            Core.Modelos.MovimientoCaja m;
            List<Core.Modelos.MovimientoCaja> lista = new List<Core.Modelos.MovimientoCaja>();
            foreach (FormaPagoPuntoVenta p in lsFPV)
            {

                //if (p.nombreFormaPago != "Cashback")
                //{
                    m = new Core.Modelos.MovimientoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, p.formaPago.id, 3, 7, p.cantidad, false, "folio", Sesion.usuario.idUsuario, Sesion.usuario.idUsuario, 0, "", p.referencia, p.idBanco, p.idValeDevolucion, p.formaPago.descripcion, p.idTransaccion, p.formaPago.esTarjeta, p.formaPago.abreCajon, p.comision);
                    lista.Add(m);
                //}
                //else
                //{
                //    m = new Core.Modelos.MovimientoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, 1, 4, 49, p.cantidad, false, "folio", Sesion.usuario.idUsuario, Sesion.usuario.idUsuario, 0, "", "Cashback", 0, 0, "Cashback", 0, false, false, p.comision);
                //    lista.Add(m);
                //}
            }
            if (porPagar < 0)
            {
                m = new Core.Modelos.MovimientoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, 1, 4, 10, porPagar, false, "folio", Sesion.usuario.idUsuario, Sesion.usuario.idUsuario, 0, "", "Cambio", 0, 0, "Cambio", 0, false, false, 0);
                lista.Add(m);
            }
            if (VariablesGlobales.cobroCashback)
            {
                m = new Core.Modelos.MovimientoCaja(Sesion.usuario.idSucursal, Sesion.usuario.idCaja, 1, 4, 49, Convert.ToDecimal(VariablesGlobales.montoCashback)*-1, false, "folio", Sesion.usuario.idUsuario, Sesion.usuario.idUsuario, 0, "", "Cashback", 0, 0, "Cashback", 0, false, false, VariablesGlobales.costoServicio);
                lista.Add(m);
            }

            return lista;
        }
        public void limpiarPagoPV()
        {
            tbImporte.Text = "";
            tbReferencia.Text = "";
            lblAPagar.Text = "00";
            lblPagado.Text = "00";
            lblPorPagarMonto.Text = "00";
            //cmbTipoDePago.SelectedIndex = 0;
            cmbTipoDePago.SelectedValue = 1;
            aPagar = 0;
            pagado = 0;
            porPagar = 0;
            idBanco = 0;
            lsFPV.Clear();
            DGVFormaDePago.Rows.Clear();
        }
        /// <summary>
        /// Cuenta el número de elementos en la lista de pagos y lo regresa como entero
        /// </summary>
        public int obtenerCantidadElementosEnListaPagos()
        {
            return lsFPV.Count;
        }
        public List<ListaIDs> obtenerIDsTransacciones()
        {
            if (iEnlaceBanco == null)
            {
                return lstIDsTPV;
            }
            else
            {
                List<ListaIDs> lista = new List<ListaIDs>();
                ListaIDs id;
                foreach (FormaPagoPuntoVenta p in lsFPV)
                {
                    if (p.formaPago.esTarjeta)
                    {
                        id = new ListaIDs(p.idTransaccion);
                        lista.Add(id);
                    }
                }
                /*List<ListaIDs> lista = iEnlaceBanco.obtenerIDsTransacciones();
                lista.AddRange(lstIDsTPV);
                lista.Sort((a,b) => (a.id.CompareTo(b.id)));
                */
                lista.Sort((a, b) => (a.id.CompareTo(b.id)));
                return lista;
            }

        }
        public void limpiarIDsTransacciones()
        {
            if (iEnlaceBanco != null)
            {
                iEnlaceBanco.limpiarIDsTransacciones();
            }
            lstIDsTPV.Clear();
        }

        public decimal obtenerTotalComision()
        {
            decimal comision = 0;
            decimal importeActual = 0;

            foreach (FormaPagoPuntoVenta p in lsFPV)
            {
                comision += p.comision;
            }
            FormaDePago pagoActual = ((FormaDePago)cmbTipoDePago.SelectedItem);
            Decimal.TryParse(tbImporte.Text, out importeActual);
            if (tbImporte.Text == "")
            {
                comision += totalSinComisionActual * (pagoActual.porcentajeCargo / 100);
            }
            else
            {
                if (totalSinComisionActual <= importeActual)
                {
                    comision += totalSinComisionActual * (pagoActual.porcentajeCargo / 100);
                }
                else
                {
                    comision += (importeActual - comision) * (pagoActual.porcentajeCargo / 100);
                }
            }
            return Math.Truncate(comision * 100) / 100;
        }

        private void importeTextChanged(object sender, EventArgs e)
        {
            completarImporte = false;
            if (!Validador.esNumerico(tbImporte.Text))
            {
                er.SetError(tbImporte, Errores.NO_NUMERICO);
            }
            else
            {
                er.SetError(tbImporte, "");
            }
            if (!cambioPorSistema)
            {
                cambioEnComisiones(obtenerTotalComision(), pagado, false);
            }
            else
            {
                cambioPorSistema = false;
            }
        }

        private void verificarPermisoFormaPago(bool permiso)
        {
            permisoEliminarFormaPago = permiso;
        }

        public void establecerTipoVenta(EsquemaTipoVenta _tipoVenta)
        {
            this.tipoVenta = _tipoVenta;
        }

        public void establecerAnticipo(bool _esAnticipo)
        {
            this.esAnticipo = _esAnticipo;
        }

        public void establecerCredito(bool _esCredito)
        {
            this.esCredito = _esCredito;
        }

        public void establecerMontoCredito(decimal _monto)
        {
            this.totalDeuda = _monto;
            aPagar = this.totalDeuda;
        }

        private void visibilidadTbReferenciaTerminal()
        {

            tbReferencia.Visible = false;
            lblReferencia.Visible = true;
            tbReferencia.Enabled = false;
            DGVFormaDePago.Location = new System.Drawing.Point(13, 111);
            DGVFormaDePago.Size = new System.Drawing.Size(365, 106);

        }

        private RespuestaTransferencia enviarReferenciaBanco(string sReferencia,decimal dMonto)
        {

            //string strReques = "https://abarrotescasavargas.mx/authorizations/backend/validatetrans.php?code=@code&type=transferencias&monto=@monto&sucursal=@sucursal";
            string strReques = "https://abarrotescasavargas.mx/authorizations/backend/validatetrans.php?code=@code&type=transferencias&monto=@monto&sucursal=@sucursal";
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

            strReques = strReques.Replace("@code", sReferencia).Replace("@monto", dMonto.ToString()).Replace("@sucursal", cveSucursal);

            var client = new RestClient(strReques);


            //var client = new RestClient("");
            //client = -1;
            var request = new RestRequest("", Method.Post);
            //var request = new RestRequest(Method.Post);
            request.AddHeader("user", "ACVprogrammer");
            request.AddHeader("pass", "V=.a{Xf}e0CR");

            var response = client.Execute(request);

            RespuestaTransferencia cr = null;


            if (response.IsSuccessStatusCode)
            {

                cr = JsonConvert.DeserializeObject<RespuestaTransferencia>(response.Content);
            }

            return cr;
            

            //RespuestaTransferencia cr = new RespuestaTransferencia(true, 1, "");
            //return cr;

            //IRestResponse response = client.Execute(request);

            /*
            string cveSucursal = Sesion.usuario.cveSucursal.Length == 1 ? "0" + Sesion.usuario.cveSucursal : Sesion.usuario.cveSucursal;

            //DateTime fecha = Convert.ToDateTime(fechaTicket);

            //string region = "Oriente";
            //int saldo = iNoIntentos > 0 ? 0 : 1;

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //string pass = "V=.a{Xf}e0CR";
            //string type = "gasto";
            string codigo = "code=" + sReferancia + "&type=transferencias" + "&monto=" + dMonto + "&sucursal=" + cveSucursal;
            byte[] postBytes = Encoding.ASCII.GetBytes(codigo);

            //HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/api/proyects/anniversary.php");
            //webRequest.Method = "POST";
            //webRequest.ContentType = "application/x-www-form-urlencoded";
            //webRequest.ContentLength = postBytes.Length;
            //Stream requestStream = webRequest.GetRequestStream();



            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://abarrotescasavargas.mx/authorizations/backend/validatetrans.php");
            webRequest.Headers.Add("user", "ACVprogrammer");
            webRequest.Headers.Add("pass", "V=.a{Xf}e0CR");
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = postBytes.Length;
            Stream requestStream = webRequest.GetRequestStream();

            requestStream.Write(postBytes, 0, postBytes.Length);
            requestStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseDataStream = webResponse.GetResponseStream();
            StreamReader readerResponseDataStream = new StreamReader(responseDataStream);
            DataContractJsonSerializer js = new DataContractJsonSerializer(typeof(RespuestaTransferencia));
            RespuestaTransferencia cr = (RespuestaTransferencia)js.ReadObject(responseDataStream);

            readerResponseDataStream.Close();
            webResponse.Close();

            return cr;

            */
        }


    }

    internal class ParametrosClip
    {
        public decimal monto { get; set; }
        public string usuario { get; set; }
        public string referencia { get; set; }

        public string mensaje { get; set; }
        public ParametrosClip(decimal _monto, string _usuario, string _referencia, string _mensaje)
        {
            this.monto = _monto;
            this.usuario = _usuario;
            this.referencia = _referencia;
            this.mensaje = _mensaje;

        }
    }



    public class DatosVale
    {
        public string referencia { get; set; }
        public decimal monto { get; set; }
        public bool usado { get; set; }
    }

    enum TipoTrama
    {
        VENTA,
        CANCELACION,
        IMPRESION
    }
}
