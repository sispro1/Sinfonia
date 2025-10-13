

/****** Object:  StoredProcedure [dbo].[[spGuardaAlmacen]]    Script Date: 15/05/2018 11:51:27 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaAlmacen]
	@idSucursal as int,
	@clave as nvarchar(50),
	@nombre as nvarchar(50),
	@esMayoreo as tinyint
AS
BEGIN
	INSERT INTO almacen (id_sucursal,clave,nombre,es_mayoreo,fecha_alta,activo) VALUES (@idSucursal,@clave,@nombre,@esMayoreo,GETDATE(),1)

	SELECT * FROM almacen WHERE clave = @clave
END
GO


