

/****** Object:  StoredProcedure [dbo].[[spConsultarBancoPorDescripcion]]    Script Date: 15/05/2018 10:42:40 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarBancoPorDescripcion]
	@descripcion as nvarchar(50)
AS
BEGIN
	SELECT * FROM banco WHERE descripcion = @descripcion
END
GO


