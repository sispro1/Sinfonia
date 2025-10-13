using Core.Auxiliares;
using Core.Interfaces.Repositorio;
using Core.Modelos;
using GeneradorFormatos.MovimientosAlmacen;
using Repositorio.Articulo;
using Repositorio.Configuraciones;
using Repositorio.Dinamicas;
using Repositorio.EnlaceBanco;
using Repositorio.Foliador;
using Repositorio.MovimientosAlmacen;
using Repositorio.MovimientosCaja;
using Repositorio.Premio;
using Repositorio.Promocion;
using Repositorio.PuntoDeVenta;
using Repositorio.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsForms.PuntoDeVenta
{
    public class ControladorPuntoVenta        
    {
        public delegate void delegadoMovPuntoVenta(EsquemaTipoVenta m );
        public event delegadoMovPuntoVenta CambiaCPuntoVenta;
        ControladorVistaPuntoDeVenta ctlVistaPuntoDeVenta;
        TableLayoutPanel tp;

        public void crearForm(EsquemaTipoVenta _movimiento)
        {
            try
            {
                WFPuntoDeVenta puntoDeVenta = new WFPuntoDeVenta(new GenerarPDF(), new DAOBitacoraImpresion(), _movimiento, new DAOVenta(), new DAORecetaVenta(), new DAOMovimientoAlmacen(), new DAOMovimientosAlmacenEncabezado(), new DAOMovimientoAlmacenDetalle(), new DAOAlmacen(), new DAOCliente(), new DAODatosFacturacion(), new DAOUnidadDeMedida(), new DAOArticulo(), new DAOArticuloPrecio(), new DAOImpuesto(), new DAOFormaDePago(), new DAOArticuloAdicionales(), new DAOPromocion(), new DAOVariableConfiguracion(), new DAOArticuloOferta(), new DAOPrecioAgrupador(), new DAOUsuario(), new DAOArticuloExistencia(), new DAOCaja(), new DAODenominacion(), new DAOMovimientoCaja(), new DAOMovimientoCajaConcepto(), new GestorFoliador(), new DAOSucursal(), new DAOArticuloProveedor(), new DAOCotizacion(), new DAOCatalogosEstaticos(), new DAOTiraBanco(), new DAOValeDevolucion(), new DAOCotizacion(), new DAOProductoRecargas(), new DAORecargasConfig(), new DAORecarga(), new DAOTransaccionBanco(), new DAOValeDevolucionTransaccion(), new DAOUsuarioSantander(), new DAODinamicas(), new DAOPremio());
                puntoDeVenta.StartPosition  = FormStartPosition.CenterScreen;
                if (!puntoDeVenta.errorCargar)
                {
                    puntoDeVenta.ShowDialog();
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en ControladorPuntoVenta y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void construirVista(EsquemaTipoVenta _movimiento, List<Control> _lstControles, bool pagoVenta, int idSwitch,int idTipoCaja)
        {
            try
            {
                ConfiguradorIUPuntoVenta c = new ConfiguradorIUPuntoVenta();
                c.CambiaColorPuntoVenta += new ConfiguradorIUPuntoVenta.delegadoMovimientoPuntoVenta(WFCambiaColor);
                c.obtenerElementosVista(_movimiento, _lstControles, pagoVenta,idTipoCaja);
                AcomodadorIUPuntodeVenta.acomodarElementos(_lstControles, _movimiento, pagoVenta, idSwitch, tp);
                ctlVistaPuntoDeVenta = new ControladorVistaPuntoDeVenta(_lstControles);
                ctlVistaPuntoDeVenta.pintarControles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en construirVistaPV y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void limpiarVista(EsquemaTipoVenta _movimiento, List<Control> _lstControles, bool pagoVenta,int idTipoCaja)
        {
            try
            {
                ConfiguradorIUPuntoVenta c = new ConfiguradorIUPuntoVenta();
                c.obtenerElementosVista(_movimiento, _lstControles, pagoVenta,idTipoCaja);
                ctlVistaPuntoDeVenta = new ControladorVistaPuntoDeVenta(_lstControles);
                ctlVistaPuntoDeVenta.limpiarPantalla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en limpiarVistaPV y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int validacionesCajaHabilitada(ICajaRepositorio iCR, int idCaja)
        {
            try
            {
                Result<Caja> res = iCR.consultarPorId(idCaja);

                if (res.isSuccess())
                {
                    Caja c = res.getResult();

                    if (c.habilitada)
                    {
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    Error error = res.getError();

                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    return -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en validacionesCajaHabilitadaPV y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        public static Caja validacionesCaja(ICajaRepositorio iCR, int idCaja)
        {
            try
            {
                Result<Caja> res = iCR.consultarPorId(idCaja);

                if (res.isSuccess())
                {
                    Caja c = res.getResult();
                    return c;
                }
                else
                {
                    Error error = res.getError();

                    if (error._message != Errores.SIN_RESULTADOS)
                    {
                        MessageBox.Show(Errores.SIN_BUSQUEDA, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporte a programación con foto el error: " + ex.Message + " en validacionesCajaPV y reinicie el sistema.", "Error De Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void WFCambiaColor(EsquemaTipoVenta m)
        {
            CambiaCPuntoVenta(m);
        }

        public void establecerPanel(TableLayoutPanel _tp)
        {
            tp = _tp;
        }
    }
}