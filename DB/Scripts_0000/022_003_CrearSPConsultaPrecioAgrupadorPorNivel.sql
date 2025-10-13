
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.mayo.208
-- Description:	Consultar precio agrupador por id agrupador articulo y nivel
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaPrecioAgrupadorPorNivel]
	@idAgrupadorArticulo as int,
	@nivelPrecio as int
AS
BEGIN
	SELECT * FROM precio_agrupador WHERE id_agrupador_articulo = @idAgrupadorArticulo AND nivel_precio = @nivelPrecio
END