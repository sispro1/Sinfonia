
/****** Object:  StoredProcedure [dbo].[spConsultarSucursalPorNombre]    Script Date: 13/05/2018 01:36:01 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarSucursalPorNombre]
	@nombre as nvarchar(50)
AS
BEGIN
	SELECT * FROM sucursal WHERE nombre = @nombre
END

GO


