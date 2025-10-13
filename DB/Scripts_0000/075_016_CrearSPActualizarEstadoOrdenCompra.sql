SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 06.julio.2018
-- Description:	Actualizar estado
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarEstadoOrdenCompra]
	@tablaIDs ListaIDs READONLY
AS
BEGIN
	DECLARE @idOrdenCompra AS INT
	DECLARE cOC CURSOR
		FOR SELECT [id] FROM @tablaIDs
	OPEN cOC
	FETCH NEXT FROM cOC INTO @idOrdenCompra
	WHILE @@FETCH_STATUS = 0
    BEGIN
		DECLARE @ingresado AS BIT
		DECLARE @banderaIngresado AS BIT
		SET @banderaIngresado = 1
		DECLARE cursorOCD CURSOR
		FOR SELECT [ingresado] FROM [orden_compra_detalle] WHERE [id_orden_compra] = @idOrdenCompra
		OPEN cursorOCD
		FETCH NEXT FROM cursorOCD INTO @ingresado
		WHILE @@FETCH_STATUS = 0
		BEGIN
			IF @ingresado = 0
				SET @banderaIngresado = 0
			FETCH NEXT FROM cursorOCD INTO @ingresado
		END
		CLOSE cursorOCD
		DEALLOCATE cursorOCD
		IF @banderaIngresado = 1
			UPDATE [orden_compra]
			SET [estado] = 'CERRADA'
			WHERE [id_orden_compra] = @idOrdenCompra
		ELSE
			UPDATE [orden_compra]
			SET [estado] = 'INCOMPLETA'
			WHERE [id_orden_compra] = @idOrdenCompra
    END
    CLOSE cOC
    DEALLOCATE cOC
	SELECT CAST(1 AS BIT) AS 'ok'
END