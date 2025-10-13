GO

/****** Object:  StoredProcedure [dbo].[spConsultarArticuloPorClave]    Script Date: 25/07/2018 4:53:44 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2018-07-25
-- Description:	Consulta articulo por clave o codigo de barras
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarArticuloPorClaveCodigoBarras]
	@clave as nvarchar(36)
AS
BEGIN
	SELECT 
		a.*,
		ivaV.tasa AS tasaIVAVenta,
		ivaC.tasa AS tasaIVACompra,
		iepsV.tasa AS tasaIEPSVenta,
		iepsC.tasa AS tasaIEPSCompra,
		uV.pesable AS uVPesable,
		uC.pesable	AS	uCPesable
	FROM 
		articulo a
		LEFT JOIN impuesto ivaV ON a.id_iva_venta = ivaV.id_impuesto
		LEFT JOIN impuesto ivaC ON a.id_iva_compra = ivaC.id_impuesto
		LEFT JOIN impuesto iepsV ON a.id_ieps_venta = iepsV.id_impuesto
		LEFT JOIN impuesto iepsC ON a.id_ieps_compra = iepsC.id_impuesto
		LEFT JOIN unidad_medida uV ON a.id_unidad_venta = uV.id_unidad_medida
		LEFT JOIN unidad_medida uC ON a.id_unidad_compra = uC.id_unidad_medida
	WHERE 
		a.clave = @clave OR a.codigo_barras1 = @clave OR a.codigo_barras2 = @clave
END
GO


