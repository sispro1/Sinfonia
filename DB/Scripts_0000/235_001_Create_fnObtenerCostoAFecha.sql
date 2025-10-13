-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Abril 2019
-- Description:	SP
-- =============================================

CREATE FUNCTION [dbo].[fnObtenerCostoAFecha] 
(	
	@articuloID as INT, 
	@fecha as DATETIME,
	@conImpuesto as INT
)
RETURNS decimal(18,2)
AS
BEGIN
	
	DECLARE @costoU AS DECIMAL(18,6)
	DECLARE @costoT AS DECIMAL(18,6)
	
	SET @costoU = 0.00
	SET @costoT = 0.00

	-- IdCompra = 1, IdTransSucEntr = 2
	select TOP 1
		@costoU = mad.costo_unitario
	from
		movimiento_almacen as ma join movimiento_almacen_detalle as mad on ma.id_movimiento_almacen = mad.id_movimiento_almacen
	where
		ma.id_movimiento_almacen_tipo in (1,2)
		and mad.id_articulo = @articuloID
		and ma.fecha_registro < @fecha
	order by
		ma.fecha_registro desc
	

	-- Si no tiene compra o entrada, ese articulo, entonces toma el costo del artículo
	IF @costoU = 0.00
	BEGIN
		select @costoU = (costo_ultimo / relacion_venta) from articulo where id_articulo = @articuloID
	END

	SET @costoT = @costoU

	IF @conImpuesto = 1
	BEGIN
		SELECT
			@costoT = @costoU + (@costoU * (iva.tasa / 100.0)) + (@costoU * (ieps.tasa / 100.0))
		FROM
			articulo as a join impuesto as iva on a.id_iva_compra = iva.id_impuesto 
			join impuesto as ieps on a.id_ieps_compra = ieps.id_impuesto
		where 
			a.id_articulo = @articuloID
	END

	RETURN ISNULL(@costoT, 0.00)
END
GO


