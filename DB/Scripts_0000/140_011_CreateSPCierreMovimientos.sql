

/****** Object:  StoredProcedure [dbo].[spCierreMovimientos]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Movimientos
-- =============================================
CREATE PROCEDURE [dbo].[spCierreMovimientos]
	@fecha as date
AS
BEGIN
	--arqueo
	delete from arqueo_desglose where id_arqueo in(select id_arqueo from arqueo where fecha_registro < @fecha);
	delete from arqueo where fecha_registro < @fecha;

	--vale_devolucion
	delete from vale_devolucion where id_devolucion in(select id_movimiento_almacen from movimiento_almacen where fecha_registro < @fecha);

	--receta_venta
	delete from receta_venta where id_venta in(select id_movimiento_almacen from movimiento_almacen where fecha_registro < @fecha);

	--promocion_venta
	delete from promocion_venta where id_ticket in(select id_movimiento_almacen from movimiento_almacen where fecha_registro < @fecha);

	--cotizacion
	delete from cotizacion_detalle where id_cotizacion in(select c.id_cotizacion from movimiento_almacen ma inner join cotizacion c on ma.id_movimiento_almacen = c.id_venta where ma.fecha_registro < @fecha);
	delete from cotizacion where id_venta in(select id_movimiento_almacen from movimiento_almacen where fecha_registro < @fecha);

	--tira_banco
	update movimiento_caja set id_tira_banco = null where fecha_registro < @fecha;
	delete from tira_banco where id_folio_final in(select id_movimiento_caja from movimiento_caja where fecha_registro < @fecha) or id_folio_inicial in(select id_movimiento_caja from movimiento_caja where fecha_registro < @fecha);

	--REGFACTCOMPRA
	delete from REGFACTCOMPRAS where RF_FECREG < @fecha;

	--movimiento_caja
	delete from movimiento_caja_desglose where id_movimiento_caja in(select id_movimiento_caja from movimiento_caja where fecha_registro < @fecha);
	delete from movimiento_caja where fecha_registro < @fecha;

	--movimiento_almacen
	delete from movimiento_almacen_detalle where id_movimiento_almacen in(select id_movimiento_almacen from movimiento_almacen where fecha_registro < @fecha);
	delete from movimiento_almacen where fecha_registro < @fecha;
	
END
GO


