SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 06.septiembre.2018
-- Description:	Chequear si la caja está habilitada
-- =============================================
CREATE PROCEDURE [dbo].[spCajaHabilitada]
	@idCaja AS int
AS
BEGIN
	SELECT CAST(habilitada AS bit) AS habilitada FROM caja
	WHERE id_caja = @idCaja
END