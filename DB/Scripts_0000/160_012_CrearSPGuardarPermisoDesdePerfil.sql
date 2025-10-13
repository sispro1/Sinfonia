SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 07.noviembre.2018
-- Description:	Agregar permiso desde perfil
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarPermisoDesdePerfil]
	@descripcionModulo AS nvarchar(50),
	@descripcionPermiso AS nvarchar(50),
	@idPerfil AS int
AS
BEGIN
	DECLARE @idModulo AS int
	DECLARE @idPermiso AS int
	DECLARE @idModuloPermiso AS int

	SELECT @idModulo = [id_modulo] FROM [dbo].[modulo] WHERE [descripcion] = @descripcionModulo
	SELECT @idPermiso = [id_permiso] FROM [dbo].[permiso] WHERE [descripcion] = @descripcionPermiso
	SELECT @idModuloPermiso = [id_modulo_permiso] FROM [dbo].[modulo_permiso]
		WHERE [id_modulo] = @idModulo AND [id_permiso] = @idPermiso

	INSERT INTO [dbo].[perfil_modulo_permiso]
			   ([id_perfil]
			   ,[id_modulo]
			   ,[id_permiso]
			   ,[id_modulo_permiso])
		 VALUES
			   (@idPerfil
			   ,@idModulo
			   ,@idPermiso
			   ,@idModuloPermiso)

	SELECT CAST(SCOPE_IDENTITY() AS int) AS id_perfil_modulo_permiso
END