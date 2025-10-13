--------------------------------------------------------------

ALTER PROCEDURE [dbo].[spConsultarMovimientosCajaCorteCashback]
	@idCaja AS INT
AS
BEGIN
	DECLARE @idMovimientoFinal AS INT
	DECLARE @idUltimoCierre As INT
	DECLARE @idMovimientoFinalVenta As INT
	DECLARE @id_forma_pago     AS INT
	DECLARE @forma_pago        AS VARCHAR(50)
	DECLARE @dotacion_inicial  AS DECIMAL(18,2)
	DECLARE @recibido          AS DECIMAL(18,2)
	DECLARE @incrementos       AS DECIMAL(18,2)
	DECLARE @retVen            AS DECIMAL(18,2)
	DECLARE @retInc            AS DECIMAL(18,2)
	DECLARE @cambio            AS DECIMAL(18,2)
	DECLARE @cashback           AS DECIMAL(18,2)
	DECLARE @comision          AS DECIMAL(18,2)
	DECLARE @gastos            AS DECIMAL(18,2)
	DECLARE @subtotal          AS DECIMAL(18,2)
	DECLARE @total             AS DECIMAL(18,2)
	DECLARE @ventas            AS DECIMAL(18,2)
	DECLARE @comprobable       AS DECIMAL(18,2)
	DECLARE @otrasFP           AS DECIMAL(18,2)
	DECLARE @primerVenta           AS VARCHAR(12)
	DECLARE @ultimaVenta           AS VARCHAR(12)
	declare @totalcash as decimal(18,2)

	DECLARE @corte TABLE(
	id_forma_pago INT,
	nombre_forma_pago NVARCHAR(200),
	dotacion_inicial DECIMAL(18,2),
	recibido DECIMAL(18,2),
	incrementos DECIMAL(18,2),
	retInc DECIMAL(18,2),
	retVen DECIMAL(18,2),
	cambio DECIMAL(18,2),
	gastos DECIMAL(18,2),
	subtotal DECIMAL(18,2),
	total DECIMAL(18,2),
	cashback Decimal(18,2),
	comision Decimal(18,2),
	descripcion NVARCHAR(50)
	)

	DECLARE @Folios TABLE(
	FolioVenta NVARCHAR(15)
	)

	DECLARE @Imp TABLE(
	id_impuestos int
	)

	SET @ventas      = 0
	SET @comprobable = 0
	SET @otrasFP     = 0

	--Id movimiento final del último cierre
	SELECT @idMovimientoFinal = MAX(id_movimiento_final) FROM cierre WHERE id_caja = @idCaja
	SET @idMovimientoFinal    = ISNULL(@idMovimientoFinal,0)

	SET @idUltimoCierre=( select max(id_cierre) from movimiento_caja where id_caja=@idCaja)
	SET @idUltimoCierre    = ISNULL(@idUltimoCierre,0)
    SET @idMovimientoFinalVenta=( select max(id_venta) from movimiento_caja where id_cierre=@idUltimoCierre)
	SET @idMovimientoFinalVenta    = ISNULL(@idMovimientoFinalVenta,0)


	
	insert into @Folios select folio from movimiento_almacen where id_movimiento_almacen_tipo=12 and id_movimiento_almacen> @idMovimientoFinalVenta and id_caja = @idCaja 
	insert into @Imp select id_impuesto from impuesto where tasa in(select distinct(tasa_ieps) from movimiento_almacen_detalle where id_movimiento_almacen in(select id_movimiento_almacen from movimiento_almacen where id_movimiento_almacen_tipo=12 and id_movimiento_almacen> @idMovimientoFinalVenta and id_caja = @idCaja)) and clave_sat='003' and id_impuesto!=4


	set @primerVenta = (select top 1 * from @Folios order by 1)
	set @primerVenta= ISNULL(@primerVenta,'')

	set @ultimaVenta = (select top 1 * from @Folios order by 1 desc)
	set @ultimaVenta= ISNULL(@ultimaVenta,'')
	set @totalcash=0
	DECLARE formas_pago CURSOR FOR SELECT id_forma_pago,descripcion FROM forma_pago
	OPEN formas_pago
	FETCH NEXT FROM formas_pago INTO @id_forma_pago,@forma_pago
	WHILE @@FETCH_STATUS = 0
	BEGIN
		SET @dotacion_inicial = 0
		SET @recibido         = 0
		SET @incrementos      = 0
		SET @retVen           = 0
		SET @retInc           = 0
		SET @cambio           = 0
		SET @gastos           = 0
		SET @subtotal         = 0
		SET @total            = 0

		

		--Dotación Inicial
		SELECT @dotacion_inicial = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND dotacion_inicial = 1
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		--Recibido
		SELECT @recibido = ISNULL(SUM(importe_total),0) FROM movimiento_caja WHERE 
		id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_tipo = 3
		AND id_movimiento_caja_concepto = 7 AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		--Suma de formas de pago diferente a efectivo
		IF( @id_forma_pago != 1)
		BEGIN
			SELECT @otrasFP = ISNULL(SUM(importe_total),0) FROM movimiento_caja WHERE 
			id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_tipo = 3
			AND id_movimiento_caja_concepto = 7 AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal
		END

		--Incrementos
		SELECT @incrementos = ISNULL(SUM(importe_total),0) FROM movimiento_caja WHERE 
		id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_tipo = 3
		AND id_movimiento_caja_concepto != 7 AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		--Retiros De Venta
		SELECT @retVen = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_concepto IN (8,9)
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal AND ISNULL(observaciones,'') != 'INCREMENTO'

		--Retiros De Incremento
		SELECT @retInc = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_concepto IN (8,9)
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal AND ISNULL(observaciones,'') = 'INCREMENTO'

		--Cambio
		SELECT @cambio = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_concepto = 10
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		--Cashback
		SELECT @cashback = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_concepto = 49
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		
		SELECT @comision = ISNULL(SUM(costo_servicio),0) FROM movimiento_caja mc inner join transaccion_banco tb on mc.id_movimiento_caja=tb.id_movimiento_caja
		WHERE mc.id_caja = @idCaja  AND id_forma_pago = @id_forma_pago
		AND id_cierre IS NULL AND mc.id_movimiento_caja > @idMovimientoFinal


		--Gastos
		SELECT @gastos = ISNULL(SUM(importe_total),0) FROM movimiento_caja
		WHERE id_caja = @idCaja AND id_forma_pago = @id_forma_pago AND id_movimiento_caja_tipo = 5
		AND id_cierre IS NULL AND id_movimiento_caja > @idMovimientoFinal

		SET @total = @recibido + @incrementos

		set @totalcash=@totalcash+@cashback;
	
		IF @total != 0
		BEGIN
			SET @ventas      = @ventas + (@recibido + @cambio)
			SET @subtotal    = @subtotal + @incrementos + @retInc + @dotacion_inicial + @recibido + @cambio +@cashback
			SET @comprobable = @comprobable + @otrasFP + (@retVen * (-1)) + (@gastos * (-1))
			INSERT INTO @corte VALUES (@id_forma_pago,@forma_pago,@dotacion_inicial,@recibido,@incrementos,@retInc,@retVen,@cambio,@gastos,@subtotal,@total,@cashback,@comision,'Formas de Pago')
		END
	
		FETCH NEXT FROM formas_pago INTO @id_forma_pago,@forma_pago
	END
	CLOSE formas_pago
	DEALLOCATE formas_pago

	--Comision
		



	INSERT INTO @corte VALUES (99,'=TOTAL COMPROBABLE',0,0,0,0,0,0,0,0,@comprobable,0,0,'Formas de Pago')
	INSERT INTO @corte VALUES (99,'-TOTAL VENTAS',0,0,0,0,0,0,0,0,@ventas,0,0,'Formas de Pago')
	INSERT INTO @corte VALUES (99,'=DIFERENCIA EN CORTE',0,0,0,0,0,0,0,0,@comprobable-@ventas-@totalcash,0,0,'Formas de Pago')

	--Incrementos
	INSERT INTO @corte
	SELECT 0,CONCAT(UPPER(nombre),'|',REPLACE(REPLACE(REPLACE(observaciones,CHAR(9),''),CHAR(10),''),CHAR(13),'')),0,0,0,0,0,0,0,0,importe_total,0,0,'Incrementos' FROM movimiento_caja mc 
	INNER JOIN movimiento_caja_concepto mcc ON mc.id_movimiento_caja_concepto=mcc.id_movimiento_caja_concepto
	WHERE id_cierre IS NULL AND id_caja=@idCaja AND mcc.id_movimiento_caja_tipo=3 AND mcc.id_movimiento_caja_concepto!=7 
	ORDER BY nombre ASC

	--Gastos
	INSERT INTO @corte
	SELECT 0,CONCAT(UPPER(nombre),'|',REPLACE(REPLACE(REPLACE(observaciones,CHAR(9),''),CHAR(10),''),CHAR(13),'')),0,0,0,0,0,0,0,0,importe_total*(-1),0,0,'Gastos' FROM movimiento_caja mc 
	INNER JOIN movimiento_caja_concepto mcc ON mc.id_movimiento_caja_concepto=mcc.id_movimiento_caja_concepto
	WHERE id_cierre IS NULL AND id_caja=@idCaja AND mcc.id_movimiento_caja_tipo=5 ORDER BY nombre ASC

	--Impuestos
	DECLARE @idImpuesto        AS INT
	DECLARE @nombre            AS NVARCHAR(50)
	DECLARE @nom               AS NVARCHAR(50)
	DECLARE @tasa              AS DECIMAL(5,2)
	DECLARE @totVent           AS DECIMAL(18,2)
	DECLARE @totCance          AS DECIMAL(18,2)
	DECLARE @fechaUltimoCierre AS DATETIME
	DECLARE @listaMA TABLE (idMA INT)

	SET @total    = 0
	SET @totVent  = 0
	SET @totCance = 0

	SELECT @fechaUltimoCierre = ISNULL(fecha_corte, '') FROM cierre WHERE id_caja = @idCaja

	INSERT @listaMA
	SELECT id_movimiento_almacen FROM movimiento_almacen WHERE id_caja = @idCaja AND 
	id_movimiento_almacen_tipo = 12 AND fecha_registro > @fechaUltimoCierre

	SELECT @totVent =ISNULL(SUM(mad.subtotal),0) FROM movimiento_almacen ma
	INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen=mad.id_movimiento_almacen
	INNER JOIN articulo art ON mad.id_articulo=art.id_articulo
	WHERE ma.id_movimiento_almacen IN (SELECT * FROM @listaMA)

	INSERT INTO @corte VALUES (0,'SUBTOTAL VENTAS',0,0,0,0,0,0,0,0,@totVent,0,0,'Impuestos')

	--Impusto IVA
	DECLARE impuestos CURSOR
	FOR SELECT id_impuesto,descripcion,tasa FROM impuesto WHERE id_impuesto IN (3) ORDER BY descripcion ASC
	OPEN impuestos
	FETCH NEXT FROM impuestos INTO @idImpuesto, @nombre, @tasa
	WHILE @@FETCH_STATUS = 0
	BEGIN
		--Total del impuesto
		SELECT @nom=CONCAT(@nombre,'% '), @total=ISNULL(SUM(mad.iva),0) FROM movimiento_almacen ma
		INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen=mad.id_movimiento_almacen
		INNER JOIN articulo art ON mad.id_articulo=art.id_articulo
		WHERE ma.id_movimiento_almacen IN (SELECT * FROM @listaMA) AND id_iva_venta=@idImpuesto

		INSERT INTO @corte VALUES (0,@nom,0,0,0,0,0,0,0,0,@total,0,0,'Impuestos')

		SET @totVent = @totVent + @total

		FETCH NEXT FROM impuestos INTO @idImpuesto, @nombre, @tasa
	END
	CLOSE impuestos
	DEALLOCATE impuestos

	--Impusto IEPS
	DECLARE impuestos CURSOR
	FOR SELECT id_impuesto,descripcion,tasa FROM impuesto WHERE id_impuesto IN (select * from @Imp) ORDER BY descripcion ASC
	OPEN impuestos
	FETCH NEXT FROM impuestos INTO @idImpuesto, @nombre, @tasa
	WHILE @@FETCH_STATUS = 0
	BEGIN
		--Total del impuesto
		SELECT @nom=CONCAT(@nombre,'% '), @total=ISNULL(SUM(mad.ieps),0) FROM movimiento_almacen ma
		INNER JOIN movimiento_almacen_detalle mad ON ma.id_movimiento_almacen=mad.id_movimiento_almacen
		INNER JOIN articulo art ON mad.id_articulo=art.id_articulo
		WHERE ma.id_movimiento_almacen IN (SELECT * FROM @listaMA) AND id_ieps_venta=@idImpuesto

		INSERT INTO @corte VALUES (0,@nom,0,0,0,0,0,0,0,0,@total,0,0,'Impuestos')

		SET @totVent = @totVent + @total

		FETCH NEXT FROM impuestos INTO @idImpuesto, @nombre, @tasa
	END
	CLOSE impuestos
	DEALLOCATE impuestos

	INSERT INTO @corte VALUES (0,'TOTAL VENTAS',0,0,0,0,0,0,0,0,@totVent,0,0,'Impuestos')

	--Ventas ELiminadas
	SELECT @totCance=ISNULL(SUM(monto),0) FROM venta_cancelacion WHERE id_caja=@idCaja
	INSERT INTO @corte VALUES (0,'VENTAS ELIMINADAS',0,0,0,0,0,0,0,0,@totCance,0,0,'Ventas Eliminadas')


	--Primer Venta
	INSERT INTO @corte VALUES (0,@primerVenta,0,0,0,0,0,0,0,0,0,0,0,'Ventas')

	--Ultima Venta

	INSERT INTO @corte VALUES (0,@ultimaVenta,0,0,0,0,0,0,0,0,0,0,0,'Ventas')

	SELECT * FROM @corte
