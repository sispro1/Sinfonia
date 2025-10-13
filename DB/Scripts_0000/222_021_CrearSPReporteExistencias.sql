/****** Object:  StoredProcedure [dbo].[spConsultaReporteExistencias]    Script Date: 06/04/2019 05:39:36 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:        Carolina Franco
-- Create date: 2091-04-06
-- Description:    SP
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaReporteExistencias]
    @idSucursal as int,
    @articulo_inicio as nvarchar(10),
    @articulo_fin as nvarchar(10),
    @idProveedor as int
AS
BEGIN
    IF(@idSucursal = 0)
    BEGIN
        IF (@idProveedor = 0)
        BEGIN
            select
                *
            from
                VtReporteExistencias
            where
                articulo >= @articulo_inicio and articulo <= @articulo_fin
        END
        ELSE
        BEGIN
            select
                *
            from
                VtReporteExistencias
            where
                articulo >= @articulo_inicio and articulo <= @articulo_fin
                and id_proveedor = @idProveedor
        END
    END
    ELSE
    BEGIN
        IF (@idProveedor = 0)
        BEGIN
            select
                *
            from
                VtReporteExistencias
            where
                articulo >= @articulo_inicio and articulo <= @articulo_fin
                and id_sucursal = @idSucursal
        END
        ELSE
        BEGIN
            select
                *
            from
                VtReporteExistencias
            where
                articulo >= @articulo_inicio and articulo <= @articulo_fin
                and id_sucursal = @idSucursal
                and id_proveedor = @idProveedor
        END
    END
END