ALTER TABLE orden_compra ALTER COLUMN subtotal decimal(18,6) NOT NULL;
ALTER TABLE orden_compra ALTER COLUMN descuento decimal(18,6) NOT NULL;
ALTER TABLE orden_compra ALTER COLUMN total_neto decimal(18,6) NOT NULL;

ALTER TABLE pretransferencia ALTER COLUMN subtotal decimal(18,6) NOT NULL ;
ALTER TABLE pretransferencia ALTER COLUMN descuento decimal(18,6) NOT NULL;
ALTER TABLE pretransferencia ALTER COLUMN total_neto decimal(18,6) NOT NULL;

ALTER TABLE orden_compra_detalle ALTER COLUMN costo_unitario decimal(18,6) NOT NULL;
ALTER TABLE orden_compra_detalle ALTER COLUMN descuento decimal(18,6) NOT NULL;
ALTER TABLE orden_compra_detalle ALTER COLUMN importe decimal(18,6) NOT NULL;

ALTER TABLE pretransferencia_detalle ALTER COLUMN costo_unitario decimal(18,6) NOT NULL;
ALTER TABLE pretransferencia_detalle ALTER COLUMN descuento decimal(18,6) NOT NULL;
ALTER TABLE pretransferencia_detalle ALTER COLUMN importe decimal(18,6) NOT NULL;