DROP PROCEDURE [dbo].[spActualizarCamposVenta]
GO

DROP TYPE [dbo].[PromocionDetalle]
GO

CREATE TYPE [dbo].[PromocionDetalle] AS TABLE(
	[id_promocion_venta] [int] NULL,
	[id_promocion] [int] NULL,
	[id_ticket] [int] NULL,
	[id_articulo_regalo] [int] NULL,
	[monto_cantidad] [decimal](18, 2) NULL,
	[fecha_registro] [datetime] NULL,
	[aplicadas] [int] NULL
)
GO