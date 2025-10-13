SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.agosto.2018
-- Description:	Guardar cotización
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarCotizacion]
	@idSucursal AS INT,
	@idCaja AS INT, 
	@idCliente AS INT,
	@nombreCliente AS NVARCHAR(50),
	@observaciones AS NVARCHAR(100),
	@subtotal AS DECIMAL(18,2),
	@descuento AS DECIMAL(18,2),
	@totalNeto AS DECIMAL(18,2),
	@idUsuario AS INT,
	@tablaArticulos AS CotizacionDetalle READONLY
AS
BEGIN
	BEGIN TRANSACTION
	BEGIN TRY
		--Si no existe el cliente
			IF @idCliente = 0
		SET @idCliente = NULL
		--Guardar cotizacion
		INSERT INTO [dbo].[cotizacion]
				([id_sucursal]
				,[id_caja]
				,[id_cliente]
				,[nombre_cliente]
				,[observaciones]
				,[subtotal]
				,[descuento]
				,[total_neto]
				,[fecha_registro]
				,[id_usuario]
				,[id_venta])
			VALUES
				(@idSucursal
				,@idCaja
				,@idCliente
				,@nombreCliente
				,@observaciones
				,@subtotal
				,@descuento
				,@totalNeto
				,GETDATE()
				,@idUsuario
				,NULL)
		--Variables para guardar cotizacion_detalle
		DECLARE @idCotizacion AS INT
		SET @idCotizacion = SCOPE_IDENTITY()
		DECLARE @idArticulo AS INT
		DECLARE @cantidad AS INT
		DECLARE @idUnidadMedida AS INT
		DECLARE @idAlmacen AS INT
		DECLARE @consecutivo AS INT
		SET @consecutivo = 1
		--Cursor para recorrer los articulos
		DECLARE cArticulos CURSOR
			FOR SELECT idArticulo, cantidad, idUnidadMedida, idAlmacen FROM @tablaArticulos
		OPEN cArticulos
		--Recorrer articulos
		FETCH NEXT FROM cArticulos
		INTO @idArticulo, @cantidad, @idUnidadMedida, @idAlmacen
		WHILE @@FETCH_STATUS = 0
		BEGIN
			--Guardar cotizacion_detalle
			INSERT INTO [dbo].[cotizacion_detalle]
						([id_cotizacion]
						,[id_articulo]
						,[consecutivo]
						,[cantidad]
						,[id_unidad_medida]
						,[id_almacen])
					VALUES
						(@idCotizacion
						,@idArticulo
						,@consecutivo
						,@cantidad
						,@idUnidadMedida
						,@idAlmacen)
			--Aumentar consecutivo
			SET @consecutivo = @consecutivo + 1
			--Actualizar existencia
			UPDATE [dbo].[articulo_existencia]
				SET [existencia_actual] = [existencia_actual] - @cantidad
					,[existencia_apartado] = ISNULL([existencia_apartado], 0) + @cantidad
			WHERE id_articulo = @idArticulo AND id_almacen = @idAlmacen
			FETCH NEXT FROM cArticulos
			INTO @idArticulo, @cantidad, @idUnidadMedida, @idAlmacen
		END
		CLOSE cArticulos
		DEALLOCATE cArticulos
		--Actualizar caja la columna “folio_cotizacion_actual” 
		UPDATE [dbo].[caja]
			SET [folio_cotizacion_actual] = @idCotizacion
		WHERE id_caja = @idCaja
		COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION
		SET @idCotizacion = 0
	END CATCH
	SELECT @idCotizacion AS id_cotizacion
END