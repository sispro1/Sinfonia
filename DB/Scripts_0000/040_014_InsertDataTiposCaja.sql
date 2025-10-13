-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo tipo_caja
-- =============================================

DELETE FROM tipo_caja DBCC CHECKIDENT ('tipo_caja',RESEED, 0);

SET IDENTITY_INSERT [dbo].[tipo_caja] ON 

INSERT [dbo].[tipo_caja] ([id_tipo_caja], [nombre], [fecha_alta]) VALUES (1, N'Sistemas', CAST(0x0000A8F3018AC4C8 AS DateTime))
INSERT [dbo].[tipo_caja] ([id_tipo_caja], [nombre], [fecha_alta]) VALUES (2, N'Mayoreo', CAST(0x0000A8F3018AC4C8 AS DateTime))
INSERT [dbo].[tipo_caja] ([id_tipo_caja], [nombre], [fecha_alta]) VALUES (3, N'Super', CAST(0x0000A8F3018AC4C9 AS DateTime))
INSERT [dbo].[tipo_caja] ([id_tipo_caja], [nombre], [fecha_alta]) VALUES (4, N'Cotizaciones', CAST(0x0000A8F3018AC4C9 AS DateTime))

SET IDENTITY_INSERT [dbo].[tipo_caja] OFF