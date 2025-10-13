-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		2018-10-29
-- Description:     Actualiza 
-- =============================================
UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'V'
WHERE
	id_movimiento_almacen_tipo = 12

UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'T'
WHERE
	id_movimiento_almacen_tipo = 5

UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'S'
WHERE
	id_movimiento_almacen_tipo = 9

UPDATE
	movimiento_almacen_tipo
SET
	nombre = 'AUDITORIA SALIDA',
	clave = 'H'
WHERE
	id_movimiento_almacen_tipo = 11

UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'Z'
WHERE
	id_movimiento_almacen_tipo = 8

UPDATE 
	movimiento_almacen_tipo
SET
	nombre = 'AUDITORIA ENTRADA',
	clave = 'J'
WHERE
	id_movimiento_almacen_tipo = 6

UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'A'
WHERE
	id_movimiento_almacen_tipo = 4

UPDATE 
	movimiento_almacen_tipo
SET
	clave = 'E'
WHERE
	id_movimiento_almacen_tipo = 8