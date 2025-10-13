SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 06.julio.2018
-- Description:	Guardar movimiento almacén detalle
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarMAD]
	@tablaDetalles MovimientoAlmacenDetalle READONLY
AS
BEGIN
	DECLARE @idMovimientoAlmacenDetalle AS INT
	DECLARE @idMovimientoAlmacen AS INT
    DECLARE @idAlmacen AS INT
    DECLARE @idArticulo AS INT
    DECLARE @consecutivo AS INT
    DECLARE @cantidad AS DECIMAL(18,2)
	DECLARE @cantidadExistencia AS DECIMAL(18,2)
    DECLARE @costoUnitario AS DECIMAL(18,2)
    DECLARE @idUnidadMedida AS INT
    DECLARE @descuento AS DECIMAL(18,2)
    DECLARE @importe AS DECIMAL(18,2)
    DECLARE @entradaArticuloExistencia AS INT
    DECLARE @salidaArticuloExistencia AS INT
    DECLARE @entradaArticulo AS INT
    DECLARE @salidaArticulo AS INT
    DECLARE @afectaCostoUltimo AS TINYINT
	DECLARE @afectaCostoPromedio AS TINYINT
	DECLARE cMAD CURSOR
		FOR SELECT * FROM @tablaDetalles
	OPEN cMAD
	FETCH NEXT FROM cMAD
	INTO @idMovimientoAlmacenDetalle,@idMovimientoAlmacen,@idAlmacen,@idArticulo,
		@consecutivo,@cantidad,@cantidadExistencia,@costoUnitario,@idUnidadMedida,@descuento,@importe,
		@entradaArticuloExistencia,@salidaArticuloExistencia,@entradaArticulo,
		@salidaArticulo,@afectaCostoUltimo,@afectaCostoPromedio
	WHILE @@FETCH_STATUS = 0
    BEGIN
		--MOVIMIENTO ALMACEN DETALLE
		INSERT INTO [movimiento_almacen_detalle]
			([id_movimiento_almacen]
			   ,[id_almacen]
			   ,[id_articulo]
			   ,[consecutivo]
			   ,[cantidad]
			   ,[costo_unitario]
			   ,[id_unidad_medida]
			   ,[descuento]
			   ,[importe]
			   ,[ingresado])
		 VALUES
			   (@idMovimientoAlmacen
			   ,@idAlmacen
			   ,@idArticulo
			   ,@consecutivo
			   ,ABS(@cantidad)
			   ,ABS(@costoUnitario)
			   ,@idUnidadMedida
			   ,@descuento
			   ,@importe
			   ,0)
        --EXISTENCIA
		UPDATE [articulo_existencia]
		SET [existencia_actual] = [existencia_actual] + @cantidadExistencia,
			[total_entradas] = [total_entradas] + @entradaArticuloExistencia,
			[total_salidas] = [total_salidas] + @salidaArticuloExistencia
		WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
        --ARTICULO
        DECLARE @costoAcumulado AS DECIMAL(18,2)
        DECLARE @costoPromedio AS DECIMAL(18,2)
        DECLARE @costoUltimo AS DECIMAL(18,2)
        DECLARE @tEnt AS INT
        SELECT @costoAcumulado = ISNULL([costo_acumulado], 0),
				@costoPromedio = ISNULL([costo_promedio], 0),
				@costoUltimo = ISNULL([costo_ultimo], 0),
				@tEnt = ISNULL([total_entradas], 0)
        FROM [articulo] WHERE [id_articulo] = @idArticulo
        IF @afectaCostoPromedio = 1
        BEGIN
			SET @costoAcumulado = @costoAcumulado + @costoUnitario
			SET @costoPromedio = @costoAcumulado / (@tEnt + @entradaArticulo)
			IF @afectaCostoUltimo = 1
			BEGIN
				SET @costoUltimo = ABS(@costoUnitario)
			END
		END
		UPDATE [articulo]
		SET [total_entradas] = ISNULL([total_entradas], 0) + @entradaArticulo,
			[total_salidas] = ISNULL([total_salidas], 0) + @salidaArticulo,
			[costo_acumulado] = @costoAcumulado,
			[costo_promedio] = @costoPromedio,
			[costo_ultimo] = @costoUltimo,
			[fecha_ultima_modificacion] = GETDATE()
		WHERE [id_articulo] = @idArticulo
		FETCH NEXT FROM cMAD
		INTO @idMovimientoAlmacenDetalle,@idMovimientoAlmacen,@idAlmacen,@idArticulo,
			@consecutivo,@cantidad,@cantidadExistencia,@costoUnitario,@idUnidadMedida,@descuento,@importe,
			@entradaArticuloExistencia,@salidaArticuloExistencia,@entradaArticulo,
			@salidaArticulo,@afectaCostoUltimo,@afectaCostoPromedio
    END
    CLOSE cMAD
    DEALLOCATE cMAD
	SELECT CAST(1 AS BIT) AS 'ok'
END