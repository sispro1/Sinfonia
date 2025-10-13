-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-09-04
-- Description:	Se agrega el módulo de la configuración del monitoreo
-- =============================================
GO
DECLARE @idModulo INT
DECLARE @idPermiso INT
INSERT INTO modulo VALUES('configuracion_monitoreo', 'Configuración Monitoreo', GETDATE())
SELECT @idModulo = id_modulo FROM modulo WHERE nombre = 'configuracion_monitoreo'

SELECT @idPermiso = id_permiso FROM permiso WHERE nombre = 'consultar'
INSERT INTO modulo_permiso VALUES(@idModulo, @idPermiso)
SELECT @idPermiso = id_permiso FROM permiso WHERE nombre = 'alta'
INSERT INTO modulo_permiso VALUES(@idModulo, @idPermiso)
SELECT @idPermiso = id_permiso FROM permiso WHERE nombre = 'edicion'
INSERT INTO modulo_permiso VALUES(@idModulo, @idPermiso)