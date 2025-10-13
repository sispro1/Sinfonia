-- =============================================
-- Author:		Carolina Franco
-- Create date: 27 Mayo 2018
-- Description:	Insercion de catálogo permiso
-- =============================================

DELETE FROM permiso DBCC CHECKIDENT ('permiso',RESEED, 0);

SET IDENTITY_INSERT [dbo].[permiso] ON 

INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (1, N'consultar', CAST(0x0000A8F301892295 AS DateTime), N'Consultar')
INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (2, N'alta', CAST(0x0000A8F301892295 AS DateTime), N'Alta')
INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (3, N'edicion', CAST(0x0000A8F301892295 AS DateTime), N'Edicion')
INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (4, N'imprimir', CAST(0x0000A8F301892295 AS DateTime), N'Imprimir')
INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (5, N'cancelar_venta', CAST(0x0000A8F301892295 AS DateTime), N'CancelarVenta')
INSERT [dbo].[permiso] ([id_permiso], [nombre], [fecha_alta], [descripcion]) VALUES (6, N'eliminar_articulo', CAST(0x0000A8F301892295 AS DateTime), N'EliminarArtículo')

SET IDENTITY_INSERT [dbo].[permiso] OFF
