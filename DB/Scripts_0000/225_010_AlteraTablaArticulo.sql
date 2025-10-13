-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		2019-04-03
-- Description:     altear columnas costo_ultimo costo_promedio y costo_acumulado de articulo
-- =============================================
GO
ALTER TABLE articulo ALTER COLUMN costo_ultimo DECIMAL(18,6)
GO
ALTER TABLE articulo ALTER COLUMN costo_promedio DECIMAL(18,6)
GO
ALTER TABLE articulo ALTER COLUMN costo_acumulado DECIMAL(18,6)