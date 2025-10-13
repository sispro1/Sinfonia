
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 06.septiembre.2018
-- Description:	Obtener totales por forma de pago para corte de caja
-- =============================================
ALTER PROCEDURE [dbo].[spConsultarMovimientosCajaCorte]
	@idCaja AS int
AS
BEGIN
	DECLARE @idFP AS int
	DECLARE @nombreFP AS nvarchar(50)
	DECLARE @DIEfectivo AS decimal(18,2)
	DECLARE @IEfectivo AS decimal(18,2)
	DECLARE @REfectivo AS decimal(18,2)
	DECLARE @CEfectivo AS decimal(18,2)
	DECLARE @GEfectivo AS decimal(18,2)
	DECLARE @TEfectivo AS decimal(18,2)
	DECLARE @retiros AS decimal(18,2)
	DECLARE @incrementos AS decimal(18,2)
	DECLARE @total AS decimal(18,2)
	DECLARE @fechaUltimoCierre AS datetime
	DECLARE @TVentas AS decimal(18,2)
	DECLARE @TDevoluciones AS decimal(18,2)
	DECLARE @descResumen AS nvarchar(50)
	DECLARE @TDisponible AS decimal(18,2)
	DECLARE @idImpuesto AS int
	DECLARE @tasa AS decimal(5,2)
	DECLARE @ventasTotales AS decimal(18,2)
	DECLARE @descImpuesto AS nvarchar(50)
	DECLARE @valorImpuesto AS decimal(18,2)
	DECLARE @ventasDevueltas AS decimal(18,2)
	DECLARE @valorImpuestoD AS decimal(18,2)
	DECLARE @idMovimientoFinalAnterior AS int
	DECLARE @idMovimientoInicial AS int
	DECLARE @idMovimientoFinal AS int
	DECLARE @numReg AS int

	CREATE TABLE #tblTemp (id_forma_pago int, nombre_forma_pago nvarchar(50), dotacion_inicial_efectivo decimal(18,2),
		incrementos_efectivo decimal(18,2), retiros_efectivo decimal(18,2), cambio_efectivo decimal(18,2),
		gastos_efectivo decimal(18,2), total_efectivo decimal(18,2), descripcion_resumen nvarchar(50))

	--Id movimiento final del último cierre
	SELECT @idMovimientoFinal = MAX(id_movimiento_final) FROM cierre WHERE id_caja = @idCaja
	SET @idMovimientoFinal = ISNULL(@idMovimientoFinal,0)
	--FORMAS DE PAGO
	SET @descResumen = 'Formas de Pago'
	SET @TDisponible = 0
	--EFECTIVO
	SELECT @idFP = id_forma_pago FROM forma_pago WHERE clave_sat = '01'
	SELECT @nombreFP = descripcion FROM forma_pago WHERE clave_sat = '01'
	--Dotación Inicial Efectivo
	SET @total = 0
	SELECT @DIEfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND dotacion_inicial = 1
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Incrementos Efectivo
	SET @total = 0
	SELECT @IEfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 3
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Retiros Efectivo
	SET @total = 0
	SELECT @REfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_concepto IN (8,9)
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Cambio Efectivo
	SET @total = 0
	SELECT @CEfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_concepto = 10
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Gastos Efectivo
	SET @total = 0
	SELECT @GEfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 5
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	IF @DIEfectivo <> 0 OR @IEfectivo <> 0 OR @REfectivo <> 0 OR @CEfectivo <> 0 OR @GEfectivo <> 0
	BEGIN
		--Total Efectivo
		SET @TEfectivo = @DIEfectivo + @IEfectivo + @REfectivo + @CEfectivo + @GEfectivo
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, @DIEfectivo, @IEfectivo, @REfectivo, @CEfectivo, @GEfectivo, @TEfectivo,
			@descResumen)
		SET @TDisponible = @TDisponible + @TEfectivo
	END

	--CHEQUE
	SELECT @idFP = id_forma_pago FROM forma_pago WHERE clave_sat = '02'
	SELECT @nombreFP = descripcion FROM forma_pago WHERE clave_sat = '02'
	--Retiros Cheque
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 4
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Incrementos Cheque
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 3
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Cheques
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--VALE
	SET @idFP = 7
	SELECT @nombreFP = descripcion FROM forma_pago WHERE id_forma_pago = @idFP
	--Retiros Vale
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 4
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Incrementos Vale
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 3
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Vale
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--TRANSFERENCIA
	SELECT @idFP = id_forma_pago FROM forma_pago WHERE clave_sat = '03'
	SELECT @nombreFP = descripcion FROM forma_pago WHERE clave_sat = '03'
	--Retiros Transferencia
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 4
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Incrementos Transferencia
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 3
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Transferencia
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--VALE DE DEVOLUCIÓN
	SET @idFP = 6
	SELECT @nombreFP = descripcion FROM forma_pago WHERE id_forma_pago = @idFP
	--Retiros Vale de Devolución
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 4
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Incrementos Vale de Devolución
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_tipo = 3
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Vale de Devolución
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--VALE DE DEVOLUCIÓN TRANSACCIÓN
	SET @nombreFP = 'Vales por Devolución Transacción'
	--Retiros Vale de Devolución Transacción
	SET @total = 0
	SELECT @retiros = (ISNULL(SUM(importe),0) * -1) FROM vale_devolucion_transaccion
	WHERE id_caja = @idCaja --AND CONVERT(date,fecha_registro) = CONVERT(date,GETDATE())
		AND aplicado = 0 AND id_cierre IS NULL
	--Incrementos Vale de Devolución Transacción
	SELECT @incrementos = ISNULL(SUM(importe),0) FROM vale_devolucion_transaccion
	WHERE id_caja = @idCaja AND CONVERT(date,fecha_registro) = CONVERT(date,GETDATE())
		AND aplicado = 1 AND id_cierre IS NULL
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Vale de Devolución Transacción
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--TARJETA DÉBITO
	SET @idFP = 99
	SET @nombreFP = 'T. Débito'
	--Retiros Tarjeta
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(mc.importe_total),0)
	FROM movimiento_caja mc
	LEFT OUTER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago
	WHERE mc.id_caja = @idCaja AND fp.es_tarjeta = 1 AND fp.usada_en_punto_venta = 1 AND fp.activo = 1 AND fp.es_credito = 0
		AND mc.id_movimiento_caja_tipo = 4 AND mc.id_cierre IS NULL AND mc.id_movimiento_caja > @idMovimientoFinal
	--Incrementos Tarjeta
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(mc.importe_total),0)
	FROM movimiento_caja mc
	LEFT OUTER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago
	WHERE mc.id_caja = @idCaja AND fp.es_tarjeta = 1 AND fp.usada_en_punto_venta = 1 AND fp.activo = 1 AND fp.es_credito = 0
		AND mc.id_movimiento_caja_tipo = 3 AND mc.id_cierre IS NULL AND mc.id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Tarjeta
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--TARJETA CRÉDITO
	SET @idFP = 99
	SET @nombreFP = 'T. Crédito'
	--Retiros Tarjeta
	SET @total = 0
	SELECT @retiros = ISNULL(SUM(mc.importe_total),0)
	FROM movimiento_caja mc
	LEFT OUTER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago
	WHERE mc.id_caja = @idCaja AND fp.es_tarjeta = 1 AND fp.usada_en_punto_venta = 1 AND fp.activo = 1 AND fp.es_credito = 1
		AND mc.id_movimiento_caja_tipo = 4 AND mc.id_cierre IS NULL AND mc.id_movimiento_caja > @idMovimientoFinal
	--Incrementos Tarjeta
	SET @total = 0
	SELECT @incrementos = ISNULL(SUM(mc.importe_total),0)
	FROM movimiento_caja mc
	LEFT OUTER JOIN forma_pago fp ON mc.id_forma_pago = fp.id_forma_pago
	WHERE mc.id_caja = @idCaja AND fp.es_tarjeta = 1 AND fp.usada_en_punto_venta = 1 AND fp.activo = 1 AND fp.es_credito = 1
		AND mc.id_movimiento_caja_tipo = 3 AND mc.id_cierre IS NULL AND mc.id_movimiento_caja > @idMovimientoFinal
	IF @retiros <> 0 OR @incrementos <> 0
	BEGIN
		--Total Tarjeta
		SELECT @total = @incrementos + @retiros
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, @incrementos, @retiros, 0, 0, @total, @descResumen)
		SET @TDisponible = @TDisponible + @total
	END

	--TOTAL DISPONIBLE
	SET @total = 0
	SET @nombreFP = 'Total Disponible'
	IF @TDisponible <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @TDisponible, @descResumen)

	--VENTAS/DEVOLUCIONES
	SET @descResumen = 'VtaDev'
	--VENTAS
	SET @total = 0
	SET @nombreFP = 'Ventas'
	--Cambio Efectivo
	SET @idFP = 1
	SET @CEfectivo = 0
	SELECT @CEfectivo = ISNULL(SUM(importe_total),0) FROM movimiento_caja
	WHERE id_caja = @idCaja AND id_forma_pago = @idFP AND id_movimiento_caja_concepto = 10
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
	--Ventas
	SET @idFP = 0
	SELECT @TVentas = ISNULL(SUM(importe_total),0)
	FROM movimiento_caja WHERE id_movimiento_caja_tipo = 3 AND id_movimiento_caja_concepto = 7
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal AND id_caja = @idCaja
	SET @TVentas = @TVentas + @CEfectivo
	IF @TVentas <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @TVentas, @descResumen)

	--DEVOLUCIONES
	SET @total = 0
	SET @nombreFP = 'Devoluciones'
	SELECT @fechaUltimoCierre = ISNULL(fecha_corte, '') FROM cierre WHERE id_caja = @idCaja
	SET @fechaUltimoCierre = ISNULL(@fechaUltimoCierre, '')
	SELECT @TDevoluciones = ISNULL(SUM(total_neto),0) FROM movimiento_almacen WHERE id_movimiento_almacen_tipo = 7
		AND fecha_registro > @fechaUltimoCierre AND id_caja = @idCaja
	IF @TDevoluciones <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @TDevoluciones, @descResumen)

	--VTA-DEV
	SET @total = 0
	SET @nombreFP = 'Vta-Dev'
	SET @total = @TVentas - @TDevoluciones
	IF @total <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)

	--CANCELADAS
	SET @descResumen = 'Canceladas'
	--VENTAS CANCELADAS EN PV
	SET @total = 0
	SET @nombreFP = 'Ventas Canceladas'
	SELECT @total = ISNULL(registros,0) FROM venta_cancelacion WHERE id_caja = @idCaja
	IF @total <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)

	--MONTO CANCELADAS EN PV
	SET @total = 0
	SET @nombreFP = 'Monto Canceladas'
	SELECT @total = ISNULL(monto,0) FROM venta_cancelacion WHERE id_caja = @idCaja
	IF @total <> 0
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)

	--IMPUESTOS
	SET @descResumen = 'Impuestos'
	--IEPS
	DECLARE cIEPS CURSOR
	FOR SELECT id_impuesto, tasa, descripcion FROM impuesto WHERE descripcion LIKE '%IEPS%'
	OPEN cIEPS
	FETCH NEXT FROM cIEPS INTO @idImpuesto, @tasa, @descImpuesto
	WHILE @@FETCH_STATUS = 0
	BEGIN
		--Ventas totales
		SET @VentasTotales = 0
		SET @nombreFP = @descImpuesto
		SELECT @VentasTotales = SUM((mad.cantidad * mad.costo_unitario)) FROM movimiento_almacen_detalle mad
		LEFT OUTER JOIN articulo a ON a.id_articulo = mad.id_articulo
		WHERE id_movimiento_almacen IN
			(SELECT id_movimiento_almacen FROM movimiento_almacen WHERE id_caja = @idCaja
				AND id_movimiento_almacen_tipo = 12 AND fecha_registro > @fechaUltimoCierre) AND a.id_ieps_venta = @idImpuesto
		SET @VentasTotales = ISNULL(@VentasTotales,0)
		IF @VentasTotales <> 0
		BEGIN
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @VentasTotales, @descResumen)
			SET @valorImpuesto = @VentasTotales * @tasa / 100
			SET @nombreFP = 'Valor ' + @descImpuesto
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @valorImpuesto, @descResumen)
		END
		--Ventas devueltas
		SET @ventasDevueltas = 0
		SET @nombreFP = 'Ventas Devueltas'
		SELECT @ventasDevueltas = SUM((mad.cantidad * mad.costo_unitario)) FROM movimiento_almacen_detalle mad
		LEFT OUTER JOIN articulo a ON a.id_articulo = mad.id_articulo
		WHERE id_movimiento_almacen IN
			(SELECT id_movimiento_almacen FROM movimiento_almacen WHERE id_caja = @idCaja
				AND id_movimiento_almacen_tipo = 7 AND fecha_registro > @fechaUltimoCierre) AND a.id_ieps_venta = @idImpuesto
		SET @ventasDevueltas = ISNULL(@ventasDevueltas,0)
		IF @ventasDevueltas <> 0
		BEGIN
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @ventasDevueltas, @descResumen)
			SET @valorImpuestoD = @ventasDevueltas * @tasa / 100
			SET @nombreFP = 'Valor ' + @descImpuesto + ' V.D.'
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @valorImpuestoD, @descResumen)
		END
		--IEPS Reportado
		IF @ventasTotales <> 0 OR @ventasDevueltas <> 0
		BEGIN
			SET @total = (@ventasTotales + ISNULL(@valorImpuesto,0)) - (@ventasDevueltas + ISNULL(@valorImpuestoD,0))
			SET @nombreFP = @descImpuesto + ' Reportado'
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)
		END
		FETCH NEXT FROM cIEPS INTO @idImpuesto, @tasa, @descImpuesto
	END
	CLOSE cIEPS
	DEALLOCATE cIEPS

	--IVA
	DECLARE cIVA CURSOR
	FOR SELECT id_impuesto, tasa, descripcion FROM impuesto WHERE descripcion LIKE '%IVA%'
	OPEN cIVA
	FETCH NEXT FROM cIVA INTO @idImpuesto, @tasa, @descImpuesto
	WHILE @@FETCH_STATUS = 0
	BEGIN
		--Ventas totales
		SET @ventasTotales = 0
		SET @nombreFP = @descImpuesto
		SELECT @VentasTotales = SUM((mad.cantidad * mad.costo_unitario)) FROM movimiento_almacen_detalle mad
		LEFT OUTER JOIN articulo a ON a.id_articulo = mad.id_articulo
		WHERE id_movimiento_almacen IN
			(SELECT id_movimiento_almacen FROM movimiento_almacen WHERE id_caja = @idCaja
				AND id_movimiento_almacen_tipo = 12 AND fecha_registro > @fechaUltimoCierre) AND a.id_iva_venta = @idImpuesto
		SET @ventasTotales = ISNULL(@VentasTotales,0)
		IF @ventasTotales <> 0
		BEGIN
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @ventasTotales, @descResumen)
			SET @valorImpuesto = @ventasTotales * @tasa / 100
			SET @nombreFP = 'Valor ' + @descImpuesto
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @valorImpuesto, @descResumen)
		END
		--Ventas devueltas
		SET @ventasDevueltas = 0
		SET @nombreFP = 'Ventas Devueltas'
		SELECT @ventasDevueltas = SUM((mad.cantidad * mad.costo_unitario)) FROM movimiento_almacen_detalle mad
		LEFT OUTER JOIN articulo a ON a.id_articulo = mad.id_articulo
		WHERE id_movimiento_almacen IN
			(SELECT id_movimiento_almacen FROM movimiento_almacen WHERE id_caja = @idCaja
				AND id_movimiento_almacen_tipo = 7 AND fecha_registro > @fechaUltimoCierre) AND a.id_iva_venta = @idImpuesto
		SET @ventasDevueltas = ISNULL(@ventasDevueltas,0)
		IF @ventasDevueltas <> 0
		BEGIN
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @ventasDevueltas, @descResumen)
			SET @valorImpuestoD = @ventasDevueltas * @tasa / 100
			SET @nombreFP = 'Valor ' + @descImpuesto + ' V.D.'
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @valorImpuestoD, @descResumen)
		END
		--IVA Reportado
		IF @ventasTotales <> 0 OR @ventasDevueltas <> 0
		BEGIN
			SET @total = (@ventasTotales + ISNULL(@valorImpuesto,0)) - (@ventasDevueltas + ISNULL(@valorImpuestoD,0))
			SET @nombreFP = @descImpuesto + ' Reportado'
			INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)
		END
		FETCH NEXT FROM cIVA INTO @idImpuesto, @tasa, @descImpuesto
	END
	CLOSE cIVA
	DEALLOCATE cIVA

	----EXISTENCIAS NEGATIVAS
	--SET @idFP = 999
	--SET @total = 0
	--SET @nombreFP = 'Existencia Actual'
	--SET @descResumen = 'Existencia Negativa'
	--SELECT @total = ISNULL(COUNT(*),0) FROM articulo_existencia WHERE id_almacen IN
	--	(SELECT id_almacen FROM almacen WHERE id_sucursal = (SELECT id_sucursal FROM caja WHERE id_caja = @idCaja))
	--	AND existencia_actual < 0
	--IF @total > 0
	--	INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, @total, @descResumen)

	SELECT @numReg = COUNT(*) FROM #tblTemp
	IF @numReg > 0
	BEGIN
		--MOVIMIENTOS
		SET @idFP = 999

		--Movimientos de Caja
		SET @nombreFP = 'Movimientos Caja'

		SET @idMovimientoInicial = 0
		SET @idMovimientoFinal = 0

		SELECT @idMovimientoFinalAnterior = MAX(id_movimiento_final) FROM cierre WHERE id_caja = @idCaja
		SET @idMovimientoFinalAnterior = ISNULL(@idMovimientoFinalAnterior, 0)

		SELECT TOP 1 @idMovimientoInicial = id_movimiento_caja FROM movimiento_caja
		WHERE --fecha_registro = (SELECT MIN(fecha_registro) FROM movimiento_caja WHERE id_caja = @idCaja) AND
			id_caja = @idCaja AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinalAnterior
		ORDER BY id_movimiento_caja ASC

		SELECT TOP 1 @idMovimientoFinal = id_movimiento_caja FROM movimiento_caja
		WHERE --fecha_registro = (SELECT MAX(fecha_registro) FROM movimiento_caja WHERE id_caja = @idCaja) AND
			id_caja = @idCaja AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinalAnterior
		ORDER BY id_movimiento_caja DESC
	
		SET @descResumen = CONVERT(varchar, @idMovimientoInicial) + ' al ' + CONVERT(varchar, @idMovimientoFinal)

		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, 0, @descResumen)

		--Movimientos de Almacén
		SET @nombreFP = 'Movimientos Almacén'
		SET @idMovimientoInicial = 0
		SET @idMovimientoFinal = 0
		SELECT @fechaUltimoCierre = ISNULL(fecha_corte, '') FROM cierre WHERE id_caja = @idCaja
	
		SELECT TOP 1 @idMovimientoInicial = id_movimiento_almacen FROM movimiento_almacen
		WHERE id_caja = @idCaja AND id_movimiento_almacen_tipo = 7 AND fecha_registro > @fechaUltimoCierre
		ORDER BY id_movimiento_almacen ASC
	
		SELECT TOP 1 @idMovimientoFinal = id_movimiento_almacen FROM movimiento_almacen
		WHERE id_caja = @idCaja AND id_movimiento_almacen_tipo = 7 AND fecha_registro > @fechaUltimoCierre
		ORDER BY id_movimiento_almacen DESC
		SET @descResumen = CONVERT(varchar, @idMovimientoInicial) + ' al ' + CONVERT(varchar, @idMovimientoFinal)
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, 0, @descResumen)

		--Facturas
		SET @nombreFP = 'Facturas'
		SET @idMovimientoInicial = 0
		SET @idMovimientoFinal = 0
		SELECT TOP 1 @idMovimientoInicial = ISNULL(id_facturacion, 0) FROM facturacion WHERE CONVERT(DATE, fecha_generado) = CONVERT(DATE, GETDATE()) ORDER BY id_facturacion ASC
		SELECT TOP 1 @idMovimientoFinal = ISNULL(id_facturacion, 0) FROM facturacion WHERE CONVERT(DATE, fecha_generado) = CONVERT(DATE, GETDATE()) ORDER BY id_facturacion DESC
		SET @descResumen = CONVERT(varchar, @idMovimientoInicial) + ' al ' + CONVERT(varchar, @idMovimientoFinal)
		INSERT INTO #tblTemp VALUES (@idFP, @nombreFP, 0, 0, 0, 0, 0, 0, @descResumen)
	END

	SELECT * FROM #tblTemp
END