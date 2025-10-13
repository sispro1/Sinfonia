SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 10.septiembre.2018
-- Description:	Variables configuración cierre
-- =============================================
INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo])
     VALUES
           (48
           ,3
           ,'DIAS_ELIM_PROMO'
           ,'5'
           ,'int')

INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo])
     VALUES
           (48
           ,3
           ,'DIAS_ELIM_OFERTA'
           ,'5'
           ,'int')

INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo])
     VALUES
           (48
           ,3
           ,'DIAS_ELIM_COTIZACION'
           ,'5'
           ,'int')