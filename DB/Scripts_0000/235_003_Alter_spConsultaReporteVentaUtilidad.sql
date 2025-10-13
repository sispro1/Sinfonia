
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 14.Mayo.2018
-- Description:	SP
-- =============================================

-- =============================================
-- Author:		Carolina Franco
-- Create date: 21 Abril 2019
-- Description:	SP
-- =============================================

ALTER PROCEDURE [dbo].[spConsultaReporteVentaUtilidad]
	
	@fechaIni as DATETIME,
	@fechaFin as DATETIME,
	@sucursal as int,
	@agrupador as int,
	@linea as int,
	@almacen as int
AS
BEGIN
iF(@agrupador=0 and @linea=0 and @almacen=0 and @sucursal=0)
BEGIN
	select		
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END
ELSE IF (@agrupador=0 and @linea=0 and @almacen=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v 
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador=0 and @linea=0 and @almacen!=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador=0 and @linea=0 and @almacen!=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		fecha_registro between @fechaIni and @fechaFin
		and v.id_linea_negocio= @linea 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_linea_negocio= @linea 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END
ELSE IF (@agrupador=0 and @linea!=0 and @almacen!=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and id_sucursal = @sucursal 
		and v.id_linea_negocio= @linea 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen!=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_linea_negocio= @linea
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from
		VtReporteVentaUtilidad v
	where
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_agrupador_articulo = @agrupador 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen=0 and @sucursal!=0)
BEGIN
select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_agrupador_articulo = @agrupador
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen!=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v 
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_agrupador_articulo = @agrupador
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen!=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_agrupador_articulo = @agrupador
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_linea_negocio= @linea
		and v.id_agrupador_articulo = @agrupador 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	
		VtReporteVentaUtilidad v
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_linea_negocio= @linea
		and v.id_agrupador_articulo = @agrupador 
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen!=0 and @sucursal=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from
		VtReporteVentaUtilidad v
	where
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_linea_negocio= @linea
		and v.id_agrupador_articulo = @agrupador
		and v.id_almacen = @almacen
	group by
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen!=0 and @sucursal!=0)
BEGIN
	select
		--count(distinct(v.id_articulo)),
		v.id_articulo,
		clave_sucursal,
		clave_almacen,
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo,
		agrupador_clave,
		sum (cantidad) as cantidad,
		sum (cantidad_uc) as cantidad_uc, 
		sum (costo)  as costo,
		sum	(total_venta) as total_venta,
		sum	(total_venta) - sum (costo) as utilidad_bruta,
		Case sum(costo) When 0 THEN 0 ELSE (((sum(total_venta) * 1.0) / (sum(costo))) - 1.0) END as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from
		VtReporteVentaUtilidad v 
	where	
		v.fecha_registro between @fechaIni and @fechaFin
		and v.id_sucursal = @sucursal
		and v.id_linea_negocio= @linea 
		and v.id_agrupador_articulo = @agrupador
		and v.id_almacen = @almacen
	group by	
		v.id_articulo,	
		v.id_agrupador_articulo,
		v.id_subcategoria,
		v.id_linea_negocio,
		v.desc_super,
		clave_articulo, 
		agrupador_clave,
		clave_sucursal,
		clave_almacen
END 
END
GO


