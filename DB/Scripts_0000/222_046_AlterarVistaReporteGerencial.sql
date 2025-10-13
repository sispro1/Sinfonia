
/****** Object:  View [dbo].[VtReporteGerencial]    Script Date: 11/05/2019 08:38:28 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER VIEW [dbo].[VtReporteGerencial]
AS
	SELECT	convert(NVARCHAR, mc.fecha_registro, 103) as 'fecha',
		convert(char(8), mc.fecha_registro, 108) as 'horaCaptura',
		ISNULL(mc.id_cliente,0)as id_cliente,
		rfc,
		no_caja,
		mc.folio as folio,
		total_neto,
		mc.subtotal, 
		total_iva as iva ,
		total_ieps as ieps,
		id_movimiento_almacen_tipo,
		mc.descuento,
		mc.id_sucursal, 
		mc.id_caja,
		con.folio as folioCon,
		mc.fecha_registro,
		ISNULL(f.folio_fiscal,' ')as folio_fiscal
from	movimiento_almacen mc LEFT JOIN 
		cliente c ON c.id_cliente = mc.id_cliente LEFT JOIN 
		datos_facturacion df ON df.id_datos_facturacion = c.id_datos_facturacion LEFT JOIN
		caja ON caja.id_caja = mc.id_caja LEFT JOIN 
		consolidacion con ON con.id_consolidacion = mc.id_consolidacion LEFT JOIN 
		facturacion f ON f.id_facturacion = mc.id_facturacion

GO


