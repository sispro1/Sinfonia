-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones tabla colonia
-- =============================================

DELETE FROM colonia DBCC CHECKIDENT ('colonia',RESEED, 0)

ALTER TABLE colonia DROP CONSTRAINT FK_colonia_cp;
ALTER TABLE datos_facturacion DROP CONSTRAINT FK_datos_facturacion_colonia;

ALTER TABLE colonia DROP CONSTRAINT UNIQUE_colonia_clave_sat;

ALTER TABLE colonia ADD CONSTRAINT FK_colonia_cp FOREIGN KEY (id_cp) REFERENCES cp(id_cp);
ALTER TABLE datos_facturacion ADD CONSTRAINT FK_datos_facturacion_colonia FOREIGN KEY (id_colonia) REFERENCES colonia(id_colonia);

ALTER TABLE colonia ALTER COLUMN nombre VARCHAR(100);