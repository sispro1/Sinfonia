


-- =============================================
-- Author:		Carolina Franco
-- Create date: 19.mayo.2018
-- Description:	Se agrega UNIQUE KEY a Tabla Impuesto
-- =============================================

ALTER TABLE impuesto ADD CONSTRAINT UNIQUE_impuesto_descripcion UNIQUE (descripcion);