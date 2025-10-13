
/****** Object:  StoredProcedure [dbo].[spConsultarSucursalPorClave]    Script Date: 13/05/2018 01:35:12 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarSucursalPorClave]
	@clave as nvarchar(50)
AS
BEGIN
	SELECT * FROM sucursal WHERE clave_sucursal = @clave
END

GO


