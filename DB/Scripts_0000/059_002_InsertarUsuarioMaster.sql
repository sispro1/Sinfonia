-- =============================================
-- Author:		Carolina Franco
-- Create date: 09 Junio 2018
-- Description:	Insercion de usuario master
-- =============================================

DELETE FROM usuario DBCC CHECKIDENT ('usuario',RESEED, 0)

SET IDENTITY_INSERT [dbo].[usuario] ON 

GO
INSERT [dbo].[usuario] ([id_usuario], [nombre], [clave], [id_perfil], [id_sucursal], [id_caja_actual], [fecha_alta], [ultima_sesion], [activo], [contrasena]) VALUES (1, N'MASTER', N'MASTER', 1, 48, NULL, CAST(0x0000A8FA00066686 AS DateTime), NULL, 1, 0x01000000279425298CBF4656D7A1D322707B64FFAE12B079B7CB5F20)
GO

SET IDENTITY_INSERT [dbo].[usuario] OFF

