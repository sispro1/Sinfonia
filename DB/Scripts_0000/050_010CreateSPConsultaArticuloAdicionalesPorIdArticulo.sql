/****** Object:  StoredProcedure [dbo].[spConsultaArticuloAdicionalesPorIdArticulo]    Script Date: 07/06/2018 12:39:52 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Consulta Articulos Adicionales por id de articulo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloAdicionalesPorIdArticulo]
	@id as int
AS
BEGIN
	SELECT aa.* FROM articulo_adicionales aa inner join articulo a on a.id_articulo_adicionales = aa.id_articulo_adicionales WHERE a.id_articulo = @id
END
GO


