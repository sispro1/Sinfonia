/****** Object:  View [dbo].[VR]    Script Date: 06/04/2019 05:35:51 p.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[VtReporteExistencias]
AS
select
    a.clave as articulo,
    al.clave as almacen,
    ae.existencia_actual as actual,
    ae.existencia_venta as venta,
    ae.existencia_apartado as apartado,
    p.id_proveedor as id_proveedor,
    p.clave as proveedor,
    al.id_sucursal as id_sucursal
from
    articulo_existencia as ae join articulo as a on ae.id_articulo = a.id_articulo
    join almacen as al on ae.id_almacen = al.id_almacen
    join articulo_proveedor as ap on ae.id_articulo = ap.id_articulo
    join proveedor as p on ap.id_proveedor = p.id_proveedor
GO