

/****** Object:  StoredProcedure [dbo].[spConsultarArticuloPorClave]    Script Date: 26/05/2018 10:52:55 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[spConsultarArticuloPorClave]
	@clave as nvarchar(10)
AS
BEGIN
	SELECT * FROM articulo WHERE clave = @clave
END
GO


