/****** Object:  StoredProcedure [dbo].[spConsultaFacturasPendientes]    Script Date: 01/03/2019 12:58:03 a.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[spConsultaFacturasPendientes]
AS
BEGIN
    select
        ISNUll(f.id_facturacion,0) as id_facturacion,
        ISNUll(f.id_consolidacion,0) as id_consolidacion,
        f.fecha_generado,
        ISNULL((case when (f.id_consolidacion is not null)
            then  (select folio from consolidacion where id_consolidacion = f.id_consolidacion)
            when (f.id_consolidacion is  null)
            then  (stuff ((select ',' + folio from movimiento_almacen where id_facturacion = f.id_facturacion FOR XML PATH('')),1,1,''))
            end),0)as venta,
        f.subtotal,
        f.iva+f.ieps as impuesto,
        f.descuento,
        f.total,
        ISNULL(f.error,'')as error,
		f.id_cliente,
    	ISNULL(nombre,'') as nombre
    from facturacion f LEFT JOIN 
	cliente c On c.id_cliente = f.id_cliente
	where folio_fiscal IS NULL
    order by fecha_generado DESC
END