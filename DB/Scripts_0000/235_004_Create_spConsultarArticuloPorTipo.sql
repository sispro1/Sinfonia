-- =============================================
-- Author:		Carolina Franco
-- Create date:	2019-04-25
-- Description:	Se consulta por columna tipo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarArticuloPorTipo]
	@clave as nvarchar(20)
AS
BEGIN
	SELECT 
		a.*,
		ivaV.tasa AS tasaIVAVenta,
		ivaC.tasa AS tasaIVACompra,
		iepsV.tasa AS tasaIEPSVenta,
		iepsC.tasa AS tasaIEPSCompra,
		uV.pesable AS uVPesable,
		uC.pesable	AS	uCPesable,
		aa.id_familia,
		f.clave AS clave_familia,
		aa.clave AS clave_agrupador,
		ln.clave AS clave_linea_negocio
	FROM 
		articulo a
		LEFT JOIN impuesto ivaV ON a.id_iva_venta = ivaV.id_impuesto
		LEFT JOIN impuesto ivaC ON a.id_iva_compra = ivaC.id_impuesto
		LEFT JOIN impuesto iepsV ON a.id_ieps_venta = iepsV.id_impuesto
		LEFT JOIN impuesto iepsC ON a.id_ieps_compra = iepsC.id_impuesto
		LEFT JOIN unidad_medida uV ON a.id_unidad_venta = uV.id_unidad_medida
		LEFT JOIN unidad_medida uC ON a.id_unidad_compra = uC.id_unidad_medida
		LEFT JOIN agrupador_articulo aa ON a.id_agrupador_articulo = aa.id_agrupador_articulo
		LEFT JOIN familia f ON aa.id_familia = f.id_familia
		LEFT JOIN linea_negocio ln ON a.id_linea_negocio = ln.id_linea_negocio
	WHERE 
		a.tipo = @clave
END



