-- =============================================
-- Author:		Carolina Franco
-- Create date: 2018-12-27
-- Description:	Inserta Catalogos auditoría
-- =============================================
DELETE FROM auditoria_tipo DBCC CHECKIDENT ('auditoria_tipo',RESEED, 0);

SET IDENTITY_INSERT [dbo].[auditoria_tipo] ON 

INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (1, N'Familia')
INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (2, N'Subfamilia')
INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (3, N'Línea de Negocio')
INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (4, N'Categoría')
INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (5, N'Subcategoría')
INSERT [dbo].[auditoria_tipo] ([id_auditoria_tipo], [descripcion]) VALUES (6, N'Manual')

SET IDENTITY_INSERT [dbo].[auditoria_tipo] OFF


DELETE FROM auditoria_estatus DBCC CHECKIDENT ('auditoria_estatus',RESEED, 0);

SET IDENTITY_INSERT [dbo].[auditoria_estatus] ON 

INSERT [dbo].[auditoria_estatus] ([id_auditoria_estatus], [descripcion]) VALUES (1, N'Iniciada')
INSERT [dbo].[auditoria_estatus] ([id_auditoria_estatus], [descripcion]) VALUES (2, N'Contada')
INSERT [dbo].[auditoria_estatus] ([id_auditoria_estatus], [descripcion]) VALUES (3, N'Aplicada')

SET IDENTITY_INSERT [dbo].[auditoria_estatus] OFF