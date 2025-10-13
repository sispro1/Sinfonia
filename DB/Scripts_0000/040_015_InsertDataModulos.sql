-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo modulo
-- =============================================

DELETE FROM modulo DBCC CHECKIDENT ('modulo',RESEED, 0);

SET IDENTITY_INSERT [dbo].[modulo] ON 

-- Catálogos
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (1, N'sucursal', N'Sucursales', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (2, N'almacen', N'Almacenes', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (3, N'marca', N'Marcas', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (4, N'submarca', N'Submarcas', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (5, N'linea_negocio', N'LíneaNegocio', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (6, N'familia', N'Familias', CAST(0x0000A8F3018B21B4 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (7, N'agrupador_articulo', N'AgrupadorArtículo', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (8, N'categoria', N'Categoría', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (9, N'subcategoria', N'Subcategoría', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (10, N'forma_pago', N'FormasDePago', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (11, N'banco', N'Bancos', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (12, N'denominacion', N'Denominaciones', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (13, N'proveedor', N'Proveedores', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (14, N'cliente', N'Clientes', CAST(0x0000A8F3018B21B5 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (15, N'usuario', N'Usuarios', CAST(0x0000A8F3018B21B6 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (16, N'permiso', N'Permisos', CAST(0x0000A8F3018B21B6 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (17, N'caja', N'Cajas', CAST(0x0000A8F3018B21B6 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (18, N'precio_agrupador', N'PreciosAgrupador', CAST(0x0000A8F3018B21B6 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (19, N'impuesto', N'Impuestos', CAST(0x0000A8F3018B21B6 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (20, N'unidad_medida', N'UnidadesMedida', CAST(0x0000A8F3018B21B6 AS DateTime))

-- Artículos
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (21, N'articulo', N'Art-InfoGeneral', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (22, N'articulo_precio', N'Art-Precios', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (23, N'articulo_oferta', N'Art-Ofertas', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (24, N'articulo_proveedor', N'Art-Proveedores', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (25, N'articulo_existencia', N'Art-Existencia', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (26, N'articulo_equivalente', N'Art-Códigos Equivalentes', CAST(0x0000A8F3018B21B7 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (27, N'articulo_adicionales', N'Art-Otras Opciones', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (28, N'articulo_sucursal', N'Art-Sucursales', CAST(0x0000A8F3018B21B8 AS DateTime))

-- Movimientos de Almacén
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (29, N'compras', N'Mov-Compras', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (30, N'trans_suc_ent', N'Mov-TransferenciaSucursal(E)', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (31, N'trans_suc_sal', N'Mov-TransferenciaSucursal(S)', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (32, N'trans_alm', N'Mov-TransferenciaAlmacén', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (33, N'trans_a', N'Mov-TransferenciaA', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (34, N'dev_cliente', N'Mov-DevolucionCliente', CAST(0x0000A8F3018B21B8 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (35, N'ajuste_inv', N'Mov-AjusteInventario(E/S)', CAST(0x0000A8F3018B21B9 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (36, N'venta', N'Mov-Venta', CAST(0x0000A8F3018B21B9 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (37, N'dev_proveedor', N'Mov-DevoluciónProveedor', CAST(0x0000A8F3018B21B9 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (38, N'consumo_interno', N'Mov-ConsumoInterno', CAST(0x0000A8F3018B21B9 AS DateTime))

-- Cajas
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (39, N'habilitar', N'Caja-Habilitar', CAST(0x0000A8F3018B21B9 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (40, N'retiro', N'Caja-Retiro', CAST(0x0000A8F3018B21B9 AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (41, N'retiro_m', N'Caja-RetiroMorralla', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (42, N'incremento', N'Caja-Incremento', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (43, N'incremento_m', N'Caja-IncrementoMorralla', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (44, N'intercambio_mb', N'Caja-Intercambio M-B', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (45, N'reimpresion_r', N'Caja-ReimpresiónRetiro', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (46, N'corte', N'Caja-Corte', CAST(0x0000A8F3018B21BA AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (47, N'bancos', N'Caja-TiraBancos', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (48, N'gastos', N'Caja-Gastos', CAST(0x0000A8F3018B21BB AS DateTime))

-- Punto de Venta
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (49, N'pv_super', N'PV-Super', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (50, N'pv_mayore', N'PV-Mayoreo', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (51, N'pv_cotizacion', N'PV-Cotizacion', CAST(0x0000A8F3018B21BB AS DateTime))

-- Varios
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (52, N'promociones', N'Promociones', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (53, N'cierre', N'Cierre de Base', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (54, N'consolidacion', N'Consolidación de Ventas', CAST(0x0000A8F3018B21BB AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (55, N'facturacion', N'Facturacion', CAST(0x0000A8F3018B21BC AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (56, N'reportes_suc', N'Reportes Sucursal', CAST(0x0000A8F3018B21BC AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (57, N'reportes_coor', N'Reportes Coorporativo', CAST(0x0000A8F3018B21BC AS DateTime))
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (58, N'scripts_sql', N'Scripts', CAST(0x0000A8F3018B21BC AS DateTime))


INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (59, N'arqueo', N'Arqueo', CAST(0x0000A8F3018B21BC AS DateTime))

SET IDENTITY_INSERT [dbo].[modulo] OFF