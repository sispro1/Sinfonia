-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Julio 2018
-- Description:	Creación tabla cotizacion
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[cotizacion]
(
	[id_cotizacion] [int] IDENTITY(1,1) NOT NULL,
	[id_sucursal] [int] NOT NULL,
	[id_almacen] [int] NOT NULL,
	[id_caja] [int] NOT NULL,	
	[id_cliente] [int] NULL,
	[nombre_cliente] [nvarchar](50) NOT NULL,
	[observaciones]  [nvarchar](100) NULL,
	[subtotal]  [decimal](18,2) NOT NULL,
	[descuento] [decimal](18,2) NOT NULL,
	[total_neto] [decimal](18,2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	[id_usuario] [int] NOT NULL,
	CONSTRAINT [PK_cotizacion] PRIMARY KEY CLUSTERED 
	(
		[id_cotizacion] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[cotizacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_sucursal] 
	FOREIGN KEY([id_sucursal])
	REFERENCES [dbo].[sucursal] ([id_sucursal])
GO

ALTER TABLE 
	[dbo].[cotizacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_almacen] 
	FOREIGN KEY([id_almacen])
	REFERENCES [dbo].[almacen] ([id_almacen])
GO

ALTER TABLE 
	[dbo].[cotizacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_caja] 
	FOREIGN KEY([id_caja])
	REFERENCES [dbo].[caja] ([id_caja])
GO

ALTER TABLE 
	[dbo].[cotizacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_cliente] 
	FOREIGN KEY([id_cliente])
	REFERENCES [dbo].[cliente] ([id_cliente])
GO

ALTER TABLE 
	[dbo].[cotizacion]  
WITH CHECK 
	ADD  CONSTRAINT [FK_cotizacion_usuario] 
	FOREIGN KEY([id_usuario])
	REFERENCES [dbo].[usuario] ([id_usuario])
GO