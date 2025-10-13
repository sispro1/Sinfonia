using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Modelos
{
    public class AuditoriaDetalle
    {
        public AuditoriaDetalle(int _idAuditoria, int _idAlmacen,int _idAuditoriaDetalle, int _id_Articulo, Decimal _ex_total_inicio, Decimal _ex_actual_conteo, Decimal _ex_apartado_conteo, Decimal _ex_venta_conteo, Decimal _ex_total_conteo, Decimal _ex_auditoria, Decimal _diferencia, String _articulo, String _clave, String _unidad_medida, Decimal _relacion_venta, Decimal _costo_promedio, String _clave_familia)
        {
            clave = _clave;
            articulo = _articulo;
            idAuditoria = _idAuditoria;
	        idAlmacen = _idAlmacen;
			idAuditoriaDetalle = _idAuditoriaDetalle;
            id_Articulo = _id_Articulo;
            ex_total_inicio = _ex_total_inicio;
            ex_actual_conteo = _ex_actual_conteo;
            ex_apartado_conteo = _ex_apartado_conteo;
            ex_venta_conteo = _ex_venta_conteo;
            ex_total_conteo = _ex_total_conteo;
            ex_auditoria = _ex_auditoria;
            diferencia = _diferencia;
	        unidad_medida = _unidad_medida;
	        relacion_venta = _relacion_venta;
			costo_promedio = _costo_promedio;
	        clave_familia = _clave_familia;
			
        }
        public String clave { get; private set; }
        public String articulo { get; private set; }
        public int idAuditoria { get; private set; }
        public int idAlmacen { get; private set; }
        public int idAuditoriaDetalle { get; private set; }
        public int id_Articulo { get; private set; }
        public Decimal ex_actual_inicio { get; private set; }
        public Decimal ex_apartado_inicio { get; private set; }
        public Decimal ex_venta_inicio { get; private set; }
        public Decimal ex_total_inicio { get; private set; }
        public Decimal ex_actual_conteo { get; private set; }
        public Decimal ex_apartado_conteo { get; private set; }
        public Decimal ex_venta_conteo { get; private set; }
        public Decimal ex_total_conteo { get; private set; }
        public Decimal ex_auditoria { get; private set; }
        public Decimal diferencia { get; set; }
        public String unidad_medida { get; private set; }
        public Decimal relacion_venta { get; private set; }
        public Decimal costo_promedio { get; private set; }
        public String clave_familia { get; private set; }
    }
}
