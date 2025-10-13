--Carlos Negrete

CREATE VIEW [dbo].[VtReportePromocion]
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
			id_promocion_aplicacion
	from	promocion p LEFT JOIN 
			promocion_tipo pt ON pt.id_promocion_tipo= p.id_promocion_tipo LEFT JOIN
			sucursal s ON s.id_sucursal = p.id_sucursal



GO


