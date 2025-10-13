GO

/****** Object:  StoredProcedure [dbo].[spActualizaFechasDevolucionesMA]    Script Date: 19/07/2018 11:14:22 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-19
-- Description:	Modifica campo devuelto en movimiento_almacen
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaDevueltoMovimientoAlmacen]
	@idsMovimientoAlmacen	AS ListaIDs READONLY
AS
BEGIN
	DECLARE @articulosNoDevueltos 	AS	INT;
	DECLARE @idMovimiento			AS	INT;

	DECLARE cursorMov CURSOR FOR
	SELECT * FROM @idsMovimientoAlmacen

	OPEN cursorMov
	FETCH NEXT FROM cursorMov
	INTO @idMovimiento

	WHILE @@FETCH_STATUS = 0
	BEGIN

		SET @articulosNoDevueltos = 0;
		SELECT
			@articulosNoDevueltos = COUNT(*)
		FROM
			movimiento_almacen_detalle mad
			LEFT JOIN movimiento_almacen ma ON mad.id_movimiento_almacen = ma.id_movimiento_almacen
		WHERE
			ma.id_movimiento_almacen = @idMovimiento AND
			mad.fecha_devuelto IS NULL


		IF(@articulosNoDevueltos = 0)
		BEGIN
			UPDATE
				movimiento_almacen
			SET
				devuelto = 1
			WHERE
				id_movimiento_almacen = @idMovimiento
		END

		FETCH  NEXT FROM cursorMov
		INTO @idMovimiento
	END

	SELECT 'OK' AS respuesta

END
GO


