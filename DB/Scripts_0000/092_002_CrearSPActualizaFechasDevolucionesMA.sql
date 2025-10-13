GO

/****** Object:  StoredProcedure [dbo].[spActualizaFechasDevolucionesMA]    Script Date: 14/07/2018 12:44:25 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-14
-- Description:	Actualiza las fecha_devuelto de las compras/ventas
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaFechasDevolucionesMA]
	@articulos		AS ArticuloPorMovimiento READONLY
AS
BEGIN
	DECLARE @idArticulo			AS	INT;
	DECLARE @idMovimiento		AS	INT;
	DECLARE @cantidadDevuelta	AS	DECIMAL;
	DECLARE @cantidadTotal		AS	DECIMAL;
	DECLARE @folio				AS	NVARCHAR(12);


	DECLARE cursorArticulos CURSOR FOR
	SELECT * FROM @articulos

	OPEN cursorArticulos

	FETCH NEXT FROM cursorArticulos
	INTO @idMovimiento, @idArticulo

	WHILE @@FETCH_STATUS = 0
	BEGIN
		SELECT 
			@cantidadTotal = CASE WHEN mad.id_unidad_medida = a.id_unidad_compra THEN cantidad * a.relacion_venta ELSE cantidad END 
		FROM 
			movimiento_almacen_detalle mad
			LEFT JOIN articulo a ON mad.id_articulo = a.id_articulo
		WHERE 
			id_movimiento_almacen_detalle = @idMovimiento
		
		SELECT 
			@folio = folio 
		FROM 
			movimiento_almacen ma
			LEFT JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen
		WHERE 
			mad.id_movimiento_almacen_detalle = @idMovimiento;

		SELECT 
			@cantidadDevuelta = SUM(CASE WHEN mad.id_unidad_medida = a.id_unidad_compra THEN cantidad * a.relacion_venta ELSE cantidad END) 
		FROM 
			movimiento_almacen_detalle mad
			LEFT JOIN movimiento_almacen ma ON mad.id_movimiento_almacen = ma.id_movimiento_almacen
			LEFT JOIN articulo a ON mad.id_articulo = a.id_articulo
		WHERE 
			ma.referencia LIKE '%' + @folio + '%' AND
			mad.id_articulo = @idArticulo;
		

		IF(@cantidadDevuelta >= @cantidadTotal)
		BEGIN
			UPDATE 
				movimiento_almacen_detalle
			SET
				fecha_devuelto = GETDATE()
			WHERE
				id_movimiento_almacen_detalle = @idMovimiento;
		END

		FETCH NEXT FROM cursorArticulos
		INTO @idMovimiento, @idArticulo
	END
	CLOSE cursorArticulos;
	DEALLOCATE cursorArticulos;

	SELECT 'OK'

END

GO


