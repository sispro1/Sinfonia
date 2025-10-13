
/****** Object:  StoredProcedure [dbo].[spConsultaDatosArticuloFacturacion]    Script Date: 28/11/2018 09:19:36 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-11-26
-- Description:	Consulta datos de articulos para facturacion
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaDatosArticuloFacturacion]
	@folios as varchar(8000)
AS
BEGIN
	select
		mad.cantidad, 
		um.descripcion as unidad_medida, 
		a.desc_super, 
		mad.costo_unitario, 
		case when mad.importe = 0 then 1 else mad.importe end as importe, 
		a.clave as identificador, 
		a.clave_sat as clave_articulo, 
		um.clave_sat as clave_unidad, 
		case when mad.importe = 0 then 1 else mad.descuento end as descuento, 
		mad.importe - mad.descuento as base_impuesto, 
		imp.clave_sat as clave_IVA, 
		imp.tasa/100 as tasa_IVA, 
		imp2.clave_sat as clave_IEPS, 
		imp2.tasa/100 as tasa_IEPS 
	from movimiento_almacen_detalle mad 
	inner join movimiento_almacen ma on ma.id_movimiento_almacen = mad.id_movimiento_almacen 
	inner join articulo a on a.id_articulo = mad.id_articulo
	inner join unidad_medida um on um.id_unidad_medida = mad.id_unidad_medida
	left join impuesto imp on imp.id_impuesto = a.id_iva_venta
	left join impuesto imp2 on imp.id_impuesto = a.id_ieps_venta

	where ma.folio in (select Value from funcListToTableString(@folios,',')) and ma.id_movimiento_almacen_tipo = 12 and id_facturacion is null and id_consolidacion is null;
END


