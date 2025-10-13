

-- =============================================
-- Author:		Carolina Franco
-- Create date: 19.mayo.2018
-- Description:	Se obsoleto de la tabla "aticulo_adicionales"
-- =============================================

ALTER TABLE
	articulo_adicionales
DROP CONSTRAINT
	DF_articulo_adicionales_obsoleto;

ALTER TABLE 
	articulo_adicionales
DROP COLUMN
	obsoleto;