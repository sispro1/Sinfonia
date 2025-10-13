



CREATE VIEW [dbo].[VtReporteVentaUtilidad]
AS
select	mc.fecha_registro,
		mc.id_sucursal,
		s.clave_sucursal,
		al.clave as clave_almacen,
		mad.id_articulo,
		a.id_agrupador_articulo,
		a.id_subcategoria,
		a.id_linea_negocio,
		a.desc_super,
		a.clave as clave_articulo,
		agp.clave as agrupador_clave,
		mad.cantidad,
		((mad.cantidad * a.relacion_compra)/a.relacion_venta) as cantidad_uc,
		((costo_ultimo * a.relacion_compra)/a.relacion_venta*cantidad) as costo,
		(importe) as total_venta,
		(importe-((costo_ultimo * a.relacion_compra)/a.relacion_venta*cantidad)) as utilidad_bruta,
		--((100*importe)/((costo_ultimo * a.relacion_compra)/a.relacion_venta*cantidad))-100 as utilidad_porcentaje, 
		((100*importe)/(((Case costo_ultimo When 0 THEN 1 ELSE cantidad END) * a.relacion_compra)/a.relacion_venta* (Case cantidad When 0 THEN 1 ELSE cantidad END)))-100 as utilidad_porcentaje, 
		(((((costo_ultimo * a.relacion_compra)/a.relacion_venta)))*cantidad+dbo.fnCalcularIEPSTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,1)+dbo.fnCalcularIvaTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,1)) as costo_neto,
		(importe)+dbo.fnCalcularIEPSTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,0)+dbo.fnCalcularIvaTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,0) as total_venta_neta,
		dbo.fnCalcularIEPSTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,0)as Ieps,
		dbo.fnCalcularIvaTotalPorArticulo(mad.id_articulo,mad.id_movimiento_almacen,0) as Iva,
		mc.id_almacen,
		a.costo_ultimo
from	movimiento_almacen_detalle mad LEFT JOIN
		movimiento_almacen mc ON mc.id_movimiento_almacen= mad.id_movimiento_almacen LEFT JOIN
		articulo a ON a.id_articulo = mad.id_articulo LEFT JOIN 
		agrupador_articulo agp ON agp.id_agrupador_articulo = a.id_agrupador_articulo LEFT JOIN
		sucursal s ON s.id_sucursal = mc.id_sucursal LEFT JOIN
		almacen al ON al.id_almacen =mc.id_almacen


GO


