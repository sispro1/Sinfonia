-- =============================================
-- Author:      Carlos Negrete
-- Create date: 21.Agosto.2018
-- Description: INSERT Data
-- =============================================

ALTER TABLE [dbo].[caja] DROP CONSTRAINT [FK_caja_tipo_caja]

DELETE FROM [dbo].[tipo_caja]

DBCC CHECKIDENT ('dbo.tipo_caja', RESEED, 0);
INSERT INTO tipo_caja VALUES('Master',GETDATE())
INSERT INTO tipo_caja VALUES('Sistemas',GETDATE())
INSERT INTO tipo_caja VALUES('Mayoreo',GETDATE())
INSERT INTO tipo_caja VALUES('Super',GETDATE())
INSERT INTO tipo_caja VALUES('Cotizaciones',GETDATE())

ALTER TABLE [dbo].[caja]  WITH CHECK ADD  CONSTRAINT [FK_caja_tipo_caja] FOREIGN KEY([id_tipo_caja])
REFERENCES [dbo].[tipo_caja] ([id_tipo_caja])
GO

ALTER TABLE [dbo].[caja] CHECK CONSTRAINT [FK_caja_tipo_caja]
GO



