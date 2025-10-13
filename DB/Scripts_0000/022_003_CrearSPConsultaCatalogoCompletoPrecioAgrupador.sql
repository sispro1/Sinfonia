
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.mayo.208
-- Description:	Consultar catálogo completo precio agrupador
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoPrecioAgrupador]
AS
BEGIN
	SELECT * FROM precio_agrupador WHERE activo = 1
END