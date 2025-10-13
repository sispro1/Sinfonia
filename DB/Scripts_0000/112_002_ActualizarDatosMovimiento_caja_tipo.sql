-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-16
-- Description:	Agregan datos de clave en la tabla movimiento_caja_tipo
-- =============================================
UPDATE movimiento_caja_tipo
SET clave = 'B'
WHERE id_movimiento_caja_tipo = 1;

UPDATE movimiento_caja_tipo
SET clave = 'F'
WHERE id_movimiento_caja_tipo = 2;

UPDATE movimiento_caja_tipo
SET clave = 'N'
WHERE id_movimiento_caja_tipo = 3;

UPDATE movimiento_caja_tipo
SET clave = 'R'
WHERE id_movimiento_caja_tipo = 4;

UPDATE movimiento_caja_tipo
SET clave = 'G'
WHERE id_movimiento_caja_tipo = 5;