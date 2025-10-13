--CarlosNegrete

INSERT INTO [dbo].[modulo]
([nombre] ,[descripcion] ,[fecha_alta]) VALUES ('cerrar_sesion' ,'Cerrar Sesion' ,GETDATE())

INSERT INTO [dbo].[modulo_permiso]
([id_modulo] ,[id_permiso]) VALUES ((SELECT max(id_modulo) from modulo) ,2)