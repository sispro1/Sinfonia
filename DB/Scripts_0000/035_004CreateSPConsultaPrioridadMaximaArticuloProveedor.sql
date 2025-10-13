

/****** Object:  StoredProcedure [dbo].[spConsultaPrioridadMaximaArticuloProveedor]    Script Date: 27/05/2018 08:06:29 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaPrioridadMaximaArticuloProveedor]
	@idArticulo as int
AS
BEGIN
	SELECT MAX(prioridad) as prioridad FROM articulo_proveedor WHERE id_articulo = @idArticulo
END


GO


