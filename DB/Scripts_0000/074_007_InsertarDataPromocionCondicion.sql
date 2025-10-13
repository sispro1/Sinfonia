-- =============================================
-- Author:		Carolina Franco
-- Create date: 03 Jun18
-- Description:	Insercion de catálogo promocion_condicion
-- =============================================

DELETE FROM promocion_condicion DBCC CHECKIDENT ('promocion_condicion',RESEED, 0);

SET IDENTITY_INSERT [dbo].[promocion_condicion] ON 

INSERT [dbo].[promocion_condicion] ([id_promocion_condicion], [descripcion], [fecha_alta], [activo]) VALUES (1, N'A y B', GETDATE(), 1)
INSERT [dbo].[promocion_condicion] ([id_promocion_condicion], [descripcion], [fecha_alta], [activo]) VALUES (2, N'A o B', GETDATE(), 1)

SET IDENTITY_INSERT [dbo].[promocion_condicion] OFF



