/****** Object:  StoredProcedure [dbo].[spConsultaFacturasPendientesPorFecha]    Script Date: 08/02/2019 08:44:09 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[spConsultaFacturasPendientesPorFecha]
	@fechaIni as Datetime,
	@fechaFin as Datetime

AS
BEGIN
	select 
		ISNUll(f.id_facturacion,0) as id_facturacion,
		ISNUll(f.id_consolidacion,0) as id_consolidacion,
		f.fecha_generado,
		(case when (f.id_consolidacion is not null) 
			then  (select folio from consolidacion where id_consolidacion = f.id_consolidacion) 
			when (f.id_consolidacion is  null)
			 then  (stuff ((select ',' + folio from movimiento_almacen where id_facturacion = f.id_facturacion FOR XML PATH('')),1,1,''))
			end)as venta,
		f.subtotal,
		f.iva+f.ieps as impuesto,
		f.descuento,
		f.total,
		ISNULL(f.error,'')as error
	from facturacion f where folio_fiscal is null
	and fecha_generado >= @fechaIni and  fecha_generado <= @fechaFin
	order by fecha_generado DESC
END