SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.diciembre.2018
-- Description:	Modulo para el cajón
-- =============================================
INSERT INTO [dbo].[modulo]
           ([nombre]
           ,[descripcion]
           ,[fecha_alta])
     VALUES
           ('cajon'
           ,'Cajón'
           ,GETDATE())
GO

INSERT INTO [dbo].[modulo_permiso]
           ([id_modulo]
           ,[id_permiso])
     VALUES
           (62
           ,1)
GO


