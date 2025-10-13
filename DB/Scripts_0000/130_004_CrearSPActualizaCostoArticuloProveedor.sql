GO

/****** Object:  StoredProcedure [dbo].[spGuardaCategoria]    Script Date: 03/09/2018 12:53:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-09-03
-- Description:	Actualiza costo en tabla articulo_proveedor
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaCostoArticuloProveedor]
	@listaArticulos AS ArticuloProveedorCostoType READONLY
AS
BEGIN
	DECLARE @idArticulo		AS	INT;
	DECLARE @idProveedor	AS	INT;
	DECLARE @costo			AS	DECIMAL(18,2);

	DECLARE cursorArticulos CURSOR FOR
	SELECT * FROM @listaArticulos

	OPEN cursorArticulos
	FETCH NEXT FROM cursorArticulos
	INTO @idArticulo, @idProveedor, @costo

	WHILE @@FETCH_STATUS = 0
	BEGIN
		
		UPDATE 
			articulo_proveedor
		SET 
			costo = @costo
		WHERE
			id_articulo = @idArticulo AND
			id_proveedor = @idProveedor

		FETCH NEXT FROM cursorArticulos
		INTO @idArticulo, @idProveedor, @costo
	END
	CLOSE cursorArticulos
	DEALLOCATE cursorArticulos

	SELECT 'OK'
END
GO


