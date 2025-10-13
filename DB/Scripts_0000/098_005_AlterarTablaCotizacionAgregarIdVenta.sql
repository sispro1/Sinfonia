SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Saul Cruces
-- Create date: 27.julio.2018
-- Description:	Agregar columna id_venta
-- =============================================

DELETE [dbo].[cotizacion]
GO

ALTER TABLE [dbo].[cotizacion] ADD [id_venta] [int] NULL
GO

ALTER TABLE [dbo].[cotizacion] WITH CHECK ADD CONSTRAINT [FK_cotizacion_movimiento_almacen] FOREIGN KEY([id_venta])
REFERENCES [dbo].[movimiento_almacen] ([id_movimiento_almacen])
GO