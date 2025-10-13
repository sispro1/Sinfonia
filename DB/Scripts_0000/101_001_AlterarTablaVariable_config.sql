-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-26
-- Description:	Elimnar columna id_almacen
-- =============================================

DELETE variable_config

ALTER TABLE variable_config DROP CONSTRAINT FK_variable_config_almacen
ALTER TABLE variable_config DROP COLUMN id_almacen