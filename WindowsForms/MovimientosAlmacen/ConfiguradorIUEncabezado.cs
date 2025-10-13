using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
      
namespace WindowsForms.MovimientosAlmacen
{
    /// <summary>
    /// Clase encargada de seleccionar los controles adecuados para cada tipo de movimiento
    /// </summary>
    public class ConfiguradorIUEncabezado
    {
        /// <summary>
        /// Elimina controles de la lista que no son requeridos para el tipo de movimiento indicado
        /// </summary>
        /// <param name="movimiento">Tipo de movimiento</param>
        /// <param name="lstControles">Lista de controles a filtrar</param>
        public static void obtenerElementosVista(EsquemaMovimientosAlmacen movimiento, List<Control> lstControles)
        {
            if (lstControles.Count > 0)
            {
                List<Control> lstControlesEliminar = new List<Control>();
                switch (movimiento)
                {
                    #region case EsquemaMovimientosAlmacen.Compra:
                    case EsquemaMovimientosAlmacen.Compra:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
								case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
								case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
								case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
								case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
								case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
								case "tbUsuario":
                                    control.TabIndex = 7;
                                    break;
								case "lblUsuario":
                                    control.TabIndex = 8;
                                    break;
								case "tbReferencia":
                                    control.TabIndex = 9;
                                    break;
								case "lblReferencia":
                                    control.TabIndex = 10;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 11;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 12;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 13;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 14;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 15;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 16;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 17;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 18;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 19;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 20;
                                    break;
								case "tbFolioFiscal":
                                    control.TabIndex = 21;
                                    break;
								case "lblFolioFiscal":
                                    control.TabIndex = 22;
                                    break;
								case "tbCodigoAutorizacion":
                                    control.TabIndex = 23;
                                    break;
								case "lblCodigoAutorizacion":
                                    control.TabIndex = 24;
                                    break;
                                //case "chkSoloProveedor":
                                //    control.TabIndex = 25;
                                //    break;

                                case "cmbSucursalOrigen":
                                case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino":
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                case "chkSoloProveedor":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
								case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
								case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
								case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
								case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
								case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
								case "tbUsuario":
                                    control.TabIndex = 7;
                                    break;
								case "lblUsuario":
                                    control.TabIndex = 8;
                                    break;
								case "tbReferencia":
                                    control.TabIndex = 9;
                                    break;
								case "lblReferencia":
                                    control.TabIndex = 10;
                                    break;
                                case "cmbSucursalOrigen":
                                    control.TabIndex = 11;
                                    break;
								case "lblSucursalOrigen":
                                    control.TabIndex = 12;
                                    break;
								case "cmbAlmacen":
                                    control.TabIndex = 13;
                                    break;
								case "lblAlmacen":
                                    control.TabIndex = 14;
                                    break;
								case "tbCaja":
                                    control.TabIndex = 15;
                                    break;
								case "lblCaja":
                                    control.TabIndex = 16;
                                    break;
								case "tbObservaciones":
                                    control.TabIndex = 17;
                                    break;
								case "lblObservaciones":
                                    control.TabIndex = 18;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 19;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 20;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 21;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 22;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 23;
                                    break;

                                case "tbFolioFiscal":
                                case "lblFolioFiscal":
                                //case "tbClave":
                                //case "lblClave":
                                //case "tbNombreProveedor":
                                //case "lblNombreProveedor":
                                case "tbCodigoAutorizacion":
                                case "lblCodigoAutorizacion":
                                //case "chkSoloProveedor":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino":
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
								case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
								case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
								case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
								case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
								case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
								case "tbUsuario":
                                    control.TabIndex = 7;
                                    break;
								case "lblUsuario":
                                    control.TabIndex = 8;
                                    break;
								case "tbReferencia":
                                    control.TabIndex = 9;
                                    break;
								case "lblReferencia":
                                    control.TabIndex = 10;
                                    break;
                                case "cmbAlmacenOrigen":
                                    control.TabIndex = 11;
                                    break;
                                case "lblAlmacenOrigen":
                                    control.TabIndex = 12;
                                    break;
                                case "cmbAlmacenDestino":
                                    control.TabIndex = 13;
                                    break;
                                case "lblAlmacenDestino":
                                    control.TabIndex = 14;
                                    break;
								case "tbCaja":
                                    control.TabIndex = 15;
                                    break;
								case "lblCaja":
                                    control.TabIndex = 16;
                                    break;
								case "tbObservaciones":
                                    control.TabIndex = 17;
                                    break;
								case "lblObservaciones":
                                    control.TabIndex = 18;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 19;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 20;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 21;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 22;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 23;
                                    break;

								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "cmbAlmacen":
								case "lblAlmacen":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.TransferenciaA:
                    case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;

								case "tbReferencia":
								case "lblReferencia":
								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.DevolucionCliente:
                    case EsquemaMovimientosAlmacen.DevolucionCliente:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 7;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 8;
                                    break;
                                case "tbReferencia":
                                    control.TabIndex = 9;
                                    break;
                                case "lblReferencia":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCliente":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCliente":
                                    control.TabIndex = 12;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 13;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 14;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 15;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 16;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 17;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 18;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 19;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 20;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 21;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 22;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 23;
                                    break;

								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.AjusteInventario:
                    case EsquemaMovimientosAlmacen.AjusteInventario:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;

								case "tbReferencia":
								case "lblReferencia":
								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.Caducado:
                    case EsquemaMovimientosAlmacen.Caducado:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;

                                case "tbReferencia":
                                case "lblReferencia":
                                case "tbFolioFiscal":
                                case "lblFolioFiscal":
                                case "tbCodigoAutorizacion":
                                case "lblCodigoAutorizacion":
                                case "cmbSucursalOrigen":
                                case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino":
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                    case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;

                                case "tbReferencia":
                                case "lblReferencia":
                                case "tbFolioFiscal":
                                case "lblFolioFiscal":
                                case "tbCodigoAutorizacion":
                                case "lblCodigoAutorizacion":
                                case "cmbSucursalOrigen":
                                case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino":
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbSucursalDestino":
                                    control.TabIndex = 7;
                                    break;
                                case "lblSucursalDestino":
                                    control.TabIndex = 8;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 9;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 10;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 11;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 12;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 13;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 14;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 15;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 16;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 17;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 18;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 19;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 20;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 21;
                                    break;

								case "tbReferencia":
								case "lblReferencia":
								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "tbReferencia":
                                    control.TabIndex = 7;
                                    break;
                                case "lblReferencia":
                                    control.TabIndex = 8;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 9;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 10;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 11;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 12;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 13;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 14;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 15;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 16;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 17;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 18;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 19;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 20;
                                    break;

								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "chkSoloProveedor":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.ConsumoInterno:
                    case EsquemaMovimientosAlmacen.AuditoriaSalida:
                    case EsquemaMovimientosAlmacen.ConsumoInterno:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;

								case "tbReferencia":
								case "lblReferencia":
								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.Venta:
                    case EsquemaMovimientosAlmacen.Venta:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 7;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 8;
                                    break;
                                case "tbCliente":
                                    control.TabIndex = 9;
                                    break;
                                case "lblCliente":
                                    control.TabIndex = 10;
                                    break;
                                case "tbAlmacenes":
                                    control.TabIndex = 11;
                                    break;
                                case "lblAlmacenes":
                                    control.TabIndex = 12;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 13;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 14;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 15;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 16;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 17;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 18;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 19;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 20;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 21;
                                    break;

								case "tbReferencia":
								case "lblReferencia":
								case "tbFolioFiscal":
								case "lblFolioFiscal":
								case "cmbAlmacen":
								case "lblAlmacen":
								case "tbCodigoAutorizacion":
								case "lblCodigoAutorizacion":
								case "cmbSucursalOrigen":
								case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "cmbSucursalDestino": 
                                case "lblSucursalDestino":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    #region case EsquemaMovimientosAlmacen.Merma:
                    case EsquemaMovimientosAlmacen.Merma:
                        foreach (Control control in lstControles)
                        {
                            switch (control.Name)
                            {
                                case "tbTipoMov":
                                    control.TabIndex = 1;
                                    break;
                                case "lblTipoMov":
                                    control.TabIndex = 2;
                                    break;
                                case "tbFolio":
                                    control.TabIndex = 3;
                                    break;
                                case "lblFolio":
                                    control.TabIndex = 4;
                                    break;
                                case "tbFecha":
                                    control.TabIndex = 5;
                                    break;
                                case "lblFecha":
                                    control.TabIndex = 6;
                                    break;
                                case "cmbAlmacen":
                                    control.TabIndex = 7;
                                    break;
                                case "lblAlmacen":
                                    control.TabIndex = 8;
                                    break;
                                case "tbUsuario":
                                    control.TabIndex = 9;
                                    break;
                                case "lblUsuario":
                                    control.TabIndex = 10;
                                    break;
                                case "tbCaja":
                                    control.TabIndex = 11;
                                    break;
                                case "lblCaja":
                                    control.TabIndex = 12;
                                    break;
                                case "tbObservaciones":
                                    control.TabIndex = 13;
                                    break;
                                case "lblObservaciones":
                                    control.TabIndex = 14;
                                    break;
                                case "chkSoloProveedor":
                                    control.TabIndex = 15;
                                    break;
                                case "tbClave":
                                    control.TabIndex = 16;
                                    break;
                                case "lblClave":
                                    control.TabIndex = 17;
                                    break;
                                case "tbNombreProveedor":
                                    control.TabIndex = 18;
                                    break;
                                case "lblNombreProveedor":
                                    control.TabIndex = 19;
                                    break;
                                

                                case "tbReferencia":
                                case "lblReferencia":
                                case "tbFolioFiscal":
                                case "lblFolioFiscal":
                                //case "tbClave":
                                //case "lblClave":
                                //case "tbNombreProveedor":
                                //case "lblNombreProveedor":
                                case "tbCodigoAutorizacion":
                                case "lblCodigoAutorizacion":
                                //case "chkSoloProveedor":
                                case "cmbSucursalOrigen":
                                case "lblSucursalOrigen":
                                case "cmbAlmacenOrigen":
                                case "lblAlmacenOrigen":
                                case "cmbAlmacenDestino":
                                case "lblAlmacenDestino":
                                case "tbCliente":
                                case "lblCliente":
                                case "cmbSucursalDestino":
                                case "lblSucursalDestino":
                                case "tbAlmacenes":
                                case "lblAlmacenes":
                                    lstControlesEliminar.Add(control);
                                    break;
                                default:
                                    break;
                            }
                        }
                        break;
                    #endregion
                    default:
                        break;
                }
                lstControlesEliminar.ToList().ForEach(x => lstControles.Remove(x));
                List<Control> ln = lstControles.OrderBy(x => x.TabIndex).ToList();
                lstControles.Clear();
                lstControles.AddRange(ln);
            }
        }
    }
}