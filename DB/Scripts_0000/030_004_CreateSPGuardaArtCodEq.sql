
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 25.mayo.2018
-- Description:	Guardar articulo equivalente
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaArtCodEq]
	@idArticulo as int,
	@codigoBarras as nvarchar(36),
	@aUnidadCompra as tinyint
AS
BEGIN
	INSERT INTO articulo_equivalente
	VALUES (@idArticulo, @codigoBarras, @aUnidadCompra, GETDATE(), 1)
	
	DECLARE @idArtEq decimal;
	SET @idArtEq = @@IDENTITY;
	SELECT CAST(@idArtEq AS int) AS 'id_articulo_equivalente'
END