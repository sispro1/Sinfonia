-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-05
-- Description:	Agregar variables de configuracion
-- =============================================

INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo])
     VALUES
           (48
           ,1
           ,'NUM_RETIROS_REIM'
           ,'10'
           ,'int')
GO

INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo])
     VALUES
           (48
           ,1
           ,'NUM_INCREMENTOS_REIM'
           ,'10'
           ,'int')
GO




