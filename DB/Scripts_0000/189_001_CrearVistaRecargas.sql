
/****** Object:  View [dbo].[VtReporteRecargas]    Script Date: 29/01/2019 02:59:58 p.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE VIEW [dbo].[VtReporteRecargas]
AS
	Select	
		r.id_recarga as id_suc,
		clave_sucursal,
		r.fecha as fecha_date,
		convert(NVARCHAR, r.fecha, 103) as fecha,
		convert(NVARCHAR, r.fecha, 108) as hora,
		ISNULL(folio_ticket,'--') as Documento,
		ISNULL(autorizacion,'--') as autorizacion,
		telefono,
		monto,
		ISNULL(id_estatus,0) as id_estatus,
		ISNULL(descripcion_estatus,'--') as estatus,
		r.id_caja,
		no_caja
From	recarga r 
		LEFT JOIN sucursal s ON r.id_sucursal =  s.id_sucursal
		LEFT JOIN caja c ON c.id_caja = r.id_caja


GO


