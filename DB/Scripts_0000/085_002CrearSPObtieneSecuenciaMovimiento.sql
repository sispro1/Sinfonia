GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Adrián Ramírez
-- Create date: 2018-07-03
-- Description:	Devuelve el sigueinte folio
--              para cada tipo de movimiento
-- =============================================
CREATE PROCEDURE [dbo].[spGetSequenceForMovement]
	@mov as nvarchar(MAX)
AS
BEGIN


	DECLARE @MOVIMIENTO NVARCHAR(MAX),
			@ErrorMessage NVARCHAR(MAX),
			@NextId BIGINT

	SET @MOVIMIENTO =
		CASE @mov
			WHEN 'Test' THEN 'Test'
			WHEN 'Compra' THEN 'Compra'
			WHEN 'TransferenciaSucursalEntrada' THEN 'TransferenciaSucursalEntrada'
			WHEN 'TransferenciaSucursalSalida' THEN 'TransferenciaSucursalSalida'
			WHEN 'TransferenciaAlmacenEntrada' THEN 'TransferenciaAlmacenEntrada'
			WHEN 'TransferenciaAlmacenSalida' THEN 'TransferenciaAlmacenSalida'
			WHEN 'TransferenciaA' THEN 'TransferenciaA'
			WHEN 'DevolucionCliente' THEN 'DevolucionCliente'
			WHEN 'AjusteInventarioEntrada' THEN 'AjusteInventarioEntrada'
			WHEN 'AjusteInventarioSalida' THEN 'AjusteInventarioSalida'
			WHEN 'DevolucionProveedor' THEN 'DevolucionProveedor'
			WHEN 'ConsumoInterno' THEN 'ConsumoInterno'
			WHEN 'Venta' THEN 'Venta'
			WHEN 'Merma' THEN 'Merma'
			ELSE 'NONE'
	END

	
	SET @ErrorMessage = CONCAT('El tipo de movimiento no existe -',@mov,'-')

	IF(@MOVIMIENTO = 'NONE')
		THROW 51000, @ErrorMessage, 1;  

	BEGIN TRANSACTION;

		IF(@MOVIMIENTO = 'Test')
			SELECT @NextId = NEXT VALUE FOR dbo.seq_Test

		IF(@MOVIMIENTO = 'Compra')
			SELECT @NextId = NEXT VALUE FOR dbo.seq_Compra

		IF(@MOVIMIENTO = 'TransferenciaSucursalEntrada')
			SELECT @NextId = NEXT VALUE FOR dbo.TransferenciaSucursalEntrada

		IF(@MOVIMIENTO = 'TransferenciaSucursalSalida')
			SELECT @NextId = NEXT VALUE FOR dbo.TransferenciaSucursalSalida

		IF(@MOVIMIENTO = 'TransferenciaAlmacenEntrada')
			SELECT @NextId = NEXT VALUE FOR dbo.TransferenciaAlmacenEntrada

		IF(@MOVIMIENTO = 'TransferenciaAlmacenSalida')
			SELECT @NextId = NEXT VALUE FOR dbo.TransferenciaAlmacenSalida

		IF(@MOVIMIENTO = 'TransferenciaA') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_TransferenciaA

		IF(@MOVIMIENTO = 'DevolucionCliente') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_DevolucionCliente

		IF(@MOVIMIENTO = 'AjusteInventarioEntrada') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_AjusteInventarioEntrada

		IF(@MOVIMIENTO = 'AjusteInventarioSalida') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_AjusteInventarioSalida

		IF(@MOVIMIENTO = 'DevolucionProveedor') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_DevolucionProveedor

		IF(@MOVIMIENTO = 'ConsumoInterno') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_ConsumoInterno

		IF(@MOVIMIENTO = 'Venta') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_Venta

		IF(@MOVIMIENTO = 'Merma') 
			SELECT @NextId = NEXT VALUE FOR dbo.seq_Merma

	COMMIT;

	SELECT @NextId;
END