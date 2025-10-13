using System;


namespace Core.Modelos
{
    public class ArticuloProveedor
    {
        public int idArticuloProveedor { get; private set; }
        public int idArticulo { get; private set; }
        public int idProveedor { get; private set; }
        public int prioridad { get; private set; }
        public Decimal costo { get; private set; }
        public DateTime fechaAlta { get; private set; }
        public string clave { get; private set; }
        public string nombre  { get; private set; }
        
        public ArticuloProveedor(int idArticulo, int idProveedor, int prioridad, Decimal costo)
        {
            this.idArticulo = idArticulo;
            this.idProveedor = idProveedor;
            this.prioridad = prioridad;
            this.costo = costo;
        }
        public ArticuloProveedor(int idArticuloProveedor,int idArticulo, int idProveedor, int prioridad, Decimal costo)
        {
            this.idArticuloProveedor = idArticuloProveedor;
            this.idArticulo = idArticulo;
            this.idProveedor = idProveedor;
            this.prioridad = prioridad;
            this.costo = costo;
        }
        public ArticuloProveedor(int idArticulo, int idProveedor, int prioridad, Decimal costo, string clave, string nombre)
        {
            this.idArticulo = idArticulo;
            this.idProveedor = idProveedor;
            this.prioridad = prioridad;
            this.costo = costo;
            this.clave= clave;
            this.nombre = nombre;
        }

        public ArticuloProveedor(string clave, int idArticuloProveedor, int idArticulo, int idProveedor, int prioridad, Decimal costo, DateTime fechaAlta)
        {
            this.clave = clave;
            this.idArticuloProveedor = idArticuloProveedor;
            this.idArticulo = idArticulo;
            this.idProveedor = idProveedor;
            this.prioridad = prioridad;
            this.costo = costo;
            this.fechaAlta = fechaAlta;
        }
        public ArticuloProveedor( int id, Decimal costo)
        {
            this.costo = costo;
            this.idArticuloProveedor = id;
        }
        public ArticuloProveedor(int id)
        {
            this.idArticuloProveedor = id;
        }

        public ArticuloProveedor(int id, string nombre) {
            this.idArticuloProveedor = id;
            this.nombre = nombre;
        }

    }
}