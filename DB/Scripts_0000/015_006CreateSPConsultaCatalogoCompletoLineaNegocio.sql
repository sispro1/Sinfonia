

/****** Object:  StoredProcedure [dbo].[spConsultarCatalogoCompletoLineaDeNegocio]    Script Date: 17/05/2018 10:11:41 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarCatalogoCompletoLineaDeNegocio]
AS
BEGIN
	SELECT * FROM linea_negocio WHERE activo = 1
END



GO


