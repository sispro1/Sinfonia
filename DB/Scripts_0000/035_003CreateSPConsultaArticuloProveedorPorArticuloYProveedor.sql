

/****** Object:  StoredProcedure [dbo].[spConsultaArticuloProveedorPorArticuloYProveedor]    Script Date: 27/05/2018 08:06:29 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloProveedorPorArticuloYProveedor]
	@idArticulo as int,
	@idProveedor as int
AS
BEGIN
	SELECT * FROM articulo_proveedor WHERE id_articulo = @idArticulo and id_proveedor = @idProveedor
END


GO


