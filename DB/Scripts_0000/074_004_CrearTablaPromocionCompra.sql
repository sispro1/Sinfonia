-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Junio 2018
-- Description:	Creación tabla promocion_compra
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion_compra]
(
	[id_promocion_compra] [int] IDENTITY(1,1) NOT NULL,
	[id_promocion] [int] NOT NULL,
	[id_referencia] [int] NOT NULL,
	[clave] [nvarchar](50) NOT NULL,
	[descripcion] [nvarchar](100) NOT NULL,
	[cantidad] [int] NOT NULL,
	[id_unidad_medida] [int] NOT NULL
	CONSTRAINT [PK_promocion_compra] PRIMARY KEY CLUSTERED
	(
		[id_promocion_compra] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[promocion_compra]  WITH CHECK ADD  CONSTRAINT [FK_promocion_compra_promocion] FOREIGN KEY([id_promocion])
REFERENCES [dbo].[promocion] ([id_promocion])
GO

ALTER TABLE [dbo].[promocion_compra]  WITH CHECK ADD  CONSTRAINT [FK_promocion_compra_unidad_medida] FOREIGN KEY([id_unidad_medida])
REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO