USE [pv_sinfonia]
GO
/****** Object:  StoredProcedure [dbo].[spGuardarMovimientoCaja]    Script Date: 22/09/2018 06:19:26 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 20.Agosto.2018
-- Description:	SP
-- =============================================
ALTER PROCEDURE [dbo].[spGuardarMovimientoCaja]
	@idSucursal as int,
	@idCaja as int,
	@idFormaPago as int,
	@idMovCajaT as int,
	@idMovCajaC as int,
	@importeTotal as decimal(18,2),
	@dotacionInicial as int,
	@folio as nvarchar(12),
	@idUsuLogueado as int,
	@idUsuAutorizo as int,
	@observaciones as nvarchar(50) = null

AS
BEGIN
Declare @id decimal;
Declare @nombreMovimientoCajaTipo AS NVARCHAR(MAX)
	DECLARE @letraMovimiento AS NVARCHAR(1)
	SELECT @letraMovimiento = clave FROM movimiento_caja_tipo WHERE id_movimiento_caja_tipo = @idMovCajaT
	DECLARE @noSucursal AS NVARCHAR(2)
	SET @noSucursal = REPLICATE('0', 2 - LEN(@idSucursal)) + CAST(@idSucursal AS NVARCHAR)
	DECLARE @noCaja AS NVARCHAR(2)
	SET @noCaja = REPLICATE('0', 2 - LEN(@idCaja)) + CAST(@idCaja AS NVARCHAR)
	SELECT @nombreMovimientoCajaTipo  = nombre FROM movimiento_caja_tipo WHERE id_movimiento_caja_tipo = @idMovCajaT

	--OBTENER CONSECUTIVO SIGUIENTE
	DECLARE @MOVIMIENTO NVARCHAR(MAX),
			@NextId BIGINT

	SET @MOVIMIENTO =
		CASE @nombreMovimientoCajaTipo
			WHEN 'Habilitar' THEN 'Habilitar'
			WHEN 'Cerrar' THEN 'Cerrar'
			WHEN 'Incremento' THEN 'Incremento'
			WHEN 'Retiro' THEN 'Retiro'
			WHEN 'Gasto' THEN 'Gasto'
			ELSE 'NONE'
	END

	IF(@MOVIMIENTO = 'Habilitar')
		SELECT @NextId = NEXT VALUE FOR dbo.seq_MCHabilitar

	IF(@MOVIMIENTO = 'Cerrar')
		SELECT @NextId = NEXT VALUE FOR dbo.seq_MCCerrar

	IF(@MOVIMIENTO = 'Incremento')
		SELECT @NextId = NEXT VALUE FOR dbo.seq_MCIncremento

	IF(@MOVIMIENTO = 'Retiro')
		SELECT @NextId = NEXT VALUE FOR dbo.seq_MCRetiro

	IF(@MOVIMIENTO = 'Gasto')
		SELECT @NextId = NEXT VALUE FOR dbo.seq_MCGasto

	SET @folio = REPLICATE('0', 7 - LEN(@NextId)) + CAST(@NextId AS NVARCHAR)
	SET @folio = @letraMovimiento + @noSucursal + @noCaja + @folio

	INSERT INTO movimiento_caja
	(
			id_sucursal,
			id_caja,
			id_forma_pago,
			id_movimiento_caja_tipo,
			id_movimiento_caja_concepto,
			importe_total,
			dotacion_inicial,
			folio,
			fecha_registro,
			id_usuario_logueado,
			id_usuario_autorizo,
			observaciones
	)
	VALUES(
		@idSucursal,
		@idCaja,
		@idFormaPago,
		@idMovCajaT,
		@idMovCajaC,
		@importeTotal,
		@dotacionInicial,
		@folio,
		GETDATE(),
		@idUsuLogueado,
		@idUsuAutorizo,
		@observaciones
	)
	set @id = @@IDENTITY;

	SELECT	Cast(@id as int)  AS 'idMovimientoCaja', @folio AS 'FolioMovimientoCaja'
END