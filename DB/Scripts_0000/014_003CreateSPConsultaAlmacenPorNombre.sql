

/****** Object:  StoredProcedure [dbo].[[spConsultaAlmacenPorNombre]]    Script Date: 16/05/2018 12:10:58 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaAlmacenPorNombre]
	@nombre as nvarchar(50)
AS
BEGIN
	SELECT * FROM almacen WHERE nombre =  @nombre
END
GO


