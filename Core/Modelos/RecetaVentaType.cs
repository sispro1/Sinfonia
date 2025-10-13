using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class RecetaVentaType
    {
        public int id_sucursal { get; private set; }
        public int id_movimiento_almacen_detalle { get; private set; }
        public int id_venta { get; private set; }
        public int id_articulo { get; private set; }
        public string folio_receta { get; private set; }
        public string cedula_profesional { get; private set; }
        public string observaciones { get; private set; }
        public int id_usuario_logueado { get; private set; }

        public RecetaVentaType(int _id_sucursal, int _id_movimiento_almacen_detalle, int _id_venta, int _id_articulo, string _folio_receta, string _cedula_profesional, string _observaciones, int _id_usuario_logueado) {
            this.id_sucursal = _id_sucursal;
            this.id_movimiento_almacen_detalle = _id_movimiento_almacen_detalle;
            this.id_venta = _id_venta;
            this.id_articulo = _id_articulo;
            this.folio_receta = _folio_receta;
            this.cedula_profesional = _cedula_profesional;
            this.observaciones = _observaciones;
            this.id_usuario_logueado = _id_usuario_logueado;
        }
    }
}
