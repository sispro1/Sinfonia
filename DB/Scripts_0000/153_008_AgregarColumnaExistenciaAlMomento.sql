SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Mod date:	27.octubre.2018
-- Description:	Agregar columna existencia_al_momento a tabla movimiento_almacen_detalle
-- =============================================
ALTER TABLE movimiento_almacen_detalle
ADD existencia_al_momento decimal(18,2) NULL;
GO

UPDATE movimiento_almacen_detalle
SET existencia_al_momento = 0;
GO

ALTER TABLE movimiento_almacen_detalle
ALTER COLUMN existencia_al_momento DECIMAL(18,2) NOT NULL;
GO