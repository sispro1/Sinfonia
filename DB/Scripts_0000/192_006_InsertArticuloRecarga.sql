

--Categoria
SET IDENTITY_INSERT [dbo].[categoria] ON 
GO
INSERT INTO categoria (id_categoria,clave,descripcion, fecha_alta, activo) VALUES (10, N'RCG001', N'Recargas', GETDATE(), 1)
GO
SET IDENTITY_INSERT [dbo].[categoria] OFF
GO

-- Subcategoria
SET IDENTITY_INSERT [dbo].[subcategoria] ON 
GO
INSERT INTO subcategoria (id_subcategoria, id_categoria, clave, descripcion, fecha_alta, activo) VALUES (138,10, N'RCG001', N'Recargas', GETDATE(), 1)
GO
SET IDENTITY_INSERT [dbo].[subcategoria] OFF
GO
 
--Marca
SET IDENTITY_INSERT [dbo].[marca] ON 
GO
INSERT INTO marca (id_marca, clave, descripcion, fecha_alta, activo) VALUES (46,46, N'Saldo Pago', GETDATE(), 1)
GO
SET IDENTITY_INSERT [dbo].[marca] OFF
GO

-- Adicionales
SET IDENTITY_INSERT [dbo].[articulo_adicionales] ON 
GO
INSERT INTO articulo_adicionales  
	(id_articulo_adicionales, vende_sin_existencia, cm_super_ancho, cm_super_alto, cm_super_largo, cm_super_peso, cm_mayoreo_ancho, cm_mayoreo_alto, cm_mayoreo_largo, cm_mayoreo_peso, pide_receta, sobre_pedido, descontinuado, margen_precio_sugerido, utilidad_minima, es_recarga)
VALUES
	(3,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1)
GO
SET IDENTITY_INSERT [dbo].[articulo_adicionales] OFF
GO

INSERT INTO [dbo].[articulo]
           ([clave]
           ,[codigo_barras1]
           ,[clave_sat]
           ,[id_linea_negocio]
           ,[id_subcategoria]
           ,[id_marca]
           ,[desc_super]
           ,[desc_mayoreo]
           ,[tipo]
           ,[id_unidad_compra]
           ,[id_unidad_venta]
           ,[relacion_compra]
           ,[relacion_venta]
           ,[es_inventariable]
           ,[id_iva_compra]
           ,[id_iva_venta]
           ,[id_ieps_compra]
           ,[id_ieps_venta]
           ,[costo_ultimo]
           ,[costo_promedio]
           ,[fecha_alta]
           ,[fecha_ultima_modificacion]
           ,[activo]
           ,[id_articulo_adicionales]
           ,[costo_acumulado]
           ,[total_entradas]
           ,[total_salidas])
     VALUES
           ('RCGGEN' --clave
           ,'' -- codigobarras
           ,'c_Sat' -- clave_sat
           ,21 -- linea_negocio
           ,138 -- subcategoria
           ,46 -- marca
		   ,'RECARGA TELEFONICA'  -- desc super
           ,'RECARGA TELEFONICA.' -- desc mayoreo
           ,'' -- tipo
           ,4 -- unidad_compra
           ,4 -- unidad_venta
           ,1 -- relacion_compra
           ,1 -- relacion_venta
           ,0 -- inventariable
           ,1 -- iva_compra
           ,1 -- iva_venta
           ,4 -- ieps_compra
           ,4 -- ieps_venta
           ,0 -- costo_ultimo
           ,0 -- costo_promedio
           ,GETDATE() -- alta
           ,GETDATE() -- modificacion
           ,1 -- activo
           ,3 -- adicionales
           ,0 -- costo_acumulado
           ,0 -- entradas
           ,0) -- salidas
GO