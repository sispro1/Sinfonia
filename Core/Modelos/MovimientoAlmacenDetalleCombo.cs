using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class MovimientoAlmacenDetalleCombo
    {
        public MovimientoAlmacenDetalleCombo(int idMovimientoAlmacenDetalle, int idMovimientoAlmacen, int idAlmacen, int idArticulo, int consecutivo, decimal cantidad, decimal costoUnitario, int idUnidadMedida, decimal descuento, decimal importe, int entradaArticulo, int salidaArticulo, int entradaArticuloExistencia, int salidaArticuloExistencia, bool afectaCostoUltimo, bool afectaCostoPromedio, decimal cantidadExistencia, int _idCombo)
        {
            this.idMovimientoAlmacenDetalle = idMovimientoAlmacenDetalle;
            this.idMovimientoAlmacen = idMovimientoAlmacen;
            this.idAlmacen = idAlmacen;
            this.idArticulo = idArticulo;
            this.consecutivo = consecutivo;
            this.cantidad = cantidad;
            this.cantidadExistencia = cantidadExistencia;
            this.costoUnitario = costoUnitario;
            this.idUnidadMedida = idUnidadMedida;
            this.descuento = descuento;
            this.importe = importe;
            this.entradaArticulo = entradaArticulo;
            this.salidaArticulo = salidaArticulo;
            this.entradaArticuloExistencia = entradaArticuloExistencia;
            this.salidaArticuloExistencia = salidaArticuloExistencia;
            this.afectaCostoUltimo = afectaCostoUltimo;
            this.afectaCostoPromedio = afectaCostoPromedio;
            this.idCombo = _idCombo;
        }
        public MovimientoAlmacenDetalleCombo(int idMovimientoAlmacenDetalle, int idMovimientoAlmacen, int idAlmacen, int idArticulo, int consecutivo, decimal cantidad, decimal costoUnitario, int idUnidadMedida, decimal descuento, decimal importe, int entradaArticulo, int salidaArticulo, int entradaArticuloExistencia, int salidaArticuloExistencia, bool afectaCostoUltimo, bool afectaCostoPromedio, decimal cantidadExistencia, bool vendeSinExistencia, decimal subtotal, decimal iva, decimal ieps, int _idCombo)
        {
            this.idMovimientoAlmacenDetalle = idMovimientoAlmacenDetalle;
            this.idMovimientoAlmacen = idMovimientoAlmacen;
            this.idAlmacen = idAlmacen;
            this.idArticulo = idArticulo;
            this.consecutivo = consecutivo;
            this.cantidad = cantidad;
            this.cantidadExistencia = cantidadExistencia;
            this.costoUnitario = costoUnitario;
            this.idUnidadMedida = idUnidadMedida;
            this.descuento = descuento;
            this.importe = importe;
            this.entradaArticulo = entradaArticulo;
            this.salidaArticulo = salidaArticulo;
            this.entradaArticuloExistencia = entradaArticuloExistencia;
            this.salidaArticuloExistencia = salidaArticuloExistencia;
            this.afectaCostoUltimo = afectaCostoUltimo;
            this.afectaCostoPromedio = afectaCostoPromedio;
            this.vendeSinExistencia = vendeSinExistencia;
            this.subtotal = subtotal;
            this.iva = iva;
            this.ieps = ieps;
            this.idCombo = _idCombo;
        }
        public int idMovimientoAlmacenDetalle { get; private set; }
        public int idMovimientoAlmacen { get; private set; }
        public int idAlmacen { get; private set; }
        public int idArticulo { get; private set; }
        public int consecutivo { get; private set; }
        public decimal cantidad { get; private set; }
        public decimal cantidadExistencia { get; private set; }
        public decimal costoUnitario { get; private set; }
        public int idUnidadMedida { get; private set; }
        public decimal descuento { get; private set; }
        public decimal importe { get; private set; }
        public int entradaArticuloExistencia { get; private set; }
        public int salidaArticuloExistencia { get; private set; }
        public int entradaArticulo { get; private set; }
        public int salidaArticulo { get; private set; }
        public bool afectaCostoUltimo { get; private set; }
        public bool afectaCostoPromedio { get; private set; }
        public bool vendeSinExistencia { get; private set; }
        public decimal subtotal { get; private set; }
        public decimal iva { get; private set; }
        public decimal ieps { get; private set; }

        public int idCombo { get; private set; }
    }
}