END


----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

go


-- Declaramos una variable para almacenar el ID insertado
DECLARE @NewArticuloAdicionalID INT;

-- Insertamos un registro en la tabla articulos_adicionales
INSERT INTO articulo_adicionales (
    vende_sin_existencia,
    cm_super_ancho,
    cm_super_alto,
    cm_super_largo,
    cm_super_peso,
    cm_mayoreo_ancho,
    cm_mayoreo_alto,
    cm_mayoreo_largo,
    cm_mayoreo_peso,
    pide_receta,
    sobre_pedido,
    descontinuado,
    margen_precio_sugerido,
    utilidad_minima,
    es_recarga
) 
VALUES (
    1, -- vende_sin_existencia
    0, -- cm_super_ancho
    0, -- cm_super_alto
    0, -- cm_super_largo
    0, -- cm_super_peso
    0, -- cm_mayoreo_ancho
    0, -- cm_mayoreo_alto
    0, -- cm_mayoreo_largo
    0, -- cm_mayoreo_peso
    0, -- pide_receta
    0, -- sobre_pedido
    0, -- descontinuado
    0, -- margen_precio_sugerido
    0, -- utilidad_minima
    0 -- es_recarga
);

-- Recuperamos el ID recién insertado
SET @NewArticuloAdicionalID = SCOPE_IDENTITY();

-- Actualizamos la tabla articulo para los registros con clave "SX001"
UPDATE articulo
SET id_articulo_adicionales = @NewArticuloAdicionalID
WHERE clave like '%SX%';

-- Opcional: Mostramos un mensaje para verificar el ID recuperado y el éxito de la actualización
SELECT @NewArticuloAdicionalID AS NuevoIDInsertado;



------------------------------------------------------------------------------------------------------------------------------------------------------------------------

go


Update ClientesCRM set numeroEmpleado=	9215	 where telefono1='7731350190';
Update ClientesCRM set numeroEmpleado=	9644	 where telefono1='7731410910';
Update ClientesCRM set numeroEmpleado=	10607	 where telefono1='5544565152';
Update ClientesCRM set numeroEmpleado=	10702	 where telefono1='5577828079';
Update ClientesCRM set numeroEmpleado=	13448	 where telefono1='5519741757';
Update ClientesCRM set numeroEmpleado=	13482	 where telefono1='5656803984';
Update ClientesCRM set numeroEmpleado=	13495	 where telefono1='7731411665';
Update ClientesCRM set numeroEmpleado=	13496	 where telefono1='5527629329';
Update ClientesCRM set numeroEmpleado=	13501	 where telefono1='7295177840';
Update ClientesCRM set numeroEmpleado=	13503	 where telefono1='5624834317';
Update ClientesCRM set numeroEmpleado=	7184	 where telefono1='4271215954';
Update ClientesCRM set numeroEmpleado=	7549	 where telefono1='4271847248';
Update ClientesCRM set numeroEmpleado=	8126	 where telefono1='4272021135';
Update ClientesCRM set numeroEmpleado=	10308	 where telefono1='4272773086';
Update ClientesCRM set numeroEmpleado=	10653	 where telefono1='4271045451';
Update ClientesCRM set numeroEmpleado=	10684	 where telefono1='4272292792';
Update ClientesCRM set numeroEmpleado=	11046	 where telefono1='4271198833';
Update ClientesCRM set numeroEmpleado=	11616	 where telefono1='4272420496';
Update ClientesCRM set numeroEmpleado=	12040	 where telefono1='5560777807';
Update ClientesCRM set numeroEmpleado=	12111	 where telefono1='4272431755';
Update ClientesCRM set numeroEmpleado=	12526	 where telefono1='4271612582';
Update ClientesCRM set numeroEmpleado=	12738	 where telefono1='4271839480';
Update ClientesCRM set numeroEmpleado=	12953	 where telefono1='4272456183';
Update ClientesCRM set numeroEmpleado=	12993	 where telefono1='4271075555';
Update ClientesCRM set numeroEmpleado=	13113	 where telefono1='4274277314';
Update ClientesCRM set numeroEmpleado=	13304	 where telefono1='3338153100';
Update ClientesCRM set numeroEmpleado=	13383	 where telefono1='4463133012';
Update ClientesCRM set numeroEmpleado=	13396	 where telefono1='4271860850';
Update ClientesCRM set numeroEmpleado=	13430	 where telefono1='7773276784';
Update ClientesCRM set numeroEmpleado=	654	 where telefono1='2481198751';
Update ClientesCRM set numeroEmpleado=	657	 where telefono1='2481628926';
Update ClientesCRM set numeroEmpleado=	1292	 where telefono1='2482588205';
Update ClientesCRM set numeroEmpleado=	6780	 where telefono1='2482010496';
Update ClientesCRM set numeroEmpleado=	9378	 where telefono1='2481998214';
Update ClientesCRM set numeroEmpleado=	9641	 where telefono1='2481583044';
Update ClientesCRM set numeroEmpleado=	11079	 where telefono1='2482289454';
Update ClientesCRM set numeroEmpleado=	12582	 where telefono1='9515303636';
Update ClientesCRM set numeroEmpleado=	12719	 where telefono1='2481951429';
Update ClientesCRM set numeroEmpleado=	13051	 where telefono1='2482503162';
Update ClientesCRM set numeroEmpleado=	13109	 where telefono1='2481859006';
Update ClientesCRM set numeroEmpleado=	5699	 where telefono1='5626384028';
Update ClientesCRM set numeroEmpleado=	9022	 where telefono1='5630282729';
Update ClientesCRM set numeroEmpleado=	12145	 where telefono1='5654001397';
Update ClientesCRM set numeroEmpleado=	12215	 where telefono1='5625930466';
Update ClientesCRM set numeroEmpleado=	12670	 where telefono1='5643019427';
Update ClientesCRM set numeroEmpleado=	13263	 where telefono1='5645950422';
Update ClientesCRM set numeroEmpleado=	13330	 where telefono1='5644556475';
Update ClientesCRM set numeroEmpleado=	13366	 where telefono1='5613309486';
Update ClientesCRM set numeroEmpleado=	13403	 where telefono1='7717292446';
Update ClientesCRM set numeroEmpleado=	13513	 where telefono1='5577375130';
Update ClientesCRM set numeroEmpleado=	316	 where telefono1='5536307623';
Update ClientesCRM set numeroEmpleado=	2945	 where telefono1='5528026681';
Update ClientesCRM set numeroEmpleado=	8433	 where telefono1='5616713948';
Update ClientesCRM set numeroEmpleado=	8880	 where telefono1='5579310252';
Update ClientesCRM set numeroEmpleado=	9778	 where telefono1='5627461666';
Update ClientesCRM set numeroEmpleado=	10579	 where telefono1='5591904837';
Update ClientesCRM set numeroEmpleado=	10730	 where telefono1='5619806010';
Update ClientesCRM set numeroEmpleado=	11332	 where telefono1='5538117125';
Update ClientesCRM set numeroEmpleado=	11401	 where telefono1='5513949014';
Update ClientesCRM set numeroEmpleado=	11540	 where telefono1='5573119648';
Update ClientesCRM set numeroEmpleado=	12778	 where telefono1='5626103594';
Update ClientesCRM set numeroEmpleado=	12968	 where telefono1='5514579646';
Update ClientesCRM set numeroEmpleado=	13108	 where telefono1='5619199146';
Update ClientesCRM set numeroEmpleado=	13410	 where telefono1='5522165244';
Update ClientesCRM set numeroEmpleado=	13468	 where telefono1='5572858570';
Update ClientesCRM set numeroEmpleado=	29	 where telefono1='5574210708';
Update ClientesCRM set numeroEmpleado=	324	 where telefono1='5512373886';
Update ClientesCRM set numeroEmpleado=	344	 where telefono1='5537916887';
Update ClientesCRM set numeroEmpleado=	423	 where telefono1='5518254819';
Update ClientesCRM set numeroEmpleado=	1935	 where telefono1='5582589692';
Update ClientesCRM set numeroEmpleado=	7654	 where telefono1='5564054139';
Update ClientesCRM set numeroEmpleado=	9522	 where telefono1='5512014542';
Update ClientesCRM set numeroEmpleado=	10081	 where telefono1='5533711914';
Update ClientesCRM set numeroEmpleado=	11216	 where telefono1='5546646919';
Update ClientesCRM set numeroEmpleado=	11746	 where telefono1='5539788252';
Update ClientesCRM set numeroEmpleado=	11844	 where telefono1='5538993389';
Update ClientesCRM set numeroEmpleado=	12225	 where telefono1='5533888948';
Update ClientesCRM set numeroEmpleado=	12598	 where telefono1='5621364477';
Update ClientesCRM set numeroEmpleado=	12636	 where telefono1='5576298736';
Update ClientesCRM set numeroEmpleado=	12793	 where telefono1='5555074835';
Update ClientesCRM set numeroEmpleado=	13097	 where telefono1='5626824007';
Update ClientesCRM set numeroEmpleado=	13172	 where telefono1='5639357564';
Update ClientesCRM set numeroEmpleado=	13392	 where telefono1='5573886740';
Update ClientesCRM set numeroEmpleado=	13476	 where telefono1='6383809554';
Update ClientesCRM set numeroEmpleado=	13487	 where telefono1='5533544998';
Update ClientesCRM set numeroEmpleado=	957	 where telefono1='7721824685';
Update ClientesCRM set numeroEmpleado=	8725	 where telefono1='771 7577446';
Update ClientesCRM set numeroEmpleado=	9615	 where telefono1='7721483092';
Update ClientesCRM set numeroEmpleado=	11009	 where telefono1='7714336166';
Update ClientesCRM set numeroEmpleado=	11539	 where telefono1='5535721508';
Update ClientesCRM set numeroEmpleado=	12071	 where telefono1='7717223416';
Update ClientesCRM set numeroEmpleado=	12387	 where telefono1='7721419152';
Update ClientesCRM set numeroEmpleado=	12471	 where telefono1='7737394424';
Update ClientesCRM set numeroEmpleado=	12657	 where telefono1='7721130999';
Update ClientesCRM set numeroEmpleado=	13445	 where telefono1='5540062345';
Update ClientesCRM set numeroEmpleado=	13464	 where telefono1='7721483393';
Update ClientesCRM set numeroEmpleado=	13466	 where telefono1='7721643180';
Update ClientesCRM set numeroEmpleado=	13480	 where telefono1='7711174758';
Update ClientesCRM set numeroEmpleado=	705	 where telefono1='2411686712';
Update ClientesCRM set numeroEmpleado=	5833	 where telefono1='2411017226';
Update ClientesCRM set numeroEmpleado=	6073	 where telefono1='2411208829';
Update ClientesCRM set numeroEmpleado=	6707	 where telefono1='2462475728';
Update ClientesCRM set numeroEmpleado=	7948	 where telefono1='2412378903';
Update ClientesCRM set numeroEmpleado=	8614	 where telefono1='2411638238';
Update ClientesCRM set numeroEmpleado=	8814	 where telefono1='2411044288';
Update ClientesCRM set numeroEmpleado=	9613	 where telefono1='2411785927';
Update ClientesCRM set numeroEmpleado=	10837	 where telefono1='2411665021';
Update ClientesCRM set numeroEmpleado=	11506	 where telefono1='2413221540';
Update ClientesCRM set numeroEmpleado=	11549	 where telefono1='2411793636';
Update ClientesCRM set numeroEmpleado=	12088	 where telefono1='2411539594';
Update ClientesCRM set numeroEmpleado=	12174	 where telefono1='2411967620';
Update ClientesCRM set numeroEmpleado=	12876	 where telefono1='2411345643';
Update ClientesCRM set numeroEmpleado=	12970	 where telefono1='9515941799';
Update ClientesCRM set numeroEmpleado=	12997	 where telefono1='2411127182';
Update ClientesCRM set numeroEmpleado=	13093	 where telefono1='2461967793';
Update ClientesCRM set numeroEmpleado=	13124	 where telefono1='2411080359';
Update ClientesCRM set numeroEmpleado=	13154	 where telefono1='2211804830';
Update ClientesCRM set numeroEmpleado=	13181	 where telefono1='2411217233';
Update ClientesCRM set numeroEmpleado=	13186	 where telefono1='2411321797';
Update ClientesCRM set numeroEmpleado=	13265	 where telefono1='2414209358';
Update ClientesCRM set numeroEmpleado=	13279	 where telefono1='2411537604';
Update ClientesCRM set numeroEmpleado=	13296	 where telefono1='2412790107';
Update ClientesCRM set numeroEmpleado=	13351	 where telefono1='7226443727';
Update ClientesCRM set numeroEmpleado=	13355	 where telefono1='2411525595';
Update ClientesCRM set numeroEmpleado=	13365	 where telefono1='2461012410';
Update ClientesCRM set numeroEmpleado=	13388	 where telefono1='2462661056';
Update ClientesCRM set numeroEmpleado=	13389	 where telefono1='2411333789';
Update ClientesCRM set numeroEmpleado=	13426	 where telefono1='5586027335';
Update ClientesCRM set numeroEmpleado=	13440	 where telefono1='2411013286';
Update ClientesCRM set numeroEmpleado=	13443	 where telefono1='6311905905';
Update ClientesCRM set numeroEmpleado=	13484	 where telefono1='2462557603';
Update ClientesCRM set numeroEmpleado=	13485	 where telefono1='2411081985';
Update ClientesCRM set numeroEmpleado=	488	 where telefono1='5538601087';
Update ClientesCRM set numeroEmpleado=	489	 where telefono1='5516360993';
Update ClientesCRM set numeroEmpleado=	521	 where telefono1='5554716297';
Update ClientesCRM set numeroEmpleado=	8884	 where telefono1='5951105919';
Update ClientesCRM set numeroEmpleado=	10528	 where telefono1='5539725884';
Update ClientesCRM set numeroEmpleado=	10568	 where telefono1='5560894656';
Update ClientesCRM set numeroEmpleado=	11264	 where telefono1='5610449947';
Update ClientesCRM set numeroEmpleado=	11432	 where telefono1='5542258720';
Update ClientesCRM set numeroEmpleado=	11561	 where telefono1='5635645184';
Update ClientesCRM set numeroEmpleado=	12451	 where telefono1='5574804754';
Update ClientesCRM set numeroEmpleado=	12536	 where telefono1='5561974508';
Update ClientesCRM set numeroEmpleado=	12795	 where telefono1='5525556316';
Update ClientesCRM set numeroEmpleado=	13444	 where telefono1='5951078385';
Update ClientesCRM set numeroEmpleado=	13477	 where telefono1='5640994901';
Update ClientesCRM set numeroEmpleado=	13478	 where telefono1='5528045935';
Update ClientesCRM set numeroEmpleado=	13490	 where telefono1='5633605752';
Update ClientesCRM set numeroEmpleado=	156	 where telefono1='5512159588';
Update ClientesCRM set numeroEmpleado=	240	 where telefono1='5564099314';
Update ClientesCRM set numeroEmpleado=	6456	 where telefono1='5546657050';
Update ClientesCRM set numeroEmpleado=	6532	 where telefono1='5527836126';
Update ClientesCRM set numeroEmpleado=	12574	 where telefono1='5635968588';
Update ClientesCRM set numeroEmpleado=	12750	 where telefono1='5566218038';
Update ClientesCRM set numeroEmpleado=	12774	 where telefono1='5559338846';
Update ClientesCRM set numeroEmpleado=	12797	 where telefono1='2761250142';
Update ClientesCRM set numeroEmpleado=	12807	 where telefono1='5638101381';
Update ClientesCRM set numeroEmpleado=	12892	 where telefono1='5576661655';
Update ClientesCRM set numeroEmpleado=	13152	 where telefono1='7298870927';
Update ClientesCRM set numeroEmpleado=	13343	 where telefono1='7299999854';
Update ClientesCRM set numeroEmpleado=	13364	 where telefono1='5571132701';
Update ClientesCRM set numeroEmpleado=	13375	 where telefono1='5645417927';
Update ClientesCRM set numeroEmpleado=	13512	 where telefono1='5637192516';
Update ClientesCRM set numeroEmpleado=	13518	 where telefono1='5565404304';
Update ClientesCRM set numeroEmpleado=	8903	 where telefono1='7731585261';
Update ClientesCRM set numeroEmpleado=	10040	 where telefono1='7737396371';
Update ClientesCRM set numeroEmpleado=	11959	 where telefono1='7731320333';
Update ClientesCRM set numeroEmpleado=	11985	 where telefono1='7731275568';
Update ClientesCRM set numeroEmpleado=	12024	 where telefono1='7731276160';
Update ClientesCRM set numeroEmpleado=	12039	 where telefono1='4424599465';
Update ClientesCRM set numeroEmpleado=	12041	 where telefono1='7731157000';
Update ClientesCRM set numeroEmpleado=	12316	 where telefono1='7731855022';
Update ClientesCRM set numeroEmpleado=	12649	 where telefono1='7297670603';
Update ClientesCRM set numeroEmpleado=	12700	 where telefono1='7299300804';
Update ClientesCRM set numeroEmpleado=	12926	 where telefono1='7731067771';
Update ClientesCRM set numeroEmpleado=	12959	 where telefono1='7731020051';
Update ClientesCRM set numeroEmpleado=	12983	 where telefono1='7737319381';
Update ClientesCRM set numeroEmpleado=	12996	 where telefono1='7295157609';
Update ClientesCRM set numeroEmpleado=	13023	 where telefono1='7731708720';
Update ClientesCRM set numeroEmpleado=	3767	 where telefono1='7711104320';
Update ClientesCRM set numeroEmpleado=	6318	 where telefono1='7716069564';
Update ClientesCRM set numeroEmpleado=	7999	 where telefono1='7714718526';
Update ClientesCRM set numeroEmpleado=	9265	 where telefono1='7712130231';
Update ClientesCRM set numeroEmpleado=	9666	 where telefono1='7713745332';
Update ClientesCRM set numeroEmpleado=	10671	 where telefono1='7711136188';
Update ClientesCRM set numeroEmpleado=	12432	 where telefono1='7712090698';
Update ClientesCRM set numeroEmpleado=	12814	 where telefono1='7713180290';
Update ClientesCRM set numeroEmpleado=	12883	 where telefono1='5550325915';
Update ClientesCRM set numeroEmpleado=	12963	 where telefono1='5631030095';
Update ClientesCRM set numeroEmpleado=	13439	 where telefono1='7718612500';
Update ClientesCRM set numeroEmpleado=	13486	 where telefono1='7721466081';
Update ClientesCRM set numeroEmpleado=	13500	 where telefono1='7716081198';
Update ClientesCRM set numeroEmpleado=	13504	 where telefono1='7718224402';
Update ClientesCRM set numeroEmpleado=	13511	 where telefono1='7711644021';
Update ClientesCRM set numeroEmpleado=	5973	 where telefono1='5530164902';
Update ClientesCRM set numeroEmpleado=	7820	 where telefono1='5610771799';
Update ClientesCRM set numeroEmpleado=	9295	 where telefono1='5650894234';
Update ClientesCRM set numeroEmpleado=	9307	 where telefono1='5578972345';
Update ClientesCRM set numeroEmpleado=	11293	 where telefono1='5645852509';
Update ClientesCRM set numeroEmpleado=	12216	 where telefono1='5587957608';
Update ClientesCRM set numeroEmpleado=	12278	 where telefono1='5663927370';
Update ClientesCRM set numeroEmpleado=	12652	 where telefono1='5522590966';
Update ClientesCRM set numeroEmpleado=	13209	 where telefono1='5618245169';
Update ClientesCRM set numeroEmpleado=	13414	 where telefono1='5531643450';
Update ClientesCRM set numeroEmpleado=	242	 where telefono1='5525006721';
Update ClientesCRM set numeroEmpleado=	10923	 where telefono1='5647891607';
Update ClientesCRM set numeroEmpleado=	11296	 where telefono1='5524395356';
Update ClientesCRM set numeroEmpleado=	11520	 where telefono1='5534794176';
Update ClientesCRM set numeroEmpleado=	12053	 where telefono1='7713963817';
Update ClientesCRM set numeroEmpleado=	12198	 where telefono1='5514292856';
Update ClientesCRM set numeroEmpleado=	12832	 where telefono1='5648099572';
Update ClientesCRM set numeroEmpleado=	12850	 where telefono1='5971140516';
Update ClientesCRM set numeroEmpleado=	13072	 where telefono1='5560223471';
Update ClientesCRM set numeroEmpleado=	13096	 where telefono1='5624492096';
Update ClientesCRM set numeroEmpleado=	13405	 where telefono1='5619424722';
Update ClientesCRM set numeroEmpleado=	13424	 where telefono1='5518758959';
Update ClientesCRM set numeroEmpleado=	13459	 where telefono1='5630778496';
Update ClientesCRM set numeroEmpleado=	13489	 where telefono1='5629116722';
Update ClientesCRM set numeroEmpleado=	12571	 where telefono1='7731018101';
Update ClientesCRM set numeroEmpleado=	12794	 where telefono1='5646637193';
Update ClientesCRM set numeroEmpleado=	12974	 where telefono1='7731829850';
Update ClientesCRM set numeroEmpleado=	13001	 where telefono1='7737360652';
Update ClientesCRM set numeroEmpleado=	13115	 where telefono1='7732187094';
Update ClientesCRM set numeroEmpleado=	13303	 where telefono1='7731133558';
Update ClientesCRM set numeroEmpleado=	13381	 where telefono1='7733343638';
Update ClientesCRM set numeroEmpleado=	13395	 where telefono1='7732176354';
Update ClientesCRM set numeroEmpleado=	13400	 where telefono1='7731017341';
Update ClientesCRM set numeroEmpleado=	6509	 where telefono1='5574066532';
Update ClientesCRM set numeroEmpleado=	7557	 where telefono1='7491051733';
Update ClientesCRM set numeroEmpleado=	10354	 where telefono1='5639271394';
Update ClientesCRM set numeroEmpleado=	11129	 where telefono1='5575082166';
Update ClientesCRM set numeroEmpleado=	12203	 where telefono1='5582252005';
Update ClientesCRM set numeroEmpleado=	12826	 where telefono1='5587334813';
Update ClientesCRM set numeroEmpleado=	12847	 where telefono1='5951213956';
Update ClientesCRM set numeroEmpleado=	12851	 where telefono1='5636386612';
Update ClientesCRM set numeroEmpleado=	13018	 where telefono1='5616206704';
Update ClientesCRM set numeroEmpleado=	13144	 where telefono1='5578041324';
Update ClientesCRM set numeroEmpleado=	13169	 where telefono1='5550596697';
Update ClientesCRM set numeroEmpleado=	13213	 where telefono1='5588147339';
Update ClientesCRM set numeroEmpleado=	13337	 where telefono1='5637296277';
Update ClientesCRM set numeroEmpleado=	13506	 where telefono1='5648127465';
Update ClientesCRM set numeroEmpleado=	339	 where telefono1='5554752785';
Update ClientesCRM set numeroEmpleado=	1559	 where telefono1='5583267318';
Update ClientesCRM set numeroEmpleado=	8186	 where telefono1='5564514302';
Update ClientesCRM set numeroEmpleado=	8480	 where telefono1='5523166817';
Update ClientesCRM set numeroEmpleado=	9090	 where telefono1='5619651158';
Update ClientesCRM set numeroEmpleado=	10854	 where telefono1='5511433032';
Update ClientesCRM set numeroEmpleado=	12142	 where telefono1='5528616310';
Update ClientesCRM set numeroEmpleado=	12395	 where telefono1='5520173062';
Update ClientesCRM set numeroEmpleado=	12976	 where telefono1='5582198245';
Update ClientesCRM set numeroEmpleado=	13191	 where telefono1='5582567131';
Update ClientesCRM set numeroEmpleado=	270	 where telefono1='7352463174';
Update ClientesCRM set numeroEmpleado=	271	 where telefono1='7352796847';
Update ClientesCRM set numeroEmpleado=	272	 where telefono1='7351205331';
Update ClientesCRM set numeroEmpleado=	12867	 where telefono1='7352105012';
Update ClientesCRM set numeroEmpleado=	13317	 where telefono1='7351121494';
Update ClientesCRM set numeroEmpleado=	13361	 where telefono1='7352520595';
Update ClientesCRM set numeroEmpleado=	13373	 where telefono1='7352307096';
Update ClientesCRM set numeroEmpleado=	7486	 where telefono1='5583685491';
Update ClientesCRM set numeroEmpleado=	10147	 where telefono1='5632514756';
Update ClientesCRM set numeroEmpleado=	11994	 where telefono1='5635972836';
Update ClientesCRM set numeroEmpleado=	13106	 where telefono1='5534697552';
Update ClientesCRM set numeroEmpleado=	13356	 where telefono1='5566535540';
Update ClientesCRM set numeroEmpleado=	13402	 where telefono1='5548803062';
Update ClientesCRM set numeroEmpleado=	13481	 where telefono1='5569411719';
Update ClientesCRM set numeroEmpleado=	13509	 where telefono1='6242398353';
Update ClientesCRM set numeroEmpleado=	9138	 where telefono1='5587419563';
Update ClientesCRM set numeroEmpleado=	12257	 where telefono1='5528230956';
Update ClientesCRM set numeroEmpleado=	12263	 where telefono1='5588275477';
Update ClientesCRM set numeroEmpleado=	12378	 where telefono1='5518785403';
Update ClientesCRM set numeroEmpleado=	12735	 where telefono1='5622085575';
Update ClientesCRM set numeroEmpleado=	13446	 where telefono1='5548173239';
Update ClientesCRM set numeroEmpleado=	13447	 where telefono1='5566740119';
Update ClientesCRM set numeroEmpleado=	13517	 where telefono1='5576574127';
Update ClientesCRM set numeroEmpleado=	13521	 where telefono1='5644707433';
Update ClientesCRM set numeroEmpleado=	10132	 where telefono1='5521147608';
Update ClientesCRM set numeroEmpleado=	10997	 where telefono1='5527488817';
Update ClientesCRM set numeroEmpleado=	11147	 where telefono1='5631114047';
Update ClientesCRM set numeroEmpleado=	11867	 where telefono1='5542135996';
Update ClientesCRM set numeroEmpleado=	12067	 where telefono1='5530936868';
Update ClientesCRM set numeroEmpleado=	12270	 where telefono1='5631922236';
Update ClientesCRM set numeroEmpleado=	12327	 where telefono1='5512390831';
Update ClientesCRM set numeroEmpleado=	12568	 where telefono1='5527708251';
Update ClientesCRM set numeroEmpleado=	12663	 where telefono1='5515031734';
Update ClientesCRM set numeroEmpleado=	13066	 where telefono1='5561914360';
Update ClientesCRM set numeroEmpleado=	13167	 where telefono1='5644442868';
Update ClientesCRM set numeroEmpleado=	13175	 where telefono1='5549219951';
Update ClientesCRM set numeroEmpleado=	13273	 where telefono1='5565276886';
Update ClientesCRM set numeroEmpleado=	13461	 where telefono1='7227851140';
Update ClientesCRM set numeroEmpleado=	13492	 where telefono1='5568677893';
Update ClientesCRM set numeroEmpleado=	13505	 where telefono1='5542178073';
Update ClientesCRM set numeroEmpleado=	6563	 where telefono1='2462577062';
Update ClientesCRM set numeroEmpleado=	7334	 where telefono1='2462432224';
Update ClientesCRM set numeroEmpleado=	8685	 where telefono1='7721599446';
Update ClientesCRM set numeroEmpleado=	9632	 where telefono1='2461919284';
Update ClientesCRM set numeroEmpleado=	10965	 where telefono1='2462958596';
Update ClientesCRM set numeroEmpleado=	11031	 where telefono1='2463612983';
Update ClientesCRM set numeroEmpleado=	11328	 where telefono1='2218989609';
Update ClientesCRM set numeroEmpleado=	12161	 where telefono1='2463342897';
Update ClientesCRM set numeroEmpleado=	12596	 where telefono1='2462503367';
Update ClientesCRM set numeroEmpleado=	12945	 where telefono1='2482666889';
Update ClientesCRM set numeroEmpleado=	13305	 where telefono1='2211963971';
Update ClientesCRM set numeroEmpleado=	13420	 where telefono1='2461611259';
Update ClientesCRM set numeroEmpleado=	13427	 where telefono1='2461784236';
Update ClientesCRM set numeroEmpleado=	13450	 where telefono1='2461911485';
Update ClientesCRM set numeroEmpleado=	13523	 where telefono1='2462432122';
Update ClientesCRM set numeroEmpleado=	13526	 where telefono1='5519058947';
Update ClientesCRM set numeroEmpleado=	325	 where telefono1='5538335738';
Update ClientesCRM set numeroEmpleado=	4306	 where telefono1='5546211470';
Update ClientesCRM set numeroEmpleado=	8087	 where telefono1='5573898117';
Update ClientesCRM set numeroEmpleado=	8151	 where telefono1='5587100412';
Update ClientesCRM set numeroEmpleado=	8690	 where telefono1='5663493141';
Update ClientesCRM set numeroEmpleado=	10861	 where telefono1='5514619957';
Update ClientesCRM set numeroEmpleado=	11270	 where telefono1='5521791108';
Update ClientesCRM set numeroEmpleado=	11486	 where telefono1='5576657130';
Update ClientesCRM set numeroEmpleado=	11743	 where telefono1='5575168466';
Update ClientesCRM set numeroEmpleado=	11932	 where telefono1='5560900943';
Update ClientesCRM set numeroEmpleado=	12296	 where telefono1='5633228182';
Update ClientesCRM set numeroEmpleado=	12312	 where telefono1='5654662667';
Update ClientesCRM set numeroEmpleado=	12342	 where telefono1='5582059021';
Update ClientesCRM set numeroEmpleado=	12467	 where telefono1='5637231784';
Update ClientesCRM set numeroEmpleado=	12888	 where telefono1='5511909315';
Update ClientesCRM set numeroEmpleado=	12910	 where telefono1='5518993627';
Update ClientesCRM set numeroEmpleado=	12917	 where telefono1='5583246633';
Update ClientesCRM set numeroEmpleado=	12929	 where telefono1='5630691098';
Update ClientesCRM set numeroEmpleado=	13019	 where telefono1='5549110618';
Update ClientesCRM set numeroEmpleado=	13107	 where telefono1='5518087924';
Update ClientesCRM set numeroEmpleado=	13293	 where telefono1='5565632987';
Update ClientesCRM set numeroEmpleado=	13474	 where telefono1='7551289330';
Update ClientesCRM set numeroEmpleado=	13483	 where telefono1='5548810209';
Update ClientesCRM set numeroEmpleado=	13497	 where telefono1='5620581239';
Update ClientesCRM set numeroEmpleado=	3915	 where telefono1='7491087241';
Update ClientesCRM set numeroEmpleado=	4229	 where telefono1='7491049148';
Update ClientesCRM set numeroEmpleado=	6637	 where telefono1='7491018962';
Update ClientesCRM set numeroEmpleado=	6793	 where telefono1='7491016436';
Update ClientesCRM set numeroEmpleado=	10608	 where telefono1='7491042896';
Update ClientesCRM set numeroEmpleado=	11739	 where telefono1='7491053743';
Update ClientesCRM set numeroEmpleado=	11883	 where telefono1='5529533767';
Update ClientesCRM set numeroEmpleado=	12253	 where telefono1='7491102368';
Update ClientesCRM set numeroEmpleado=	12333	 where telefono1='7491220205';
Update ClientesCRM set numeroEmpleado=	12708	 where telefono1='7717023612';
Update ClientesCRM set numeroEmpleado=	12835	 where telefono1='5951017820';
Update ClientesCRM set numeroEmpleado=	13065	 where telefono1='2414109759';
Update ClientesCRM set numeroEmpleado=	13147	 where telefono1='7491102260';
Update ClientesCRM set numeroEmpleado=	13153	 where telefono1='7491038755';
Update ClientesCRM set numeroEmpleado=	13346	 where telefono1='7491062895';
Update ClientesCRM set numeroEmpleado=	13368	 where telefono1='5951079804';
Update ClientesCRM set numeroEmpleado=	621	 where telefono1='2221900921';
Update ClientesCRM set numeroEmpleado=	622	 where telefono1='2214352852';
Update ClientesCRM set numeroEmpleado=	624	 where telefono1='2221525653';
Update ClientesCRM set numeroEmpleado=	8470	 where telefono1='2228420095';
Update ClientesCRM set numeroEmpleado=	9836	 where telefono1='2441282001';
Update ClientesCRM set numeroEmpleado=	11344	 where telefono1='2215599594';
Update ClientesCRM set numeroEmpleado=	12093	 where telefono1='2215876982';
Update ClientesCRM set numeroEmpleado=	12178	 where telefono1='2228141653';
Update ClientesCRM set numeroEmpleado=	12376	 where telefono1='2212679716';
Update ClientesCRM set numeroEmpleado=	12423	 where telefono1='2222502755';
Update ClientesCRM set numeroEmpleado=	12564	 where telefono1='2214402961';
Update ClientesCRM set numeroEmpleado=	12952	 where telefono1='2221232370';
Update ClientesCRM set numeroEmpleado=	12985	 where telefono1='2228417230';
Update ClientesCRM set numeroEmpleado=	278	 where telefono1='7352988115';
Update ClientesCRM set numeroEmpleado=	281	 where telefono1='7352344511';
Update ClientesCRM set numeroEmpleado=	282	 where telefono1='7351950107';
Update ClientesCRM set numeroEmpleado=	286	 where telefono1='2219257443';
Update ClientesCRM set numeroEmpleado=	287	 where telefono1='7351732274';
Update ClientesCRM set numeroEmpleado=	298	 where telefono1='7351587367';
Update ClientesCRM set numeroEmpleado=	301	 where telefono1='7352510130';
Update ClientesCRM set numeroEmpleado=	2188	 where telefono1='7352567910';
Update ClientesCRM set numeroEmpleado=	2805	 where telefono1='7352179608';
Update ClientesCRM set numeroEmpleado=	3753	 where telefono1='7352802429';
Update ClientesCRM set numeroEmpleado=	9668	 where telefono1='7352883725';
Update ClientesCRM set numeroEmpleado=	11391	 where telefono1='7351581885';
Update ClientesCRM set numeroEmpleado=	12136	 where telefono1='7352876213';
Update ClientesCRM set numeroEmpleado=	12146	 where telefono1='7351067681';
Update ClientesCRM set numeroEmpleado=	12605	 where telefono1='7353426333';
Update ClientesCRM set numeroEmpleado=	12733	 where telefono1='7351131569';
Update ClientesCRM set numeroEmpleado=	13295	 where telefono1='7353232067';
Update ClientesCRM set numeroEmpleado=	13372	 where telefono1='7352593182';
Update ClientesCRM set numeroEmpleado=	13416	 where telefono1='7352096346';
Update ClientesCRM set numeroEmpleado=	13488	 where telefono1='7352887788';
Update ClientesCRM set numeroEmpleado=	685	 where telefono1='2411690320';
Update ClientesCRM set numeroEmpleado=	11383	 where telefono1='2472044767';
Update ClientesCRM set numeroEmpleado=	11761	 where telefono1='2471281455';
Update ClientesCRM set numeroEmpleado=	11769	 where telefono1='2471086138';
Update ClientesCRM set numeroEmpleado=	12158	 where telefono1='2472054182';
Update ClientesCRM set numeroEmpleado=	12234	 where telefono1='2472568973';
Update ClientesCRM set numeroEmpleado=	12363	 where telefono1='2471298455';
Update ClientesCRM set numeroEmpleado=	12429	 where telefono1='2231223151';
Update ClientesCRM set numeroEmpleado=	12457	 where telefono1='2471184769';
Update ClientesCRM set numeroEmpleado=	12579	 where telefono1='2471260181';
Update ClientesCRM set numeroEmpleado=	13120	 where telefono1='2471000482';
Update ClientesCRM set numeroEmpleado=	13171	 where telefono1='2471215765';
Update ClientesCRM set numeroEmpleado=	13380	 where telefono1='2471275425';
Update ClientesCRM set numeroEmpleado=	13455	 where telefono1='2471310146';
Update ClientesCRM set numeroEmpleado=	13520	 where telefono1='2474716221';
Update ClientesCRM set numeroEmpleado=	766	 where telefono1='2492125259';
Update ClientesCRM set numeroEmpleado=	773	 where telefono1='2491758779';
Update ClientesCRM set numeroEmpleado=	1727	 where telefono1='2491359706';
Update ClientesCRM set numeroEmpleado=	6653	 where telefono1='2491366938';
Update ClientesCRM set numeroEmpleado=	6703	 where telefono1='2231088213';
Update ClientesCRM set numeroEmpleado=	9863	 where telefono1='2221736501';
Update ClientesCRM set numeroEmpleado=	10498	 where telefono1='2492090129';
Update ClientesCRM set numeroEmpleado=	12283	 where telefono1='2491371625';
Update ClientesCRM set numeroEmpleado=	12816	 where telefono1='2231168776';
Update ClientesCRM set numeroEmpleado=	13229	 where telefono1='2491736529';
Update ClientesCRM set numeroEmpleado=	13302	 where telefono1='2491627243';
Update ClientesCRM set numeroEmpleado=	13326	 where telefono1='2491835844';
Update ClientesCRM set numeroEmpleado=	321	 where telefono1='5562099855';
Update ClientesCRM set numeroEmpleado=	323	 where telefono1='5569750310';
Update ClientesCRM set numeroEmpleado=	326	 where telefono1='5569077475';
Update ClientesCRM set numeroEmpleado=	331	 where telefono1='5561363677';
Update ClientesCRM set numeroEmpleado=	360	 where telefono1='5511749645';
Update ClientesCRM set numeroEmpleado=	420	 where telefono1='5564682725';
Update ClientesCRM set numeroEmpleado=	3175	 where telefono1='5522794282';
Update ClientesCRM set numeroEmpleado=	4122	 where telefono1='5537624211';
Update ClientesCRM set numeroEmpleado=	10407	 where telefono1='5624110212';
Update ClientesCRM set numeroEmpleado=	10760	 where telefono1='5583828139';
Update ClientesCRM set numeroEmpleado=	10969	 where telefono1='5573618539';
Update ClientesCRM set numeroEmpleado=	11134	 where telefono1='5628013956';
Update ClientesCRM set numeroEmpleado=	11363	 where telefono1='5610742020';
Update ClientesCRM set numeroEmpleado=	11451	 where telefono1='5574772138';
Update ClientesCRM set numeroEmpleado=	11889	 where telefono1='5539344700';
Update ClientesCRM set numeroEmpleado=	12095	 where telefono1='5628444491';
Update ClientesCRM set numeroEmpleado=	12129	 where telefono1='5616924691';
Update ClientesCRM set numeroEmpleado=	12315	 where telefono1='5639698090';
Update ClientesCRM set numeroEmpleado=	12656	 where telefono1='5613840139';
Update ClientesCRM set numeroEmpleado=	13328	 where telefono1='5579411443';
Update ClientesCRM set numeroEmpleado=	13336	 where telefono1='5523249698';
Update ClientesCRM set numeroEmpleado=	13369	 where telefono1='5620077885';
Update ClientesCRM set numeroEmpleado=	523	 where telefono1='5552148286';
Update ClientesCRM set numeroEmpleado=	526	 where telefono1='5567547779';
Update ClientesCRM set numeroEmpleado=	11021	 where telefono1='5614264486';
Update ClientesCRM set numeroEmpleado=	12034	 where telefono1='5536966426';
Update ClientesCRM set numeroEmpleado=	12785	 where telefono1='5629100453';
Update ClientesCRM set numeroEmpleado=	13021	 where telefono1='5648217257';
Update ClientesCRM set numeroEmpleado=	13126	 where telefono1='7295469868';
Update ClientesCRM set numeroEmpleado=	13226	 where telefono1='5547153311';
Update ClientesCRM set numeroEmpleado=	13271	 where telefono1='5615857854';
Update ClientesCRM set numeroEmpleado=	13417	 where telefono1='5620330529';
Update ClientesCRM set numeroEmpleado=	13434	 where telefono1='5579329084';
Update ClientesCRM set numeroEmpleado=	708	 where telefono1='7721015817';
Update ClientesCRM set numeroEmpleado=	714	 where telefono1='7721042742';
Update ClientesCRM set numeroEmpleado=	717	 where telefono1='7721380534';
Update ClientesCRM set numeroEmpleado=	3073	 where telefono1='7721429554';
Update ClientesCRM set numeroEmpleado=	4429	 where telefono1='7721541865';
Update ClientesCRM set numeroEmpleado=	5077	 where telefono1='7721394014';
Update ClientesCRM set numeroEmpleado=	6664	 where telefono1='7721369204';
Update ClientesCRM set numeroEmpleado=	7837	 where telefono1='7717472588';
Update ClientesCRM set numeroEmpleado=	7935	 where telefono1='7721844099';
Update ClientesCRM set numeroEmpleado=	8928	 where telefono1='7721843448';
Update ClientesCRM set numeroEmpleado=	9157	 where telefono1='7721594956';
Update ClientesCRM set numeroEmpleado=	11064	 where telefono1='7721327844';
Update ClientesCRM set numeroEmpleado=	11098	 where telefono1='5534263674';
Update ClientesCRM set numeroEmpleado=	11269	 where telefono1='7721322971';
Update ClientesCRM set numeroEmpleado=	11424	 where telefono1='7721254496';
Update ClientesCRM set numeroEmpleado=	11814	 where telefono1='7721364286';
Update ClientesCRM set numeroEmpleado=	12615	 where telefono1='5522755745';
Update ClientesCRM set numeroEmpleado=	12760	 where telefono1='7721357899';
Update ClientesCRM set numeroEmpleado=	12902	 where telefono1='4481072602';
Update ClientesCRM set numeroEmpleado=	13050	 where telefono1='7712456114';
Update ClientesCRM set numeroEmpleado=	13514	 where telefono1='7714439505';
Update ClientesCRM set numeroEmpleado=	7903	 where telefono1=' 5610958136';
Update ClientesCRM set numeroEmpleado=	9683	 where telefono1=' 5573538192';
Update ClientesCRM set numeroEmpleado=	9939	 where telefono1=' 5512407133';
Update ClientesCRM set numeroEmpleado=	10454	 where telefono1=' 5644338200';
Update ClientesCRM set numeroEmpleado=	11479	 where telefono1=' 5626151069';
Update ClientesCRM set numeroEmpleado=	12331	 where telefono1=' 5591907793';
Update ClientesCRM set numeroEmpleado=	13217	 where telefono1=' 5546529546';
Update ClientesCRM set numeroEmpleado=	13390	 where telefono1=' 5540682162';
Update ClientesCRM set numeroEmpleado=	13522	 where telefono1=' 5578548520';
Update ClientesCRM set numeroEmpleado=	11690	 where telefono1='5532179294';
Update ClientesCRM set numeroEmpleado=	13099	 where telefono1='5548953147';
Update ClientesCRM set numeroEmpleado=	13259	 where telefono1='5573707689';
Update ClientesCRM set numeroEmpleado=	13320	 where telefono1='5564734220';
Update ClientesCRM set numeroEmpleado=	13353	 where telefono1='5588231042';
Update ClientesCRM set numeroEmpleado=	13384	 where telefono1='5566880730';
Update ClientesCRM set numeroEmpleado=	13457	 where telefono1='5630941642';
Update ClientesCRM set numeroEmpleado=	605	 where telefono1='2229317121';
Update ClientesCRM set numeroEmpleado=	1489	 where telefono1='2215825830';
Update ClientesCRM set numeroEmpleado=	6496	 where telefono1='2228529252';
Update ClientesCRM set numeroEmpleado=	7941	 where telefono1='2224527013';
Update ClientesCRM set numeroEmpleado=	9393	 where telefono1='9631147644';
Update ClientesCRM set numeroEmpleado=	11169	 where telefono1='2217398995';
Update ClientesCRM set numeroEmpleado=	11602	 where telefono1='2216441718';
Update ClientesCRM set numeroEmpleado=	12767	 where telefono1='2214059856';
Update ClientesCRM set numeroEmpleado=	12780	 where telefono1='2217085439';
Update ClientesCRM set numeroEmpleado=	12939	 where telefono1='2217990014';
Update ClientesCRM set numeroEmpleado=	13406	 where telefono1='2228386021';
Update ClientesCRM set numeroEmpleado=	6807	 where telefono1='5574514134';
Update ClientesCRM set numeroEmpleado=	11396	 where telefono1='7791321910';
Update ClientesCRM set numeroEmpleado=	11495	 where telefono1='5560038182';
Update ClientesCRM set numeroEmpleado=	11523	 where telefono1='5638191797';
Update ClientesCRM set numeroEmpleado=	12208	 where telefono1='5528756655';
Update ClientesCRM set numeroEmpleado=	12251	 where telefono1='3344408875';
Update ClientesCRM set numeroEmpleado=	12869	 where telefono1='5542569488';
Update ClientesCRM set numeroEmpleado=	13085	 where telefono1='5649246772';
Update ClientesCRM set numeroEmpleado=	13183	 where telefono1='7714402515';
Update ClientesCRM set numeroEmpleado=	13243	 where telefono1='5543883201';
Update ClientesCRM set numeroEmpleado=	13248	 where telefono1='5614163645';
Update ClientesCRM set numeroEmpleado=	13267	 where telefono1='5523507031';
Update ClientesCRM set numeroEmpleado=	13367	 where telefono1='7201337814';
Update ClientesCRM set numeroEmpleado=	13370	 where telefono1='5628191195';
Update ClientesCRM set numeroEmpleado=	13394	 where telefono1='5635445874';
Update ClientesCRM set numeroEmpleado=	13419	 where telefono1='5580897854';
Update ClientesCRM set numeroEmpleado=	13527	 where telefono1='5618535758';
Update ClientesCRM set numeroEmpleado=	1451	 where telefono1='5560831016';
Update ClientesCRM set numeroEmpleado=	5722	 where telefono1='5513675355';
Update ClientesCRM set numeroEmpleado=	10148	 where telefono1='55421673535';
Update ClientesCRM set numeroEmpleado=	10432	 where telefono1='5587892387';
Update ClientesCRM set numeroEmpleado=	12003	 where telefono1='5517307339';
Update ClientesCRM set numeroEmpleado=	12127	 where telefono1='5561133707';
Update ClientesCRM set numeroEmpleado=	12337	 where telefono1='5552893895';
Update ClientesCRM set numeroEmpleado=	12611	 where telefono1='5533914761';
Update ClientesCRM set numeroEmpleado=	12900	 where telefono1='5520068852';
Update ClientesCRM set numeroEmpleado=	13316	 where telefono1='5618587751';
Update ClientesCRM set numeroEmpleado=	13494	 where telefono1='7223811678';
Update ClientesCRM set numeroEmpleado=	13498	 where telefono1='5531094856';
Update ClientesCRM set numeroEmpleado=	13524	 where telefono1='5538793526';
Update ClientesCRM set numeroEmpleado=	2991	 where telefono1='7731259088';
Update ClientesCRM set numeroEmpleado=	3108	 where telefono1='7737314006';
Update ClientesCRM set numeroEmpleado=	3210	 where telefono1='7731173811';
Update ClientesCRM set numeroEmpleado=	3551	 where telefono1='7732018726';
Update ClientesCRM set numeroEmpleado=	8766	 where telefono1='7731257751';
Update ClientesCRM set numeroEmpleado=	10130	 where telefono1='7731334324';
Update ClientesCRM set numeroEmpleado=	10146	 where telefono1='7717789662';
Update ClientesCRM set numeroEmpleado=	10391	 where telefono1='7731074356';
Update ClientesCRM set numeroEmpleado=	11805	 where telefono1='5618521324';
Update ClientesCRM set numeroEmpleado=	11956	 where telefono1='7721500003';
Update ClientesCRM set numeroEmpleado=	11987	 where telefono1='7733230863';
Update ClientesCRM set numeroEmpleado=	12019	 where telefono1='7714854079';
Update ClientesCRM set numeroEmpleado=	12470	 where telefono1='7731376709';
Update ClientesCRM set numeroEmpleado=	12806	 where telefono1='7731193317';
Update ClientesCRM set numeroEmpleado=	13315	 where telefono1='7731135898';
Update ClientesCRM set numeroEmpleado=	13345	 where telefono1='5615195156';
Update ClientesCRM set numeroEmpleado=	13363	 where telefono1='5615195156';
Update ClientesCRM set numeroEmpleado=	86	 where telefono1='5539386437';
Update ClientesCRM set numeroEmpleado=	9577	 where telefono1='5529431220';
Update ClientesCRM set numeroEmpleado=	10991	 where telefono1='5564204797';
Update ClientesCRM set numeroEmpleado=	12284	 where telefono1='5551817699';
Update ClientesCRM set numeroEmpleado=	12684	 where telefono1='5520250937';
Update ClientesCRM set numeroEmpleado=	12777	 where telefono1='5519682148';
Update ClientesCRM set numeroEmpleado=	12911	 where telefono1='5577220905';
Update ClientesCRM set numeroEmpleado=	13064	 where telefono1='5584796072';
Update ClientesCRM set numeroEmpleado=	13203	 where telefono1='5632375863';
Update ClientesCRM set numeroEmpleado=	13252	 where telefono1='5530306182';
Update ClientesCRM set numeroEmpleado=	13358	 where telefono1='5534342120';
Update ClientesCRM set numeroEmpleado=	13387	 where telefono1='5538368423';
Update ClientesCRM set numeroEmpleado=	13507	 where telefono1='5576693123';
Update ClientesCRM set numeroEmpleado=	13519	 where telefono1='5584491078';


go