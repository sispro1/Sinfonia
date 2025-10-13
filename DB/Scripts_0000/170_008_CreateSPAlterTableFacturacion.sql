--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018/11/30
-- Description:	Cambiar campos de la tabla facturacion
-- =============================================

ALTER TABLE facturacion DROP COLUMN fecha_sellado
ALTER TABLE facturacion DROP COLUMN fecha_timbrado
ALTER TABLE facturacion ALTER COLUMN fecha_generado datetime null
ALTER TABLE facturacion ADD subtotal decimal(18,4)
ALTER TABLE facturacion ADD iva decimal(18,4)
ALTER TABLE facturacion ADD ieps decimal(18,4)
ALTER TABLE facturacion ADD descuento decimal(18,4)
ALTER TABLE facturacion ADD total decimal(18,4)
ALTER TABLE facturacion ADD id_cliente int not null

ALTER TABLE facturacion WITH CHECK ADD CONSTRAINT [FK_facturacion_cliente] FOREIGN KEY (id_cliente)
REFERENCES cliente (id_cliente)