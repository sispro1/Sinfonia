SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 09.Agosto.2018
-- Description:	Obtener todas las promociones activas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaListaPromocionesActivas]
AS
BEGIN
	SELECT	p.id_promocion,
			id_sucursal,
			p.clave,
			p.nombre,
			id_promocion_tipo,
			id_promocion_condicion,
			id_promocion_aplicacion,
			vigencia_inicio,
			vigencia_fin,
			promos_por_venta,
			visible_en_pv,
			acumulable,
			limite_sucursal,
			p.activo,
			ISNULL(nombre_imagen, '') AS nombre_imagen,
			id_proveedor,
			(SELECT COUNT(*) FROM promocion_venta pv WHERE pv.id_promocion = p.id_promocion) AS promosVendidas
			FROM promocion p
			LEFT JOIN promocion_imagen pi ON p.id_promocion = pi.id_promocion
			WHERE activo = 1 AND (SELECT COUNT(*) FROM promocion_venta pv WHERE pv.id_promocion = p.id_promocion) < p.limite_sucursal
END