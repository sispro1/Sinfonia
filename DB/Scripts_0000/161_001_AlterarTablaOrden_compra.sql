-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-11-07
-- Description:	Agrega columna id_compra a la tabla orden_compra 
-- =============================================

ALTER TABLE
	orden_compra
ADD
	id_compra INT null

ALTER TABLE 
	orden_compra
WITH CHECK ADD  CONSTRAINT 
	FK_orden_compra_compra 
FOREIGN KEY
	(id_compra)
REFERENCES 
	movimiento_almacen(id_movimiento_almacen)