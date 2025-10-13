--Carlos Negrete
ALTER VIEW [dbo].[VtReporteRetiros]
AS
	SELECT	
		convert(nvarchar, mc.fecha_registro,103)as fecha,
		mc.id_caja,
		caja.no_caja,
		u.nombre as nombre_caja,
		mc.folio,
		convert(nvarchar, mc.fecha_registro,108)as hora,
		importe_total,
		mct.nombre as tipomc,
		fp.descripcion,
		mc.observaciones,
		mc.id_movimiento_caja_tipo,
		mc.fecha_registro,
		caja.habilitada,
		mc.id_sucursal
	from 
		movimiento_caja mc LEFT JOIN 
		caja ON caja.id_caja = mc.id_caja LEFT JOIN
		movimiento_caja_tipo mct ON mct.id_movimiento_caja_tipo = mc.id_movimiento_caja_tipo LEFT JOIN
		forma_pago fp ON fp.id_forma_pago = mc.id_forma_pago LEFT JOIN
		usuario as u on mc.id_usuario_logueado = u.id_usuario

GO


