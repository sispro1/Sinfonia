SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.mayo.2018
-- Description:	Consulta articulo equivalente por codigo equivalente
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArtCodEqPorCodEq]
	@codigoBarras as nvarchar(36)
AS
BEGIN
	SELECT * FROM articulo_equivalente WHERE codigo_barras = @codigoBarras
END