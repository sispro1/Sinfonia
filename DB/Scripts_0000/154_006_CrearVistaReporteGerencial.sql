--Carlos Negrete
CREATE VIEW [dbo].[VtReporteGerencial]
AS
	SELECT	convert(NVARCHAR, mc.fecha_registro, 103) as 'fecha',
		convert(char(8), mc.fecha_registro, 108) as 'horaCaptura',
		ISNULL(mc.id_cliente,0)as id_cliente,
		rfc,
		no_caja,
		mc.folio as folio,
		total_neto,
		subtotal, 
		dbo.fnCalcularIvaTotaldeCompra(mc.id_movimiento_almacen)as iva ,
		dbo.fnCalcularIEPSTotaldeCompra(mc.id_movimiento_almacen)as ieps,
		id_movimiento_almacen_tipo,
		descuento,
		mc.id_sucursal, 
		mc.id_caja,
		con.folio as folioCon
from	movimiento_almacen mc LEFT JOIN 
		cliente c ON c.id_cliente = mc.id_cliente LEFT JOIN 
		datos_facturacion df ON df.id_datos_facturacion = c.id_datos_facturacion LEFT JOIN
		caja ON caja.id_caja = mc.id_caja LEFT JOIN 
		consolidacion con ON con.id_consolidacion = mc.id_consolidacion
GO


