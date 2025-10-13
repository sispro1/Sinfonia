
/****** Object:  StoredProcedure [dbo].[spConsultaMovimientoAlmacenDetallePorIdMovimientoAlmacen]    Script Date: 28/06/2018 05:22:17 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 27 junio 2018
-- Description:	Consulta de Orden Compra Detalle pendientes por Orden de Compra
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaMovimientoAlmacenDetallePorIdMovimientoAlmacen]
	@idMovimientoAlmacen as int
AS
BEGIN	
	SELECT mad.id_movimiento_almacen_detalle,a.id_articulo, a.desc_mayoreo FROM movimiento_almacen_detalle mad INNER JOIN articulo a ON a.id_articulo = mad.id_articulo WHERE mad.id_movimiento_almacen = @idMovimientoAlmacen;

END
GO


