SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 15.junio.2018
-- Description:	Busca si el codigo de barras ya existe en articulo equivalente y articulo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCodigoEnCodigoArticuloYEquivalente]
	@codigoBarras as nvarchar(36)
AS
BEGIN
	DECLARE @idArticulo	AS INT;

	SET @idArticulo = NULL;

	SELECT @idArticulo = id_articulo FROM articulo_equivalente WHERE codigo_barras = @codigoBarras

	IF(@idArticulo IS NULL)
	BEGIN
		SELECT @idArticulo = id_articulo FROM articulo WHERE codigo_barras1 = @codigoBarras OR codigo_barras2 = @codigoBarras
		IF(@idArticulo IS NULL)
			SELECT 0 AS existe
		ELSE
			SELECT 1 AS	existe
	END
	ELSE
		SELECT 1 AS	existe
END