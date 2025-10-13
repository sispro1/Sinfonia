

/****** Object:  StoredProcedure [dbo].[spConsultarArticuloPorDescSup]    Script Date: 26/05/2018 10:52:55 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[spConsultarArticuloPorDescSup]
	@descSup as nvarchar(100)
AS
BEGIN
	SELECT * FROM articulo WHERE desc_super = @descSup
END
GO


