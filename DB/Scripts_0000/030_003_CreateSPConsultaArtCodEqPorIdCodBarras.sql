
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 25.mayo.2018
-- Description:	Consulta articulo equivalente por codigo barras
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArtCodEqPorCodBarras]
	@codigoBarras as nvarchar(36)
AS
BEGIN
	SELECT ROW_NUMBER() OVER(ORDER BY id_articulo_equivalente DESC) AS numero, * FROM articulo_equivalente WHERE codigo_barras = @codigoBarras
END