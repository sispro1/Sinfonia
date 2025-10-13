GO

/****** Object:  StoredProcedure [dbo].[spConsultaCatalogoCompletoPrecioAgrupador]    Script Date: 12/06/2018 14:08:43 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-06-12
-- Description:	Consultar precios por idAgrupadorArticulo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoPrecioAgrupadorPorAgrupador]
	@idAgrupadorArticulo AS	INT
AS
BEGIN
	SELECT
		pa.id_precio_agrupador AS idPrecioAgrupador,
		pa.id_agrupador_articulo AS idAgrupador,
		agrupador_articulo.clave AS Clave,
		agrupador_articulo.descripcion AS Nombre,
		pa.nivel_precio AS Nivel,
		pa.cantidad AS Cantidad,
		pa.fecha_alta AS fechaAlta,
		pa.activo AS Activo
	FROM precio_agrupador pa
		LEFT JOIN agrupador_articulo ON agrupador_articulo.id_agrupador_articulo = pa.id_agrupador_articulo
	WHERE
		pa.id_agrupador_articulo = @idAgrupadorArticulo AND
		pa.activo = 1
	ORDER BY
		pa.nivel_precio ASC
END
GO


