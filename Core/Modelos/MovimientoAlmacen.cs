using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacen
    {
        public MovimientoAlmacen(MovimientoAlmacenEncabezado _mae, List<MovimientoAlmacenDetalle> _mad)
        {
            this.mae = _mae;
            this.mad = _mad;
        }

        public MovimientoAlmacen(MovimientoAlmacenEncabezado _mae, List<MovimientoAlmacenDetalleCombo> _mad)
        {
            this.mae = _mae;
            this.madc = _mad;
        }
        public MovimientoAlmacenEncabezado mae { get; private set; }
        public List<MovimientoAlmacenDetalle> mad { get; private set; }
        public List<MovimientoAlmacenDetalleCombo> madc { get; private set; }
    }
}
