-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo zonas
-- =============================================

DELETE FROM zona DBCC CHECKIDENT ('zona',RESEED, 0);


SET IDENTITY_INSERT [dbo].[zona] ON 

INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (1, N'Oriente Mexico Metropolitana', CAST(0x0000A8F3018815BA AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (2, N'Hidalgo', CAST(0x0000A8F3018815BA AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (3, N'Norte Mexico Metropolitana', CAST(0x0000A8F3018815BA AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (4, N'Morelos', CAST(0x0000A8F3018815BA AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (5, N'Puebla', CAST(0x0000A8F3018815BB AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (6, N'Queretaro', CAST(0x0000A8F3018815BB AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (7, N'Tlaxcala', CAST(0x0000A8F3018815BB AS DateTime), 1)
INSERT [dbo].[zona] ([id_zona], [nombre], [fecha_alta], [activo]) VALUES (8, N'Coorporativo', CAST(0x0000A8F3018815BB AS DateTime), 1)

SET IDENTITY_INSERT [dbo].[zona] OFF


