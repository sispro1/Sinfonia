/****** Object:  StoredProcedure [dbo].[spGuardaOferta]    Script Date: 17/06/2018 08:25:39 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 07/06/2018
-- Description:	Guarda Oferta
-- =============================================

-- =============================================
-- Author Modificación:		Carolina Franco
-- Create date: 17/06/2018
-- Description:	Se agrego cantidad min y max
-- =============================================
ALTER PROCEDURE [dbo].[spGuardaOferta]
	@IdArticulo as int,
	@noOrden as decimal(18,2),
	@MargenUtilidad as decimal(18,2),
	@PrecioVenta as decimal(18,2),
	@CantidadMin as decimal(18,4),
	@CantidadMax as decimal(18,4),
	@Utilidad as decimal(18,2),
	@FechaInicio as DateTime,
	@FechaTermino as DateTime
AS
BEGIN
	INSERT INTO articulo_oferta
           (id_articulo,
		   no_orden,
		   margen_utilidad,
		   precio_venta,
		   cantidad_min,
		   cantidad_max,
		   utilidad,
		   fecha_inicio,
		   fecha_termino,
		   fecha_alta,
		   activo)
     VALUES
			(@IdArticulo,
			@noOrden,
			@MargenUtilidad,
			@PrecioVenta,
			@CantidadMin,
			@CantidadMax,
			@Utilidad,
			@FechaInicio,
			@FechaTermino,
			GETDATE(),
			1)

	SELECT id_articulo_oferta FROM articulo_oferta WHERE id_articulo = @idArticulo 
END