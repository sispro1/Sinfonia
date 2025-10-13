

/****** Object:  StoredProcedure [dbo].[spActualizaArticuloPrecio]    Script Date: 27/05/2018 06:04:55 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaArticuloPrecio]
	@idArticuloPrecio as int,
	@noOrden as int,
	@margen as decimal(18,2),
	@precio as decimal(18,4),
	@cantidad as int,
	@utilidad as decimal(18,2)
AS
BEGIN
	UPDATE [dbo].[articulo_precio]
   SET [no_orden] = @noOrden
      ,[margen_utilidad] = @margen
      ,[precio_venta] = @precio
      ,[cantidad] = @cantidad
      ,[utilidad] = @utilidad
      ,[fecha_modificacion] = GETDATE()
 WHERE id_articulo_precio = @idArticuloPrecio
	SELECT * FROM articulo_precio WHERE id_articulo_precio = @idArticuloPrecio
END

GO


