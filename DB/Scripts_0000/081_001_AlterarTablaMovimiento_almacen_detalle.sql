-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2018-06-29
-- Description:	Se cambio cantidad a decimal y se eliminaron iva e ieps
-- =============================================
DELETE movimiento_almacen_detalle

ALTER TABLE 
	movimiento_almacen_detalle 
ALTER COLUMN 
	cantidad DECIMAL(18,2)

ALTER TABLE
	movimiento_almacen_detalle
DROP CONSTRAINT 
	FK_movimiento_almacen_detalle_impuesto_iva,
	FK_movimiento_almacen_detalle_impuesto_ieps

ALTER TABLE 
	movimiento_almacen_detalle 
DROP COLUMN
	id_impuesto_iva,
	id_impuesto_ieps