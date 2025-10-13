SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 08.enero.2019
-- Description:	Guardar inicio auditoría
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarAuditoriaInicio]
	@idAlmacen AS int,
	@nombre AS nvarchar(50),
	@idAuditoriaTipo AS int,
	@idAutorizoInicio AS int,
	@tablaIDs AS ListaIDs READONLY
AS
BEGIN
	DECLARE @idAuditoria AS int
	DECLARE @idArticulo AS int
	DECLARE @existenciaActual AS decimal(18,4)
	DECLARE @existenciaApartado AS decimal(18,4)
	DECLARE @existenciaVenta AS decimal(18,4)

	INSERT INTO [dbo].[auditoria]
			   ([id_almacen]
			   ,[nombre]
			   ,[id_auditoria_tipo]
			   ,[id_inicio]
			   ,[fecha_inicio]
			   ,[id_auditoria_estatus])
		 VALUES
			   (@idAlmacen
			   ,@nombre
			   ,@idAuditoriaTipo
			   ,@idAutorizoInicio
			   ,GETDATE()
			   ,1)

	SET @idAuditoria = SCOPE_IDENTITY()

	DECLARE cIDs CURSOR
		FOR SELECT id
		FROM @tablaIDs
	
	OPEN cIDs

	FETCH NEXT FROM cIDs
	INTO @idArticulo

	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @existenciaActual = 0
		SET @existenciaApartado = 0
		SET @existenciaVenta = 0

		SELECT @existenciaActual = ISNULL([existencia_actual], 0)
			  ,@existenciaApartado = ISNULL([existencia_apartado], 0)
			  ,@existenciaVenta = ISNULL([existencia_venta], 0)
		  FROM [dbo].[articulo_existencia]
		  WHERE [id_articulo] = @idArticulo AND [id_almacen] = @idAlmacen

		INSERT INTO [dbo].[auditoria_detalle]
				   ([id_auditoria]
				   ,[id_articulo]
				   ,[ex_actual_inicio]
				   ,[ex_apartado_inicio]
				   ,[ex_venta_inicio]
				   ,[ex_total_inicio])
			 VALUES
				   (@idAuditoria
				   ,@idArticulo
				   ,@existenciaActual
				   ,@existenciaApartado
				   ,@existenciaVenta
				   ,(@existenciaActual + @existenciaApartado + @existenciaVenta))

		FETCH NEXT FROM cIDs
		INTO @idArticulo
	END
	CLOSE cIDs
	DEALLOCATE cIDS

	SELECT @idAuditoria AS 'id_auditoria'
END