-- =============================================
-- Author:		Marco Gonzalez
-- Mod date:	2019-03-09
-- Description:	Se actualizan los decimales que va a tener el costoUnitario
-- =============================================
GO
DROP PROCEDURE spGuardarMAD
GO
DROP PROCEDURE spGuardarMADVentaPV
GO
DROP TYPE MovimientoAlmacenDetalle
GO
CREATE TYPE [dbo].[MovimientoAlmacenDetalle] AS TABLE(
	[idMovimientoAlmacenDetalle] [int] NULL,
	[idMovimientoAlmacen] [int] NULL,
	[idAlmacen] [int] NULL,
	[idArticulo] [int] NULL,
	[consecutivo] [int] NULL,
	[cantidad] [decimal](18, 2) NULL,
	[cantidadExistencia] [decimal](18, 2) NULL,
	[costoUnitario] [decimal](18, 6) NULL,
	[idUnidadMedida] [int] NULL,
	[descuento] [decimal](18, 2) NULL,
	[importe] [decimal](18, 2) NULL,
	[entradaArticuloExistencia] [int] NULL,
	[salidaArticuloExistencia] [int] NULL,
	[entradaArticulo] [int] NULL,
	[salidaArticulo] [int] NULL,
	[afectaCostoUltimo] [tinyint] NULL,
	[afectaCostoPromedio] [tinyint] NULL,
	[vendeSinExistencia] [bit] NULL,
	[subtotal] [decimal](18, 2) NULL,
	[iva] [decimal](18, 2) NULL,
	[ieps] [decimal](18, 2) NULL
)
GO

/****** Object:  StoredProcedure [dbo].[spGuardarMAD]    Script Date: 09/03/2019 08:34:47 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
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
    DECLARE @costoUnitario AS DECIMAL(18,6)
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
	DECLARE @idUnidadMedidaCompra AS INT
	DECLARE @idUnidadMedidaVenta AS INT
	DECLARE @esMayoreo AS BIT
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
		--UNIDADES MEDIDA
		SELECT @idUnidadMedidaVenta = id_unidad_venta, @idUnidadMedidaCompra = id_unidad_compra FROM articulo WHERE id_articulo = @idArticulo
		--ES MAYOREO
		IF @idUnidadMedida = @idUnidadMedidaCompra
			SET @esMayoreo = 1
		ELSE
			SET @esMayoreo = 0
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
			   ,[ieps]
			   ,[es_mayoreo])
		 VALUES
			   (@idMovimientoAlm
			   ,@idAlmacen
			   ,@idArticulo
			   ,@consecutivo
			   ,ABS(@cantidad)
			   ,ABS(@costoUnitario)
			   ,@idUnidadMedidaVenta
			   ,@descuento
			   ,@importe
			   ,0
			   ,@idMovimientoAlmacenDetalle
			   ,@existenciaActual
			   ,@subtotal
			   ,@iva
			   ,@ieps
			   ,@esMayoreo)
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
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[spGuardarMADVentaPV]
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
    DECLARE @costoUnitario AS DECIMAL(18,6)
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
	DECLARE @vendeSinExistencia AS BIT
	DECLARE @subtotal AS DECIMAL(18,2)
	DECLARE @iva AS DECIMAL(18,2)
	DECLARE @ieps AS DECIMAL(18,2)
	DECLARE @idUnidadMedidaCompra AS INT
	DECLARE @idUnidadMedidaVenta AS INT
	DECLARE @esMayoreo AS BIT

	--Variables Receta
	DECLARE @pideReceta AS TINYINT
	DECLARE @idArticuloAdicionales AS INT

	CREATE TABLE #tblTempArtsReceta (id_articulo INT, id_movimiento_almacen_detalle INT)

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
		--UNIDADES MEDIDA
		SELECT @idUnidadMedidaVenta = id_unidad_venta, @idUnidadMedidaCompra = id_unidad_compra FROM articulo WHERE id_articulo = @idArticulo
		--ES MAYOREO
		IF @idUnidadMedida = @idUnidadMedidaCompra
			SET @esMayoreo = 1
		ELSE
			SET @esMayoreo = 0
		--EXISTENCIA_AL_MOMENTO
		SET @existenciaActual = 0
		SELECT @existenciaActual = ISNULL([existencia_actual],0) FROM [articulo_existencia] WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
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
			   ,[ieps]
			   ,[es_mayoreo])
		 VALUES
			   (@idMovimientoAlm
			   ,@idAlmacen
			   ,@idArticulo
			   ,@consecutivo
			   ,ABS(@cantidad)
			   ,ABS(@costoUnitario)
			   ,@idUnidadMedidaVenta
			   ,@descuento
			   ,@importe
			   ,0
			   ,@idMovimientoAlmacenDetalle
			   ,@existenciaActual
			   ,@subtotal
			   ,@iva
			   ,@ieps
			   ,@esMayoreo)

		--Revisar si pide receta
		SELECT @idArticuloAdicionales = id_articulo_adicionales FROM articulo WHERE id_articulo = @idArticulo
		SELECT @pideReceta = pide_receta FROM articulo_adicionales WHERE id_articulo_adicionales = @idArticuloAdicionales
		IF @pideReceta = 1
			INSERT INTO #tblTempArtsReceta VALUES(@idArticulo, SCOPE_IDENTITY())
		--EXISTENCIA
		IF @vendeSinExistencia = 0
			UPDATE [articulo_existencia]
			SET [existencia_venta] = [existencia_venta] + @cantidadExistencia,
				[total_entradas] = [total_entradas] + @entradaArticuloExistencia,
				[total_salidas] = [total_salidas] + @salidaArticuloExistencia
			WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
		--EXISTENCIA PROMOCIONES
		IF @importe = 0
			UPDATE [articulo_existencia]
			SET [existencia_venta] = [existencia_venta] - @cantidad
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
			@salidaArticulo,@afectaCostoUltimo,@afectaCostoPromedio,@vendeSinExistencia,
			@subtotal,@iva,@ieps
    END
    CLOSE cMAD
    DEALLOCATE cMAD
	SELECT * FROM #tblTempArtsReceta 
END
GO


