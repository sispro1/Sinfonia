SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--============================================
-- Author:		Saul Cruces
-- Create date: 08.agosto.2018
-- Description:	Obtener lista de promociones regalo activas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaListaPromocionesRegaloActivas]
AS
BEGIN
SELECT	pr.id_promocion,
		art.id_articulo,
		art.clave,
		art.desc_super as descripcion,
		cantidad,
		ISNULL(pr.id_unidad_medida, 0) AS id_unidad_medida,
		ISNULL(um.descripcion,'s/n') AS sUnidad
		FROM promocion_regalo pr 
		LEFT JOIN articulo art ON art.id_articulo = pr.id_articulo
		LEFT JOIN unidad_medida um ON um.id_unidad_medida = pr.id_unidad_medida
		LEFT JOIN promocion p ON p.id_promocion = pr.id_promocion
		WHERE p.activo = 1;
END