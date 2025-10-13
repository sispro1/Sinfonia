-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla movimiento_almacen_detalle
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[movimiento_almacen_detalle]
(
	[id_movimiento_almacen_detalle] [int] IDENTITY(1,1) NOT NULL,
	[id_movimiento_almacen] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[id_articulo] [int] NOT NULL,
	[consecutivo] [int] NOT NULL,
	[cantidad] [int] NOT NULL,
	[costo_unitario] [decimal](18,2) NOT NULL,
	[id_unidad_medida] [int] NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[importe] [decimal](18,2) NOT NULL,
	[id_impuesto_iva] [int] NULL,
	[id_impuesto_ieps] [int] NULL,
	CONSTRAINT [PK_movimiento_almacen_detalle] PRIMARY KEY CLUSTERED 
	(
		[id_movimiento_almacen_detalle] ASC,
		[id_movimiento_almacen] ASC,
		[id_articulo] ASC
	)
) ON [PRIMARY]
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_movimiento_almacen] 
	FOREIGN KEY([id_movimiento_almacen])
	REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_almacen] 
	FOREIGN KEY([id_almacen])
	REFERENCES [dbo].[almacen] ([id_almacen])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_articulo] 
	FOREIGN KEY([id_articulo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_unidad_medida] 
	FOREIGN KEY([id_unidad_medida])
	REFERENCES [dbo].[unidad_medida] ([id_unidad_medida])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_impuesto_iva] 
	FOREIGN KEY([id_impuesto_iva])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen_detalle]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_detalle_impuesto_ieps] 
	FOREIGN KEY([id_impuesto_ieps])
	REFERENCES [dbo].[impuesto] ([id_impuesto])
GO


