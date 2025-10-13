

/****** Object:  StoredProcedure [dbo].[spGuardaArticuloPrecio]    Script Date: 27/05/2018 06:04:55 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaArticuloPrecio]
	@idArticulo as int,
	@noOrden as int,
	@margen as decimal(18,2),
	@precio as decimal(18,4),
	@cantidad as int,
	@utilidad as decimal(18,2)
AS
BEGIN
	INSERT INTO [dbo].[articulo_precio]
           ([id_articulo]
           ,[no_orden]
           ,[margen_utilidad]
           ,[precio_venta]
           ,[cantidad]
           ,[utilidad]
           ,[fecha_modificacion]
           ,[fecha_alta])
     VALUES
           (@idArticulo
           ,@noOrden
           ,@margen
           ,@precio
           ,@cantidad
           ,@utilidad
           ,GETDATE()
           ,GETDATE())
	SELECT * FROM articulo_precio WHERE id_articulo = @idArticulo and no_orden = @noOrden
END

GO


