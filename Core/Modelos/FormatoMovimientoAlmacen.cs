using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Auxiliares;

namespace Core.Modelos
{
    public class FormatoMovimientoAlmacen
    {
        public EsquemaMovimientosAlmacen movimiento { get; set; }
        public Decimal subTotal { get; set; }
        public Decimal descuento { get; set; }
        public Decimal ieps { get; set; }
        public Decimal iva { get; set; }
        public Decimal total { get; set; }
        public String tipo { get; set; }
        public String documento { get; set; }
        public String referencia { get; set; }
        public String almacen { get; set; }
        public String caja { get; set; }
        public String cajero { get; set; }
        public String observaciones { get; set; }
        public String proveedor { get; set; }
        public String direccion { get; set; }
        public String colonia { get; set; }
        public String ciudad { get; set; }
        public String cpostal { get; set; }
        public String vendedor { get; set; }
        public String cliente { get; set; }
        public String almacenOrigen { get; set; }
        public String almacenDestino { get; set; }
        public String tiendaOrigen { get; set; }
        public String tiendaDestino { get; set; }
        public String rfc { get; set; }
        public DateTime fechaMovimiento { get; set; }
        public String folioFactura { get; set; }
        public String claveProveedor { get; set; }
        public List<FormatoMovimientoAlmacenDetalle> articulos { get; set; }
        public bool transAlmacenes { get; set; }

        //Secciones del header
        public bool bloqueA { get; set; }
        public bool bloqueB { get; set; }
        public bool bloqueC { get; set; }
        public bool tieneObservaciones { get; set; }
        public bool tieneProveedor { get; set; }
        public bool tieneCiudad { get; set; }
        public bool tieneAlmacenO { get; set; }
        public bool tieneAlmacenD { get; set; }
        public bool tieneSucursalO { get; set; }
        public bool tieneSucursalD { get; set; }
        public String tituloVale { get; set; }

        public FormatoMovimientoAlmacen(EsquemaMovimientosAlmacen movimiento)
        {
            this.movimiento = movimiento;

            switch(movimiento){
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenEntrada:
                    this.tipo = "Transferencia de Almacen de Entrada";
                    this.bloqueA = true;
                    this.tieneAlmacenO = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenSalida:
                    this.tipo = "Transferencia de Almacen de Salida";
                    this.bloqueA = true;
                    this.tieneAlmacenD = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaSalida:
                    this.tipo = "Auditoria Salida";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.ConsumoInterno:
                    this.tipo = "Consumo Interno";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.Caducado:
                    this.tipo = "Caducado";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                    this.tipo = "Auditoria Entrada";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                    this.tipo = "Consumo Interno/Merma (ENT)";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.Merma:
                    this.tipo = "Merma";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    this.tipo = "Transf. de entrada Sucursal";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    this.tieneSucursalO = true;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    this.tipo = "Transf. de salida Sucursal";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    this.tieneSucursalD = true;
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    this.tipo = "Devolucion a proveedor";
                    this.bloqueA = true;
                    this.bloqueB = true;
                    this.tieneProveedor = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    this.tipo = "Devolucion de venta";
                    this.bloqueA = true;
                    this.bloqueC = true;
                    this.tieneCiudad = true;
                    this.tieneObservaciones = true;
                    break;
                case EsquemaMovimientosAlmacen.Venta:
                    this.tipo = "Venta";
                    this.bloqueA = true;
                    this.bloqueC = true;
                    break;
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                    this.tipo = "Transferencia Almacenes";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    this.tieneAlmacenD = true;
                    this.tieneAlmacenO = true;
                    this.transAlmacenes = true;
                    break;
                case EsquemaMovimientosAlmacen.AjusteInventario:
                    this.tipo = "Ajuste de Inventario";
                    this.bloqueA = true;
                    this.tieneObservaciones = true;
                    break;

                default:
                    this.tipo = "Anticipo";
                    this.bloqueA = true;
                    this.bloqueC = true;

                    break;
            }
        }
    }
}
