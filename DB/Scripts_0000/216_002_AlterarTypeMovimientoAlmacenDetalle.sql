-- =============================================
-- Author:		Marco Gonzalez
-- Mod date:	2019-03-16
-- Description:	Cambiar montos a 18,6
-- =============================================
GO
DROP PROCEDURE spGuardarMAD
GO
DROP PROCEDURE spGuardarMADVentaPV
GO
DROP TYPE MovimientoAlmacenDetalle
GO
/****** Object:  UserDefinedTableType [dbo].[MovimientoAlmacenDetalle]    Script Date: 16/03/2019 10:00:06 p. m. ******/
CREATE TYPE [dbo].[MovimientoAlmacenDetalle] AS TABLE(
	[idMovimientoAlmacenDetalle] [int] NULL,
	[idMovimientoAlmacen] [int] NULL,
	[idAlmacen] [int] NULL,
	[idArticulo] [int] NULL,
	[consecutivo] [int] NULL,
	[cantidad] [decimal](18, 2) NULL,
	[cantidadExistencia] [decimal](18, 2) NULL,
	[costoUnitario] [decimal](18, 6) NULL,
	[idUnidadMedida] [int] NULL,
	[descuento] [decimal](18, 6) NULL,
	[importe] [decimal](18, 6) NULL,
	[entradaArticuloExistencia] [int] NULL,
	[salidaArticuloExistencia] [int] NULL,
	[entradaArticulo] [int] NULL,
	[salidaArticulo] [int] NULL,
	[afectaCostoUltimo] [tinyint] NULL,
	[afectaCostoPromedio] [tinyint] NULL,
	[vendeSinExistencia] [bit] NULL,
	[subtotal] [decimal](18, 6) NULL,
	[iva] [decimal](18, 6) NULL,
	[ieps] [decimal](18, 6) NULL
)
GO


