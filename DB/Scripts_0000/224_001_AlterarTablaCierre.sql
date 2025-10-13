SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 24.septiembre.2018
-- Description:	Guardar Cierre
-- =============================================
ALTER TABLE cierre
ALTER COLUMN id_movimiento_inicial int NULL

ALTER TABLE cierre
ALTER COLUMN id_movimiento_final int NULL

ALTER TABLE cierre
ALTER COLUMN folio_inicial nvarchar(12) NULL

ALTER TABLE cierre
ALTER COLUMN folio_final nvarchar(12) NULL

ALTER TABLE cierre
ALTER COLUMN fecha_inicio datetime NULL

ALTER TABLE cierre
ALTER COLUMN fecha_final datetime NULL