SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 06.julio.2018
-- Description:	Actualizar estado e idTransferenciaEntrada
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarEstadoPretransferencia]
	@idMovimiento AS INT,
	@tablaIDs ListaIDs READONLY
AS
BEGIN
	DECLARE @idPretransferencia AS INT
	DECLARE cPret CURSOR
		FOR SELECT [id] FROM @tablaIDs
	OPEN cPret
	FETCH NEXT FROM cPret INTO @idPretransferencia
	WHILE @@FETCH_STATUS = 0
    BEGIN
        UPDATE [pretransferencia]
        SET [estado] = 'CERRADA',
        	[id_transferencia_entrada] = @idMovimiento
    	WHERE [id_pretransferencia] = @idPretransferencia
        FETCH NEXT FROM cPret INTO @idPretransferencia
    END
    CLOSE cPret
    DEALLOCATE cPret
	SELECT CAST(1 AS BIT) AS 'ok'
END