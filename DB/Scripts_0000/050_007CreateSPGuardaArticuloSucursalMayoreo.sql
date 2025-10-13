
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Inserta articulo_sucursal_mayoreo
-- =============================================
CREATE PROCEDURE spGuardaArticuloSucursalMayoreo
	@idArticulo as int,
	@idSucursal as int
AS
BEGIN
Declare @id decimal;
	INSERT INTO [dbo].[articulo_sucursal_mayoreo]
           ([id_articulo]
           ,[id_sucursal])
     VALUES
           (@idArticulo
           ,@idSucursal)
		   set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_articulo_sucursal_mayoreo'
END
GO
