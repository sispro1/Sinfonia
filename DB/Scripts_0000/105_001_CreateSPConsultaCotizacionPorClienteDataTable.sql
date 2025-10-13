/****** Object:  StoredProcedure [dbo].[spConsultaCotizacionPorClienteDataTable]    Script Date: 03/08/2018 11:03:37 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-08-03
-- Description:	Consulta de Cotizacion por Cliente o RFC
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCotizacionPorClienteDataTable]
	@comodin AS	nvarchar(36),
	@idSucursal AS int
AS
BEGIN
	SELECT 
		cot.id_cotizacion,
		c.nombre,
		cot.fecha_registro,
		count(cd.id_cotizacion_detalle) total_articulos
	FROM cotizacion cot 
	INNER JOIN cliente c ON c.id_cliente = cot.id_cliente
	INNER JOIN cotizacion_detalle cd ON cd.id_cotizacion = cot.id_cotizacion
	INNER JOIN datos_facturacion df ON df.id_datos_facturacion = c.id_datos_facturacion
	WHERE (c.nombre like @comodin OR df.rfc like @comodin) 
	AND DATEADD( month,-2,getDate()) <= cot.fecha_registro
	AND cot.id_sucursal = @idSucursal
	GROUP BY c.id_cliente,c.nombre,cot.fecha_registro,cot.id_cotizacion;
END
GO


