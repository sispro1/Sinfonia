SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.agosto.2018
-- Description:	Actualizar campos afectados por una venta
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarCamposVenta]
	@idMovimientoAlmacen	AS INT, 
	@idCaja					AS INT,
	@tablaArticulos			AS ListaIDs READONLY,
	@idCotizacion			AS INT,
	@idCliente				AS INT,
	@tablaPromociones		AS PromocionDetalle READONLY
AS
BEGIN
	UPDATE [dbo].[caja]
	   SET [folio_ticket_actual] = @idMovimientoAlmacen
	WHERE [id_caja] = @idCaja

	DECLARE @idArticulo AS INT
	DECLARE cArticulos CURSOR
		FOR SELECT id FROM @tablaArticulos
	OPEN cArticulos
	FETCH NEXT FROM cArticulos
	INTO @idArticulo
	WHILE @@FETCH_STATUS = 0
	BEGIN
		UPDATE [dbo].[articulo]
			SET [fecha_ultima_venta] = GETDATE()
		WHERE [id_articulo] = @idArticulo
		FETCH NEXT FROM cArticulos
		INTO @idArticulo
	END
	CLOSE cArticulos
	DEALLOCATE cArticulos

	IF @idCotizacion <> 0
		UPDATE [dbo].[cotizacion]
			SET [id_venta] = @idMovimientoAlmacen
		WHERE [id_cotizacion] = @idCotizacion

	IF @idCliente <> 0
		UPDATE [dbo].[cliente]
			SET [ultima_compra] = GETDATE()
		WHERE [id_cliente] = @idCliente

	DECLARE @idPromocion		AS INT
	DECLARE @idArticuloRegalo	AS INT
	DECLARE @montoCantidad		AS DECIMAL(18,2)
	DECLARE cPromociones CURSOR
		FOR SELECT id_promocion, id_articulo_regalo, monto_cantidad FROM @tablaPromociones
	OPEN cPromociones
	FETCH NEXT FROM cPromociones
	INTO @idPromocion, @idArticuloRegalo, @montoCantidad
	WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO [dbo].[promocion_venta]
				   ([id_promocion]
				   ,[id_ticket]
				   ,[id_articulo_regalo]
				   ,[monto_cantidad]
				   ,[fecha_registro])
			 VALUES
				   (@idPromocion
				   ,@idMovimientoAlmacen
				   ,@idArticuloregalo
				   ,@montoCantidad
				   ,GETDATE())
		FETCH NEXT FROM cPromociones
		INTO @idPromocion, @idArticuloRegalo, @montoCantidad
	END
	CLOSE cPromociones
	DEALLOCATE cPromociones
END
GO