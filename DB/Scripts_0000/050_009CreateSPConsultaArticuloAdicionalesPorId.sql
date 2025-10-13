SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Consulta Articulos Adicionales por su id
-- =============================================
CREATE PROCEDURE spConsultaArticuloSAdicionalesPorId
	@id as int
AS
BEGIN
	SELECT * FROM articulo_adicionales WHERE id_articulo_adicionales = @id 
END
GO
