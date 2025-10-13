
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 25.mayo.2018
-- Description:	Consulta articulo equivalente por ID articulo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArtCodEqPorIdArt]
	@idArticulo as int
AS
BEGIN
	SELECT ROW_NUMBER() OVER(ORDER BY id_articulo_equivalente DESC) AS No, * FROM articulo_equivalente WHERE id_articulo = @idArticulo
END