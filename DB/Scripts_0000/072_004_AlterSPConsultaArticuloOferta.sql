/****** Object:  StoredProcedure [dbo].[spConsultaArticuloOferta]    Script Date: 17/06/2018 08:46:29 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-06-14
-- Description:	Se agregaron a la consulta las fechas inicio y fin como datetime
-- =============================================

-- =============================================
-- Mofidificacion: Carolina Franco
-- Create date: 2018-06-17
-- Description:	Se agregó cantidad max y min
-- =============================================

ALTER PROCEDURE [dbo].[spConsultaArticuloOferta]
    @idArticulo as int
AS
BEGIN
    update articulo_oferta set activo = 0
    where fecha_termino<GETDATE() and id_articulo= @idArticulo

    update articulo_oferta set activo = 1
    where fecha_inicio<GETDATE() and fecha_termino>GETDATE() and id_articulo= @idArticulo

    SELECT    
			id_articulo_oferta ,
            id_articulo,
            no_orden as 'No',
            margen_utilidad as '% MU',
            precio_venta as PVenta,
            Convert(decimal(18,2), cantidad_min) as 'Cant Min',
			Convert(decimal(18,2), cantidad_max) as 'Cant Max',
            utilidad as 'Utilidad',
            convert(varchar,fecha_inicio,105)+' '+convert(varchar, fecha_inicio , 108) as 'Fecha Inicial',
            convert(varchar,fecha_termino,105)+' '+convert(varchar, fecha_termino , 108)as 'Fecha Final',
            ISNULL(fecha_modificacion,0) AS fecha_modificacion,
            ISNULL(fecha_alta,0) AS fecha_alta,
            activo,
			ISNULL(fecha_inicio,0) AS fecha_inicio,
			ISNULL(fecha_termino,0) AS fecha_termino
    FROM articulo_oferta
    WHERE id_articulo = @idArticulo
END