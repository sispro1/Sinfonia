
ALTER TABLE promocion add [id_proveedor] [int] NOT NULL

ALTER TABLE [dbo].[promocion]  WITH CHECK ADD  CONSTRAINT [FK_promocion_proveedor] FOREIGN KEY([id_proveedor])
REFERENCES [dbo].[proveedor] ([id_proveedor])
GO

ALTER TABLE [dbo].[promocion] CHECK CONSTRAINT [FK_promocion_proveedor]
GO