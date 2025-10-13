-- =============================================
-- Author:		Carolina Franco
-- Create date: 05 Septiembre 2018
-- Description:	Alter tabla cierre
-- =============================================

ALTER TABLE cierre DROP COLUMN monto_entrada_efectivo
ALTER TABLE cierre DROP COLUMN monto_salida_efectivo
ALTER TABLE cierre DROP COLUMN monto_entrada_tarjeta
ALTER TABLE cierre DROP COLUMN monto_devuelto
ALTER TABLE cierre DROP COLUMN monto_vales


ALTER TABLE cierre ADD dotacion_inicial decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_incrementos decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_retiros decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_cambio decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_gastos decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_efec_caja decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_otras_formas_pago decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_venta decimal(18,4) NOT NULL
ALTER TABLE cierre ADD total_devoluciones decimal(18,4) NOT NULL