ALTER VIEW [dbo].[VtReporteRecargas]
AS
	select
		r.id_sucursal AS id_suc,
		s.clave_sucursal AS clave_sucursal,
		r.fecha AS fecha_date,
		Convert(DATE, r.fecha) AS fecha,
		Convert(TIME, r.fecha) AS hora,
		ISNULL(a.clave, '--') as articulo,
		(CASE r.id_estatus WHEN 0 THEN 'Si' ELSE 'No' END) AS aplicada,
		ISNULL(ma.folio, '--') AS Documento,
		ISNULL(r.autorizacion, '--') AS autorizacion,
		r.telefono,
		r.monto,
		r.id_estatus AS id_estatus,
		(CASE WHEN r.id_estatus = 0 THEN 'EXITO' WHEN r.id_estatus IS NULL THEN 'Sin Información' ELSE r.descripcion_estatus END) as estatus,
		r.id_caja,
		c.no_caja
	FROM
		recarga r LEFT JOIN recarga_estatus rs on r.id_estatus = rs.id_recarga_estatus
		LEFT JOIN movimiento_almacen ma on r.id_movimiento_almacen = ma.id_movimiento_almacen
		LEFT JOIN movimiento_almacen_detalle mad on ma.id_movimiento_almacen = mad.id_movimiento_almacen
		LEFT JOIN articulo a on mad.id_articulo = a.id_articulo
		LEFT JOIN caja c on r.id_caja = c.id_caja
		JOIN sucursal s on r.id_sucursal = s.id_sucursal

GO


