
-- =============================================
-- Author:        Carolina Franco
-- Create date:	  15.mayo.2019
-- Description:   Se modifica para art que venden sin existencia
-- =============================================

-- =============================================
-- Author:        Saúl Cruces
-- Create date: 08.mayo.2019
-- Description:    Validar existencias
-- =============================================
ALTER PROCEDURE [dbo].[spValidarExistencias]
    @idAlmacen AS int,
    @tablaArts AS ListaIDsCantidad READONLY
AS
BEGIN
    DECLARE @idArt AS int
    DECLARE @cantidad AS decimal(18,4)
    DECLARE @existenciaActual AS decimal(18,4)
    DECLARE @existenciaVenta AS decimal(18,4)
    DECLARE @artsSinExistencia AS varchar(200)
    DECLARE @claveArt AS nvarchar(10)
    DECLARE @vendeSinExistencia as INT
    SET @artsSinExistencia = ''
    
    DECLARE cArts CURSOR
        FOR SELECT id, cantidad FROM @tablaArts
    
    OPEN cArts
    FETCH NEXT FROM cArts INTO @idArt, @cantidad

    WHILE @@FETCH_STATUS = 0
    BEGIN
        
        SELECT @vendeSinExistencia = vende_sin_existencia FROM articulo_adicionales WHERE id_articulo_adicionales =
        (select id_articulo_adicionales from articulo where id_articulo = @idArt)
        
        IF @vendeSinExistencia = 0
        BEGIN
            SELECT @existenciaActual = ISNULL(existencia_actual, 0), @existenciaVenta = ISNULL(existencia_venta, 0)
            FROM articulo_existencia WHERE id_articulo = @idArt AND id_almacen = @idAlmacen

            IF @cantidad > @existenciaVenta
            BEGIN
                IF @existenciaVenta < 0
                    SET @existenciaVenta = 0
            
                SET @cantidad = @cantidad - @existenciaVenta
                IF @cantidad <= @existenciaActual
                BEGIN
                    UPDATE articulo_existencia
                        SET existencia_actual = existencia_actual - @cantidad,
                            existencia_venta = existencia_venta + @cantidad
                        WHERE id_articulo = @idArt AND id_almacen = @idAlmacen
                END
                ELSE
                BEGIN
                    SELECT @claveArt = clave FROM articulo WHERE id_articulo = @idArt
                    IF @artsSinExistencia = ''
                        SET @artsSinExistencia = @claveArt
                    ELSE
                        SET @artsSinExistencia = CONCAT(@artsSinExistencia, ', ', @claveArt)
                END
            END
        END

        FETCH NEXT FROM cArts INTO @idArt, @cantidad
    END
    CLOSE cArts
    DEALLOCATE cArts

    SELECT @artsSinExistencia as articulos_sin_existencia
END
