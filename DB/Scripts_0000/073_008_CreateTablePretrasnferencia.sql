-- =============================================
-- Author:		Carolina Franco
-- Create date: 0 Junio 2018
-- Description:	Creación tabla pretransferncia
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[pretransferencia]
(
	[id_pretransferencia] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[folio] [nvarchar](10) NOT NULL,
	[observaciones]  [nvarchar](100) NULL,
	[subtotal]  [decimal](18,2) NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[total_neto] [decimal](18,2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_sucursal_origen] [int] NOT NULL,
	[fecha_cancelado] [datetime] NULL,
	[fecha_fin_vigencia] [datetime] NULL,
	[estado] [nvarchar](10) NULL,
	[id_transferencia_entrada] [int] NULL,
	CONSTRAINT [PK_pretransferencia] PRIMARY KEY CLUSTERED 
	(
		[id_pretransferencia] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
	CONSTRAINT [UNIQUE_premovimiento_folio] UNIQUE NONCLUSTERED 
	(
		[folio] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[pretransferencia]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[pretransferencia]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_sucursal_origen] 
	FOREIGN KEY([id_sucursal_origen])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[pretransferencia]  
WITH CHECK 
	ADD  CONSTRAINT [FK_pretransferencia_transferencia_entrada] 
	FOREIGN KEY([id_transferencia_entrada])
	REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO


