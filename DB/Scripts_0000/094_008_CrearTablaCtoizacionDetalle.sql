-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Julio 2018
-- Description:	Creación tabla cotizacion_detalle
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[cotizacion_detalle]
(
	[id_cotizacion_detalle] [int] IDENTITY(1,1) NOT NULL,
	[id_cotizacion] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[consecutivo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[id_unidad_medida] [int] NOT NULL,
	CONSTRAINT [PK_cotizacion_detalle] PRIMARY KEY CLUSTERED 
	(
		[id_cotizacion_detalle] ASC,
		[id_cotizacion] ASC,
		[id_articulo] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE 
	[dbo].[cotizacion_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotazion_detalle_cotizacion] 
	FOREIGN KEY([id_cotizacion])
	REFERENCES [dbo].[cotizacion] ([id_cotizacion])
GO

ALTER TABLE 
	[dbo].[cotizacion_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_detalle_articulo] 
	FOREIGN KEY([id_articulo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE 
	[dbo].[cotizacion_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_detalle_unidad_medida] 
	FOREIGN KEY([id_unidad_medida])
	REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO
