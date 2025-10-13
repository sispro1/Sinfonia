-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		2019-03-30
-- Description:     altear columna precio_venta de articulo_oferta
-- =============================================
GO
ALTER TABLE articulo_oferta ALTER COLUMN precio_venta DECIMAL(18,6)
GO
ALTER TABLE articulo_oferta ALTER COLUMN utilidad DECIMAL(18,6)