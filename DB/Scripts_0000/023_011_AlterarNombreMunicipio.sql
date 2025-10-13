
-- =============================================
-- Author:		Carlos Negrete
-- Create date:	25.mayo.2018
-- Description:	Cambio tipo dato varbinary por nvarchar campo nombre tabla municipio
-- =============================================

ALTER TABLE	municipio DROP CONSTRAINT UNIQUE_municipio_nombre;
ALTER TABLE municipio ALTER COLUMN nombre nvarchar(50);
ALTER TABLE municipio ADD CONSTRAINT UNIQUE_municipio_nombre UNIQUE (nombre);