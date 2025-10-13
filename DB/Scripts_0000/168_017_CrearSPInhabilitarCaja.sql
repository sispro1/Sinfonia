SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.diciembre.2018
-- Description:	Inhabilitar Caja
-- =============================================
CREATE PROCEDURE [dbo].[spInhabilitarCaja]
	@idCaja AS int
AS
BEGIN
	UPDATE [dbo].[caja]
	   SET [habilitada] = 0
	 WHERE id_caja = @idCaja
END