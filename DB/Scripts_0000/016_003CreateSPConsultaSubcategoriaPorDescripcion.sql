

/****** Object:  StoredProcedure [dbo].[spConsultaSubcategoriaPorDescripcion]    Script Date: 17/05/2018 11:14:34 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaSubcategoriaPorDescripcion]
	@descripcion as nvarchar(50)
AS
BEGIN

	SELECT * FROM subcategoria WHERE descripcion = @descripcion
END

GO


