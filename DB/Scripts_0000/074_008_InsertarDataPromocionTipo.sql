-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Jun18
-- Description:	Insercion de catálogo promocion_tipo
-- =============================================

DELETE FROM promocion_tipo DBCC CHECKIDENT ('promocion_tipo',RESEED, 0);

SET IDENTITY_INSERT [dbo].[promocion_tipo] ON 

INSERT [dbo].[promocion_tipo] ([id_promocion_tipo], [descripcion], [fecha_alta], [activo]) VALUES (1, N'Artículo', GETDATE(), 1)
INSERT [dbo].[promocion_tipo] ([id_promocion_tipo], [descripcion], [fecha_alta], [activo]) VALUES (2, N'Agrupador Artículo', GETDATE(), 1)
INSERT [dbo].[promocion_tipo] ([id_promocion_tipo], [descripcion], [fecha_alta], [activo]) VALUES (3, N'Familia', GETDATE(), 1)
INSERT [dbo].[promocion_tipo] ([id_promocion_tipo], [descripcion], [fecha_alta], [activo]) VALUES (4, N'Proveedor', GETDATE(), 1)

SET IDENTITY_INSERT [dbo].[promocion_tipo] OFF



