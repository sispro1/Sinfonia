
/****** Object:  View [dbo].[VtReporteListaPrecios]    Script Date: 14/04/2019 03:50:39 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--Carlos Negrete
ALTER VIEW [dbo].[VtReporteListaPrecios]
AS
	SELECT	 a.id_articulo,
			a.clave, 
			codigo_barras1,
			desc_super,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=1) + (select tasa from impuesto where id_impuesto = id_iva_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=1)/100+ (select tasa from impuesto where id_impuesto = id_ieps_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=1)/100 ,0) as precio1,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=2)+ (select tasa from impuesto where id_impuesto = id_iva_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=2)/100+ (select tasa from impuesto where id_impuesto = id_ieps_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=2)/100,0) as precio2,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=3)+ (select tasa from impuesto where id_impuesto = id_iva_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=3)/100+ (select tasa from impuesto where id_impuesto = id_ieps_venta )*(Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=3)/100,0) as precio3,
			(select MAX(fecha_modificacion) from articulo_precio where id_articulo= a.id_articulo) as fecha_ultima_modificacion,
			id_linea_negocio,
			ap.id_proveedor,
			agrp.id_familia,
			ae.id_articulo_existencia,
			a.relacion_compra,
			a.relacion_venta,
			(select id_sucursal from almacen al LEFT JOIN articulo_existencia aex ON al.id_almacen =aex.id_almacen where ae.id_articulo_existencia= aex.id_articulo_existencia)as id_sucursal
			,fecha_modificacion
	from	articulo  a LEFT JOIN 
			articulo_proveedor ap ON ap.id_articulo=a.id_articulo LEFT JOIN
			agrupador_articulo agrp ON agrp.id_agrupador_articulo= a.id_agrupador_articulo LEFT JOIN
			articulo_existencia ae ON ae.id_articulo=a.id_articulo 
			LEFT JOIN
			articulo_precio artp ON artp.id_articulo =a.id_articulo
	where a.id_articulo= a.id_articulo
GO


