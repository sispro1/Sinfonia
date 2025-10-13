CREATE TYPE [dbo].[PromocionVenta] AS TABLE(
	idPromocionVenta [int] NULL,
	idPromocion [int] NULL,
	idTicket [int] NULL,
	idArticuloRegalo [int] NULL,
	montoCantidad [decimal](18,2) NULL,
	fechaRegistro [datetime2] NULL,
	aplicadas [int] NULL
)
GO


