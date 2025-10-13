-- =============================================
-- Author:		Carlos Negrete
-- Create date: 10.Agosto.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarMovimientoDesglose]
	@idDenominacion as int,
	@cantidad as int,
	@idMovimientoCaja as int

AS
BEGIN
Declare @id decimal;

	INSERT INTO movimiento_caja_desglose
	(
			id_movimiento_caja,
			id_denominacion,
			cantidad
	)
	VALUES(
		@idMovimientoCaja,
		@idDenominacion,
		@cantidad
	)
	set @id = @@IDENTITY;

	SELECT	Cast(@id as int)  AS 'idMovimientoDesglose'
END