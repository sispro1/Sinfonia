-- =============================================
-- Author:		Carolina Franco
-- Create date: 26 Agosto 2018
-- Description:	Insercion de almacenes y cajas defaults
-- =============================================

DELETE FROM usuario DBCC CHECKIDENT ('usuario',RESEED, 0);
DELETE FROM caja DBCC CHECKIDENT ('caja',RESEED, 0);
DELETE FROM almacen DBCC CHECKIDENT ('almacen',RESEED, 0);
GO

SET IDENTITY_INSERT [dbo].[almacen] ON 

GO
INSERT [dbo].[almacen] ([id_almacen], [id_sucursal], [clave], [nombre], [es_mayoreo], [fecha_alta], [activo]) VALUES (1, 48, N'001', N'SUPER', 0, CAST(0x0000A94801540BF0 AS DateTime), 1)
GO
INSERT [dbo].[almacen] ([id_almacen], [id_sucursal], [clave], [nombre], [es_mayoreo], [fecha_alta], [activo]) VALUES (2, 48, N'002', N'MAYOREO 1', 1, CAST(0x0000A948015420CC AS DateTime), 1)
GO
INSERT [dbo].[almacen] ([id_almacen], [id_sucursal], [clave], [nombre], [es_mayoreo], [fecha_alta], [activo]) VALUES (3, 48, N'003', N'MAYOREO 2', 1, CAST(0x0000A94801542758 AS DateTime), 1)
GO
SET IDENTITY_INSERT [dbo].[almacen] OFF
GO
SET IDENTITY_INSERT [dbo].[caja] ON 

GO
INSERT [dbo].[caja] ([id_caja], [id_sucursal], [id_almacen], [no_caja], [nombre], [habilitada], [en_uso_pv], [folio_retiro_actual], [folio_corte_actual], [folio_ticket_actual], [folio_factura_actual], [folio_cotizacion_actual], [folio_dev_cli_actual], [folio_compra_actual], [folio_dev_prov_actual], [folio_aju_ent_actual], [folio_aju_sal_actual], [folio_trans_ent_actual], [folio_trans_sal_actual], [folio_trans_alm_ent_actual], [folio_trans_alm_sal_actual], [folio_cons_int_actual], [folio_gastos_actual], [fecha_alta], [ultimo_acceso], [activo], [id_tipo_caja]) VALUES (1, 48, 1, 1, N'SUPER', 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, CAST(0x0000A94800000000 AS DateTime), NULL, 1, 4)
GO
INSERT [dbo].[caja] ([id_caja], [id_sucursal], [id_almacen], [no_caja], [nombre], [habilitada], [en_uso_pv], [folio_retiro_actual], [folio_corte_actual], [folio_ticket_actual], [folio_factura_actual], [folio_cotizacion_actual], [folio_dev_cli_actual], [folio_compra_actual], [folio_dev_prov_actual], [folio_aju_ent_actual], [folio_aju_sal_actual], [folio_trans_ent_actual], [folio_trans_sal_actual], [folio_trans_alm_ent_actual], [folio_trans_alm_sal_actual], [folio_cons_int_actual], [folio_gastos_actual], [fecha_alta], [ultimo_acceso], [activo], [id_tipo_caja]) VALUES (2, 48, 2, 2, N'MAYOREO', 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, CAST(0x0000A94800000000 AS DateTime), NULL, 1, 3)
GO
INSERT [dbo].[caja] ([id_caja], [id_sucursal], [id_almacen], [no_caja], [nombre], [habilitada], [en_uso_pv], [folio_retiro_actual], [folio_corte_actual], [folio_ticket_actual], [folio_factura_actual], [folio_cotizacion_actual], [folio_dev_cli_actual], [folio_compra_actual], [folio_dev_prov_actual], [folio_aju_ent_actual], [folio_aju_sal_actual], [folio_trans_ent_actual], [folio_trans_sal_actual], [folio_trans_alm_ent_actual], [folio_trans_alm_sal_actual], [folio_cons_int_actual], [folio_gastos_actual], [fecha_alta], [ultimo_acceso], [activo], [id_tipo_caja]) VALUES (3, 48, 3, 3, N'COTIZACIONES', 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, CAST(0x0000A94800000000 AS DateTime), NULL, 1, 5)
GO
SET IDENTITY_INSERT [dbo].[caja] OFF
GO