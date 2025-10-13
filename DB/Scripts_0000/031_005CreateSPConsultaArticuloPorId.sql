

/****** Object:  StoredProcedure [dbo].[spConsultarArticuloPorId]    Script Date: 26/05/2018 10:52:55 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[spConsultarArticuloPorId]
	@id as int
AS
BEGIN
	SELECT * FROM articulo WHERE id_articulo = @id
END
GO


