-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-04-03
-- Description:	Agrega la columna afiliacion_bancomer a la tabla sucursal 
-- =============================================
ALTER TABLE sucursal ADD afiliacion_bancomer NVARCHAR(8) 
GO
UPDATE sucursal SET afiliacion_bancomer = '07036401'