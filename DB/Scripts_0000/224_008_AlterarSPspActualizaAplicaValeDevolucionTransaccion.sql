SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 02.marzo.2019
-- Description:	Actualizar campo aplicado de vale de devolución transacción
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaAplicaValeDevolucionTransaccion]
	@folio AS nvarchar(12),
	@aplicado AS bit
AS
BEGIN
	UPDATE [dbo].[vale_devolucion_transaccion]
	   SET [aplicado] = @aplicado
	 WHERE [folio] = @folio
END