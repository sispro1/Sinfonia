-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-30
-- Description:	Quitar NOT NULL y UNIQUE del campo codigo_barras1
-- =============================================
ALTER TABLE articulo ALTER COLUMN codigo_barras1 NVARCHAR(36) NULL 
ALTER TABLE articulo DROP CONSTRAINT UNIQUE_articulo_codigo_barras