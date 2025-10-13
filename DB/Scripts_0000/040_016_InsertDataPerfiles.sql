-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo perfil
-- =============================================

DELETE FROM perfil DBCC CHECKIDENT ('perfil',RESEED, 0);

SET IDENTITY_INSERT [dbo].[perfil] ON 

INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (1, N'Administrador', CAST(0x0000A8F30188B142 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (2, N'Analista', CAST(0x0000A8F30188B142 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (3, N'Relevo Analista', CAST(0x0000A8F30188B142 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (4, N'Supervisor Caja', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (5, N'Relevo Sup Caja', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (6, N'Cajero Super', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (7, N'Cajero Mayoreo', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (8, N'Vendedor', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (9, N'Consultor', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (10, N'Consultor Interno', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (11, N'Sistemas', CAST(0x0000A8F30188B143 AS DateTime))
INSERT [dbo].[perfil] ([id_perfil], [nombre], [fecha_alta]) VALUES (12, N'Sistemas Coorp', CAST(0x0000A8F30188B143 AS DateTime))

SET IDENTITY_INSERT [dbo].[perfil] OFF
