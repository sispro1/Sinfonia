-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-06-21
-- Description:	Cambia de entero a decimal la columna cantidad de cotizacion_detalle
-- =============================================
ALTER TABLE cotizacion_detalle ALTER COLUMN cantidad DECIMAL(18,2) NOT NULL