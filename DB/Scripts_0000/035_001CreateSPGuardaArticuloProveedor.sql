

/****** Object:  StoredProcedure [dbo].[spGuardaArticuloProveedor]    Script Date: 27/05/2018 08:06:29 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaArticuloProveedor]
	@idArticulo as int,
	@idProveedor as int,
	@prioridad as int,
	@costo as decimal(18,2)
AS
BEGIN
	INSERT INTO [dbo].[articulo_proveedor]
           ([id_articulo]
           ,[id_proveedor]
           ,[prioridad]
           ,[costo]
           ,[fecha_alta])
     VALUES
           (@idArticulo
           ,@idProveedor
           ,@prioridad
           ,@costo
           ,GETDATE())
	SELECT * FROM articulo_proveedor WHERE id_articulo = @idArticulo and id_proveedor = @idProveedor
END


GO


