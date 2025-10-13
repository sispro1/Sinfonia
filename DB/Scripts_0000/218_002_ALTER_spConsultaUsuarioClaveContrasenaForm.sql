ALTER PROCEDURE [dbo].[spConsultaUsuarioClaveContrasenaForm]
	@clave as nvarchar(50),
	@contrasena as nvarchar(50),
	@llave as nvarchar(50),
	@idCaja	as int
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
		ELSE
		BEGIN
			--IF ((select sesion_abierta from caja where id_caja= @idCaja) = 0)
			--BEGIN
				UPDATE
					caja 
				SET 
					ultimo_acceso = GETDATE(),
					sesion_abierta = 1 
				WHERE 
					id_caja = @idCaja
					and activo = 1

				UPDATE
					usuario
				SET
					ultima_sesion = GETDATE()
				WHERE
					id_usuario = @idUsuario
			--END
			--ELSE 
			--BEGIN
			--	SELECT @idUsuario = -1;
			--END
		END
	END
	ELSE
	BEGIN
		SELECT @idUsuario = 0;
	END
	

        
	
	SELECT @idUsuario AS id_usuario;
END
