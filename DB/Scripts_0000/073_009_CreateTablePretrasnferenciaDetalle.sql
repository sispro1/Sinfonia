-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla pretransferencia_detalle
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[pretransferencia_detalle]
(
	[id_pretransferencia_detalle] [int] IDENTITY(1,1) NOT NULL,
	[id_pretransferencia] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[consecutivo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[costo_unitario] [decimal](18,2) NOT NULL,
	[id_unidad_medida] [int] NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[importe] [decimal](18,2) NOT NULL,
	[id_impuesto_iva] [int] NULL,
	[id_impuesto_ieps] [int] NULL,
	CONSTRAINT [PK_pretransferencia_detalle] PRIMARY KEY CLUSTERED 
	(
		[id_pretransferencia_detalle] ASC,
		[id_pretransferencia] ASC,
		[id_articulo] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE 
	[dbo].[pretransferencia_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_detalle_pretransferencia] 
	FOREIGN KEY([id_pretransferencia])
	REFERENCES [dbo].[pretransferencia] ([id_pretransferencia])
GO

ALTER TABLE 
	[dbo].[pretransferencia_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_detalle_articulo] 
	FOREIGN KEY([id_articulo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE 
	[dbo].[pretransferencia_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_detalle_unidad_medida] 
	FOREIGN KEY([id_unidad_medida])
	REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO

ALTER TABLE 
	[dbo].[pretransferencia_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_detalle_iva] 
	FOREIGN KEY([id_impuesto_iva])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO

ALTER TABLE 
	[dbo].[pretransferencia_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_detalle_ieps] 
	FOREIGN KEY([id_impuesto_ieps])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO


