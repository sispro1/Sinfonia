GO

/****** Object:  StoredProcedure [dbo].[spGuardaArticuloProveedor]    Script Date: 28/01/2019 01:09:56 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-01-28
-- Description:	Guardar el conteo de auditoria y cambia de estatus la misma
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaConteoAuditoria]
	@idAuditoria as int,
	@username as nvarchar(100),
	@conteo ConteoAuditoria READONLY
AS
BEGIN
	DECLARE @claveArticulo					AS	NVARCHAR(50)
	DECLARE @idArticulo						AS	INT
	DECLARE @descripcion					AS	NVARCHAR(100)
	DECLARE @conteoExistenciaActual			AS	DECIMAL(18,2)
	DECLARE @conteoExistenciaApartado		AS	DECIMAL(18,2)
	DECLARE @conteoExistenciaVenta			AS	DECIMAL(18,2)
	DECLARE @conteoAuditoria				AS	DECIMAL(18,2)
	DECLARE @idAlmacen						AS	INT
	DECLARE @idAuditoriaDetalle				AS	INT
	DECLARE @totalElementosListaInicial		AS	INT
	DECLARE @totalElementosNoEncontrados	AS	INT
	DECLARE @idUsuario						AS	INT

	DECLARE @codigosNoEncontrados TABLE(codigo NVARCHAR(10), motivo int)

	SELECT @idAlmacen = id_almacen FROM auditoria WHERE id_auditoria = @idAuditoria

	SELECT @idUsuario = id_usuario FROM usuario WHERE nombre = @username

	DECLARE cursorConteo CURSOR FOR
		SELECT * FROM @conteo
		
	OPEN cursorConteo
	FETCH NEXT FROM cursorConteo
	INTO @claveArticulo, @conteoAuditoria
	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @idArticulo = null
		SELECT 
			@idArticulo = a.id_articulo
		FROM 
			articulo a
			LEFT JOIN articulo_equivalente ae ON a.id_articulo = ae.id_articulo
		WHERE 
			a.clave = @claveArticulo OR a.codigo_barras1 = @claveArticulo OR a.codigo_barras2 = @claveArticulo OR ae.codigo_barras = @claveArticulo

		IF(@idArticulo IS NOT NULL)
		BEGIN

			SET @idAuditoriaDetalle =NULL
			SELECT @idAuditoriaDetalle = id_auditoria_detalle FROM auditoria_detalle WHERE id_auditoria = @idAuditoria AND id_articulo = @idArticulo

			IF(@idAuditoriaDetalle IS NOT NULL)
			BEGIN
				SELECT @conteoExistenciaActual = ISNULL([existencia_actual], 0)
					  ,@conteoExistenciaApartado = ISNULL([existencia_apartado], 0)
					  ,@conteoExistenciaVenta = ISNULL([existencia_venta], 0)
				  FROM [dbo].[articulo_existencia]
				  WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen
				
				UPDATE 
					auditoria_detalle
				SET
					ex_actual_conteo = @conteoExistenciaActual,
					ex_apartado_conteo = @conteoExistenciaApartado,
					ex_venta_conteo = @conteoExistenciaVenta,
					ex_total_conteo = @conteoExistenciaActual + @conteoExistenciaApartado + @conteoExistenciaVenta,
					ex_auditoria = @conteoAuditoria,
					diferencia = ex_total_inicio - (@conteoExistenciaActual + @conteoExistenciaApartado + @conteoExistenciaVenta)
				WHERE
					id_auditoria_detalle = @idAuditoriaDetalle
			END
			ELSE
			BEGIN
				INSERT INTO @codigosNoEncontrados VALUES(@claveArticulo, 2)
			END
			
		END
		ELSE
		BEGIN
			INSERT INTO @codigosNoEncontrados VALUES(@claveArticulo, 1)
		END
		

		FETCH NEXT FROM cursorConteo
		INTO @claveArticulo, @conteoAuditoria
	END

	SELECT @totalElementosListaInicial = COUNT(*) FROM @conteo
	SELECT @totalElementosNoEncontrados = COUNT(*) FROM @codigosNoEncontrados

	IF(@totalElementosListaInicial > @totalElementosNoEncontrados)
	BEGIN
		UPDATE
			auditoria
		SET
			id_auditoria_estatus = 2,
			id_conto = @idUsuario,
			fecha_conteo = GETDATE()
		WHERe
			id_auditoria = @idAuditoria
	END
	ELSE
	BEGIN
		BEGIN TRY
			THROW 666, 'Ningun elemento del archivo pudo registrarse correctamente', 1
		END TRY
		BEGIN CATCH
			THROW
		END CATCH
	END


END

GO


