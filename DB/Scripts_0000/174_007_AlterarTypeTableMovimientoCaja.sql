GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 29.septiembre.2018
-- Description:	Guardar lista de movimientos de caja de punto de venta
-- =============================================

DROP PROCEDURE [dbo].[spGuardarListaMovimientoCaja]

DROP TYPE [dbo].[MovimientoCaja]


CREATE TYPE [dbo].[MovimientoCaja] AS TABLE(
	[idMovimientoCaja] [int] NULL,
	[idSucursal] [int] NULL,
	[idCaja] [int] NULL,
	[idFormaPago] [int] NULL,
	[idMovimientoCajaTipo] [int] NULL,
	[idMovimientoCajaConcepto] [int] NULL,
	[importeTotal] [decimal](18, 2) NULL,
	[dotacionInicial] [bit] NULL,
	[folio] [nvarchar](12) NULL,
	[idTiraBanco] [int] NULL,
	[folioVenta] [nvarchar](12) NULL,
	[idVenta] [int] NULL,
	[idCierre] [int] NULL,
	[idConsolidacion] [int] NULL,
	[codigoAutorizacion] [nvarchar](10) NULL,
	[observaciones] [nvarchar](50) NULL,
	[fechaRegistro] [datetime] NULL,
	[idUsuarioLogueado] [int] NULL,
	[idUsuarioAutorizo] [int] NULL,
	[referencia] [nvarchar](20) NULL,
	[idBanco] [int] NULL,
	[idValeDevolucion] [int] NULL,
	[nombreFormaPago] [nvarchar](100) NULL,
	[idTransaccion] [int] NULL,
	[esTarjeta][bit] NULL,
	[abreCajon][bit] NULL,
	[comision][decimal](18,2) NULL
)
GO

GO

CREATE PROCEDURE [dbo].[spGuardarListaMovimientoCaja]
	@tablaMovsCaja AS MovimientoCaja READONLY
AS
BEGIN
	--VARIABLES MODELO MOVIMIENTO CAJA
	DECLARE @idSucursal as int
	DECLARE @idCaja as int
	DECLARE @idFormaPago as int
	DECLARE @idMovCajaT as int
	DECLARE @idMovCajaC as int
	DECLARE @importeTotal as decimal(18,2)
	DECLARE @dotacionInicial as int
	DECLARE @folio as nvarchar(12)
	DECLARE @idUsuLogueado as int
	DECLARE @idUsuAutorizo as int
	DECLARE @observaciones as nvarchar(50) = null
	DECLARE @idValeDevolucion as int
	DECLARE @idVenta as int
	DECLARE @folioVenta as nvarchar(12)
	DECLARE @referencia as nvarchar(20)
	DECLARE @idBanco as int
	DECLARE @idTransaccion as int

	DECLARE cMovCaja CURSOR
		FOR SELECT idSucursal, idCaja, idFormaPago, idMovimientoCajaTipo, idMovimientoCajaConcepto, importeTotal, dotacionInicial, folio,
			idUsuarioLogueado, idUsuarioAutorizo, observaciones, idValeDevolucion, idVenta, folioVenta, referencia, idBanco, idTransaccion
		FROM @tablaMovsCaja
	OPEN cMovCaja
	FETCH NEXT FROM cMovCaja
	INTO @idSucursal, @idCaja, @idFormaPago, @idMovCajaT, @idMovCajaC, @importeTotal, @dotacionInicial, @folio, @idUsuLogueado, @idUsuAutorizo,
		@observaciones, @idValeDevolucion, @idVenta, @folioVenta, @referencia, @idBanco, @idTransaccion
	WHILE @@FETCH_STATUS = 0
	BEGIN
		--VARIABLES PARA CREAR FOLIO
		DECLARE @nombreMovimientoCajaTipo AS NVARCHAR(MAX)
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

		DECLARE @nombreSecuencia AS NVARCHAR(max)
		EXEC spObtenerNombreSecuencia
			@nombreMovimiento = @MOVIMIENTO,
			@idSucursal = @idSucursal,
			@idCaja = @idCaja,
			@nombreSecuencia = @nombreSecuencia OUTPUT

		DECLARE @query AS NVARCHAR(max)
		SET @query = CONCAT('SELECT @NextId = NEXT VALUE FOR ', @nombreSecuencia)
		EXEC sp_executesql
			@Query = @query,
			@Params = N'@NextId INT OUTPUT',
			@NextId = @NextId OUTPUT

		--CREAR FOLIO
		SET @folio = REPLICATE('0', 7 - LEN(@NextId)) + CAST(@NextId AS NVARCHAR)
		SET @folio = @letraMovimiento + @noSucursal + @noCaja + @folio

		IF @idVenta = 0
			SET @idVenta = NULL
		IF @folioVenta = ''
			SET @folioVenta = NULL
		IF @referencia = ''
			SET @referencia = NULL
		IF  @idBanco = 0
			SET @idBanco = NULL

		--GUARDAR MOVIMIENTO CAJA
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
				observaciones,
				id_venta,
				folio_venta,
				referencia,
				id_banco,
				consecutivo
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
			@observaciones,
			@idVenta,
			@folioVenta,
			@referencia,
			@idBanco,
			@NextId
		)

		--PONER VALES DEVOLUCION APLICADO
		IF @idFormaPago = 11
			UPDATE [dbo].[vale_devolucion]
			   SET [aplicado] = 1
			 WHERE [id_vale_devolucion] = @idValeDevolucion

		IF @idTransaccion > 0
			UPDATE [dbo].[transaccion_banco]
			   SET [id_movimiento_caja] = SCOPE_IDENTITY(),
				   [folio_mov_caja] = @folio
			WHERE  [id_transaccion] = @idTransaccion

		FETCH NEXT FROM cMovCaja
		INTO @idSucursal, @idCaja, @idFormaPago, @idMovCajaT, @idMovCajaC, @importeTotal, @dotacionInicial, @folio, @idUsuLogueado, @idUsuAutorizo,
			@observaciones, @idValeDevolucion, @idVenta, @folioVenta, @referencia, @idBanco, @idTransaccion
	END
END

GO


