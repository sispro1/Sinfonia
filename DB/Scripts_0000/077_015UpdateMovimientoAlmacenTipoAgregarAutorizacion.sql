-- =============================================
-- Author:		Aldo Barugola
-- Create date: 02 JULIO 2018
-- Description:	Agregar dato autorizacion
-- =============================================
UPDATE movimiento_almacen_tipo SET autorizacion = 1 WHERE id_movimiento_almacen_tipo IN(1,2,8,9,10,11);
UPDATE movimiento_almacen_tipo SET autorizacion = 0 WHERE id_movimiento_almacen_tipo IN(3,4,5,6,7,12);