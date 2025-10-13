ALTER TABLE [dbo].[articulo] drop CONSTRAINT [FK_articulo_articulo_adicionales]
GO

ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_articulo_adicionales] FOREIGN KEY([id_articulo_adicionales])
REFERENCES [dbo].[articulo_adicionales] ([id_articulo_adicionales])
GO

ALTER TABLE [dbo].[articulo] CHECK CONSTRAINT [FK_articulo_articulo_adicionales]
GO