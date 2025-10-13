-- =============================================
-- Author:		Carolina Franco
-- Create date: 2019-03-09
-- Description:	Actualiza columna folio_facturacion de caja
-- =============================================


ALTER TABLE caja
ALTER COLUMN folio_factura_actual nvarchar(40);

ALTER TABLE caja
ALTER COLUMN folio_cons_int_actual nvarchar(40);

