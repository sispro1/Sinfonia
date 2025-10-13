SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-18
-- Description:	Guardar id_referencia_detalle
-- =============================================
-- =============================================
-- Author:		Marco Gonzalez
-- Mod date: 2018-09-08
-- Description:	Error dividir entre 0 en costo promedio
-- =============================================
-- =============================================
-- Author:		Marco Gonzalez
-- Mod date:	2018-09-21
-- Description:	Si la unidad es de venta, mutiplica el costo unitario por relacion venta
-- =============================================
-- =============================================
-- Author:		Marco Gonzalez
-- Mod date:	2018-10-05
-- Description:	Actualizar fecha ultima compra
-- =============================================
-- =============================================
-- Author:		Saúl Cruces
-- Mod date:	27.octubre.2018
-- Description:	Guardar existencia_al_momento
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarMAD]
	@idMovimientoAlm AS INT,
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
	DECLARE @existenciaActual AS DECIMAL(18,2)
	DECLARE @vendeSinExistencia	AS	BIT
	DECLARE @subtotal AS DECIMAL(18,2)
	DECLARE @iva AS DECIMAL(18,2)
	DECLARE @ieps AS DECIMAL(18,2)
	DECLARE cMAD CURSOR
		FOR SELECT * FROM @tablaDetalles
	OPEN cMAD
	FETCH NEXT FROM cMAD
	INTO @idMovimientoAlmacenDetalle,@idMovimientoAlmacen,@idAlmacen,@idArticulo,
		@consecutivo,@cantidad,@cantidadExistencia,@costoUnitario,@idUnidadMedida,@descuento,@importe,
		@entradaArticuloExistencia,@salidaArticuloExistencia,@entradaArticulo,
		@salidaArticulo,@afectaCostoUltimo,@afectaCostoPromedio,@vendeSinExistencia,
		@subtotal,@iva,@ieps
	WHILE @@FETCH_STATUS = 0
    BEGIN
		IF(@idMovimientoAlmacenDetalle = 0)
		BEGIN
			SET @idMovimientoAlmacenDetalle = NULL;
		END
		--EXISTENCIA
		SET @existenciaActual = 0
		SELECT @existenciaActual = ISNULL([existencia_actual],0) FROM [articulo_existencia] WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
		IF @vendeSinExistencia = 0
		BEGIN
			SET @existenciaActual = @existenciaActual + @cantidadExistencia;
			UPDATE [articulo_existencia]
			SET [existencia_actual] = @existenciaActual,
				[total_entradas] = [total_entradas] + @entradaArticuloExistencia,
				[total_salidas] = [total_salidas] + @salidaArticuloExistencia
			WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
		END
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
			   ,[ingresado]
			   ,[id_referencia_detalle]
			   ,[existencia_al_momento]
			   ,[subtotal]
			   ,[iva]
			   ,[ieps])
		 VALUES
			   (@idMovimientoAlm
			   ,@idAlmacen
			   ,@idArticulo
			   ,@consecutivo
			   ,ABS(@cantidad)
			   ,ABS(@costoUnitario)
			   ,@idUnidadMedida
			   ,@descuento
			   ,@importe
			   ,0
			   ,@idMovimientoAlmacenDetalle
			   ,@existenciaActual
			   ,@subtotal
			   ,@iva
			   ,@ieps)
        --ARTICULO
        DECLARE @costoAcumulado AS DECIMAL(18,2)
        DECLARE @costoPromedio AS DECIMAL(18,2)
        DECLARE @costoUltimo AS DECIMAL(18,2)
        DECLARE @tEnt AS INT
		DECLARE @idUnidadVenta AS INT
		DECLARE @relacionVenta AS DECIMAL(18,2)
        SELECT @costoAcumulado = ISNULL([costo_acumulado], 0),
				@costoPromedio = ISNULL([costo_promedio], 0),
				@costoUltimo = ISNULL([costo_ultimo], 0),
				@tEnt = ISNULL([total_entradas], 0),
				@idUnidadVenta = [id_unidad_venta],
				@relacionVenta = [relacion_venta]
        FROM [articulo] WHERE [id_articulo] = @idArticulo
        IF @afectaCostoPromedio = 1
        BEGIN
			
			IF(@idUnidadMedida = @idUnidadVenta)
			BEGIN
				SET @costoUnitario = @costoUnitario * @relacionVenta
			END

			SET @costoAcumulado = @costoAcumulado + @costoUnitario
			IF((@tEnt + @entradaArticulo) != 0)
			BEGIN
				SET @costoPromedio = @costoAcumulado / (@tEnt + @entradaArticulo)
			END
			ELSE
			BEGIN
				SET @costoPromedio = 0;
			END
			IF @afectaCostoUltimo = 1
			BEGIN
				SET @costoUltimo = ABS(@costoUnitario)
			END
		END

		DECLARE @fecha DATETIME
		SET @fecha = GETDATE()

		UPDATE [articulo]
		SET [total_entradas] = ISNULL([total_entradas], 0) + @entradaArticulo,
			[total_salidas] = ISNULL([total_salidas], 0) + @salidaArticulo,
			[costo_acumulado] = @costoAcumulado,
			[costo_promedio] = @costoPromedio,
			[costo_ultimo] = @costoUltimo,
			[fecha_ultima_modificacion] = @fecha
		WHERE [id_articulo] = @idArticulo

		DECLARE @esCompra BIT
		SELECT @esCompra = (CASE id_movimiento_almacen_tipo WHEN 1 THEN 1 ELSE 0 END) FROM movimiento_almacen WHERE id_movimiento_almacen = @idMovimientoAlm 
		IF(@esCompra = 1)
		BEGIN
			UPDATE 
				[articulo]
			SET
				[fecha_ultima_compra] = @fecha
			WHERE
				[id_articulo] = @idArticulo
		END


		FETCH NEXT FROM cMAD
		INTO @idMovimientoAlmacenDetalle,@idMovimientoAlmacen,@idAlmacen,@idArticulo,
			@consecutivo,@cantidad,@cantidadExistencia,@costoUnitario,@idUnidadMedida,@descuento,@importe,
			@entradaArticuloExistencia,@salidaArticuloExistencia,@entradaArticulo,
			@salidaArticulo,@afectaCostoUltimo,@afectaCostoPromedio,@vendeSinExistencia,
			@subtotal,@iva,@ieps
    END
    CLOSE cMAD
    DEALLOCATE cMAD
	SELECT CAST(1 AS BIT) AS 'ok'
END