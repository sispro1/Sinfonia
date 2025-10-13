SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 11.julio.2018
-- Description:	Obtener todos los id_movimiento_almacen_detalle por id_movimiento_alamcen
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarListaIDsMADetallePorMA]
	@idMovimientoAlmacen AS INT
AS
BEGIN
	SELECT id_movimiento_almacen_detalle FROM movimiento_almacen_detalle
	WHERE id_movimiento_almacen = @idMovimientoAlmacen
END