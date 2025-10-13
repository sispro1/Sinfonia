ALTER PROCEDURE [dbo].[spConsultaUsuarioClaveContrasenaFormSesionAbierta]
	@clave as nvarchar(50),
	@contrasena as nvarchar(50),
	@llave as nvarchar(50),
	@idCaja	as int
AS
BEGIN
	DECLARE @contrasenaBD		AS	NVARCHAR(50);
	DECLARE @idUsuario			AS	INT;
	DECLARE @sesion				AS	INT;

	SET @contrasenaBD = NULL;
	SELECT @contrasenaBD = DECRYPTBYPASSPHRASE(@llave, contrasena), @idUsuario = id_usuario FROM usuario WHERE clave = @clave and activo = 1;

	IF(@contrasenaBD IS NOT NULL)
	BEGIN

		IF(@contrasenaBD != @contrasena)
		BEGIN
			SELECT @idUsuario = 0;
		END
		ELSE
		BEGIN
			select @sesion = sesion_abierta from caja where id_caja= @idCaja
			
		END
	END
	ELSE
	BEGIN
		SELECT @idUsuario = 0;
	END
	

        
	
	SELECT @idUsuario AS id_usuario,  @sesion as sesion;
END
