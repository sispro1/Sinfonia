-- =============================================
-- Author:		Carolina Franco
-- Create date: 04 Junio 2018
-- Description:	Modificaciones a tabla articulo_adicionales
-- =============================================

ALTER TABLE articulo_adicionales ADD utilidad_minima decimal(5,2)  NULL
ALTER TABLE articulo_adicionales ALTER COLUMN margen_precio_sugerido decimal(5,2)  NULL