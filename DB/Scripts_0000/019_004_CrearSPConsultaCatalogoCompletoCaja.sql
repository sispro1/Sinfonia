
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.mayo.2018
-- Description:	Consulta todas las cajas activas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaConsultarCatalogoCaja]
AS
BEGIN
	SELECT * FROM caja WHERE activo = 1
END