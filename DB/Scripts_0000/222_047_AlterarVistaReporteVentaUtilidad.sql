
/****** Object:  View [dbo].[VtReporteVentaUtilidad]    Script Date: 18/05/2019 11:51:22 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Abril 2019
-- Description:	SP
-- =============================================

ALTER VIEW [dbo].[VtReporteVentaUtilidad]
AS
	select	 
		ma.id_sucursal,
		s.clave_sucursal,
		al.clave as clave_almacen,
		mad.id_articulo, 
		a.id_agrupador_articulo,
		a.id_subcategoria,
		a.id_linea_negocio,
		a.desc_super,
		a.clave as clave_articulo,
		agp.clave as agrupador_clave,
		ma.fecha_registro,
		mad.cantidad,
		mad.cantidad / a.relacion_venta as cantidad_uc,
		dbo.fnObtenerCostoAFecha(mad.id_articulo, ma.fecha_registro, 0) as costo_ultimo,
		mad.cantidad * dbo.fnObtenerCostoAFecha(mad.id_articulo, ma.fecha_registro, 0) as costo,
		mad.subtotal as total_venta,
		1.00 as utilidad_brutal, --mad.subtotal - (mad.cantidad * dbo.fnObtenerCostoAFecha(mad.id_articulo, ma.fecha_registro, 0)) as utilidad_bruta,
		0 as utilidad_porcentaje,
		mad.cantidad * dbo.fnObtenerCostoAFecha(mad.id_articulo, ma.fecha_registro, 1) as costo_neto,
		mad.importe as total_venta_neta,
		mad.ieps as Ieps,
		mad.iva as Iva,
		ma.id_almacen,
		ln.descripcion as linea
	from	
		movimiento_almacen as ma LEFT JOIN movimiento_almacen_detalle as mad ON ma.id_movimiento_almacen = mad.id_movimiento_almacen
		LEFT JOIN articulo as a ON mad.id_articulo = a.id_articulo 
		LEFT JOIN agrupador_articulo as agp ON a.id_agrupador_articulo = agp.id_agrupador_articulo 
		LEFT JOIN sucursal s ON ma.id_sucursal = s.id_sucursal 
		LEFT JOIN almacen as al ON mad.id_almacen = al.id_almacen
		LEFT JOIN linea_negocio as ln ON ln.id_linea_negocio = a.id_linea_negocio
	where 
		ma.id_movimiento_almacen_tipo = 12

GO


