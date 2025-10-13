-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2019-01-31
-- Description:	Agrega columan id_cliente_global
-- =============================================

ALTER TABLE configuracion_facturacion ADD id_cliente_global int not null;
ALTER TABLE configuracion_facturacion WITH CHECK ADD  CONSTRAINT [FK_configuracion_facturacion_cliente] FOREIGN KEY([id_cliente_global])
REFERENCES [dbo].[cliente] ([id_cliente]);