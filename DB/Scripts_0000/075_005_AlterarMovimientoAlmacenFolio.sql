SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 05.julio.2018
-- Description:	Modificar longitud folia a 12
-- =============================================
ALTER TABLE movimiento_almacen
ALTER COLUMN folio NVARCHAR(12)