
/****** Object:  View [dbo].[VtReporteExistencias]    Script Date: 18/05/2019 04:17:36 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER VIEW [dbo].[VtReporteExistencias]
AS
select
	distinct(a.clave + al.clave) as unico,
    a.clave as articulo,
	a.desc_super as descripcion,
    al.clave as almacen,
    ae.existencia_actual as actual,
    ae.existencia_venta as venta,
    ae.existencia_apartado as apartado,
    ISNULL(p.id_proveedor,0) as id_proveedor,
    ISNULL(p.clave,'---') as proveedor,
    al.id_sucursal as id_sucursal,
	s.clave_sucursal
from
    articulo_existencia as ae join articulo as a on ae.id_articulo = a.id_articulo
    left  join almacen as al on ae.id_almacen = al.id_almacen
    left join articulo_proveedor as ap on ae.id_articulo = ap.id_articulo
    left join proveedor as p on ap.id_proveedor = p.id_proveedor 
	left join sucursal as s on s.id_sucursal = al.id_sucursal
	group by 
    a.clave ,
	a.desc_super,
    al.clave,
    ae.existencia_actual,
    ae.existencia_venta ,
    ae.existencia_apartado,
    p.id_proveedor ,
    p.clave,
    al.id_sucursal,
	s.clave_sucursal

GO


