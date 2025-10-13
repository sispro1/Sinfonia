SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 12.julio.2018
-- Description:	Actualizar fecha ultima compra
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarFechaUltimaCompra]
	@dtIDsArticulos ListaIDs READONLY
AS
BEGIN
	DECLARE @idArticulo AS INT
	DECLARE cArt CURSOR
		FOR SELECT id FROM @dtIDsArticulos
	OPEN cArt
	WHILE @@FETCH_STATUS = 0
    BEGIN
		UPDATE articulo SET fecha_ultima_compra = GETDATE()
		WHERE id_articulo = @idArticulo

		FETCH NEXT FROM cArt
		INTO @idArticulo
    END
    CLOSE cArt
    DEALLOCATE cArt
	SELECT CAST(1 AS BIT) AS 'ok'
END