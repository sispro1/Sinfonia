using Core.Auxiliares;
using Core.Interfaces.MovimientoAlmacen;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Core.Modelos;
using Core.Interfaces.Repositorio;

namespace WindowsForms.MovimientosAlmacen
{
    public class ControladorEncabezado
    {
        int idCliente = 0;
        public string mensajeError = "";
        public delegate void delegateInt(int id);
        public event delegateInt cambioAlmacen;
        public MovimientoAlmacenEncabezado mae;
        ValidadorEncabezado validador;
        ControladorVistaEncabezado ctlVistaEncabezado;
        List<int> lstOrigenes = new List<int>();
        List<Control> lstControles = new List<Control>();
        IMovimientoAlmacenEncabezado iMAE;
        IOrdenCompraABC iOC;
        IPretransferenciaABC iPretransferencia;
        EsquemaMovimientosAlmacen movimiento;
        EsquemaSelectorOrigen origen;
        IProveedorRepositorio iProveedor;
        
        public bool construirVista(IMovimientoAlmacenEncabezado _iMAE, IOrdenCompraABC _iOC, IPretransferenciaABC _iPretransferencia, EsquemaMovimientosAlmacen _movimiento, EsquemaSelectorOrigen _origen, List<int> _lstOrigenes, List<Control> _lstControles, int _anchoGpInfoGeneral, ErrorProvider _proveedorErrores, IProveedorRepositorio _iProveedor, int numArticulos,bool esPremovimiento)
        {
            try
            {
                iMAE              = _iMAE;
                iOC               = _iOC;
                iPretransferencia = _iPretransferencia;
                movimiento        = _movimiento;
                origen            = _origen;
                lstOrigenes       = _lstOrigenes;
                lstControles      = _lstControles;
                iProveedor        = _iProveedor;
                validador          = new ValidadorEncabezado(lstControles, _proveedorErrores, _origen);

                ConfiguradorIUEncabezado.obtenerElementosVista(movimiento, lstControles);
                AcomodadorIUEncabezado.acomodarElementos(lstControles, movimiento, _anchoGpInfoGeneral);

                ctlVistaEncabezado = new ControladorVistaEncabezado(lstControles, _proveedorErrores, movimiento, origen);

                ctlVistaEncabezado.pintarControles();
                ctlVistaEncabezado.configurarCamposPorOrigen();

                ctlVistaEncabezado.cambioAlmacenSeleccionado += ctlVistaEncabezado_cambioAlmacenSeleccionado;

                if (origen != EsquemaSelectorOrigen.Libre)
                {
                    if (lstOrigenes.Count > 0)
                    {

                        if (esPremovimiento)
                        {
                            mae = obtenerDatosPre(movimiento, origen, lstOrigenes);
                        }
                        else {
                            mae = obtenerDatos(movimiento, origen, lstOrigenes);
                        }
                        

                        if (mae != null)
                        {
                            mae = agregarDatosSesion(mae);
                            ctlVistaEncabezado.llenarControles(mae);

                            //Result<MovimientoAlmacenEncabezado> res = iMAE.

                            if ((int)movimiento == 1)
                            {
                                iMAE.ActulizarCTONuevo(lstOrigenes[0]);
                            }
                            else if ((int)movimiento == 2)
                            {
                                iMAE.ActulizarCTONuevoTransfer(lstOrigenes[0]);
                            }

                        }
                        else
                        {
                            mensajeError += Errores.SIN_CONSULTA_CATALOGO.Replace(":catalogo", "Movimiento");
                            return false;
                        }
                    }
                }
                else
                {
                    mae = new MovimientoAlmacenEncabezado(movimiento.ToString(), DateTime.Now, Sesion.usuario.nombreUsuario, Sesion.usuario.caja);
                    ctlVistaEncabezado.llenarControles(mae);
                }

                if (numArticulos > 0 && !(origen.Equals(EsquemaSelectorOrigen.Origenes) || origen.Equals(EsquemaSelectorOrigen.Archivo)))
                {
                    foreach (Control control in lstControles)
                    {
                        if (control.Name.Equals("cmbAlmacen") || control.Name.Equals("cmbAlmacenOrigen"))
                        {
                            control.Enabled = false;
                        }
                    }
                }

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en construir vista", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
        }

        

        void ctlVistaEncabezado_cambioAlmacenSeleccionado(int idAlmacen)
        {
            try
            {
                cambioAlmacen(idAlmacen);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en cambio de almacén seleccionado", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Agrega nombre de la caja y usuario al MovimientoAlmacenEncabezado
        /// </summary>
        /// <param name="mae"></param>
        /// <returns></returns>
        private MovimientoAlmacenEncabezado agregarDatosSesion(MovimientoAlmacenEncabezado mae)
        {
            try
            {
                //return new MovimientoAlmacenEncabezado(movimiento.ToString(), "FOLIO", mae.fechaRegistro, Sesion.usuario.nombreUsuario, mae.referencia, Sesion.usuario.caja, mae.idSucursalOrigen);
                return new MovimientoAlmacenEncabezado(mae.idMovimiento, movimiento.ToString(), mae.idMovimientoAlmacenTipo, mae.idSucursal, mae.idAlmacen, mae.idCaja, Sesion.usuario.caja, mae.folio, mae.observaciones,
                mae.subtotal, mae.descuento, mae.totalNeto, mae.fechaRegistro, mae.idUsuarioLogueado, Sesion.usuario.nombreUsuario, mae.idUsuarioAutorizo, mae.idFacturacion, mae.referencia, mae.codigoAutorizacion, mae.folioFiscal,
                mae.idSucursalOrigen, mae.idSucursalDestino, mae.idAlmacenOrigen, mae.idProveedor, mae.nombreProveedor, mae.claveProveedor, mae.idCliente, mae.nombreCliente, mae.idConsolidacion, mae.fechaCancelado, mae.devuelto,mae.movAlmCat);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en agregar datos de sesión", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        /// <summary>
        /// Obtiene los datos de encabezado o detalle dependiendo del tipo de movimiento y del selector de origen
        /// </summary>
        /// <param name="movimiento"></param>
        /// <param name="origen"></param>
        /// <param name="lstOrdenes"></param>
        /// <returns></returns>
        private MovimientoAlmacenEncabezado obtenerDatos(EsquemaMovimientosAlmacen movimiento, EsquemaSelectorOrigen origen, List<int> lstOrdenes)
        {
            try
            {
                if (lstOrdenes.Count > 0)
                {
                    if (origen.Equals(EsquemaSelectorOrigen.Consulta))
                    {
                        Result<MovimientoAlmacenEncabezado> res = iMAE.ActulizarCostosCompra(lstOrdenes[0]);

                        if (res.isSuccess())
                        {
                            return res.getResult();
                        }

                        else
                        {
                            return null;
                        }
                    }
                    else
                    {
                        if (movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                        {
                            Result<MovimientoAlmacenEncabezado> res = iOC.consultarPorListaId(lstOrdenes);

                            if (res.isSuccess())
                            {
                                return res.getResult();
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else if (movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                        {
                            Result<MovimientoAlmacenEncabezado> res = iPretransferencia.consultarPorListaId(lstOrdenes);

                            if (res.isSuccess())
                            {
                                return res.getResult();
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else
                        {
                            Result<MovimientoAlmacenEncabezado> res = iMAE.ActulizarCostosCompra(lstOrdenes[0]);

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
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener datos", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        private MovimientoAlmacenEncabezado obtenerDatosPre(EsquemaMovimientosAlmacen movimiento, EsquemaSelectorOrigen origen, List<int> lstOrdenes)
        {
            try
            {
                if (lstOrdenes.Count > 0)
                {
                    if (origen.Equals(EsquemaSelectorOrigen.Consulta))
                    {
                        Result<MovimientoAlmacenEncabezado> res = iMAE.consultarInformacionPorIdMovimientoPre(lstOrdenes[0]);

                        if (res.isSuccess())
                        {
                            return res.getResult();
                        }

                        else
                        {
                            return null;
                        }
                    }
                    else
                    {
                        if (movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                        {
                            Result<MovimientoAlmacenEncabezado> res = iOC.consultarPorListaId(lstOrdenes);

                            if (res.isSuccess())
                            {
                                return res.getResult();
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else if (movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                        {
                            Result<MovimientoAlmacenEncabezado> res = iPretransferencia.consultarPorListaId(lstOrdenes);

                            if (res.isSuccess())
                            {
                                return res.getResult();
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else
                        {
                            Result<MovimientoAlmacenEncabezado> res = iMAE.ActulizarCostosCompra(lstOrdenes[0]);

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
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener datos", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        public MovimientoAlmacenEncabezado obtenerModeloMovimientoAlmacenEncabezado(EsquemaMovimientosAlmacen movimiento, int idProveedor, int idCliente, MovimientoAlmacenTotales mat, int idMovimientoAlmacen)
        {
            try
            {
                return construirModeloMovimientoAlmacenEncabezado(movimiento, idProveedor, idCliente, mat, idMovimientoAlmacen);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener movimiento almacén encabezado", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        public string validarCampos(bool soloProveedor, int premovimiento)
        {
            try
            {
                return validador.camposValidos(soloProveedor, idCliente, premovimiento);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en validar campos", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        public void limpiar()
        {
            try
            {
                ctlVistaEncabezado.limpiarControles();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en limpiar", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void habilitarProveedor()
        {
            try
            {
                ctlVistaEncabezado.habilitarProveedor();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en habilitar proveedor", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void inhabilitarProveedor()
        {
            try
            {
                ctlVistaEncabezado.inhabilitarProveedor();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en inhabilitar proveedor", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MovimientoAlmacenEncabezado construirModeloMovimientoAlmacenEncabezado(EsquemaMovimientosAlmacen movimiento, int _idProveedor, int _idCliente, MovimientoAlmacenTotales _mat, int idMovimientoAlmacen)
        {
            try
            {
                int idMovimientoAlmacenTipo = Convert.ToInt32(movimiento);
                int idSucursal              = Sesion.usuario.idSucursal;
                int idAlmacen               = 0;
                int idCaja                  = Sesion.usuario.idCaja;
                string folio                = "";
                string observaciones        = "";
                decimal subtotal            = _mat.subtotal;
                decimal descuento           = _mat.descuento;
                decimal totalNeto           = _mat.total;
                int idUsuarioLogueado       = Sesion.usuario.idUsuario;
                int idUsuarioAutorizo       = 1;
                string idReferencia         = lstOrigenes.Count > 0 ? lstOrigenes[0].ToString() : "";

                int idMovCatTipo=0;

                if (idMovimientoAlmacen != 0)
                {
                    idReferencia = idMovimientoAlmacen.ToString();
                }

                string referencia         = "";
                string codigoAutorizacion = "";
                string folioFiscal        = "";
                int idSucursalOrigen      = 0;
                int idSucursalDestino     = 0;
                int idAlmacenOrigen       = 0;
                int idProveedor           = _idProveedor;
                int idCliente             = _idCliente;
                decimal totalIVA          = _mat.iva;
                decimal totalIEPS         = _mat.ieps;

                foreach (Control control in lstControles)
                {
                    switch (control.Name)
                    {
                        case "tbReferencia":
                            referencia = control.Text;
                            break;

                        case "tbFolioFiscal":
                            folioFiscal = control.Text;
                            break;

                        case "cmbAlmacen":
                            idAlmacen = (int)((ComboBox)control).SelectedValue;
                            break;

                        case "tbObservaciones":
                            observaciones = control.Text;
                            break;

                        case "tbCodigoAutorizacion":
                            codigoAutorizacion = control.Text;
                            break;

                        case "cmbSucursalOrigen":
                            idSucursalOrigen = (int)((ComboBox)control).SelectedValue;
                            break;

                        case "cmbAlmacenOrigen":
                            idAlmacen = (int)((ComboBox)control).SelectedValue;
                            break;

                        case "cmbAlmacenDestino":
                            idAlmacenOrigen = (int)((ComboBox)control).SelectedValue;
                            break;

                        case "cmbSucursalDestino":
                            idSucursalDestino = (int)((ComboBox)control).SelectedValue;
                            break;

                        case "cmbTipo":
                            if (control.Visible)
                                idMovCatTipo = (int)((ComboBox)control).SelectedValue;
                            else
                                idMovCatTipo = 0;
                            break;

                        default:
                            break;
                    }
                }

                if (movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada))
                {
                    idSucursalDestino = Sesion.usuario.idSucursal;
                }
                    
                if (movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaSucursalSalida))
                {
                    idSucursalOrigen = Sesion.usuario.idSucursal;
                }

                return new MovimientoAlmacenEncabezado(idMovimientoAlmacenTipo, movimiento.ToString(), idSucursal,
                    idAlmacen, idCaja, folio, observaciones, subtotal, descuento, totalNeto, idUsuarioLogueado,
                    idUsuarioAutorizo, idReferencia, referencia, codigoAutorizacion, folioFiscal, idSucursalOrigen,
                    idSucursalDestino, idAlmacenOrigen, idProveedor, idCliente, totalIVA, totalIEPS,idMovCatTipo);
            }
            catch (Exception)
            {
                MessageBox.Show("Error construir modelo movimiento almacen encabezado", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return null;
            }
        }

        public void establecerIdCliente(int idCliente)
        {
            try
            {
                this.idCliente = idCliente;
            }
            catch (Exception)
            {
                MessageBox.Show("Error establecer id de cliente", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public int obtenerAlmacenOrigen()
        {
            try
            {
                int idAlmacen;
                ComboBox almacen       = null;
                ComboBox almacenOrigen = null;

                foreach (Control control in lstControles)
                {
                    if (control.Name.Equals("cmbAlmacen"))
                    {
                        almacen = (ComboBox)control;
                    }
                    else if (control.Name.Equals("cmbAlmacenOrigen"))
                    {
                        almacenOrigen = (ComboBox)control;
                    }
                }

                if (movimiento.Equals(EsquemaMovimientosAlmacen.TransferenciaAlmacenes))
                {
                    idAlmacen = (int)almacenOrigen.SelectedValue;
                }
                else
                {
                    idAlmacen = (int)almacen.SelectedValue;
                }

                return idAlmacen;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en obtener almacén origen", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return 0;
            }
        }

        private void cmbAlmacenChangedSelectedIndex(object sender, EventArgs e)
        {
            try
            {
                cambioAlmacen(Convert.ToInt32(((ComboBox)sender).SelectedValue));
            }
            catch (Exception)
            {
                MessageBox.Show("Error seleccionar cambio de almacén", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void pintarFolioGenerico(string letraMovimiento, int sucursal, int caja)
        {
            try
            {
                ctlVistaEncabezado.pintarFolioGenerico(letraMovimiento, sucursal, caja);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en pintar folio generico", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool sinCambios()
        {
            try
            {
                foreach (Control c in lstControles)
                {
                    if (!"tbFolio,tbUsuario,tbCaja,tbTipoMov,tbFecha,tbReferencia".Contains(c.Name))
                    {
                        if (typeof(TextBox).Equals(c.GetType()))
                        {
                            if (!((TextBox)c).Text.Equals(""))
                            {
                                return false;
                            }
                        }

                        if (typeof(ComboBox).Equals(c.GetType()))
                        {
                            if (((ComboBox)c).SelectedIndex != 0)
                            {
                                return false;
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Error en sin cambios", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
        }

        public void establecerOrigenYListas(EsquemaSelectorOrigen _origen, List<int> _lstOrigenes)
        {
            try
            {
                this.origen      = _origen;
                this.lstOrigenes = _lstOrigenes;

                validador.establecerSelectorOrigen(origen);
            }
            catch (Exception)
            {
                MessageBox.Show("Error en establecer origen y listas", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void limpiarConsulta()
        {
            try
            {
                ctlVistaEncabezado.limpiarConsulta();
            }
            catch (Exception)
            {
                MessageBox.Show("Error en limpiar consulta", "Error De Controlador De Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}