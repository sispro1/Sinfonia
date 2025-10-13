
/****** Object:  StoredProcedure [dbo].[spActualizarSucursal]    Script Date: 13/05/2018 01:33:48 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarSucursal]
	@clave as nvarchar(50),
	@nombre as nvarchar(50),
	@idZona as int,
	@ip as nvarchar(50),
	@nombreBD as nvarchar(50),
	@usuarioBD as nvarchar(50),
	@contrasena as nvarchar(50),
	@activo as tinyint
AS
BEGIN
	UPDATE sucursal SET clave_sucursal = @clave,
						nombre = @nombre,
						id_zona = @idZona,
						direccion_ip = @ip,
						nombre_bd = @nombreBD,
						usuario_bd = @usuarioBD,
						contrasena = @contrasena,
						activo = @activo
	WHERE clave_sucursal = @clave

	SELECT * FROM sucursal WHERE clave_sucursal = @clave
END

GO


