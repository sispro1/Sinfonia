-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-09-04
-- Description:	Se agrega el módulo de la consulta del monitoreo
-- =============================================
GO
DECLARE @idModulo INT
DECLARE @idPermiso INT
INSERT INTO modulo VALUES('consulta_monitoreo', 'Consulta Monitoreo', GETDATE())
SELECT @idModulo = id_modulo FROM modulo WHERE nombre = 'consulta_monitoreo'

SELECT @idPermiso = id_permiso FROM permiso WHERE nombre = 'consultar'
INSERT INTO modulo_permiso VALUES(@idModulo, @idPermiso)