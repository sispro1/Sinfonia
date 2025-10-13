/****** Object:  View [dbo].[VtKardex]    Script Date: 13/04/2019 02:51:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER VIEW [dbo].[VtKardex]
AS
select 
	mc.id_sucursal,
	mad.id_articulo,
	a.clave as claveArt,
	a.id_agrupador_articulo,
	a.id_linea_negocio,
	a.id_subcategoria,
	mc.id_movimiento_almacen,
	mc.fecha_registro,
	mat.clave,
	folio,
	mad.id_movimiento_almacen_detalle,
	mc.id_movimiento_almacen_tipo,
	(SELECT CASE 
		WHEN
			(ISNULL((select id_unidad_medida from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo),0) = (select id_unidad_compra from articulo where id_articulo = mad.id_articulo) )  
		THEN
			(ISNULL((select (cantidad * relacion_venta) / relacion_compra  from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 1 or id_movimiento_almacen_tipo = 2 or id_movimiento_almacen_tipo = 4
			or id_movimiento_almacen_tipo = 6 or id_movimiento_almacen_tipo = 7 or id_movimiento_almacen_tipo = 8 or id_movimiento_almacen_tipo = 14) ),0) )
		ELSE 
			(ISNULL((select  cantidad   from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 1 or id_movimiento_almacen_tipo = 2 or id_movimiento_almacen_tipo = 4
			or id_movimiento_almacen_tipo = 6 or id_movimiento_almacen_tipo = 7 or id_movimiento_almacen_tipo = 8 or id_movimiento_almacen_tipo = 14) ),0) ) END ) as EntradasU,
	(SELECT CASE 
		WHEN
			(ISNULL((select id_unidad_medida from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo),0) = (select id_unidad_compra from articulo where id_articulo = mad.id_articulo) )  
		THEN
			(ISNULL((select (cantidad * relacion_venta) / relacion_compra  from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 3 or id_movimiento_almacen_tipo = 5 or id_movimiento_almacen_tipo = 9
			or id_movimiento_almacen_tipo = 10 or id_movimiento_almacen_tipo = 11 or id_movimiento_almacen_tipo = 12 
			or id_movimiento_almacen_tipo = 13 or id_movimiento_almacen_tipo = 15)),0) )
		ELSE 
			(ISNULL((select  cantidad   from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 3 or id_movimiento_almacen_tipo = 5 or id_movimiento_almacen_tipo = 9
			or id_movimiento_almacen_tipo = 10 or id_movimiento_almacen_tipo = 11 or id_movimiento_almacen_tipo = 12 
			or id_movimiento_almacen_tipo = 13 or id_movimiento_almacen_tipo = 15) ),0) ) END ) as SalidasU,
		costo_unitario,
		costo_promedio,
		(SELECT CASE 
		WHEN
			(ISNULL((select id_unidad_medida from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo),0) = (select id_unidad_compra from articulo where id_articulo = mad.id_articulo) )  
		THEN
			(ISNULL((select costo_unitario*((cantidad * relacion_venta) / relacion_compra)  from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 1 or id_movimiento_almacen_tipo = 2 or id_movimiento_almacen_tipo = 4
			or id_movimiento_almacen_tipo = 6 or id_movimiento_almacen_tipo = 7 or id_movimiento_almacen_tipo = 8 or id_movimiento_almacen_tipo = 14) ),0) )
		ELSE 
			(ISNULL((select  costo_unitario*cantidad   from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 1 or id_movimiento_almacen_tipo = 2 or id_movimiento_almacen_tipo = 4
			or id_movimiento_almacen_tipo = 6 or id_movimiento_almacen_tipo = 7 or id_movimiento_almacen_tipo = 8 or id_movimiento_almacen_tipo = 14) ),0) ) END ) as Entradas,
		(SELECT CASE 
		WHEN
			(ISNULL((select id_unidad_medida from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo),0) = (select id_unidad_compra from articulo where id_articulo = mad.id_articulo) )  
		THEN
			(ISNULL((select costo_unitario*((cantidad * relacion_venta) / relacion_compra)  from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 3 or id_movimiento_almacen_tipo = 5 or id_movimiento_almacen_tipo = 9
			or id_movimiento_almacen_tipo = 10 or id_movimiento_almacen_tipo = 11 or id_movimiento_almacen_tipo = 12 or id_movimiento_almacen_tipo = 15) ),0) )
		ELSE 
			(ISNULL((select  costo_unitario*cantidad   from movimiento_almacen mcc LEFT JOIN 
			movimiento_almacen_detalle madd ON madd.id_movimiento_almacen = mcc.id_movimiento_almacen LEFT JOIN
			articulo a ON madd.id_articulo= a.id_articulo
			where mad.id_movimiento_almacen_detalle = madd.id_movimiento_almacen_detalle  and mad.id_articulo= madd.id_articulo and 
			(id_movimiento_almacen_tipo = 3 or id_movimiento_almacen_tipo = 5 or id_movimiento_almacen_tipo = 9
			or id_movimiento_almacen_tipo = 10 or id_movimiento_almacen_tipo = 11 or id_movimiento_almacen_tipo = 12  or id_movimiento_almacen_tipo = 15) ),0) ) END ) as Salidas,

		existencia_al_momento as existencia_al_momento,
		(existencia_al_momento * costo_unitario) as existencia_valor,
		al.id_almacen,
		al.clave as almacen,
		a.relacion_venta,
		um.descripcion

from	movimiento_almacen mc LEFT JOIN 
		movimiento_almacen_detalle mad ON mad.id_movimiento_almacen = mc.id_movimiento_almacen LEFT JOIN
		movimiento_almacen_tipo mat ON mat.id_movimiento_almacen_tipo = mc.id_movimiento_almacen_tipo lEFT JOIN 
		articulo a ON mad.id_articulo=a.id_articulo LEFT JOIN
		almacen al ON al.id_almacen = mc.id_almacen LEFT JOIN 
		unidad_medida um ON um.id_unidad_medida = a.id_unidad_venta

GO


