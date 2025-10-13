
/****** Object:  StoredProcedure [dbo].[spConsultaOrdenCompraDetallePorIdOrdenCompra]    Script Date: 02/07/2018 11:00:52 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 02 julio 2018
-- Description:	Consulta de Orden Compra Detalle pendientes por Orden de Compra
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaMovimientoAlmacenTipoPorId]
	@idMovimientoAlmacenTipo as int
AS
BEGIN	
	select * from movimiento_almacen_tipo where id_movimiento_almacen_tipo = @idMovimientoAlmacenTipo;
END
GO


