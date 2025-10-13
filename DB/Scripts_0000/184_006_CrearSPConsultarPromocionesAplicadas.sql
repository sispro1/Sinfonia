SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.enero.2019
-- Description:	Obtener número de promociones aplicadas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarPromocionesAplicadas]
	@idPromocion AS int
AS
BEGIN
	SELECT SUM([aplicadas]) AS promociones_aplicadas
	  FROM [dbo].[promocion_venta]
	  WHERE [id_promocion] = @idPromocion
END
