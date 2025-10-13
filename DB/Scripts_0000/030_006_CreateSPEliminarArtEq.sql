SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.mayo.2018
-- Description:	Eliminar articulo equivalente
-- =============================================
CREATE PROCEDURE [dbo].[spEliminarArtEq]
	@idArtEq as int
AS
BEGIN
	DELETE FROM articulo_equivalente WHERE id_articulo_equivalente = @idArtEq
END