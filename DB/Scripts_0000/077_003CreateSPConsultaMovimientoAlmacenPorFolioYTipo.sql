
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 24 junio 2018
-- Description:	Consulta de Movimiento de Almacen por folio y tipo de movimiento
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaMovimientoAlmacenPorFolioYTipo]
	@folio as nvarchar(40),
	@idMovimientoTipo as int
AS
BEGIN
	SELECT [id_movimiento_almacen]
		  ,[id_movimiento_almacen_tipo]
		  ,[id_sucursal]
		  ,[id_almacen]
		  ,[id_caja]
		  ,[folio]
		  ,[movimiento_almacen].[observaciones]
		  ,[subtotal]
		  ,[descuento]
		  ,[total_neto]
		  ,[fecha_registro]
		  ,[id_usuario_logueado]
		  ,[id_usuario_autorizo]
		  ,ISNULL([id_facturacion], 0) AS 'id_facturacion'
		  ,ISNULL([id_referencia], 0) AS 'id_referencia'
		  ,ISNULL([referencia], '') AS 'referencia'
		  ,ISNULL([codigo_autorizacion], '') AS 'codigo_autorizacion'
		  ,ISNULL([folio_fiscal], '') AS 'folio_fiscal'
		  ,ISNULL([id_sucursal_origen], 0) AS 'id_sucursal_origen'
		  ,ISNULL([id_sucursal_destino], 0) AS 'id_sucursal_destino'
		  ,ISNULL([id_almacen_origen], 0) AS 'id_almacen_origen'
		  ,ISNULL([movimiento_almacen].[id_proveedor], 0) AS 'id_proveedor'
		  ,ISNULL([proveedor].[nombre], '') AS 'nombre_proveedor'
		  ,ISNULL([proveedor].[clave], '') AS 'clave_proveedor'
		  ,ISNULL([movimiento_almacen].[id_cliente], 0) AS 'id_cliente'
		  ,ISNULL([cliente].[nombre], '') AS 'nombre_cliente'
		  ,ISNULL([id_consolidacion], 0) AS 'id_consolidacion'
		  ,ISNULL([fecha_cancelado], 0) AS 'fecha_cancelado'
		  ,ISNULL([devuelto], 0) AS 'devuelto'
	  FROM [movimiento_almacen]
	  LEFT OUTER JOIN [proveedor] ON
		[proveedor].[id_proveedor] = [movimiento_almacen].[id_proveedor]
	  LEFT OUTER JOIN [cliente] ON
		[cliente].[id_cliente] = [movimiento_almacen].[id_cliente]
	  WHERE [folio] = @folio AND [id_movimiento_almacen_tipo] = @idMovimientoTipo;
END
GO


