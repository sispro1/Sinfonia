GO

/****** Object:  StoredProcedure [dbo].[spConsultaArticuloProveedorPorArticulo]    Script Date: 20/08/2018 14:27:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-06-21
-- Description:	Crea spConsultaDetalleCotizacion
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaDetalleCotizacion]
	@idCotizacion	AS	INT
AS
BEGIN
	SELECT
		cd.id_cotizacion_detalle,
		cd.id_cotizacion,
		cd.id_articulo,
		cd.consecutivo,
		cd.cantidad,
		cd.id_unidad_medida,
		cd.id_almacen,
		a.clave,
		a.desc_super,
		a.desc_mayoreo,
		um.descripcion AS descripcion_unidad,
		a.id_agrupador_articulo,
		iva.tasa AS tasaIVA,
		ieps.tasa AS tasaIEPS,
		f.clave AS clave_familia,
		aa.clave AS clave_agrupador,
		ln.clave AS clave_linea_negocio,
		CONVERT(BIT,um.pesable) AS pesable,
		a.relacion_venta
	FROM 
		cotizacion_detalle cd
		LEFT JOIN articulo a ON cd.id_articulo = a.id_articulo
		LEFT JOIN unidad_medida um ON cd.id_unidad_medida = um.id_unidad_medida
		LEFT JOIN impuesto iva ON a.id_iva_venta = iva.id_impuesto
		LEFT JOIN impuesto ieps ON a.id_ieps_venta = ieps.id_impuesto
		LEFT JOIN agrupador_articulo aa ON a.id_agrupador_articulo = aa.id_agrupador_articulo
		LEFT JOIN familia f ON aa.id_familia = f.id_familia
		LEFT JOIN linea_negocio ln ON a.id_linea_negocio = ln.id_linea_negocio
	WHERE 
		cd.id_cotizacion = @idCotizacion
END
GO


