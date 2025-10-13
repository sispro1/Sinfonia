/**Marco Gonzalez**/
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[spConsultaPermisosPerfil]
	@idPerfil	AS	INT
AS
BEGIN
	DECLARE @idPerfilModuloPermiso	AS	INT;
	DECLARE @idModulo				AS	INT;
	DECLARE @nombreModulo			AS	NVARCHAR(50);
	DECLARE @idPermiso				AS	INT;
	DECLARE @nombrePermiso			AS NVARCHAR(50);

	DECLARE @temp TABLE
				(
					idPerfilModuloPermiso	INT,
					idModulo				INT,
					nombreModulo			NVARCHAR(50),
					idPermiso				INT,
					nombrePermiso			NVARCHAR(50),
					tipo					INT
				)

	IF((SELECT COUNT(*) FROM perfil WHERE id_perfil = @idPerfil) > 0 OR @idPerfil = 0)
	BEGIN
		DECLARE modulos CURSOR FOR
		SELECT id_modulo, nombre FROM modulo


		OPEN modulos
		FETCH NEXT FROM modulos
		INTO @idModulo, @nombreModulo

		WHILE @@FETCH_STATUS = 0
		BEGIN
			DECLARE permisos CURSOR FOR
			SELECT id_permiso, nombre FROM permiso
			
			OPEN permisos
			FETCH NEXT FROM permisos
			INTO @idPermiso, @nombrePermiso

			WHILE @@FETCH_STATUS = 0
			BEGIN
				INSERT INTO @temp 
				VALUES(
					ISNULL((SELECT id_perf_mod_perm FROM perfil_modulo_permiso WHERE id_perfil = @idPerfil AND id_modulo = @idModulo AND id_permiso = @idPermiso),-1),
					@idModulo,
					@nombreModulo,
					@idPermiso,
					@nombrePermiso,
					(
						CASE 
							(SELECT COUNT(*) FROM modulo_permiso WHERE id_modulo = @idModulo AND id_permiso = @idPermiso) 
						WHEN 
							0 
						THEN
							-1
						ELSE
							(
								CASE
									(SELECT COUNT(*) FROM perfil_modulo_permiso WHERE id_perfil = @idPerfil AND id_modulo = @idModulo AND id_permiso = @idPermiso)
								WHEN
									0
								THEN
									0
								ELSE
									1
								END
							)
						END
					)
				)
				FETCH NEXT FROM permisos
				INTO @idPermiso, @nombrePermiso
			END
			CLOSE permisos
			DEALLOCATE permisos

			FETCH NEXT FROM modulos
			INTO @idModulo, @nombreModulo
		END
		CLOSE modulos
		DEALLOCATE modulos


		SELECT * FROM @temp
	END

END

GO


