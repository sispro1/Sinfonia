GO

/****** Object:  StoredProcedure [dbo].[spCreaVariablesConfiguracionCaja]    Script Date: 07/03/2019 06:21:27 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-07
-- Description:	Se agregan variables de configuración globales
-- =============================================
CREATE PROCEDURE [dbo].[spCreaVariablesConfiguracionGlobales]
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
           ,'Minutos que se apartarán los artículos de una cotización después de su creación, si no se ha convertido en venta');

	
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
           ,'Indica si las cotizaciones, buscarán existencia en todos los almacenes o solamente en el que tengan ligado');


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
           ,'Indica los segundos que tardará en quitarse una imagen, del carrusel de promociones desplegado en el punto de venta');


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
           ,'Indica los días que se mantendrá en base de datos una promoción después de su fecha fin');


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
           ,'Indica los días que se mantendrá en base de datos una oferta después de su fecha fin');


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
           ,'Indica los días que se mantendrá una cotización en base de datos después de su fecha de creación');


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
           ,'Indica el número máximo de incrementos a mostrar en la pantalla de reimpresión de incrementos');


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
           ,'Indica el número máximo de retiro a mostrar en la pantalla de reimpresión de retiros');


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
           ,'Minutos en los que estará corriendo la rutina que desaparta los artículos de las cotizaciones');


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
           ,'Segundos que durará mostrandos un precios, en el módulo de verificador de precios');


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
           ,'Los días de vigencia que se le pondrá por default a una partitura al momento de crearla');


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
           ,'URL_PROMO_DEFAUL'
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
           ,'Tamaño en pixeles del ancho que debe tener la imagen de promoción');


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
           ,'Tamaño en pixeles del alto que debe tener la imagen de promoción');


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
           ,'Dirección de la sucursal');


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
           ,'Código Postal de la sucursal');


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
           ,'Número de teléfono de la sucursal');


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
           ,'Indica si el reporte global se agrupará por día o todos los que no están consolidados');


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
           ,'Indica si el archivo de la auditoría pendiente cuenta con header');
	
END


GO


