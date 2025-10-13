-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-07
-- Description:	Se agregan variables de configuraci�n globales
-- =============================================
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-04-12
-- Description:	Se agregó variable redondeo
-- =============================================
ALTER PROCEDURE [dbo].[spCreaVariablesConfiguracionGlobales]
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
           ,NULL
           ,'MIN_COT_APARTADO'
           ,'30'
           ,'int'
           ,'Minutos que se apartar�n los art�culos de una cotizaci�n despu�s de su creaci�n, si no se ha convertido en venta');

	
	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'MULTIALMACEN_COTIZACION'
           ,'true'
           ,'bool'
           ,'Indica si las cotizaciones, buscar�n existencia en todos los almacenes o solamente en el que tengan ligado');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'SEG_GAL_PROMOCIONES'
           ,'10'
           ,'int'
           ,'Indica los segundos que tardar� en quitarse una imagen, del carrusel de promociones desplegado en el punto de venta');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIAS_ELIM_PROMO'
           ,'15'
           ,'int'
           ,'Indica los d�as que se mantendr� en base de datos una promoci�n despu�s de su fecha fin');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIAS_ELIM_OFERTA'
           ,'15'
           ,'int'
           ,'Indica los d�as que se mantendr� en base de datos una oferta despu�s de su fecha fin');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIAS_ELIM_COTIZACION'
           ,'60'
           ,'int'
           ,'Indica los d�as que se mantendr� una cotizaci�n en base de datos despu�s de su fecha de creaci�n');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'NUM_INCREMENTOS_REIM'
           ,'30'
           ,'int'
           ,'Indica el n�mero m�ximo de incrementos a mostrar en la pantalla de reimpresi�n de incrementos');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'NUM_RETIROS_REIM'
           ,'30'
           ,'int'
           ,'Indica el n�mero m�ximo de retiro a mostrar en la pantalla de reimpresi�n de retiros');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'MIN_RUTINA_DESAPARTADO'
           ,'5'
           ,'int'
           ,'Minutos en los que estar� corriendo la rutina que desaparta los art�culos de las cotizaciones');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'SEG_VERIF_PRECIOS'
           ,'5'
           ,'int'
           ,'Segundos que durar� mostrandos un precios, en el m�dulo de verificador de precios');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIAS_VIGENCIA_PARTITURA'
           ,'30'
           ,'int'
           ,'Los d�as de vigencia que se le pondr� por default a una partitura al momento de crearla');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'URL_PROMO_DEFAULT'
           ,'C:\Sinfonia\promo_default.jpg'
           ,'String'
           ,'URL de la imagen que se muestra por default si no hay promociones');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'PIX_ANCHO_IMG_PROMO'
           ,'300'
           ,'int'
           ,'Tama�o en pixeles del ancho que debe tener la imagen de promoci�n');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'PIX_ALTO_IMG_PROMO'
           ,'300'
           ,'int'
           ,'Tama�o en pixeles del alto que debe tener la imagen de promoci�n');
	
	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'MAX_PESO_IMG_PROMO'
           ,'1000'
           ,'int'
           ,'Peso del tamaño de la imagen (Bytes)');

	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIRECCION_SUCURSAL'
           ,''
           ,'String'
           ,'Direcci�n de la sucursal');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'CP_SUCURSAL'
           ,''
           ,'String'
           ,'C�digo Postal de la sucursal');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'TELEFONO_SUCURSAL'
           ,''
           ,'String'
           ,'N�mero de tel�fono de la sucursal');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'URL_RECARGAS'
           ,'http://saldopago.homeip.net/taepruebas/transact.asmx?wsdl'
           ,'String'
           ,'URL del servicio web de recargas');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'USUARIO_RECARGAS'
           ,'ACV_01'
           ,'String'
           ,'Usuario de acceso al servicio de recargas');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'CONTRASENA_RECARGAS'
           ,'16581Vrn'
           ,'String'
           ,'Contrasena de acceso al servicio de recargas');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'PIE_TICKET'
           ,''
           ,'String'
           ,'Leyenda localizada en el pie del ticket');



	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'CONSOLIDAR_POR_DIA'
           ,'false'
           ,'bool'
           ,'Indica si el reporte global se agrupar� por d�a o todos los que no est�n consolidados');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'TITULO_TICKET'
           ,'ABARROTES CASA VARGAS'
           ,'String'
           ,'Titulo del ticket de venta');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'RAZON_SOCIAL'
           ,'ABARROTES CASA VARGAS S.A. DE C.V.'
           ,'String'
           ,'Razon social de la empresa');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'DIRECCION'
           ,'INSURGENTES NORTE 1894 INT. 702 LINDAVISTA NORTE, DEL. GUSTAVO A. MADERO CD. MEXICO'
           ,'String'
           ,'Direccion de la empresa');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'CODIGO_POSTAL'
           ,'07300'
           ,'String'
           ,'Codigo postal de la empresa');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'TELEFONO'
           ,'52345678'
           ,'String'
           ,'Telefono de la empresa');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'RFC'
           ,'ACV850817FR6'
           ,'String'
           ,'Registro federal del contribuyente');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'ARCHIVO_AUD_PEN_CON_HEADER'
           ,'true'
           ,'bool'
           ,'Indica si el archivo de la auditor�a pendiente cuenta con header');


	INSERT INTO [dbo].[variable_config]
           ([id_sucursal]
           ,[id_caja]
           ,[nombre]
           ,[valor]
           ,[tipo]
           ,[descripcion])
     VALUES
           (@idSucursal
           ,NULL
           ,'TIPO_RECORTE_2_DECIMALES_PV'
           ,'String'
           ,'redondear'
           ,'Indica el método de recorte a dos decimales en el importe y precio unitario en PV');
	
END