SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 06.julio.2018
-- Description:	Actualizar ingresao e idCompra
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarIngresadoOCD]
	@idMovimiento AS INT,
	@tablaIDs ListaIDs READONLY
AS
BEGIN
	DECLARE @idOrdenCompraDetalle AS INT
    DECLARE @idArt AS INT
    DECLARE cOCD CURSOR
        FOR SELECT [id] FROM @tablaIDs
    OPEN cOCD
    FETCH NEXT FROM cOCD INTO @idOrdenCompraDetalle
    WHILE @@FETCH_STATUS = 0
    BEGIN
        UPDATE [orden_compra_detalle]
        SET [ingresado] = 1,
            [id_compra] = @idMovimiento
        WHERE [id_orden_compra_detalle] = @idOrdenCompraDetalle
        
        --ACTUALIZAR articulo.fecha_ultima_compra
        SELECT @idArt = id_articulo FROM [orden_compra_detalle]
        WHERE [id_orden_compra_detalle] = @idOrdenCompraDetalle
        UPDATE articulo SET fecha_ultima_compra = GETDATE()
        WHERE id_articulo = @idArt
        
        FETCH NEXT FROM cOCD INTO @idOrdenCompraDetalle
    END
    CLOSE cOCD
    DEALLOCATE cOCD
    SELECT CAST(1 AS BIT) AS 'ok'
END