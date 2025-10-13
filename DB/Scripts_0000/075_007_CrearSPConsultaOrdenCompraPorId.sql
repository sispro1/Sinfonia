SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 22.junio.2018
-- Description:	Consultar orden compra por id
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaOrdenCompraPorId]
	@idOrdenCompra as int
AS
BEGIN
	SELECT [fecha_registro]
		  ,ISNULL([folio], '') AS 'folio'
		  ,[observaciones]
		  ,ISNULL([orden_compra].[id_proveedor], 0) AS 'id_proveedor'
		  ,[proveedor].[clave] AS 'clave_proveedor'
		  ,[proveedor].[nombre] AS 'nombre_proveedor'
	  FROM [orden_compra]
	  LEFT OUTER JOIN [proveedor] ON
		  [proveedor].[id_proveedor] = [orden_compra].[id_proveedor]
	  WHERE [id_orden_compra] = @idOrdenCompra
END


