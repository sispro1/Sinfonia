using System;

namespace Core.Modelos
{
    public class ArticuloPrecio
    {
        public int idArticuloPrecio { get; private set; }
        public int idArticulo { get; private set; }
        public int noOrden { get; private set; }
        public Decimal precioVenta { get;  set; }
        public Decimal cantidad { get; private set; }
        public Decimal margenUtilidad { get; private set; }
        public Decimal utilidad { get; private set; }
        public DateTime? fechaModificacion { get; private set; }
        public DateTime fechaAlta { get; private set; }

        public ArticuloPrecio(int idArticulo, int noOrden, Decimal margen, Decimal precio, Decimal cantidad,Decimal utilidad)
        {
            this.idArticulo = idArticulo;
            this.noOrden = noOrden;
            this.margenUtilidad = margen;
            this.precioVenta = precio;
            this.cantidad = cantidad;
            this.utilidad = utilidad;
        }

        public ArticuloPrecio(int idArticuloPrecio,int idArticulo, int noOrden, Decimal margen, Decimal precio, Decimal cantidad, Decimal utilidad)
        {
            this.idArticuloPrecio = idArticuloPrecio;
            this.idArticulo = idArticulo;
            this.noOrden = noOrden;
            this.margenUtilidad = margen;
            this.precioVenta = precio;
            this.cantidad = cantidad;
            this.utilidad = utilidad;
        }
        public ArticuloPrecio(int idArticuloPrecio, int idArticulo, int noOrden, Decimal margen, Decimal precio, Decimal cantidad, Decimal utilidad, DateTime fechaMod, DateTime fechaAlta)
        {
            this.idArticuloPrecio = idArticuloPrecio;
            this.idArticulo = idArticulo;
            this.noOrden = noOrden;
            this.margenUtilidad = margen;
            this.precioVenta = precio;
            this.cantidad = cantidad;
            this.utilidad = utilidad;
            this.fechaModificacion = fechaMod;
            this.fechaAlta = fechaAlta; 
        }

        public ArticuloPrecio(int idArticuloPrecio, int idArticulo,int noOrden,Decimal margenUtilidad,Decimal precioVenta,Decimal cantidad,Decimal utilidad,DateTime? fechaModificacion,DateTime fechaAlta)
        {
            this.idArticuloPrecio = idArticuloPrecio;
            this.idArticulo = idArticulo;
            this.noOrden = noOrden;
            this.margenUtilidad = margenUtilidad;
            this.precioVenta = precioVenta;
            this.cantidad = cantidad;
            this.utilidad = utilidad;
            this.fechaModificacion = fechaModificacion;
            this.fechaAlta = fechaAlta;
        }
    }
}
