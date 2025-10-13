--Carlos Negrete
CREATE VIEW [dbo].[VtReporteVenta]
AS
	SELECT	
		fecha_registro,
		convert(datetime, mc.fecha_registro,103)as fecha,
		convert(datetime, mc.fecha_registro,108)as hora,
		caja.no_caja,
		folio,
		subtotal,
		dbo.fnCalcularIvaTotaldeCompra(mc.id_movimiento_almacen) as iva , 
		dbo.fnCalcularIEPSTotaldeCompra(mc.id_movimiento_almacen) as ieps,
		total_neto,
		mc.id_sucursal,
		mc.id_caja
	from movimiento_almacen mc LEFT JOIN 
	caja ON caja.id_caja = mc.id_caja 
	where id_movimiento_almacen_tipo =12




GO


