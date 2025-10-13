-- =============================================
-- Author:		Carolina Franco
-- Create date: 26 Agosto 2018
-- Description:	Insercion de usuarios default
-- =============================================


SET IDENTITY_INSERT [dbo].[usuario] ON 

GO
INSERT [dbo].[usuario] ([id_usuario], [nombre], [clave], [id_perfil], [id_sucursal], [id_caja_actual], [fecha_alta], [ultima_sesion], [activo], [contrasena]) VALUES (1, N'MASTER', N'MASTER', 1, 48, 1, CAST(0x0000A948015ACFF5 AS DateTime), NULL, 1, 0x01000000C23CDC6C82618F65482932D600F88647A34820F084298AF43065DEA9101456D1)
GO
INSERT [dbo].[usuario] ([id_usuario], [nombre], [clave], [id_perfil], [id_sucursal], [id_caja_actual], [fecha_alta], [ultima_sesion], [activo], [contrasena]) VALUES (2, N'CAJEROS', N'CAJEROS', 6, 48, 1, CAST(0x0000A948015A6791 AS DateTime), NULL, 1, 0x01000000C85FC5F5584684D34BFBEFE49E3F52A6E14B5DB6DEB232C3D117448F89F39465)
GO
INSERT [dbo].[usuario] ([id_usuario], [nombre], [clave], [id_perfil], [id_sucursal], [id_caja_actual], [fecha_alta], [ultima_sesion], [activo], [contrasena]) VALUES (3, N'CAJEROM', N'CAJEROM', 7, 48, 2, CAST(0x0000A948015A928E AS DateTime), NULL, 1, 0x01000000B768CDAF3CEB1534559A7A6D252E2ABCAA8F3B4B5EFA84FA8F38C24B634E8A54)
GO
INSERT [dbo].[usuario] ([id_usuario], [nombre], [clave], [id_perfil], [id_sucursal], [id_caja_actual], [fecha_alta], [ultima_sesion], [activo], [contrasena]) VALUES (4, N'SUPERVISOR', N'SUPERVISOR', 4, 48, 1, CAST(0x0000A948015ABB5C AS DateTime), NULL, 1, 0x01000000EDD2C387E255EB07BC6C03CB19A2A459FD6E72BEFABB93A94A32AE1DA657E6EF)
GO
SET IDENTITY_INSERT [dbo].[usuario] OFF
GO
