--Carlos Negrete
CREATE FUNCTION [dbo].[fnCalcularIvaTotaldeCompra] 
(
	@movAlmacen			AS INT
)
RETURNS DECIMAL(18,2)
AS
BEGIN
	DECLARE @totalIva	AS Decimal(18,4)
		
	SELECT @totalIva = sum(dbo.fnCalcularIvaTotalPorArticulo(id_articulo,@movAlmacen))
	from movimiento_almacen_detalle where id_movimiento_almacen=@movAlmacen

	RETURN @totalIva
END
GO


