--Carlos Negrete
CREATE FUNCTION [dbo].[fnCalcularIvaTotalPorArticulo] 
(
    @articulo           AS INT,
    @movAlmacen         AS INT
)
RETURNS DECIMAL (18,2)
AS
BEGIN
    DECLARE @totalIva   AS Decimal(18,2)
        
    SELECT @totalIva = (subtotal*i.tasa)/100
    from movimiento_almacen_detalle mad LEFT JOIN
    movimiento_almacen mc ON mc.id_movimiento_almacen = mad.id_movimiento_almacen LEFT JOIN 
    articulo a ON a.id_articulo=mad.id_articulo LEFT JOIN 
    impuesto i ON i.id_impuesto=id_iva_venta
    where mad.id_movimiento_almacen=@movAlmacen and mad.id_articulo= @articulo and importe !=0
    RETURN @totalIva
END