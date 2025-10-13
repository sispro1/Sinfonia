-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Jun18
-- Description:	Insercion de catálogo movimiento_almacen_tipo
-- =============================================
SET IDENTITY_INSERT [dbo].[movimiento_almacen_tipo] ON 

INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (1, 'COMPRA', 'C', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (2, 'TRANS SUCURSAL (ENT)', 'K', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (3, 'TRANS SUCURSAL (SAL)', 'L', 0, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (4, 'TRANS ALMACEN (ENT)', 'E', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (5, 'TRANS ALMACEN (SAL)', 'S', 0, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (6, 'TRANS ALMACEN A', 'A', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (7, 'DEVOLUCION CLIENTE', 'D', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (8, 'AJUSTE INVENTARIO (ENT)', 'J', 1, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (9, 'AJUSTE INVENTARIO (SAL)', 'H', 0, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (10, 'DEVOLUCION PROVEEDOR', 'P', 0, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (11, 'CONSUMO INTERNO', 'I', 0, GETDATE(), 1)
INSERT INTO [dbo].[movimiento_almacen_tipo] ([id_movimiento_almacen_tipo],[nombre],[clave],[es_entrada],[fecha_alta],[activo]) VALUES (12, 'VENTA', 'V', 0, GETDATE(), 1)

SET IDENTITY_INSERT [dbo].[movimiento_almacen_tipo] OFF



