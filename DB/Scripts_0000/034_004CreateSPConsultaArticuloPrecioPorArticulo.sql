
/****** Object:  StoredProcedure [dbo].[spConsultaArticuloPrecioPorArticulo]    Script Date: 27/05/2018 06:04:55 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloPrecioPorArticulo]
	@idArticulo as int
AS
BEGIN
	
	SELECT * FROM articulo_precio WHERE id_articulo = @idArticulo
END

GO


