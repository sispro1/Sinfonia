GO
/****** Object:  StoredProcedure [dbo].[spGuardaCategoria]    Script Date: 27/07/2019 01:47:05 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-07-27
-- Description:	Inserta o actualiza configuracion de seguridad
-- =============================================
CREATE PROCEDURE [dbo].[spUpsertConfiguracionSeguridad]
	@idConfiguracionSeguridad INT,
	@idSucursal INT,
	@monitoreoActivo BIT,
	@forzarModulos BIT,
	@formatoMonitoreo NVARCHAR(50),
	@maxDiasAlmacenados INT,
	@modificadoPor INT
AS
BEGIN
	DECLARE @id INT
	SET @id = 0;
	IF(@idConfiguracionSeguridad = 0)
	BEGIN
		INSERT INTO configuracion_seguridad VALUES(
			@idSucursal,
			@monitoreoActivo,
			@forzarModulos,
			@formatoMonitoreo,
			@maxDiasAlmacenados,
			GETDATE(),
			@modificadoPor
		)
		SELECT @id = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		UPDATE
			configuracion_seguridad
		SET
			monitoreo_activo = @monitoreoActivo,
			forzar_modulos = @forzarModulos,
			formato_monitoreo = @formatoMonitoreo,
			max_dias_almacenados = @maxDiasAlmacenados,
			ultima_modificacion = GETDATE(),
			modificado_por = @modificadoPor
		WHERE
			id_configuracion_seguridad = @idConfiguracionSeguridad
		SELECT @id = @idConfiguracionSeguridad
	END 

	SELECT @id as id_configuracion_seguridad
END
