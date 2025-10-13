
/****** Object:  StoredProcedure [dbo].[spConsultarCatalogoCompletoSucursal]    Script Date: 13/05/2018 01:37:00 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarCatalogoCompletoSucursal]
AS
BEGIN
	SELECT * FROM sucursal WHERE activo = 1
END


GO


