--Carlos Negrete
CREATE FUNCTION [dbo].[fnObtenerCantidadesPromocion] 
(
	@idPromo		AS INT,
	@Ref			AS INT
)
RETURNS NVARCHAR(MAX)
AS
BEGIN
	DECLARE @articulosCant	AS NVARCHAR(max)
		set @articulosCant =''

	if(@Ref=6)
	BEGIN
	SELECT  @articulosCant = ISNULL(cast(cantidad as nvarchar(10)),0) 
		from	promocion
		where	id_promocion = @idPromo
	END
	ELSE
	BEGIN
		SELECT  @articulosCant=ISNULL(cast(cantidad as nvarchar(10)),0) +', '+@articulosCant
		from	promocion_compra
		where	id_promocion = @idPromo
	END
	return @articulosCant
END
GO


