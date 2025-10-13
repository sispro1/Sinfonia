-- =============================================
-- Author:		Saul Cruces
-- Create date: 13.julio.2018
-- Description:	Cambiar tipo dato a columna referencia
-- =============================================
DELETE [movimiento_almacen_detalle]
DELETE [movimiento_almacen]

ALTER TABLE [movimiento_almacen] ALTER COLUMN [id_referencia] NVARCHAR(MAX) NULL
ALTER TABLE [movimiento_almacen] ALTER COLUMN [referencia] NVARCHAR(MAX) NULL
