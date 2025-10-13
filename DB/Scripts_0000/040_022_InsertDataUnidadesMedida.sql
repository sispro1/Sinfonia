-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo unidades de medida
-- =============================================

DELETE FROM unidad_medida DBCC CHECKIDENT ('unidad_medida',RESEED, 0);


SET IDENTITY_INSERT [dbo].[unidad_medida] ON 

INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (1, N'BL', 0, N'15', CAST(0x0000A8F40000DD58 AS DateTime), 1)
INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (2, N'CJ', 0, N'20', CAST(0x0000A8F40000DD59 AS DateTime), 1)
INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (3, N'EX', 0, N'XPK', CAST(0x0000A8F40000DD59 AS DateTime), 1)
INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (4, N'PZ', 0, N'6', CAST(0x0000A8F40000DD59 AS DateTime), 1)
INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (5, N'KG', 1, N'1', CAST(0x0000A8F40000DD59 AS DateTime), 1)
INSERT [dbo].[unidad_medida] ([id_unidad_medida], [descripcion], [pesable], [clave_sat], [fecha_alta], [activo]) VALUES (6, N'SV', 0, N'99', CAST(0x0000A8F40000DD59 AS DateTime), 1)

SET IDENTITY_INSERT [dbo].[unidad_medida] OFF