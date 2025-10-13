SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 26.junio.2018
-- Description:	Hacer campo id_compra nullable
-- =============================================
ALTER TABLE orden_compra_detalle
ALTER COLUMN id_compra int NULL