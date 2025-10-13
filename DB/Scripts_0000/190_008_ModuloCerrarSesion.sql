--carlos negrete

declare  @id as int
select @id = id_modulo from modulo where nombre = 'cerrar_sesion'

delete from perfil_modulo_permiso where id_modulo = @id
delete from modulo_permiso where id_modulo = @id  
delete from modulo where nombre = 'cerrar_sesion'




SET IDENTITY_INSERT [dbo].[modulo] ON 
INSERT [dbo].[modulo] ([id_modulo], [nombre], [descripcion], [fecha_alta]) VALUES (64, N'cerrar_sesion', N'Cerrar Sesion', GETDATE())
SET IDENTITY_INSERT [dbo].[modulo] OFF

INSERT INTO [dbo].[modulo_permiso]
([id_modulo] ,[id_permiso]) VALUES ((SELECT max(id_modulo) from modulo) ,2)