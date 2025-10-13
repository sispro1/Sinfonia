
/****** Object:  StoredProcedure [dbo].[spConsultaArticuloPrecioPorArticuloDataTable]    Script Date: 26/07/2018 11:16:01 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-27
-- Description:	Consulta de Articulo Precio por Articulo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloPrecioPorArticuloDataTable]
	@id_articulo AS	int
AS
BEGIN
	SELECT 
		no_orden,
		precio_venta,
		cantidad,
		precio_venta * cantidad precio_cantidad
	FROM
		articulo_precio
	WHERE
		id_articulo = @id_articulo
END
GO


