SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.julio.2018
-- Description:	Cambiar la columna almacen de cotizacion a cotizacion_detalle
-- =============================================
DELETE [cotizacion]
GO

ALTER TABLE [cotizacion]
DROP CONSTRAINT [FK_cotizacion_almacen]
GO

ALTER TABLE [cotizacion]
DROP COLUMN [id_almacen]
GO