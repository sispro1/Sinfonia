DROP PROCEDURE spGuardarCotizacion
GO

DROP TYPE [dbo].[CotizacionDetalle]
GO

CREATE TYPE [dbo].[CotizacionDetalle] AS TABLE(
	[idCotizacionDetalle] [int] NULL,
	[idCotizacion] [int] NULL,
	[idArticulo] [int] NULL,
	[consecutivo] [int] NULL,
	[cantidad] [int] NULL,
	[idUnidadMedida] [int] NULL,
	[idAlmacen] [int] NULL,
	[esPromocion] [bit] NULL
)
GO