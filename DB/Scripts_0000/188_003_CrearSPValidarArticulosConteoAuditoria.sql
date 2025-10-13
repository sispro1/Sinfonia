GO

/****** Object:  StoredProcedure [dbo].[spGuardaArticuloProveedor]    Script Date: 28/01/2019 01:09:56 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-01-28
-- Description:	Verifica los artículos que no se pueden agregar a la auditoría
-- =============================================
CREATE PROCEDURE [dbo].[spValidarArticulosConteoAuditoria]
	@idAuditoria as int,
	@conteo ConteoAuditoria READONLY
AS
BEGIN
	DECLARE @claveArticulo					AS	NVARCHAR(50)
	DECLARE @idArticulo						AS	INT
	DECLARE @idAlmacen						AS	INT
	DECLARE @idAuditoriaDetalle				AS	INT
	DECLARE @totalElementosEnAuditoria		AS	INT
	DECLARE @conteoAuditoria				AS	DECIMAL(18,2)
	DECLARE @codigosNoEncontrados TABLE(codigo NVARCHAR(10), motivo int)

	SELECT @idAlmacen = id_almacen FROM auditoria WHERE id_auditoria = @idAuditoria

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

			IF(@idAuditoriaDetalle IS NULL)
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

	SELECT @totalElementosEnAuditoria = COUNT(*) FROM @conteo


	SELECT noEncontrados.*, @totalElementosEnAuditoria AS noElementosEnAuditoria FROM @codigosNoEncontrados AS noEncontrados


END

GO


