
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 18.mayo.2018
-- Description:	Consulta catalogo activo unidad de medida
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoUnidadMedida]
AS
BEGIN
	SELECT * FROM unidad_medida WHERE activo = 1
END