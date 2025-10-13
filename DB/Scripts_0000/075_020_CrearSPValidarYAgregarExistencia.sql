SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 11.julio.2018
-- Description:	Si no existe registro, lo agrega
-- =============================================
CREATE PROCEDURE [dbo].[spValidarYAgregarExistencia]
	@idAlmacen AS INT,
	@tablaIDsArtsCant ListaIDsCantidad READONLY
AS
BEGIN
	DECLARE @idArticulo AS INT
	DECLARE @cantidad AS DECIMAL
	DECLARE cAC CURSOR
		FOR SELECT [id], [cantidad] FROM @tablaIDsArtsCant
	OPEN cAC
	FETCH NEXT FROM cAC INTO @idArticulo, @cantidad
	WHILE @@FETCH_STATUS = 0
    BEGIN
		DECLARE @existenciaActual AS DECIMAL
		SELECT @existenciaActual = existencia_actual FROM articulo_existencia
		WHERE id_articulo = @idArticulo AND id_almacen = @idAlmacen
		IF @existenciaActual IS NULL
			INSERT INTO articulo_existencia
				(id_articulo
				,id_almacen
				,total_entradas
				,total_salidas
				,existencia_actual
				,stock_minimo
				,stock_maximo
				,existencia_inicial)
			VALUES
				(@idArticulo
				,@idAlmacen
				,0
				,0
				,0
				,1
				,10000
				,ABS(@cantidad))
		FETCH NEXT FROM cAC INTO @idArticulo, @cantidad	
    END
    CLOSE cAC
    DEALLOCATE cAC
	SELECT CAST(1 AS BIT) AS 'ok'
END