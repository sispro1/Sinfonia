

/****** Object:  StoredProcedure [dbo].[[spConsultaAlmacenPorId]]    Script Date: 16/05/2018 12:14:56 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaAlmacenPorId]
	@id as int
AS
BEGIN
	SELECT * FROM almacen WHERE id_almacen = @id
END
GO


