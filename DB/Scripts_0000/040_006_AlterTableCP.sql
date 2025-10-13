-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones tabla cp
-- =============================================

DELETE FROM cp DBCC CHECKIDENT ('cp',RESEED, 0);

ALTER TABLE cp ALTER COLUMN id_municipio int NULL;

ALTER TABLE cp DROP CONSTRAINT UNIQUE_cp_clave_sat;