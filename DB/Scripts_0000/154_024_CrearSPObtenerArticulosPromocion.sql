--Carlos Negrete
CREATE FUNCTION [dbo].[fnObtenerArticulosPromocion] 
(
	@idPromo	AS INT
)
RETURNS NVARCHAR(MAX)
AS
BEGIN
	DECLARE @articulosPromo	AS NVARCHAR(MAX)
		set @articulosPromo =''
	SELECT  @articulosPromo=clave +', '+@articulosPromo
	from	promocion_compra
	where	id_promocion=@idPromo

	return @articulosPromo
END
GO


