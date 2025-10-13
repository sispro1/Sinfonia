
/****** Object:  StoredProcedure [dbo].[[spConsultaCatalogoCompletoBanco]]    Script Date: 15/05/2018 10:55:31 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoBanco]
AS
BEGIN
	SELECT * FROM banco WHERE activo = 1
END
GO


