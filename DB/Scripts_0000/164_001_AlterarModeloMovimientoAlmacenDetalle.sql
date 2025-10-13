-- =============================================
-- Author:		Saúl Cruces
-- Create date: 13.noviembre.2018
-- Description:	Se agregó el campo vendeSinExistencia
-- =============================================
DROP PROCEDURE [dbo].[spGuardarMAD]
GO

DROP PROCEDURE [dbo].[spGuardarMADVentaPV]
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
	[vendeSinExistencia] [bit] NULL
)
GO