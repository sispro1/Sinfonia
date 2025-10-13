using Core.Auxiliares;
using Core.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Auxiliares
{
    public class ControlAutorizacionesMovimientoAlmacen
    {
        ControlAutorizacionesIU autorizaciones;
        EsquemaMovimientosAlmacen movimiento;
        EsquemaSelectorOrigen origen;
        bool tienePermiso = false;
        bool autorizacionObtenida = false;
        public ControlAutorizacionesMovimientoAlmacen(EsquemaMovimientosAlmacen _movimiento, EsquemaSelectorOrigen _origen) {
            movimiento = _movimiento;
            origen = _origen;
        }

        public bool tieneAutorizacion(EsquemaPermisos permiso, string titulo) {
            if(!tienePermiso){
                switch(movimiento)
                {
                    case EsquemaMovimientosAlmacen.AjusteInventario:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.Compra:
                        permiso = EsquemaPermisos.edicion;
                        if (origen == EsquemaSelectorOrigen.Origenes || origen == EsquemaSelectorOrigen.Archivo)
                        {
                            autorizaciones = new ControlAutorizacionesIU(EsquemaModulos.compras, permiso, titulo);
                            autorizaciones.autorizacionBuscada += manejoAutorizacion;
                            autorizaciones.verificaAutorizacion();
                            tienePermiso = autorizacionObtenida;
                            return autorizacionObtenida;
                        }
                        else {
                            tienePermiso = true;
                            return true;
                        }
                            
                    case EsquemaMovimientosAlmacen.AuditoriaSalida:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.ConsumoInterno:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.Caducado:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.DevolucionCliente:
                        if (permiso == EsquemaPermisos.alta)
                        {
                            return false;
                        }
                        else {
                            tienePermiso = true;
                            return true;
                        } 
                    case EsquemaMovimientosAlmacen.DevolucionProveedor:
                        permiso = EsquemaPermisos.edicion; 
                        if (origen == EsquemaSelectorOrigen.Origenes)
                        {
                            autorizaciones = new ControlAutorizacionesIU(EsquemaModulos.devolucionProveedor, permiso, titulo);
                            autorizaciones.autorizacionBuscada += manejoAutorizacion;
                            autorizaciones.verificaAutorizacion();
                            tienePermiso = autorizacionObtenida;
                            return autorizacionObtenida;
                        }
                        else {
                            tienePermiso = true;
                            return true;
                        }
                    case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                        permiso = EsquemaPermisos.edicion;
                        if (origen == EsquemaSelectorOrigen.Origenes || origen == EsquemaSelectorOrigen.Archivo)
                        {
                            autorizaciones = new ControlAutorizacionesIU(EsquemaModulos.transfernciaSuccursalEntrada, permiso, titulo);
                            autorizaciones.autorizacionBuscada += manejoAutorizacion;
                            autorizaciones.verificaAutorizacion();
                            tienePermiso = autorizacionObtenida;
                            return autorizacionObtenida;
                        }
                        else {
                            tienePermiso = true;
                            return true;
                        }
                            
                    case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.Venta:
                        tienePermiso = true;
                        return true;
                    case EsquemaMovimientosAlmacen.Merma:
                        tienePermiso = true;
                        return true;
                    default:
                        return false;
                }
            }else{
                return tienePermiso;
            }
        }
        private void manejoAutorizacion(bool autorizado) {
            autorizacionObtenida = autorizado;
        }
        public void establecerSelectorOrigen(EsquemaSelectorOrigen _origen) {
            origen = _origen;
        }
    }
}
