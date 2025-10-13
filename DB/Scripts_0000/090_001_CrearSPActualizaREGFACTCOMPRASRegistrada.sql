SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 13.julio.2018
-- Description:	Actualiza registrada
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaREGFACTCOMPRASRegistrada]
	@idRegi AS INT
AS
BEGIN
	UPDATE [REGFACTCOMPRAS] SET [RF_Registrada] = 1
	WHERE [RF_IDREGI] = @idRegi

	SELECT CAST(1 AS BIT) AS 'ok'
END
