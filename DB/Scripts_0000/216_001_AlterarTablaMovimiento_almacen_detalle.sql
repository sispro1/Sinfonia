-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-16
-- Description:	Cabiar a 18,6 los decimales de movimiento almacen detalle
-- =============================================

ALTER TABLE movimiento_almacen_detalle ALTER COLUMN descuento DECIMAL(18,6) NOT NULL
GO
ALTER TABLE movimiento_almacen_detalle ALTER COLUMN importe DECIMAL(18,6) NOT NULL
GO
ALTER TABLE movimiento_almacen_detalle ALTER COLUMN subtotal DECIMAL(18,6) NOT NULL
GO
ALTER TABLE movimiento_almacen_detalle ALTER COLUMN iva DECIMAL(18,6) NOT NULL
GO
ALTER TABLE movimiento_almacen_detalle ALTER COLUMN ieps DECIMAL(18,6) NOT NULL
