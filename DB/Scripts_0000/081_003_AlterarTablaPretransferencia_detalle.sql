-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2018-06-29
-- Description:	Se cambio cantidad a decimal y se eliminaron iva e ieps
-- =============================================
DELETE pretransferencia_detalle

ALTER TABLE 
	pretransferencia_detalle 
ALTER COLUMN 
	cantidad DECIMAL(18,2)

ALTER TABLE
	pretransferencia_detalle
DROP CONSTRAINT 
	FK_pretransferencia_detalle_iva,
	FK_pretransferencia_detalle_ieps

ALTER TABLE 
	pretransferencia_detalle 
DROP COLUMN
	id_impuesto_iva,
	id_impuesto_ieps