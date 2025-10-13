-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-11-30
-- Description:	Agregar columna abre_cajon a forma_pago
-- =============================================

UPDATE
	forma_pago
SET
	abre_cajon = 1
WHERE
	id_forma_pago = 1 OR
	id_forma_pago = 8 OR
	id_forma_pago = 11 OR
	id_forma_pago = 13