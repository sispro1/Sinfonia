
-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Abril 2019
-- Description:	SP
-- =============================================

ALTER VIEW [dbo].[VtReporteVentaUtilidad]
AS
	select	 
		ma.id_movimiento_almacen,
		ma.id_sucursal,
		s.clave_sucursal,
		al.clave as clave_almacen,
		mad.id_articulo, 
		a.id_agrupador_articulo,
		a.id_subcategoria,
		a.id_linea_negocio,
		a.desc_super,
		a.clave as clave_articulo,
		agp.clave as agrupador_clave,
		ma.fecha_registro,
		ma.id_movimiento_almacen_tipo,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.cantidad * -1) WHEN 12 THEN (mad.cantidad) END as cantidad,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.cantidad / a.relacion_venta) * -1 WHEN 12 THEN (mad.cantidad / a.relacion_venta) END as cantidad_uc,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (a.costo_ultimo / a.relacion_venta * -1) WHEN 12 THEN (a.costo_ultimo / a.relacion_venta) END as costo_ultimo,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN ISNULL(mad.costo, 0) * -1 WHEN 12 THEN ISNULL(mad.costo, 0) END as costo,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.subtotal * -1) WHEN 12 THEN (mad.subtotal) END as total_venta,
		1.00 as utilidad_brutal, 
		0 as utilidad_porcentaje,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (ISNULL(mad.costo, 0) + (ISNULL(mad.costo, 0) * (mad.tasa_iva / 100.0)) + (ISNULL(mad.costo, 0) * (mad.tasa_ieps / 100.0))) * -1 WHEN 12 THEN (ISNULL(mad.costo, 0) + (ISNULL(mad.costo, 0) * (mad.tasa_iva / 100.0)) + (ISNULL(mad.costo, 0) * (mad.tasa_ieps / 100.0))) END as costo_neto,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.importe * -1) WHEN 12 THEN mad.importe END as total_venta_neta,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.ieps * -1) WHEN 12 THEN mad.ieps END as Ieps,
		CASE ma.id_movimiento_almacen_tipo WHEN 7 THEN (mad.iva * -1) WHEN 12 THEN mad.iva END as Iva,
		mad.id_almacen,
		ln.descripcion as linea,
		CASE 
			WHEN mad.importe != 0 THEN '--' 
			ELSE 
			(
				select 
					p.clave 
				from 
					promocion_venta pv join promocion p on pv.id_promocion = p.id_promocion
				where 
					id_ticket = mad.id_movimiento_almacen and id_articulo_regalo = mad.id_articulo
			)
		END as promocion
	from	
		movimiento_almacen as ma LEFT JOIN movimiento_almacen_detalle as mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen
		LEFT JOIN articulo as a ON mad.id_articulo = a.id_articulo 
		LEFT JOIN agrupador_articulo as agp ON a.id_agrupador_articulo = agp.id_agrupador_articulo 
		LEFT JOIN sucursal s ON ma.id_sucursal = s.id_sucursal 
		LEFT JOIN almacen as al ON mad.id_almacen = al.id_almacen
		LEFT JOIN linea_negocio as ln ON ln.id_linea_negocio = a.id_linea_negocio
	where 
		ma.id_movimiento_almacen_tipo in (12, 7) -- Para reportar ventas y devoluciones
GO


