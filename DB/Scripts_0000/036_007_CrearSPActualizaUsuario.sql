
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 28.mayo.2018
-- Description:	Actualizar usuario y consultar id
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaUsuario]
	@nombre as nvarchar(50),
	@clave as nvarchar(50),
	@contrasena as nvarchar(50),
	@idPerfil as int,
	@idSucursal as int,
	@idCajaActual as int,
	@activo as tinyint
AS
BEGIN
	UPDATE usuario SET	nombre = @nombre,
						contrasena = @contrasena,
						id_perfil = @idPerfil,
						id_sucursal = @idSucursal,
						id_caja_actual = @idCajaActual,
						activo = @activo
	WHERE clave = @clave

	SELECT * FROM usuario WHERE clave = @clave
END