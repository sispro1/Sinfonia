SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 12.febrero.2019
-- Description:	Agregar campos subtotal, iva e ieps
-- =============================================
DROP PROCEDURE spGuardarMAD
GO

DROP PROCEDURE spGuardarMADVentaPV
GO

DROP TYPE [dbo].[MovimientoAlmacenDetalle]
GO

CREATE TYPE [dbo].[MovimientoAlmacenDetalle] AS TABLE(
	[idMovimientoAlmacenDetalle] [int] NULL,
	[idMovimientoAlmacen] [int] NULL,
	[idAlmacen] [int] NULL,
	[idArticulo] [int] NULL,
	[consecutivo] [int] NULL,
	[cantidad] [decimal](18, 2) NULL,
	[cantidadExistencia] [decimal](18, 2) NULL,
	[costoUnitario] [decimal](18, 2) NULL,
	[idUnidadMedida] [int] NULL,
	[descuento] [decimal](18, 2) NULL,
	[importe] [decimal](18, 2) NULL,
	[entradaArticuloExistencia] [int] NULL,
	[salidaArticuloExistencia] [int] NULL,
	[entradaArticulo] [int] NULL,
	[salidaArticulo] [int] NULL,
	[afectaCostoUltimo] [tinyint] NULL,
	[afectaCostoPromedio] [tinyint] NULL,
	[vendeSinExistencia] [bit] NULL,
	[subtotal] [decimal](18, 2) NULL,
	[iva] [decimal](18, 2) NULL,
	[ieps] [decimal](18, 2) NULL
)
GO


