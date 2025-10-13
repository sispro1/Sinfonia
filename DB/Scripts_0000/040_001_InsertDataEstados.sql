-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo estados
-- =============================================

DELETE FROM estado DBCC CHECKIDENT ('estado',RESEED, 0)

SET IDENTITY_INSERT [dbo].[estado] ON 

INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (1, N'AGUASCALIENTES', N'AGU', N'AGU')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (2, N'BAJA CALIFORNIA', N'BCN', N'BCN')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (3, N'BAJA CALIFORNIA SUR', N'BCS', N'BCS')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (4, N'CAMPECHE', N'CAM', N'CAM')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (5, N'CHIAPAS', N'CHP', N'CHP')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (6, N'CHIHUAHUA', N'CHH', N'CHH')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (7, N'COAHUILA', N'COA', N'COA')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (8, N'COLIMA', N'COL', N'COL')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (9, N'CIUDAD DE MÉXICO', N'DIF', N'DIF')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (10, N'DURANGO', N'DUR', N'DUR')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (11, N'GUANAJUATO', N'GUA', N'GUA')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (12, N'GUERRERO', N'GRO', N'GRO')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (13, N'HIDALGO', N'HID', N'HID')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (14, N'JALISCO', N'JAL', N'JAL')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (15, N'ESTADO DE MÉXICO', N'MEX', N'MEX')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (16, N'MICHOACÁN', N'MIC', N'MIC')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (17, N'MORELOS', N'MOR', N'MOR')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (18, N'NAYARIT', N'NAY', N'NAY')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (19, N'NUEVO LEÓN', N'NLE', N'NLE')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (20, N'OAXACA', N'OAX', N'OAX')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (21, N'PUEBLA', N'PUE', N'PUE')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (22, N'QUERÉTARO', N'QUE', N'QUE')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (23, N'QUINTANA ROO', N'ROO', N'ROO')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (24, N'SAN LUIS POTOSÍ', N'SLP', N'SLP')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (25, N'SINALOA', N'SIN', N'SIN')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (26, N'SONORA', N'SON', N'SON')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (27, N'TABASCO', N'TAB', N'TAB')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (28, N'TAMAULIPAS', N'TAM', N'TAM')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (29, N'TLAXCALA', N'TLA', N'TLA')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (30, N'VERACRUZ', N'VER', N'VER')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (31, N'YUCATÁN', N'YUC', N'YUC')
INSERT [dbo].[estado] ([id_estado], [nombre], [abreviacion], [clave_sat]) VALUES (32, N'ZACATECAS', N'ZAC', N'ZAC')

SET IDENTITY_INSERT [dbo].[estado] OFF