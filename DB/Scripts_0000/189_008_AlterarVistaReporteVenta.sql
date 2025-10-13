/****** Object:  View [dbo].[VtReporteVenta]    Script Date: 01/02/2019 01:37:51 p.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO





--Carlos Negrete
ALTER VIEW [dbo].[VtReporteVenta]
AS
	SELECT	
		fecha_registro,
		convert(nvarchar, mc.fecha_registro,103)as fecha_string,
		convert(nvarchar, mc.fecha_registro,108)as hora_string,
		caja.no_caja,
		folio,
		(case  WHEN (devuelto = 1) THEN (SELECT folio from movimiento_almacen where referencia = mc.folio) ELSE (ISNULL((select folio_fiscal FROM facturacion f WHERE mc.id_facturacion = f.id_facturacion),'--')) END) as folio_fiscal,
		subtotal,
		dbo.fnCalcularIvaTotaldeCompra(mc.id_movimiento_almacen,0) as iva , 
		dbo.fnCalcularIEPSTotaldeCompra(mc.id_movimiento_almacen,0) as ieps,
		total_neto,
		mc.id_sucursal,
		mc.id_caja
	from movimiento_almacen mc LEFT JOIN 
	caja ON caja.id_caja = mc.id_caja 
	where id_movimiento_almacen_tipo =12

GO


