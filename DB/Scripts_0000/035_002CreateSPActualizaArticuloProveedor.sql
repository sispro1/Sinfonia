

/****** Object:  StoredProcedure [dbo].[spActualizaArticuloProveedor]    Script Date: 27/05/2018 08:06:29 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaArticuloProveedor]
	@idArticuloProveedor as int,
	@prioridad as int,
	@costo as decimal(18,2)
AS
BEGIN
	UPDATE [dbo].[articulo_proveedor]
   SET [prioridad] = @prioridad
      ,[costo] = @costo
 WHERE id_articulo_proveedor = @idArticuloProveedor
	SELECT * FROM articulo_proveedor WHERE id_articulo_proveedor = @idArticuloProveedor
END


GO


