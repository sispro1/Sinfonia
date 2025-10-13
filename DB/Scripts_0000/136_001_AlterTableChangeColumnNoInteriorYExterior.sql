-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-12
-- Description:	Cambiar el tipo de dato de los campos numero interior y exterior
-- =============================================

ALTER TABLE datos_facturacion ALTER COLUMN no_exterior nvarchar(4);
ALTER TABLE datos_facturacion ALTER COLUMN no_interior nvarchar(4);