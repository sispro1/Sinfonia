SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 30.julio.2018
-- Description:	Agregar y modificar mini transferencia entrada y salida
-- =============================================

INSERT INTO [dbo].[movimiento_almacen_tipo]
           ([nombre]
           ,[clave]
           ,[es_entrada]
           ,[fecha_alta]
           ,[activo]
           ,[autorizacion])
     VALUES
           ('TRANS AUTOMATICA EN SUPER (ENT)'
           ,'X'
           ,1
           ,GETDATE()
           ,1
           ,0)
GO

INSERT INTO [dbo].[movimiento_almacen_tipo]
           ([nombre]
           ,[clave]
           ,[es_entrada]
           ,[fecha_alta]
           ,[activo]
           ,[autorizacion])
     VALUES
           ('TRANS AUTOMATICA EN SUPER (SAL)'
           ,'Y'
           ,0
           ,GETDATE()
           ,1
           ,0)
GO