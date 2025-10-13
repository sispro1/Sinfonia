-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla promocion_regalo
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion_regalo]
(
	[id_promocion_regalo] [int] IDENTITY(1,1) NOT NULL,
	[id_promocion] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[cantidad] [nvarchar](50) NOT NULL,
	[id_unidad_medida] [int] NOT NULL
	CONSTRAINT [PK_promocion_regalo] PRIMARY KEY CLUSTERED
	(
		[id_promocion_regalo] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[promocion_regalo]  WITH CHECK ADD  CONSTRAINT [FK_promocion_regalo_promocion] FOREIGN KEY([id_promocion])
REFERENCES [dbo].[promocion] ([id_promocion])
GO

ALTER TABLE [dbo].[promocion_regalo]  WITH CHECK ADD  CONSTRAINT [FK_promocion_regalo_articulo] FOREIGN KEY([id_articulo])
REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE [dbo].[promocion_regalo]  WITH CHECK ADD  CONSTRAINT [FK_promocion_regalo_unidad_medida] FOREIGN KEY([id_unidad_medida])
REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO