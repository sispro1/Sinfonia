ALTER PROCEDURE [dbo].[spConsultaFolio]
	@folio as nvarchar(40)
AS
BEGIN
DECLARE @mc as NVARCHAR(40)
DECLARE @consolidado as INT
DECLARE @facturacion as INT
DECLARE @existe as INT
DECLARE @desc as INT
DECLARE @articulos as INT
DECLARE @total as Decimal(16,2)
DECLARE @date as Date
DECLARE @subTotal as Decimal(16,2)
DECLARE @iva as Decimal(16,2)
DECLARE @ieps as Decimal(16,2)

SET @ieps =0;
SET @iva =0;
SET @mc = 0;
SET @consolidado = 0;
SET @facturacion = 0;
SET @existe = 0;
SET @total = 0;
SET @desc = 0;
SET @articulos =0;
sET @subTotal = 0;
SET @date = getdate();

	SELECT 
		@consolidado = ISNULL(id_consolidacion,0)
	FROM [movimiento_almacen]
	WHERE [folio] = @folio

	SELECT 
		@facturacion = ISNULL(id_facturacion,0)
	FROM [movimiento_almacen]
	WHERE [folio] = @folio

	SELECT 
		@existe = ISNULL(id_movimiento_almacen,0)
	FROM [movimiento_almacen]
	WHERE [folio] = @folio
	IF(@existe!=0)
	BEGIN
		IF(@consolidado!=0 or @facturacion!=0 )
		BEGIN
			IF(@consolidado!=0)
			BEGIN
				SET @mc = 'Consolidado';
				SELECT	@mc as folio,
				@total as total, 
				@date as fecha,
				@desc as descuento,
				@articulos as articulos,
				@subtotal as subtotal,
				@iva as iva,
				@ieps as ieps	
			END
			ELSE IF(@facturacion!=0)
			BEGIN
				SET @mc = 'Facturado';
				SELECT	@mc as folio,
				@total as total, 
				@date as fecha,
				@desc as descuento,
				@articulos as articulos,
				@subtotal as subtotal,
				@iva as iva,
				@ieps as ieps	
			END
		END
		ELSE
			BEGIN
				SELECT 
				  [folio] as folio,
				  [total_neto] as total,
				  [fecha_registro] as fecha,
				  (select count(id_articulo) from movimiento_almacen_detalle where id_movimiento_almacen = m.id_movimiento_almacen and importe =0)as descuento,
				  (select count(id_articulo) from movimiento_almacen_detalle where id_movimiento_almacen = m.id_movimiento_almacen)as articulos,
				  subtotal as subtotal,
				  dbo.fnCalcularIvaTotaldeCompra(m.id_movimiento_almacen,1)as iva, 
				  dbo.fnCalcularIEPSTotaldeCompra(m.id_movimiento_almacen,1) as ieps
			  FROM [movimiento_almacen] m 
			  LEFT OUTER JOIN [proveedor] ON
				[proveedor].[id_proveedor] = m.[id_proveedor]
			  LEFT OUTER JOIN [cliente] ON
				[cliente].[id_cliente] = m.[id_cliente]
			  WHERE [folio] = @folio
			END
	END
	ELSE
	BEGIN
		SET @mc = 'NoExiste';
				SELECT	@mc as folio,
				@total as total, 
				@date as fecha,
				@desc as descuento,
				@articulos as articulos,
				@subtotal as subtotal,
				@iva as iva,
				@ieps as ieps	
	END
	END