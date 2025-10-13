USE [pv_sinfonia]
GO

/****** Object:  View [dbo].[VtReportePromocion]    Script Date: 01/12/2018 02:02:02 a.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO






ALTER VIEW [dbo].[VtReportePromocion]
AS
	SELECT	clave, 
			p.id_promocion_tipo, 
			descripcion, 
			p.nombre as promocion,
			(dbo.fnObtenerArticulosPromocion(p.id_promocion)) as articulos,
			(dbo.fnObtenerCantidadesPromocion(p.id_promocion, p.id_promocion_tipo))as cantidades,
			convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
			convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin, 
			limite_sucursal,
			p.id_sucursal,
			s.nombre,
			id_promocion_aplicacion, 
			vigencia_inicio as vigencia
	from	promocion p LEFT JOIN 
			promocion_tipo pt ON pt.id_promocion_tipo= p.id_promocion_tipo LEFT JOIN
			sucursal s ON s.id_sucursal = p.id_sucursal



GO


