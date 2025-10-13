-- =============================================
-- Author:		Carolina Franco
-- Create date: 2019-04-06
-- Description:	Se agrega la variable SEG_PROMOCION
-- =============================================


-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-13
-- Description:	Crear variables de configuracion para la caja creada 
-- =============================================

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-01-20
-- Description:	Se agregaron LIMITAR_VENTA_FAC_EFEC y ENLACE_BANCO_TIPO
-- =============================================

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-02-11
-- Description:	Se agregaron NUM_INCREMENTOS_REIM y NUM_RETIROS_REIM
-- =============================================

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-25
-- Description:	Se agregó PRECIOS_BUSCAR_ARTICULO_PV
-- =============================================
ALTER PROCEDURE [dbo].[spCreaVariablesConfiguracionCaja]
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
           ,'Habilita mostrar existencia de art�culos');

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
           ,'7'
           ,'String'
           ,'Comando para abrir el caj�n de dinero');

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
           ,'IMPRESORA_TICKET_GRANDE'
           ,'false'
           ,'bool'
           ,'Tipo de impresora de tickets');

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
           ,'LIMITAR_VENTA_FAC_EFEC'
           ,'true'
           ,'bool'
           ,'Indica si el punto de venta debe preguntar si se va a facturar con efectivo al cargar una nueva venta');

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
           ,'ENLACE_BANCO_TIPO'
           ,'none'
           ,'String'
           ,'Indica que banco se ultilizará para realizar los cobros en pv');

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
           ,'NUM_INCREMENTOS_REIM'
           ,'30'
           ,'int'
           ,'Indica el número máximo de incrementos que aparecerán en la reimpresión');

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
           ,'NUM_RETIROS_REIM'
           ,'30'
           ,'int'
           ,'Indica el número máximo de retiros que aparecerán en la reimpresión');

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
           ,'MIN_RETIRO_MORRALLA'
           ,'0'
           ,'decimal'
           ,'Indica la cantidad minima de retiro de morralla');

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
           ,'PRECIOS_BUSCAR_ARTICULO_PV'
           ,'true'
           ,'bool'
           ,'Indica si se deben mostrar los precios al buscar artículo y dar tabulador');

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
           ,'SEG_PROMOCION'
           ,'8'
           ,'int'
           ,'Segundos que se visualiza la imagen de promocion en PV');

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
           ,'RETIRO_LBRE'
           ,'true'
           ,'bool'
           ,'Indica si la caja puede realizar retiros mayores al conteo en caja');
END
