SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Mod date:	5.noviembre.2018
-- Description:	Agregar columna consecutivo a tabla movimiento_caja
-- =============================================
ALTER TABLE movimiento_caja
ADD consecutivo int NULL;
GO

UPDATE movimiento_caja
SET consecutivo = 0;
GO

ALTER TABLE movimiento_caja
ALTER COLUMN consecutivo int NOT NULL;
GO