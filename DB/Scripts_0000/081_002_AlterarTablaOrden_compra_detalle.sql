-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2018-06-29
-- Description:	Se cambio cantidad a decimal y se eliminaron iva e ieps
-- =============================================
DELETE orden_compra_detalle

ALTER TABLE 
	orden_compra_detalle 
ALTER COLUMN 
	cantidad DECIMAL(18,2)

ALTER TABLE
	orden_compra_detalle
DROP CONSTRAINT 
	FK_orden_compra_detalle_iva,
	FK_orden_compra_detalle_ieps

ALTER TABLE 
	orden_compra_detalle 
DROP COLUMN
	id_impuesto_iva,
	id_impuesto_ieps