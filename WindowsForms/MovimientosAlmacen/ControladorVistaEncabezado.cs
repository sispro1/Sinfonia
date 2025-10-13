using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WindowsForms.Auxiliares;
using Repositorio.Foliador;

namespace WindowsForms.MovimientosAlmacen
{
    class ControladorVistaEncabezado
    {
        public delegate void delegadoInt(int idAlmacen);
        public event delegadoInt cambioAlmacenSeleccionado;
        List<Control> lstControles = new List<Control>();
        ErrorProvider proveedorErrores;
        EsquemaMovimientosAlmacen movimiento;
        EsquemaSelectorOrigen origen;
        public ControladorVistaEncabezado(List<Control> lstControles, ErrorProvider _proveedorErrores, EsquemaMovimientosAlmacen _movimiento, EsquemaSelectorOrigen _origen)
        {
            if (lstControles != null)
            {
                this.lstControles = lstControles; 
            }
            proveedorErrores = _proveedorErrores;
            movimiento = _movimiento;
            origen = _origen;
        }
        /// <summary>
        /// Hace visibles los controles seleccionados para el tipo de movimiento
        /// </summary>
        public void pintarControles()
        {
            foreach (Control control in lstControles)
            {
                control.Visible = true;
                switch (control.Name) { 
                    case "cmbAlmacen":
                        if (movimiento == EsquemaMovimientosAlmacen.Compra || movimiento == EsquemaMovimientosAlmacen.AuditoriaEntrada || movimiento == EsquemaMovimientosAlmacen.AjusteInventario || movimiento == EsquemaMovimientosAlmacen.DevolucionProveedor || movimiento == EsquemaMovimientosAlmacen.AuditoriaSalida || movimiento == EsquemaMovimientosAlmacen.ConsumoInterno || movimiento == EsquemaMovimientosAlmacen.Merma||movimiento==EsquemaMovimientosAlmacen.ReversaConsumoMerma ||movimiento==EsquemaMovimientosAlmacen.Caducado)
                            control.Select();
                        break;
                    case "cmbSucursalOrigen":
                        if (movimiento == EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada)
                            control.Select();
                        break;
                    case "cmbAlmacenOrigen":
                        if (movimiento == EsquemaMovimientosAlmacen.TransferenciaAlmacenes)
                            control.Select();
                        break;
                    case "tbCliente":
                        if (movimiento == EsquemaMovimientosAlmacen.DevolucionCliente)
                            control.Select();
                        break;
                    case "cmbSucursalDestino":
                        if (movimiento == EsquemaMovimientosAlmacen.TransferenciaSucursalSalida)
                            control.Select();
                        break;
                }
            }
        }
        /// <summary>
        /// Llena los controles con los datos enviados a través del parametro 
        /// </summary>
        /// <param name="mae"></param>
        public void llenarControles(MovimientoAlmacenEncabezado mae)
        {
            foreach (Control control in lstControles)
            {
                switch (control.Name)
                {
                    case "tbTipoMov":
                        control.Text = mae.nombreMovimientoAlmacenTipo;
                        break;
                    case "tbFolio":
                        if (origen.Equals(EsquemaSelectorOrigen.Consulta))
                            control.Text = mae.folio;
                        else
                        {
                            control.Text = "X48010000000";
                        }
                        break;
                    case "tbFecha":
                        control.Text = mae.fechaRegistro.ToString("dd/MM/yyyy");
                        break;
                    case "tbUsuario":
                        control.Text = mae.nombreUsuarioLogueado;
                        break;
                    case "tbReferencia":
                        if (movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor) || movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionCliente))
                            control.Text = mae.folio;
                        else
                            control.Text = mae.referencia;
                        break;
                    case "cmbAlmacen":
                        ((ComboBox)control).SelectedValue = mae.idAlmacen;
                        cambioAlmacenSeleccionado(mae.idAlmacen);
                        break;
                    case "tbCaja":
                        control.Text = mae.nombreCaja;
                        break;
                    case "tbObservaciones":
                        control.Text = mae.observaciones;
                        break;
                    case "tbClave":
                        control.Text = mae.claveProveedor;
                        break;
                    case "tbNombreProveedor":
                        control.Text = mae.nombreProveedor;
                        break;
                    case "tbFolioFiscal":
                        control.Text = mae.folioFiscal;
                        break;
                    case "tbCodigoAutorizacion":
                        control.Text = mae.codigoAutorizacion;
                        break;
                    case "cmbSucursalOrigen":
                        ((ComboBox)control).SelectedValue = mae.idSucursalOrigen;
                        break;
                    case "cmbAlmacenOrigen":
                        if (!string.IsNullOrWhiteSpace(mae.folio))
                            //if (mae.folio.Substring(0, 1).Equals("T"))
                            if (mae.idMovimientoAlmacenTipo == (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida)
                                ((ComboBox)control).SelectedValue = mae.idAlmacen;
                            else
                                ((ComboBox)control).SelectedValue = mae.idAlmacenOrigen;
                        cambioAlmacenSeleccionado((int)((ComboBox)control).SelectedValue);
                        break;
                    case "cmbAlmacenDestino":
                        if (!string.IsNullOrWhiteSpace(mae.folio))
                            //if (mae.folio.Substring(0, 1).Equals("T"))
                            if (mae.idMovimientoAlmacenTipo == (int)EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida)
                                ((ComboBox)control).SelectedValue = mae.idAlmacenOrigen;
                            else
                                ((ComboBox)control).SelectedValue = mae.idAlmacen;
                        break;
                    case "tbCliente":
                        control.Text = mae.nombreCliente;
                        break;
                    case "cmbSucursalDestino":
                        ((ComboBox)control).SelectedValue = mae.idSucursalDestino;
                        break;
                    case "tbAlmacenes":
                        control.Text = mae.referencia;
                        break;
                    case "tbDescuento":
                        control.Text = mae.descuento.ToString("0.##");
                        break;
                    default:
                        break;

                    case "cmbTipo":
                        if (control.Visible) { 
                        ((ComboBox)control).SelectedValue = mae.movAlmCat;
                        
                }
                        break;
                }
            }
        }
        public void limpiarControles()
        {
            foreach (Control control in lstControles)
            {
                if (control.GetType() == typeof(TextBox))
                {
                    TextBox tv = (TextBox)control;
                    if (!((tv.ReadOnly)))
                    {
                        tv.Text = "";
                        if ("tbClave,tbNombreProveedor,tbCodigoAutorizacion".Contains(tv.Name))
                        {
                            if(movimiento.Equals(EsquemaMovimientosAlmacen.Compra) || movimiento.Equals(EsquemaMovimientosAlmacen.DevolucionProveedor)){
                                tv.Enabled = true;
                            }
                        }
                    }
                    else {
                        if (tv.Name.Equals("tbReferencia")) {
                            tv.ReadOnly = false;
                            tv.Text = "";
                            tv.ReadOnly = true;
                        }
                    }
                    if (movimiento.Equals(EsquemaMovimientosAlmacen.Compra))
                    {
                        if (control.Name.Equals("tbClave") || control.Name.Equals("tbNombreProveedor"))
                        {
                            control.Enabled = true;
                        }
                    }
                }
                else if (control.GetType() == typeof(ComboBox))
                {
                    ((ComboBox)control).SelectedIndex = 0;
                    if (control.Name.Equals("cmbAlmacen") || control.Name.Equals("cmbAlmacenOrigen"))
                        control.Enabled = true;
                }
                else if (control.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)control).Checked = false;
                    control.Enabled = true;
                }
                proveedorErrores.SetError(control, "");
            }
        }
        /// <summary>
        /// Obtiene la configuracion de los campos (habilitar o deshabilitarlos)
        /// </summary>
        public void configurarCamposPorOrigen() {
            ConfiguradorCampos config = new ConfiguradorCampos(lstControles, movimiento, origen);
            config.configurarCampos();
        }
        public void habilitarProveedor()
        {
            foreach (Control control in lstControles)
            {
                if (control.Name.Equals("tbClave") || control.Name.Equals("tbNombreProveedor"))
                {
                    control.Enabled = true;
                }
            }
        }
        public void inhabilitarProveedor()
        {
            foreach (Control control in lstControles)
            {
                if (control.Name.Equals("tbClave") || control.Name.Equals("tbNombreProveedor"))
                {
                    control.Text = "";
                    control.Enabled = false;
                    proveedorErrores.SetError(control, "");
                }
            }
        }
        public void pintarFolioGenerico(string letraFolio, int sucursal, int caja)
        {
            foreach (Control control in lstControles)
            {
                if (control.Name.Equals("tbFolio"))
                {
                    if (caja.ToString().Length == 1)
                        control.Text = letraFolio + sucursal + string.Format("{0:00}", caja);
                    else
                        control.Text = letraFolio + sucursal + caja;
                }
            }
        }
        public void limpiarConsulta()
        {
            foreach (Control control in lstControles)
            {
                if (control.GetType() == typeof(TextBox))
                    control.Text = "";
                else if (control.GetType() == typeof(ComboBox))
                    ((ComboBox)control).SelectedIndex = 0;
            }
        }
    }
}
