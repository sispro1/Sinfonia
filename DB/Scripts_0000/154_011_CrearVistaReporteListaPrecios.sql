--Carlos Negrete
CREATE VIEW [dbo].[VtReporteListaPrecios]
AS
	SELECT	a.id_articulo,
			a.clave, 
			codigo_barras1,
			desc_super,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=1),0) as precio1,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=2),0) as precio2,
			ISNULL((Select precio_venta from articulo_precio where id_articulo= a.id_articulo and no_orden=3),0) as precio3,
			MAX(apre.fecha_modificacion) as fecha_ultima_modificacion,
			id_linea_negocio,
			ap.id_proveedor,
			agrp.id_familia,
			ae.id_articulo_existencia,
			a.relacion_compra,
			a.relacion_venta
	from	articulo  a LEFT JOIN 
			articulo_proveedor ap ON ap.id_articulo=a.id_articulo LEFT JOIN
			agrupador_articulo agrp ON agrp.id_agrupador_articulo= a.id_agrupador_articulo LEFT JOIN
			articulo_existencia ae ON ae.id_articulo=a.id_articulo LEFT JOIN 
			articulo_precio apre ON apre.id_articulo = a.id_articulo
	where a.id_articulo= a.id_articulo
	group by a.id_articulo, a.clave, a.codigo_barras1, a.desc_super, a.id_linea_negocio, ap.id_proveedor, agrp.id_familia, ae.id_articulo_existencia, a.relacion_compra, a.relacion_venta



GO


