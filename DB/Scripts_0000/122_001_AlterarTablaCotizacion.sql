-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-25
-- Description: Agrega columna cotizacion_apartada a tabla cotizacion
-- =============================================
ALTER TABLE cotizacion
        ADD cotizacion_apartada Bit NULL
 CONSTRAINT valor_por_default_cotizacion_apartada
    DEFAULT (1)
WITH VALUES