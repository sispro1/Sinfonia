-- =============================================
-- Author:		Carlos Negrete
-- Create date: 17 julio 2018
-- Description:	alterar pretransferencia
-- =============================================
ALTER TABLE pretransferencia DROP COLUMN estado
ALTER TABLE pretransferencia ADD id_promovimiento_almacen_estado int NOT NULL FOREIGN KEY REFERENCES promovimiento_almacen_estado(id_promovimiento_almacen_estado)

