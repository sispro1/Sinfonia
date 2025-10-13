/****** Object:  StoredProcedure [dbo].[spConsultaArticuloPorClaveNombreCodigo]    Script Date: 02/03/2019 01:25:31 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-26
-- Description:	Consulta de Articulo por Clave, Codigo o nombre
-- =============================================
ALTER PROCEDURE [dbo].[spConsultaArticuloPorClaveNombreCodigo]
	@comodin AS	nvarchar(36)
AS
BEGIN
	SELECT DISTINCT
		a.id_articulo ,
		a.clave,
		a.desc_super,
		a.desc_mayoreo,
		a.codigo_barras1 as codigo_barras,
		aa.margen_precio_sugerido,
		a.relacion_compra,
		a.relacion_venta,
		um.descripcion as unidad_compra,
		um2.descripcion as unidad_venta,
		iva.tasa as iva,
		ieps.tasa as ieps
	FROM
		articulo a
	INNER JOIN articulo_adicionales aa ON aa.id_articulo_adicionales = a.id_articulo_adicionales
	INNER JOIN unidad_medida um ON a.id_unidad_compra = um.id_unidad_medida
	INNER JOIN unidad_medida um2 ON a.id_unidad_venta = um2.id_unidad_medida
	INNER JOIN impuesto iva ON a.id_iva_venta = iva.id_impuesto
	INNER JOIN impuesto ieps ON a.id_ieps_venta = ieps.id_impuesto
	LEFT JOIN articulo_equivalente ae ON a.id_articulo = ae.id_articulo
	WHERE		
		(clave like @comodin or codigo_barras1 like @comodin or codigo_barras2 like @comodin or desc_mayoreo like @comodin or desc_super like @comodin or ae.codigo_barras like @comodin) and a.activo = 1
		
END


