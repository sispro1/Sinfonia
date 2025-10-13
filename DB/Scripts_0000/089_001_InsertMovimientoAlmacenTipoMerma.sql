
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 10 JULIO 2018
-- Description:	agregar el tipo de movimiento merma
-- =============================================
INSERT INTO [dbo].[movimiento_almacen_tipo]
           ([nombre]
           ,[clave]
           ,[es_entrada]
           ,[fecha_alta]
           ,[activo]
           ,[autorizacion])
     VALUES
           ('MERMA'
           ,'M'
           ,0
           ,GETDATE()
           ,1
           ,1)
GO


