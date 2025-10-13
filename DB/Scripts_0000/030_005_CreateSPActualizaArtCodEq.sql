
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 25.mayo.2018
-- Description:	Actualizar articulo equivalente
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaArtCodEq]
	@idArtEq as int,
	@idArticulo as int,
	@codigoBarras as nvarchar(36),
	@aUnidadCompra as tinyint,
	@activo as tinyint
AS
BEGIN
	UPDATE articulo_equivalente
	SET id_articulo = @idArticulo,
		codigo_barras = @codigoBarras,
		a_unidad_compra = @aUnidadCompra, 
		activo = @activo
	WHERE id_articulo_equivalente = @idArtEq
	
	SELECT * FROM articulo_equivalente WHERE id_articulo_equivalente = @idArtEq
END