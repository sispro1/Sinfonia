-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla movimiento_almacen
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[movimiento_almacen]
(
	[id_movimiento_almacen] [int] IDENTITY(1,1) NOT NULL,
	[id_movimiento_almacen_tipo] [int] NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[id_caja] [int] NOT NULL,
	[folio] [nvarchar](10) NOT NULL,
	[observaciones]  [nvarchar](100) NULL,
	[subtotal]  [decimal](18,2) NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[total_neto] [decimal](18,2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario_logueado] [int] NOT NULL,
	[id_usuario_autorizo] [int] NOT NULL,
	-- NO FORZOSOS
	[id_facturacion]  [int] NULL,
	[id_referencia][int] NULL,
	[referencia] [nvarchar](10) NULL,
	[codigo_autorizacion] [nvarchar](10) NULL,
	[folio_fiscal] [nvarchar](50) NULL,
	[id_sucursal_origen] [int] NULL,
	[id_sucursal_destino] [int] NULL,
	[id_almacen_origen] [int] NULL,
	[id_proveedor] [int] NULL,
	[id_cliente] [int] NULL,
	[id_consolidacion] [int] NULL,
	[fecha_cancelado] [datetime] NULL,
	[fecha_devuelto] [datetime] NULL,
	CONSTRAINT [PK_movimiento_almacen] PRIMARY KEY CLUSTERED 
	(
		[id_movimiento_almacen] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_movimiento_almacen_folio] UNIQUE NONCLUSTERED 
	(
		[folio] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_movimiento_almacen_tipo] 
	FOREIGN KEY([id_movimiento_almacen_tipo])
	REFERENCES [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_almacen] 
	FOREIGN KEY([id_almacen])
	REFERENCES [dbo].[almacen] ([id_almacen])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_usuario_logueado] 
	FOREIGN KEY([id_usuario_logueado])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_usuario_autorizo] 
	FOREIGN KEY([id_usuario_autorizo])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_facturacion] 
	FOREIGN KEY([id_facturacion])
	REFERENCES [dbo].[facturacion] ([id_facturacion])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_sucursal_origen] 
	FOREIGN KEY([id_sucursal_origen])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_sucursal_destino] 
	FOREIGN KEY([id_sucursal_destino])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_almacen_origen] 
	FOREIGN KEY([id_almacen_origen])
	REFERENCES [dbo].[almacen] ([id_almacen])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_proveedor] 
	FOREIGN KEY([id_proveedor])
	REFERENCES [dbo].[proveedor] ([id_proveedor])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_cliente] 
	FOREIGN KEY([id_cliente])
	REFERENCES [dbo].[cliente] ([id_cliente])
GO

ALTER TABLE 
	[dbo].[movimiento_almacen]  
WITH CHECK 
	ADD  CONSTRAINT [FK_movimiento_almacen_consolidacion] 
	FOREIGN KEY([id_consolidacion])
	REFERENCES [dbo].[consolidacion] ([id_consolidacion])
GO

