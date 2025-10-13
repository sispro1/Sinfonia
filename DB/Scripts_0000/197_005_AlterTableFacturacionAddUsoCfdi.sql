
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2019-03-01
-- Description:	Agregar campo id_uso_cfdi a facturacion
-- =============================================

ALTER TABLE facturacion ADD id_uso_cfdi int not null DEFAULT 1;

ALTER TABLE [dbo].[facturacion]  WITH CHECK ADD  CONSTRAINT [FK_facturacion_uso_cfdi] FOREIGN KEY(id_uso_cfdi)
REFERENCES [dbo].[uso_cfdi] (id_uso_cfdi)