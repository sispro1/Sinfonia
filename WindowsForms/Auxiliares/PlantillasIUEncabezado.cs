using Core.Auxiliares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WindowsForms.Modelos;

namespace WindowsForms.Auxiliares
{
    //c,f,cs,rs
    public class PlantillasIUEncabezado
    {
        private static List<List<CeldaIU>> plantilla1 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,2,1), new CeldaIU(3,1,2,1), new CeldaIU(5,1,2,1), new CeldaIU(7,1,2,1)},
            new List<CeldaIU>{new CeldaIU(1,2,2,1), new CeldaIU(3,2,2,1), new CeldaIU(5,2,2,1), new CeldaIU(7,2,2,1)},
            new List<CeldaIU>{new CeldaIU(1,3,4,2), new CeldaIU(5,3,4,1)},
            new List<CeldaIU>{new CeldaIU(1,4,4,0), new CeldaIU(5,4,1,1), new CeldaIU(6,4,3,1)}
        };

        private static List<List<CeldaIU>> plantilla2 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,4,1), new CeldaIU(5,1,2,1), new CeldaIU(7,1,2,1)},
            new List<CeldaIU>{new CeldaIU(1,2,4,1), new CeldaIU(5,2,2,1), new CeldaIU(7,2,2,1)},
            new List<CeldaIU>{new CeldaIU(1,3,4,2), new CeldaIU(5,3,4,1)},
            new List<CeldaIU>{new CeldaIU(1,4,4,0), new CeldaIU(5,4,1,1), new CeldaIU(6,4,3,1)}
        };

        private static List<List<CeldaIU>> plantilla3 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,4,1), new CeldaIU(5,1,2,1), new CeldaIU(7,1,2,1)},
            new List<CeldaIU>{new CeldaIU(1,2,2,1), new CeldaIU(3,2,2,1), new CeldaIU(5,2,2,1), new CeldaIU(7,2,2,1)},
            new List<CeldaIU>{new CeldaIU(1,3,4,2), new CeldaIU(5,3,4,1)},
            new List<CeldaIU>{new CeldaIU(1,4,4,0), new CeldaIU(5,4,1,1), new CeldaIU(6,4,3,1)}
        };

        private static List<List<CeldaIU>> plantilla4 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,2,1), new CeldaIU(3,1,2,1), new CeldaIU(5,1,2,1), new CeldaIU(7,1,2,1)},
            new List<CeldaIU>{new CeldaIU(1,2,2,1), new CeldaIU(3,2,4,1), new CeldaIU(7,2,2,1)},
            new List<CeldaIU>{new CeldaIU(1,3,4,2), new CeldaIU(5,3,4,1)},
            new List<CeldaIU>{new CeldaIU(1,4,4,0), new CeldaIU(5,4,1,1), new CeldaIU(6,4,3,1)}
        };

        private static List<List<CeldaIU>> plantilla5 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,3,1), new CeldaIU(4,1,3,1), new CeldaIU(7,1,3,1), new CeldaIU(10,1,3,1)},
            new List<CeldaIU>{new CeldaIU(1,2,4,1), new CeldaIU(5,2,4,1), new CeldaIU(9,2,4,1)},
            new List<CeldaIU>{new CeldaIU(1,3,6,2), new CeldaIU(7,3,2,1), new CeldaIU(9,3,4,1)},
            new List<CeldaIU>{new CeldaIU(1,4,6,0), new CeldaIU(7,4,3,1), new CeldaIU(10,4,3,1)}
        };

        private static List<List<CeldaIU>> plantilla6 = new List<List<CeldaIU>>{
            new List<CeldaIU>{new CeldaIU(1,1,4,1), new CeldaIU(5,1,2,1), new CeldaIU(7,1,2,1)},
            new List<CeldaIU>{new CeldaIU(1,2,2,1), new CeldaIU(3,2,2,1), new CeldaIU(5,2,2,1), new CeldaIU(7,2,2,1)},
            new List<CeldaIU>{new CeldaIU(1,3,4,2), new CeldaIU(5,3,1,1), new CeldaIU(6,3,3,1)},
            new List<CeldaIU>{new CeldaIU(5,4,2,1), new CeldaIU(7,4,2,1)}
        };
        public static List<List<CeldaIU>> obtenerPlantilla(EsquemaMovimientosAlmacen movimiento)
        {
            switch (movimiento) { 
                case EsquemaMovimientosAlmacen.TransferenciaSucursalEntrada:
                case EsquemaMovimientosAlmacen.DevolucionCliente:
                case EsquemaMovimientosAlmacen.TransferenciaAlmacenes:
                    return plantilla1;
                case EsquemaMovimientosAlmacen.AjusteInventario:
                case EsquemaMovimientosAlmacen.AuditoriaSalida:
                case EsquemaMovimientosAlmacen.Caducado:
                case EsquemaMovimientosAlmacen.AuditoriaEntrada:
                case EsquemaMovimientosAlmacen.ReversaConsumoMerma:
                case EsquemaMovimientosAlmacen.Merma:
                case EsquemaMovimientosAlmacen.ConsumoInterno:
                    return plantilla2;
                case EsquemaMovimientosAlmacen.TransferenciaSucursalSalida:
                    return plantilla3;
                case EsquemaMovimientosAlmacen.Venta:
                    return plantilla4;
                case EsquemaMovimientosAlmacen.Compra:
                    return plantilla5;
                case EsquemaMovimientosAlmacen.DevolucionProveedor:
                    return plantilla6;
                default:
                    return plantilla1;
            }
        }
    }
}
