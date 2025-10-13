-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		2019-03-30
-- Description:     altear columna precio_venta de articulo_precio
-- =============================================
GO
ALTER TABLE articulo_precio ALTER COLUMN precio_venta DECIMAL(18,6)
GO
ALTER TABLE articulo_precio ALTER COLUMN utilidad DECIMAL(18,6)