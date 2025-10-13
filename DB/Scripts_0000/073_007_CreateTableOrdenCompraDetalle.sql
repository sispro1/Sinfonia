-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla orden_compra_detalle
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[orden_compra_detalle]
(
	[id_orden_compra_detalle] [int] IDENTITY(1,1) NOT NULL,
	[id_orden_compra] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[consecutivo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[costo_unitario] [decimal](18,2) NOT NULL,
	[id_unidad_medida] [int] NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[importe] [decimal](18,2) NOT NULL,
	[id_impuesto_iva] [int] NULL,
	[id_impuesto_ieps] [int] NULL,
	[ingresado] [bit] NOT NULL,
	[id_compra] [int] NOT NULL,
	CONSTRAINT [PK_orden_compra_detalle] PRIMARY KEY CLUSTERED 
	(
		[id_orden_compra_detalle] ASC,
		[id_orden_compra] ASC,
		[id_articulo] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_orden_compra] 
	FOREIGN KEY([id_orden_compra])
	REFERENCES [dbo].[orden_compra] ([id_orden_compra])
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_articulo] 
	FOREIGN KEY([id_articulo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_unidad_medida] 
	FOREIGN KEY([id_unidad_medida])
	REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_iva] 
	FOREIGN KEY([id_impuesto_iva])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_ieps] 
	FOREIGN KEY([id_impuesto_ieps])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO

ALTER TABLE 
	[dbo].[orden_compra_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_detalle_recepcion] 
	FOREIGN KEY([id_compra])
	REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO



