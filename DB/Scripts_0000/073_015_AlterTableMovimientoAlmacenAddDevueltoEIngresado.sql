
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 02 JULIO 2018
-- Description:	Eliminar columna fecha_devuelto y agregar devuelto en tabla movimiento_almacen
-- =============================================

ALTER TABLE movimiento_almacen ADD devuelto tinyint;
ALTER TABLE movimiento_almacen DROP COLUMN fecha_devuelto