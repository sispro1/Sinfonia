-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-06-13
-- Description:	Se agregan columnas costo, tasa_iva, tasa_ieps a la tabla movimiento_almacen_detalle
-- =============================================
ALTER TABLE movimiento_almacen_detalle ADD costo DECIMAL(18,6) NULL, tasa_iva DECIMAL(5,2) NULL, tasa_ieps DECIMAL(5,2) NULL