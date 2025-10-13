SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 04.marzo.2019
-- Description:	Agregar campo es_mayoreo
-- =============================================
ALTER TABLE pretransferencia_detalle
ADD es_mayoreo bit
GO

UPDATE pretransferencia_detalle set es_mayoreo = 0
GO

ALTER TABLE pretransferencia_detalle
ALTER COLUMN es_mayoreo bit NOT NULL
GO