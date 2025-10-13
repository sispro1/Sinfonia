

/****** Object:  StoredProcedure [dbo].[spActualizaAlmacen]    Script Date: 16/05/2018 12:14:56 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaAlmacen]
	@nombre as nvarchar(50),
	@esMayoreo as tinyint,
	@activo as tinyint,
	@idSucursal as int,
	@clave as nvarchar(50)
AS
BEGIN

	UPDATE almacen SET activo = @activo,nombre = @nombre, id_sucursal = @idSucursal, es_mayoreo = @esMayoreo where clave = @clave

	SELECT * FROM almacen WHERE clave = @clave
END
GO


