--Permiso
SET IDENTITY_INSERT [dbo].[permiso] ON 
GO
INSERT INTO [dbo].[permiso]
           ([id_permiso]
           ,[nombre]
           ,[descripcion]
           ,[fecha_alta])
     VALUES
           (7
           ,'iniciar_auditoria'
           ,'IniciarAuditoria'
		   ,GETDATE())
GO
INSERT INTO [dbo].[permiso]
           ([id_permiso]
           ,[nombre]
           ,[descripcion]
           ,[fecha_alta])
     VALUES
           (8
           ,'conteo_auditoria'
           ,'ConteoAuditoria'
		   ,GETDATE())
GO
INSERT INTO [dbo].[permiso]
           ([id_permiso]
           ,[nombre]
           ,[descripcion]
           ,[fecha_alta])
     VALUES
           (9
           ,'aplicar_auditoria'
           ,'AplicarAuditoria'
		   ,GETDATE())
GO
SET IDENTITY_INSERT [dbo].[permiso] OFF
--Modulo
SET IDENTITY_INSERT [dbo].[modulo] ON 
GO
INSERT INTO [dbo].[modulo]
           ([id_modulo]
           ,[nombre]
           ,[descripcion]
           ,[fecha_alta])
     VALUES
           (63
           ,'auditoria'
           ,'Auditoria'
           ,GETDATE())
GO
GO
SET IDENTITY_INSERT [dbo].[modulo] OFF
GO


--Modulo Permiso
INSERT INTO [dbo].[modulo_permiso]
           ([id_modulo]
           ,[id_permiso])
     VALUES
           (63,7)
INSERT INTO [dbo].[modulo_permiso]
           ([id_modulo]
           ,[id_permiso])
     VALUES
           (63,8)
INSERT INTO [dbo].[modulo_permiso]
           ([id_modulo]
           ,[id_permiso])
     VALUES
           (63,9)