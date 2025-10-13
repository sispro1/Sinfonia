-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.agosto.2018
-- Description:	Modelo para guardar cotización detalle
-- =============================================
CREATE TYPE [dbo].[CotizacionDetalle] AS TABLE 
(
	idCotizacionDetalle [int] NULL,
	idCotizacion [int] NULL,
	idArticulo [int] NULL,
	consecutivo [int] NULL,
	cantidad [int] NULL,
	idUnidadMedida [int] NULL,
	idAlmacen [int] NULL
)
GO