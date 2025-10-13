SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 29.septiembre.2018
-- Description:	Cambiar tipo dato folio_venta
-- =============================================
ALTER TABLE movimiento_caja
ALTER COLUMN folio_venta nvarchar(12) NULL