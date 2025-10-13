-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla OrdenCompra
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[orden_compra]
(
	[id_orden_compra] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[folio] [nvarchar](10) NOT NULL,
	[observaciones]  [nvarchar](100) NULL,
	[subtotal]  [decimal](18,2) NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[total_neto] [decimal](18,2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_proveedor] [int] NOT NULL,
	[fecha_cancelado] [datetime] NULL,
	[fecha_fin_vigencia] [datetime] NULL,
	[estado] [nvarchar](10) NOT NULL,
	CONSTRAINT [PK_orden_compra] PRIMARY KEY CLUSTERED 
	(
		[id_orden_compra] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_orden_compra_folio] UNIQUE NONCLUSTERED 
	(
		[folio] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[orden_compra]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[orden_compra]  
WITH CHECK 
	ADD  CONSTRAINT [FK_orden_compra_proveedor] 
	FOREIGN KEY([id_proveedor])
	REFERENCES [dbo].[proveedor] ([id_proveedor])
GO
