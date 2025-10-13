-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018/12/04
-- Description:	Quitar constraint de folio fiscal
-- =============================================

ALTER TABLE facturacion DROP CONSTRAINT [UNIQUE_facturacion_folio_fiscal]