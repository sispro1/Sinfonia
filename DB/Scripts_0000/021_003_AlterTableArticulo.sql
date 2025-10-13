


-- =============================================
-- Author:		Carolina Franco
-- Create date: 19.mayo.2018
-- Description:	Se agrega NOT NULL a columna clave_sat de Table impuesto
-- =============================================

ALTER TABLE 
	articulo
ALTER COLUMN
	clave_sat nvarchar(8) NOT NULL;