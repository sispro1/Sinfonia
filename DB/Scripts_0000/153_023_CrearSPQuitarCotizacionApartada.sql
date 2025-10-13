SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 31.octubre.2018
-- Description:	Quitar cotización apartada
-- =============================================
CREATE PROCEDURE [dbo].[spQuitarCotizacionApartada]
	@idCotizacion AS int
AS
BEGIN
	UPDATE [dbo].[cotizacion]
	   SET [cotizacion_apartada] = 0
	 WHERE [id_cotizacion] = @idCotizacion
END