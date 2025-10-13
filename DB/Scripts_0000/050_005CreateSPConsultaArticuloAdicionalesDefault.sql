
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Devuelve el registro por default de articulos adicionales
-- =============================================
CREATE PROCEDURE spConsultaArticuloAdicionalesDefault
	@idArticuloAdicionales as int
AS
BEGIN
	SELECT TOP 1 * FROM articulo_adicionales WHERE id_articulo_adicionales = @idArticuloAdicionales
END
GO
