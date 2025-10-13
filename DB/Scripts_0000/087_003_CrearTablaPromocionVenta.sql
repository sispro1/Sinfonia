-- =============================================
-- Author:		Carolina Franco
-- Create date: 2 Julio 2018
-- Description:	Creación tabla promocion_venta
-- =============================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[promocion_venta]
(
	[id_promocion_venta] [int] IDENTITY(1,1) NOT NULL,
	[id_promocion] [int] NOT NULL,
	[id_ticket] [int] NOT NULL,
	[id_articulo_regalo] [int] NOT NULL,
	[monto_cantidad]  [decimal](18,2) NOT NULL,
	[fecha_registro] [datetime] NOT NULL,
	CONSTRAINT [PK_promocion_venta] PRIMARY KEY CLUSTERED 
	(
		[id_promocion_venta] ASC
	)
) ON [PRIMARY]
GO

-------
--  FOREIGN KEYS
-------

ALTER TABLE 
	[dbo].[promocion_venta]  
WITH CHECK 
	ADD  CONSTRAINT [FK_promo_venta_promocion] 
	FOREIGN KEY([id_promocion])
	REFERENCES [dbo].[promocion] ([id_promocion])
GO

ALTER TABLE 
	[dbo].[promocion_venta]  
WITH CHECK 
	ADD  CONSTRAINT [FK_promo_venta_ticket] 
	FOREIGN KEY([id_ticket])
	REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO

ALTER TABLE 
	[dbo].[promocion_venta]  
WITH CHECK 
	ADD  CONSTRAINT [FK_promo_venta_articulo] 
	FOREIGN KEY([id_articulo_regalo])
	REFERENCES [dbo].[articulo] ([id_articulo])
GO


