using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WindowsForms.Modelos
{
    public class PlantillaPreselector
    {
        public EsquemaMovimientosAlmacen tipoMovimiento { get; private set; }
        public String movimiento { get; private set; }
        public bool btnLibre { get; private set; }
        public bool btnArchivo { get; private set; }
        public bool btnConsulta { get; private set; }
        public String  labelBuscador1 { get; private set; }
        public String labelBuscador2 { get; private set; }
        public bool tbBuscador1 { get; private set; }
        public bool tbBuscador2 { get; private set; }
        public String labelOrigen { get; private set; }
        public String headerOrigen { get; private set; }
        public int tamañoBuscador1 { get; private set; }
        public int caracteresBuscador1 { get; private set; }
        public bool lupita { get; private set; }

        public PlantillaPreselector(EsquemaMovimientosAlmacen tipoMovimiento,String movimiento, bool btnLibre, bool btnArchivo, bool btnConsulta, String  labelBuscador1, String labelBuscador2, bool tbBuscador1, bool tbBuscador2, String labelOrigen, String headerOrigen, int tamañoBuscador1, int caracteresBuscador1, bool lupita)
        {
            this.tipoMovimiento = tipoMovimiento;
            this.movimiento = movimiento;
            this.btnLibre = btnLibre;
            this.btnArchivo = btnArchivo;
            this.btnConsulta = btnConsulta;
            this.labelBuscador1 = labelBuscador1;
            this.labelBuscador2 = labelBuscador2;
            this.tbBuscador1 = tbBuscador1;
            this.tbBuscador2 = tbBuscador2;
            this.labelOrigen = labelOrigen;
            this.headerOrigen = headerOrigen;
            this.tamañoBuscador1 = tamañoBuscador1;
            this.caracteresBuscador1 = caracteresBuscador1;
            this.lupita = lupita;
        }

        public static PlantillaPreselector obtenerPlantilla(EsquemaMovimientosAlmacen tipoMovimiento)
        {
            PlantillaPreselector plantilla = null;
            switch(tipoMovimiento){
                case EsquemaMovimientosAlmacen.Compra:
                    plantilla = new PlantillaPreselector(tipoMovimiento,"Compras", true,true,true,"Clave Proveedor:","Nombre Proveedor:",true,true,"Ordenes de Compra:", "ORDEN DE COMPRA",136,6,true);
                    break;
                //case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                //    plantilla = new PlantillaPreselector(tipoMovimiento, "Transferencia Sucursal Entrada", true, true, true, "No. Pretransferencia:", "", true, false, "Pretransferencia:", "NO PRETRANSFERENCIA", 412,10,true);
                //    break;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                    plantilla = new PlantillaPreselector(tipoMovimiento, "Transferencia Sucursal Entrada", true, true, true, "No. Pretransferencia:", "", true, false, "Pretransferencia:", "NO PRETRANSFERENCIA", 412, 10, true);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                    plantilla = new PlantillaPreselector(tipoMovimiento, "Devolución a Cliente", false, false, true, "No. Ticket o No. Factura:", "", true, false, "Tickets:", "FOLIO TICKET", 412,40,false);
                    break;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    plantilla = new PlantillaPreselector(tipoMovimiento, "Devolución a Proveedor", true, false, true, "Folio Compra:", "", true, false, "Tickets", "FOLIO TICKET", 412,12,true);
                    break;
            }

            return plantilla;
        }
    }
}
