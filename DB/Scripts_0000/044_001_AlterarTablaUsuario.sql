-- =============================================
-- Author:           Marco Gonzalez
-- Create date:    31 Mayo 2018
-- Description:    Modificacion tabla usuario, se cambia el tipo de dato de la columna contrasena de nvarchar a varbinary
-- =============================================

DELETE FROM usuario
ALTER TABLE usuario DROP COLUMN contrasena
ALTER TABLE usuario ADD contrasena VARBINARY(8000) NOT NULL