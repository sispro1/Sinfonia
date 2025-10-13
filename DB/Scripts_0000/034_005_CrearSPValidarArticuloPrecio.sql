SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.mayo.2018
-- Description:	Validar si se puede guardar el precio
-- =============================================
CREATE PROCEDURE [dbo].[spValidarArticuloPrecio]
	@idArticulo as int,
	@noOrden as int,
	@margen as decimal(18,2),
	@precio as decimal(18,4),
	@cantidad as int,
	@utilidad as decimal(18,2)
AS
BEGIN
	DECLARE @nOrd as int
	DECLARE @mar as decimal(18,2)
	DECLARE @pre as decimal(18,4)
	DECLARE @cant as int
	DECLARE @uti as decimal(18,2)
	DECLARE @res as int
	SET @res = 1
	
	DECLARE precios_cursor CURSOR
		FOR SELECT  no_orden,
					margen_utilidad,
					precio_venta,
					cantidad,
					utilidad
			FROM articulo_precio WHERE id_articulo = @idArticulo
	OPEN precios_cursor
	FETCH NEXT FROM precios_cursor
	INTO @nOrd, @mar, @pre, @cant, @uti
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF @noOrden > @nOrd
		BEGIN
			IF @utilidad >= @uti
				SET @res = -1
			IF @precio >= @pre
				SET @res = -1
			IF @cantidad <= @cant
				SET @res = -1
			IF @margen >= @mar
				SET @res = -1
		END
		IF @noOrden < @nOrd
		BEGIN
			IF @utilidad <= @uti
				SET @res = -1
			IF @precio <= @pre
				SET @res = -1
			IF @cantidad >= @cant
				SET @res = -1
			IF @margen <= @mar
				SET @res = -1
		END
		FETCH NEXT FROM precios_cursor
		INTO @nOrd, @mar, @pre, @cant, @uti
	END
	CLOSE precios_cursor
	DEALLOCATE precios_cursor
	
	SELECT @res AS res
END