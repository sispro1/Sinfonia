GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Marco Gonzalez
-- Create date:		2019-09-04
-- Description:		Si no hay registro, insertar datos por default
-- =============================================
ALTER PROCEDURE [dbo].[spConsultarConfiguracionSeguridad]
    @idSucursal INT
AS
BEGIN
    DECLARE @count as INT

    SELECT @count = count(*) FROM configuracion_seguridad WHERE id_sucursal = @idSucursal

    IF @count = 0
    BEGIN
        INSERT INTO [dbo].[configuracion_seguridad]
           ([id_sucursal]
           ,[monitoreo_activo]
           ,[forzar_modulos]
           ,[formato_monitoreo]
           ,[max_dias_almacenados]
           ,[ultima_modificacion]
           ,[modificado_por])
     VALUES
           (@idSucursal
           ,0
           ,0
           ,'Foto'
           ,30
           ,GETDATE()
           ,1)
    END

    SELECT 
        *
    FROM
        configuracion_seguridad
    WHERE
        id_sucursal = @idSucursal
END