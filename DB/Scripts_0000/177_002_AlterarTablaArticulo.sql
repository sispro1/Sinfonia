--CarlosNegrete
ALTER TABLE [dbo].[articulo]  WITH CHECK ADD  CONSTRAINT [FK_articulo_familia] FOREIGN KEY([id_familia])
REFERENCES [dbo].[familia] ([id_familia])
GO