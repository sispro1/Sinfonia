/****** Object:  StoredProcedure [dbo].[spConsultaFacturasPendientes]    Script Date: 09/03/2019 02:02:31 p.m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[spConsultaFacturasPendientes]
AS
BEGIN
    select
        ISNUll(f.id_facturacion,0) as id_facturacion,
        ISNUll(con.id_consolidacion,0) as id_consolidacion,
        f.fecha_generado,
        ISNULL((case when (con.id_consolidacion is not null)
            then  (select folio from consolidacion where id_consolidacion = con.id_consolidacion)
            when (con.id_consolidacion is  null)
            then  (stuff ((select ',' + folio from movimiento_almacen where id_facturacion = f.id_facturacion FOR XML PATH('')),1,1,''))
            end),0)as venta,
        f.subtotal,
        f.iva+f.ieps as impuesto,
        f.descuento,
        f.total,
        ISNULL(f.error,'')as error,
		f.id_cliente,
		ISNULL(nombre,'') as nombre,	
		uc.clave_sat as uso_cfdi,
		uc.id_uso_cfdi
    from facturacion f 
	LEFT JOIN consolidacion con ON con.id_facturacion = f.id_facturacion
	LEFT JOIN cliente c On c.id_cliente = f.id_cliente
	inner join uso_cfdi uc on uc.id_uso_cfdi = f.id_uso_cfdi where folio_fiscal is null
    order by f.fecha_generado DESC
END