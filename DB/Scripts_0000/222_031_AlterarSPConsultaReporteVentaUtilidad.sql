/****** Object:  StoredProcedure [dbo].[spConsultaReporteVentaUtilidad]    Script Date: 13/04/2019 02:38:31 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Carlos Negrete
-- Create date: 14.Mayo.2018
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
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END
ELSE IF (@agrupador=0 and @linea=0 and @almacen=0 and @sucursal!=0)
BEGIN
	select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador=0 and @linea=0 and @almacen!=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador=0 and @linea=0 and @almacen!=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			v.id_linea_negocio= @linea 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_linea_negocio= @linea 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END
ELSE IF (@agrupador=0 and @linea!=0 and @almacen!=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_linea_negocio= @linea 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador=0 and @linea!=0 and @almacen!=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_linea_negocio= @linea and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			v.id_agrupador_articulo = @agrupador 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_agrupador_articulo = @agrupador
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen!=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and
			v.id_agrupador_articulo = @agrupador and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea=0 and @almacen!=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_agrupador_articulo = @agrupador and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			v.id_linea_negocio= @linea and 
			v.id_agrupador_articulo = @agrupador 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_linea_negocio= @linea and 
			v.id_agrupador_articulo = @agrupador 
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen!=0 and @sucursal=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and
			v.id_linea_negocio= @linea and 
			v.id_agrupador_articulo = @agrupador and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
ELSE IF (@agrupador!=0 and @linea!=0 and @almacen!=0 and @sucursal!=0)
BEGIN
select
		count(distinct(v.id_articulo)),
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
		sum	(total_venta)as total_venta,
		sum (utilidad_bruta) as utilidad_bruta,
		(sum(total_venta)/case when sum(costo)=0 THEN 1 else sum(costo)end)-100 as utilidad_porcentaje,
		sum (costo_neto) as costo_neto,
		sum(total_venta_neta) as total_venta_neta,
		sum(Ieps)as ieps,
		sum(Iva) as iva
	from	VtReporteVentaUtilidad v LEFT JOIN 
			articulo a ON v.id_articulo=a.id_articulo
	where	@fechaIni <= fecha_registro  and 
			fecha_registro <= @fechaFin and 
			id_sucursal = @sucursal and 
			v.id_linea_negocio= @linea and 
			v.id_agrupador_articulo = @agrupador and 
			id_almacen = @almacen
	group by	v.id_articulo,	
				v.id_agrupador_articulo,
				v.id_subcategoria,
				v.id_linea_negocio,
				v.desc_super,
				clave_articulo, 
				agrupador_clave,
				clave_sucursal,
				clave_almacen,
				relacion_compra,
				relacion_venta
END 
END