

/****** Object:  StoredProcedure [dbo].[spConsultaLineaDeNegocioPorDescripcion]    Script Date: 17/05/2018 01:29:23 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaLineaDeNegocioPorDescripcion]
	@descripcion as nvarchar(50)
AS
BEGIN
	SELECT * FROM linea_negocio WHERE descripcion = @descripcion
END


GO


