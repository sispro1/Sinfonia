-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		31 Mayo 2018
-- Description:     Cambios al consultar por la decodificacion de la contrasena
-- =============================================
ALTER PROCEDURE [dbo].[spConsultaUsuarioClaveContrasena]
	@clave as nvarchar(50),
	@contrasena as nvarchar(50),
	@llave as nvarchar(50)
AS
BEGIN
	DECLARE @contrasenaBD		AS	NVARCHAR(50);
	DECLARE @idUsuario			AS	INT;

	SET @contrasenaBD = NULL;
	SELECT @contrasenaBD = DECRYPTBYPASSPHRASE(@llave, contrasena), @idUsuario = id_usuario FROM usuario WHERE clave = @clave and activo = 1;

	IF(@contrasenaBD IS NOT NULL)
	BEGIN

		IF(@contrasenaBD != @contrasena)
		BEGIN
			SELECT @idUsuario = 0;
		END
	END
	ELSE
	BEGIN
		SELECT @idUsuario = 0;
	END
	

        
	
	SELECT @idUsuario AS id_usuario;
END


