
/****** Object:  StoredProcedure [dbo].[spConsultaOrdenCompraDetallePorIdOrdenCompra]    Script Date: 26/06/2018 11:51:17 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 24 junio 2018
-- Description:	Consulta de Orden Compra Detalle pendientes por Orden de Compra
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaOrdenCompraDetallePorIdOrdenCompra]
	@idOrdenCompra as int
AS
BEGIN	
	select ocd.id_orden_compra_detalle,a.id_articulo, a.desc_mayoreo from orden_compra_detalle ocd inner join articulo a on a.id_articulo = ocd.id_articulo where ocd.id_orden_compra = @idOrdenCompra and ingresado = 0;
END
GO


