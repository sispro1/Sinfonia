-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Jun18
-- Description:	Insercion de catálogo promocion_aplicacion
-- =============================================

DELETE FROM promocion_aplicacion DBCC CHECKIDENT ('promocion_aplicacion',RESEED, 0);

SET IDENTITY_INSERT [dbo].[promocion_aplicacion] ON 

INSERT [dbo].[promocion_aplicacion] ([id_promocion_aplicacion], [descripcion], [fecha_alta], [activo]) VALUES (1, N'Unidades', GETDATE(), 1)
INSERT [dbo].[promocion_aplicacion] ([id_promocion_aplicacion], [descripcion], [fecha_alta], [activo]) VALUES (2, N'Monto', GETDATE(), 1)

SET IDENTITY_INSERT [dbo].[promocion_aplicacion] OFF



