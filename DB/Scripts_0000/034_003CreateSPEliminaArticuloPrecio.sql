

/****** Object:  StoredProcedure [dbo].[spEliminarArticuloPrecio]    Script Date: 27/05/2018 06:04:55 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spEliminarArticuloPrecio]
	@idArticuloPrecio as int
AS
BEGIN
	DELETE FROM [dbo].[articulo_precio]
      WHERE id_articulo_precio = @idArticuloPrecio
END

GO


