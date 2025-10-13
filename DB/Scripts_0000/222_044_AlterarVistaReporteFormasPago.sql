
/****** Object:  View [dbo].[VtReporteTotalesPorPago]    Script Date: 03/05/2019 01:46:16 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--Carlos Negrete
ALTER VIEW [dbo].[VtReporteTotalesPorPago]
AS
	SELECT	mc.fecha_registro,
			no_caja,
			ISNULL(u.nombre,'--')as nombre ,
			folio,
			importe_total,
			mc.id_forma_pago,
			fp.descripcion,
			mc.id_movimiento_caja_tipo,
			mct.nombre as tipo,
			mc.id_movimiento_caja_concepto,
			mcc.nombre as concepto,
			mc.id_sucursal,
			fp.activo
	from	movimiento_caja  mc LEFT JOIN 
			caja c ON c.id_caja = mc.id_caja LEFT JOIN 
			usuario u ON u.id_caja_actual= mc.id_caja lEFT JOIN
			forma_pago fp ON mc.id_forma_pago= fp.id_forma_pago LEFT JOIN
			movimiento_caja_tipo mct ON mct.id_movimiento_caja_tipo = mc.id_movimiento_caja_tipo LEFT JOIN
			movimiento_caja_concepto mcc ON mcc.id_movimiento_caja_concepto = mc.id_movimiento_caja_concepto

GO


