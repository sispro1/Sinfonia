SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 21.junio.2018
-- Description:	Guardar movimiento almacén
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarMovimientoAlmacen]
	@idMovimientoAlmacenTipo AS INT,
    @idSucursal AS INT,
    @idAlmacen AS INT,
    @idCaja AS INT,
    @folio AS NVARCHAR(10),
    @observaciones AS NVARCHAR(100),
    @subtotal AS DECIMAL(18,2),
    @descuento AS DECIMAL(18,2),
    @totalNeto AS DECIMAL(18,2),
    @idUsuarioLogueado AS INT,
    @idUsuarioAutorizo AS INT,
    --@idFacturacion AS INT,
    @idReferencia AS INT,
    @referencia AS NVARCHAR(10),
    @codigoAutorizacion AS NVARCHAR(10),
    @folioFiscal AS NVARCHAR(50),
    @idSucursalOrigen AS INT,
    @idSucursalDestino AS INT,
    @idAlmacenOrigen AS INT,
    @idProveedor AS INT,
    @idCliente AS INT
    --@idConsolidacion AS INT
AS
BEGIN
	IF @idSucursal = 0
		SET @idSucursal = NULL
	IF @idSucursalOrigen = 0
		SET @idSucursalOrigen = NULL
	IF @idSucursalDestino = 0
		SET @idSucursalDestino = NULL
	IF @idAlmacenOrigen = 0
		SET @idAlmacenOrigen = NULL
	IF @idProveedor = 0
		SET @idProveedor = NULL
	IF @idCliente = 0
		SET @idCliente = NULL
	INSERT INTO [pv_sinfonia].[dbo].[movimiento_almacen]
			   ([id_movimiento_almacen_tipo]
			   ,[id_sucursal]
			   ,[id_almacen]
			   ,[id_caja]
			   ,[folio]
			   ,[observaciones]
			   ,[subtotal]
			   ,[descuento]
			   ,[total_neto]
			   ,[fecha_registro]
			   ,[id_usuario_logueado]
			   ,[id_usuario_autorizo]
			   --,[id_facturacion]
			   ,[id_referencia]
			   ,[referencia]
			   ,[codigo_autorizacion]
			   ,[folio_fiscal]
			   ,[id_sucursal_origen]
			   ,[id_sucursal_destino]
			   ,[id_almacen_origen]
			   ,[id_proveedor]
			   ,[id_cliente])
			   --,[id_consolidacion])
		 VALUES
			   (@idMovimientoAlmacenTipo
			   ,@idSucursal
			   ,@idAlmacen
			   ,@idCaja
			   ,@folio
			   ,@observaciones
			   ,@subtotal
			   ,@descuento
			   ,@totalNeto
			   ,GETDATE()
			   ,@idUsuarioLogueado
			   ,@idUsuarioAutorizo
			   --,@idFacturacion
			   ,@idReferencia
			   ,@referencia
			   ,@codigoAutorizacion
			   ,@folioFiscal
			   ,@idSucursalOrigen
			   ,@idSucursalDestino
			   ,@idAlmacenOrigen
			   ,@idProveedor
			   ,@idCliente)
			   --,@idConsolidacion)
			   
		SELECT id_movimiento_almacen FROM movimiento_almacen WHERE folio = @folio
END