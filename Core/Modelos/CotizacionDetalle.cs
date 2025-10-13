using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class CotizacionDetalle
    {
        public CotizacionDetalle(int _idCotizacionDetalle, int _idCotizacion, int _idArticulo, int _consecutivo, decimal _cantidad, int _idUnidadMedida, int _idAlmacen)
        {
            this.idCotizacionDetalle = _idCotizacionDetalle;
            this.idCotizacion = _idCotizacion;
            this.idArticulo = _idArticulo;
            this.consecutivo = _consecutivo;
            this.cantidad = _cantidad;
            this.idUnidadMedida = _idUnidadMedida;
            this.idAlmacen = _idAlmacen;
        }
        public CotizacionDetalle(int _idArticulo, decimal _cantidad, int _idUnidadMedida, int _idAlmacen, bool _esPromocion)
        {
            this.idArticulo = _idArticulo;
            this.cantidad = _cantidad;
            this.idUnidadMedida = _idUnidadMedida;
            this.idAlmacen = _idAlmacen;
            this.esPromocion = _esPromocion;
        }
        public int idCotizacionDetalle { get; private set; }
        public int idCotizacion { get; private set; }
        public int idArticulo { get; private set; }
        public int consecutivo { get; private set; }
        public decimal cantidad { get; private set; }
        public int idUnidadMedida { get; private set; }
        public int idAlmacen { get; private set; }
        public bool esPromocion { get; private set; }
    }
}
