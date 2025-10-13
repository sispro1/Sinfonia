
/****** Object:  StoredProcedure [dbo].[spCreaVariablesConfiguracionCaja]    Script Date: 13/09/2018 10:53:40 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-13
-- Description:	Crear variables de configuracion para la caja creada 
-- =============================================
CREATE PROCEDURE [dbo].[spCreaVariablesConfiguracionCaja]
	@idCaja as int,
	@idSucursal as int

AS
BEGIN
	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,@idCaja
           ,'MONTO_AVISO_BLOQUEO_CAJA'
           ,'2000'
           ,'int'
           ,'Monto de aviso de bloqueo de caja');

	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,@idCaja
           ,'MONTO_BLOQUEO_CAJA'
           ,'3000'
           ,'int'
           ,'Monto que bloquea los movimientos de caja');

	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,@idCaja
           ,'MOSTRAR_EXISTENCIA'
           ,'false'
           ,'bool'
           ,'Habilita mostrar existencia de artículos');

	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,@idCaja
           ,'COMANDO_CAJON'
           ,''
           ,'String'
           ,'Comando para abrir el cajón de dinero');
END
GO


