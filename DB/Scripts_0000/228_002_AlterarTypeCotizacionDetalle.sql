GO

DROP PROCEDURE [dbo].[spGuardarCotizacion]
GO
DROP TYPE [dbo].[CotizacionDetalle]
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-04-06
-- Description:	Cambiar cantidad a decimal
-- =============================================
CREATE TYPE [dbo].[CotizacionDetalle] AS TABLE(
	[idCotizacionDetalle] [int] NULL,
	[idCotizacion] [int] NULL,
	[idArticulo] [int] NULL,
	[consecutivo] [int] NULL,
	[cantidad] [decimal](18,2) NULL,
	[idUnidadMedida] [int] NULL,
	[idAlmacen] [int] NULL,
	[esPromocion] [bit] NULL
)
GO


