
/****** Object:  View [dbo].[VtReporteRecargas]    Script Date: 18/05/2019 02:07:17 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER VIEW [dbo].[VtReporteRecargas]
AS
	Select	
		r.id_sucursal as id_suc,
		clave_sucursal,
		r.fecha as fecha_date,
		convert(NVARCHAR, r.fecha, 103) as fecha,
		convert(NVARCHAR, r.fecha, 108) as hora,
		(case id_estatus WHEN 1 THEN 'SI' else 'NO' END) as aplicada,
		ISNULL(folio_ticket,'--') as Documento,
		(case id_estatus WHEN 1 THEN autorizacion else '--' END) as autorizacion,
		telefono,
		monto,
		ISNULL(id_estatus,4) as id_estatus,
		ISNULL(re.descripcion,'--') as estatus,
		r.id_caja,
		no_caja,
		a.clave as articulo
From	recarga r 
		LEFT JOIN sucursal s ON r.id_sucursal =  s.id_sucursal
		LEFT JOIN caja c ON c.id_caja = r.id_caja
		LEFT JOIN recarga_estatus re ON re.id_recarga_estatus =r.id_estatus
		LEFT JOIN movimiento_almacen_detalle mad ON mad.id_movimiento_almacen = r.id_movimiento_almacen
		LEFT JOIN articulo a ON a.id_articulo = mad.id_articulo

GO


