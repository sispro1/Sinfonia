SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 12.febrero.2019
-- Description:	Se agrega iva e ieps a movimiento almacén
-- =============================================
ALTER TABLE movimiento_almacen
ADD total_iva decimal(18,2),
	total_ieps decimal(18,2)
GO

UPDATE movimiento_almacen SET total_iva = 0, total_ieps = 0
GO

ALTER TABLE movimiento_almacen
ALTER COLUMN total_iva decimal(18,2) NOT NULL

ALTER TABLE movimiento_almacen
ALTER COLUMN total_ieps decimal(18,2) NOT NULL
GO