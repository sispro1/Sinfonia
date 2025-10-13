-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-18
-- Description:	Llenado tabla reglas_movimiento_almacen
-- =============================================
GO
--COMPRAS
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (1
           ,1
           ,0
           ,1
           ,0
           ,1
           ,1
           ,1
          ,GETDATE());

--TRANSFERENCIA SUCURSAL ENTRADA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (2
           ,1
           ,0
           ,1
           ,0
           ,1
           ,1
           ,1
           ,GETDATE());

--TRANSFERENCIA SUCURSAL SALIDA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (3
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,-1
           ,GETDATE());

--TRANSFERENCIA ALMACEN ENTRADA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (4
           ,1
           ,0
           ,1
           ,0
           ,1
           ,1
           ,1
           ,GETDATE());

--TRANSFERENCIA ALMACEN SALIDA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (5
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,-1
           ,GETDATE());

--TRANSFERENCIA A
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (6
           ,1
           ,0
           ,1
           ,0
           ,0
           ,0
           ,1
           ,GETDATE());

--DEVOLUCION CLIENTE
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (7
           ,1
           ,0
           ,1
           ,0
           ,0
           ,0
           ,1
           ,GETDATE());

--AJUSTE INVENTARIO ENTRADA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (8
           ,1
           ,0
           ,1
           ,0
           ,0
           ,0
           ,1
           ,GETDATE());

--AJUSTE INVENTARIO SALIDA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (9
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,1
           ,GETDATE());

--DEVOLUCION DE PROVEEDOR
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (10
           ,-1
           ,1
           ,-1
           ,1
           ,0
           ,1
           ,-1
           ,GETDATE());

--CONSUMO INTERO
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (11
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,-1
           ,GETDATE());

--VENTA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (12
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,-1
           ,GETDATE());

--MERMA
INSERT INTO [dbo].[reglas_movimiento_almacen]
           ([id_movimiento_almacen_tipo]
           ,[entrada_articulo]
           ,[salida_articulo]
           ,[entrada_articulo_existencia]
           ,[salida_articulo_existencia]
           ,[afecta_costo_ultimo]
           ,[afecta_costo_promedio]
           ,[factor]
           ,[fecha_registro])
     VALUES
           (13
           ,0
           ,1
           ,0
           ,1
           ,0
           ,0
           ,-1
           ,GETDATE());

GO


