SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.julio.2018
-- Description:	Agregar columna id almacen
-- =============================================
ALTER TABLE [cotizacion_detalle]
ADD [id_almacen] INT NOT NULL
GO

ALTER TABLE [cotizacion_detalle]  
WITH CHECK 
	ADD CONSTRAINT [FK_cotizacion_detalle_almacen] 
	FOREIGN KEY([id_almacen])
	REFERENCES [almacen] ([id_almacen])
GO