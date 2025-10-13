GO

/****** Object:  StoredProcedure [dbo].[spConsultaReglasMovimientoAlmacen]    Script Date: 18/07/2018 10:24:41 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-18
-- Description:	Obtiene las reglas del movimiento almacen indicado
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaReglasMovimientoAlmacen]
	@idMovimientoAlmacenTipo AS INT
AS
BEGIN
	SELECT 
		r.id_reglas_movimiento_almacen,
		r.id_movimiento_almacen_tipo,
		r.entrada_articulo,
		r.salida_articulo,
		r.entrada_articulo_existencia,
		r.salida_articulo_existencia,
		r.afecta_costo_ultimo,
		r.afecta_costo_promedio,
		r.factor,
		mat.clave,
		mat.es_entrada
	FROM 
		reglas_movimiento_almacen r
		LEFT JOIN movimiento_almacen_tipo mat ON r.id_movimiento_almacen_tipo = mat.id_movimiento_almacen_tipo
	WHERE 
		r.id_movimiento_almacen_tipo = @idMovimientoAlmacenTipo
END

GO


