
-- =============================================
-- Author:         Carlos Negrete
-- Create date:    2 Agosto 2018
-- Description:    spConsultaUsuarioPorPerfil
-- =============================================
CREATE PROCEDURE [dbo].spConsultaAuditores
	@sucursal as int,
	@llave as nvarchar(50)
AS
BEGIN
	SELECT
		 id_usuario,
		 nombre,
		 clave,
		 ISNULL(u.id_perfil,0) AS id_perfil,
		 ISNULL(id_sucursal,0) AS id_sucursal,
		 ISNULL(id_caja_actual,0) AS id_caja_actual,
		 fecha_alta,
		 ISNULL(ultima_sesion,0) AS ultima_sesion,
		 activo,
		 CONVERT(NVARCHAR(50),DECRYPTBYPASSPHRASE(@llave, contrasena)) AS contrasena
	FROM 
		usuario u 
		LEFT JOIN perfil_modulo_permiso pmp ON pmp.id_perfil = u.id_perfil
	WHERE 
		activo = 1
		and id_sucursal = @sucursal 
		and pmp.id_modulo = 63
		and pmp.id_permiso = 8

END