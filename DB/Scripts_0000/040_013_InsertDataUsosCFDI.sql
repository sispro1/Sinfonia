-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo uso_cfdi
-- =============================================

DELETE FROM uso_cfdi DBCC CHECKIDENT ('uso_cfdi',RESEED, 0);

SET IDENTITY_INSERT [dbo].[uso_cfdi] ON 

INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (1, N'G01', N'Adquisición de mercancias', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (2, N'G02', N'Devoluciones, descuentos o bonificaciones', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (3, N'G03', N'Gastos en general', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (4, N'I01', N'Construcciones', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (5, N'I02', N'Mobilario y equipo de oficina por inversiones', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (6, N'I03', N'Equipo de transporte', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (7, N'I04', N'Equipo de computo y accesorios', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (8, N'I05', N'Dados, troqueles, moldes, matrices y herramental', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (9, N'I06', N'Comunicaciones telefónicas', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (10, N'I07', N'Comunicaciones satelitales', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (11, N'I08', N'Otra maquinaria y equipo', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (12, N'D01', N'Honorarios médicos, dentales y gastos hospitalarios.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (13, N'D02', N'Gastos médicos por incapacidad o discapacidad', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (14, N'D03', N'Gastos funerales.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (15, N'D04', N'Donativos.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (16, N'D05', N'Intereses reales efectivamente pagados por créditos hipotecarios (casa habitación).', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (17, N'D06', N'Aportaciones voluntarias al SAR.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (18, N'D07', N'Primas por seguros de gastos médicos.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (19, N'D08', N'Gastos de transportación escolar obligatoria.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (20, N'D09', N'Depósitos en cuentas para el ahorro, primas que tengan como base planes de pensiones.', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (21, N'D10', N'Pagos por servicios educativos (colegiaturas)', 1)
INSERT [dbo].[uso_cfdi] ([id_uso_cfdi], [clave_sat], [descripcion], [activo]) VALUES (22, N'P01', N'Por definir', 1)

SET IDENTITY_INSERT [dbo].[uso_cfdi] OFF