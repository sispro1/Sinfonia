
/****** Object:  StoredProcedure [dbo].[spGuardarSucursal]    Script Date: 13/05/2018 01:36:36 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarSucursal]
	@clave as nvarchar(50),
	@nombre as nvarchar(50),
	@idZona as int,
	@ip as nvarchar(50),
	@nombreBD as nvarchar(50),
	@usuarioBD as nvarchar(50),
	@contrasena as nvarchar(50)
AS
BEGIN
	INSERT INTO sucursal VALUES(@clave,@nombre,@idZona,@ip,@nombreBD,@usuarioBD,@contrasena,GETDATE(),1)

	SELECT * FROM sucursal WHERE clave_sucursal = @clave
END

GO


