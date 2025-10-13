-- =============================================
-- Author:		Saul Cruces
-- Create date: 22.agosto.2018
-- Description:	Modelo Movimiento Caja
-- =============================================
CREATE TYPE [dbo].[MovimientoCaja] AS TABLE(
	[idMovimientoCaja] [int] NULL,
	[idSucursal] [int] NULL,
	[idCaja] [int] NULL,
	[idFormaPago] [int] NULL,
	[idMovimientoCajaTipo] [int] NULL,
	[idMovimientoCajaConcepto] [int] NULL,
	[importeTotal] [decimal](18,2) NULL,
	[dotacionInicial] [bit] NULL,
	[folio] [nvarchar](12) NULL,
	[idTiraBanco] [int] NULL,
	[folioVenta] [nvarchar](10) NULL,
	[idVenta] [int] NULL,
	[idCierre] [int] NULL,
	[idConsolidacion] [int] NULL,
	[codigoAutorizacion] [nvarchar](10) NULL,
	[observaciones] [nvarchar](50) NULL,
	[fechaRegistro] [DateTime] NULL,
	[idUsuarioLogueado] [int] NULL,
	[idUsuarioAutorizo] [int] NULL,
	[referencia] [nvarchar](20) NULL,
	[idBanco] [int] NULL,
	[idValeDevolucion] [int] NULL
)
GO