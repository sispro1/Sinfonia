-- =============================================
-- Author:		Carolina Franco
-- Create date: 17 Junio 2018
-- Description:	Modificacion tabla articulo_oferta
-- =============================================

EXEC sp_RENAME 'articulo_oferta.cantidad', 'cantidad_min', 'COLUMN';
ALTER TABLE articulo_oferta ALTER COLUMN cantidad_min decimal(18,4) NOT NULL;
ALTER TABLE articulo_oferta ADD cantidad_max decimal(18,4) NOT NULL;