-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Modificaciones a tabla articulo
-- =============================================

ALTER TABLE articulo ADD costo_acumulado decimal(18,2) DEFAULT 0
ALTER TABLE articulo ADD fecha_ultima_compra datetime
ALTER TABLE articulo ADD fecha_ultima_venta datetime
ALTER TABLE articulo ADD total_entradas int
ALTER TABLE articulo ADD total_salidas int
