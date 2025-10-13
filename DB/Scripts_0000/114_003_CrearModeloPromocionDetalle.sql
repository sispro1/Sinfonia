-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.agosto.2018
-- Description:	Modelo promocion detalle
-- =============================================
CREATE TYPE [dbo].[PromocionDetalle] AS TABLE(
	[id_promocion_venta]    [int]           NULL,
	[id_promocion]          [int]           NULL,
	[id_ticket]             [int]           NULL,
	[id_articulo_regalo]    [int]           NULL,
	[monto_cantidad]        [decimal](18,2) NULL,
	[fecha_registro]        [datetime]      NULL
)
GO


