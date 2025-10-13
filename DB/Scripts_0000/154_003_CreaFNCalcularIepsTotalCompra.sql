--Carlos Negrete

CREATE FUNCTION [dbo].[fnCalcularIEPSTotaldeCompra] 
(
	@movAlmacen			AS INT
)
RETURNS DECIMAL(18,2)
AS
BEGIN
	DECLARE @totalIEPS	AS Decimal(18,4)
		
	SELECT @totalIEPS = sum(dbo.fnCalcularIEPSTotalPorArticulo(id_articulo,@movAlmacen))
	from movimiento_almacen_detalle where id_movimiento_almacen=@movAlmacen

	RETURN @totalIEPS
END
GO


