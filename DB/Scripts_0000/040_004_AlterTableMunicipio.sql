-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones a tabla municipio
-- =============================================

DELETE FROM municipio DBCC CHECKIDENT ('municipio',RESEED, 0)

ALTER TABLE municipio DROP CONSTRAINT FK_municipio_estado;
ALTER TABLE cp DROP CONSTRAINT FK_cp_municipio;
ALTER TABLE datos_facturacion DROP CONSTRAINT FK_datos_facturacion_municipio;

ALTER TABLE municipio DROP CONSTRAINT UNIQUE_municipio_clave;
ALTER TABLE municipio DROP CONSTRAINT UNIQUE_municipio_nombre;

ALTER TABLE municipio ADD CONSTRAINT FK_municipio_estado FOREIGN KEY (id_estado) REFERENCES estado(id_estado);
ALTER TABLE cp ADD CONSTRAINT FK_cp_municipio FOREIGN KEY (id_municipio) REFERENCES municipio(id_municipio);
ALTER TABLE datos_facturacion ADD CONSTRAINT FK_datos_facturacion_municipio FOREIGN KEY (id_municipio) REFERENCES municipio(id_municipio);

ALTER TABLE municipio ALTER COLUMN nombre nvarchar(50) NOT NULL;