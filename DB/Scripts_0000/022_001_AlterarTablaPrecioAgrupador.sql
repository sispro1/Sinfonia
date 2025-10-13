
-- =============================================
-- Author:        Carolina Franco
-- Create date: 21.mayo.2018
-- Description:    Correcciones a la tabla precio agrupador
-- =============================================

ALTER TABLE
	precio_agrupador
ADD
	id_agrupador_articulo int NOT NULL;
	
ALTER TABLE
	precio_agrupador
ADD CONSTRAINT

FK_precio_agrupador_articulo_agrupador
FOREIGN KEY
(id_agrupador_articulo)
REFERENCES
agrupador_articulo(id_agrupador_articulo);

EXEC sp_rename 'precio_agrupador.fecha_atla', 'fecha_alta', 'COLUMN'