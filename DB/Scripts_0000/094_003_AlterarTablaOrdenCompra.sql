-- =============================================
-- Author:		Carlos Negrete
-- Create date: 17 julio 2018
-- Description:	orden compra
-- =============================================
ALTER TABLE orden_compra DROP COLUMN estado
ALTER TABLE orden_compra ADD id_promovimiento_almacen_estado int NOT NULL FOREIGN KEY REFERENCES promovimiento_almacen_estado(id_promovimiento_almacen_estado)


