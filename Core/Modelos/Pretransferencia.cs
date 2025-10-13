using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class Pretransferencia
    {
        public int id_pretransferencia { get; private set; }
        public int id_sucursal { get; private set; }
        public String folio { get; private set; }
        public String observaciones { get; private set; }
        public Decimal subtotal { get; private set; }
        public Decimal? descuento { get; private set; }
        public Decimal total_neto { get; private set; }
        public DateTime fecha_registro { get; private set; }
        public int id_sucursal_origen { get; private set; }
        public DateTime? fecha_cancelado { get; private set; }
        public DateTime? fecha_fin_vigencia { get; private set; }
        public int id_estado { get; private set; }
        public int id_transferencia_entrada { get; private set; }
        public String errores { get; private set; }
        public List<PretransferenciaDetalle> articulos { get; private set; }

        public Pretransferencia( int id_pretransferencia, int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal? descuento, Decimal total_nuevo, DateTime fecha_registro,
             int id_sucursal_origen, DateTime? fecha_cancelado, DateTime? fecha_fin_vigencia, int id_estado, int id_transferencia_entrada)
        {
            this.id_pretransferencia = id_pretransferencia;
            this.id_sucursal = id_sucursal;
            this.folio = folio;
            this.observaciones = observaciones;
            this.subtotal = subtotal;
            this.descuento = descuento;
            this.total_neto = total_nuevo;
            this.fecha_registro = fecha_registro;
            this.id_sucursal_origen = id_sucursal_origen;
            this.fecha_cancelado = fecha_cancelado;
            this.fecha_fin_vigencia = fecha_fin_vigencia;
            this.id_estado = id_estado;
            this.id_transferencia_entrada = id_transferencia_entrada;
        }

        public Pretransferencia(int id_pretransferencia, int id_sucursal, String folio, String observaciones, Decimal subtotal, Decimal? descuento, Decimal total_nuevo, DateTime fecha_registro,
             int id_sucursal_origen, DateTime? fecha_cancelado, DateTime? fecha_fin_vigencia, int idEstado, int id_transferencia_entrada, List<PretransferenciaDetalle> articulos)
        {
            this.id_pretransferencia = id_pretransferencia;
            this.id_sucursal = id_sucursal;
            this.folio = folio;
            this.observaciones = observaciones;
            this.subtotal = subtotal;
            this.descuento = descuento;
            this.total_neto = total_nuevo;
            this.fecha_registro = fecha_registro;
            this.id_sucursal_origen = id_sucursal_origen;
            this.fecha_cancelado = fecha_cancelado;
            this.fecha_fin_vigencia = fecha_fin_vigencia;
            this.id_estado = id_estado;
            this.id_transferencia_entrada = id_transferencia_entrada;
            this.articulos = articulos;
        }

        public void setArticulos(List<PretransferenciaDetalle> articulos)
        {
            this.articulos = articulos;
        }

        public Pretransferencia(String errores)
        {
            this.errores = errores;
        }

        public bool isSuccess()
        {
            return string.IsNullOrWhiteSpace(errores);
        }
    }
}
