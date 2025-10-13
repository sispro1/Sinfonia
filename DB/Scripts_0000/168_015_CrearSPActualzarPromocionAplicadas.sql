SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 20.diciembre.2018
-- Description:	Actualizar promociones aplicadas
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarPromocionAplicadas]
	@tablaPV PromocionVenta READONLY
AS
BEGIN
	DECLARE @idPromocionVenta AS INT
	DECLARE @aplicadas AS INT
	DECLARE cPV CURSOR
		FOR SELECT idPromocionVenta, aplicadas FROM @tablaPV
	OPEN cPV
	FETCH NEXT FROM cPV
	INTO @idPromocionVenta, @aplicadas
	WHILE @@FETCH_STATUS = 0
    BEGIN
		UPDATE [dbo].[promocion_venta]
		   SET [aplicadas] = @aplicadas
		 WHERE id_promocion_venta = @idPromocionVenta
		FETCH NEXT FROM cPV
		INTO @idPromocionVenta, @aplicadas
    END
    CLOSE cPV
    DEALLOCATE cPV
END