
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Insertar articulo_adicionales
-- =============================================
CREATE PROCEDURE spGuardaArticuloAdicionales
	@idArticulo as int,
	@vendeSinExistencia as tinyint
           ,@cmSuperAncho as int
           ,@cmSuperAlto as int
           ,@cmSuperLargo as int
           ,@cmSuperPeso as int
           ,@cmMayoreoAncho as int
           ,@cmMayoreoAlto as int
           ,@cmMayoreoLargo as int
           ,@cmMayoreoPeso as int
           ,@pideReceta as tinyint
           ,@sobrePedido as tinyint
           ,@descontinuado as tinyint
           ,@margenPrecioSugerido as decimal(5,2)
           ,@utilidadMinima as decimal(5,2)
AS
BEGIN
Declare @id decimal;
	INSERT INTO [dbo].[articulo_adicionales]
           ([vende_sin_existencia]
           ,[cm_super_ancho]
           ,[cm_super_alto]
           ,[cm_super_largo]
           ,[cm_super_peso]
           ,[cm_mayoreo_ancho]
           ,[cm_mayoreo_alto]
           ,[cm_mayoreo_largo]
           ,[cm_mayoreo_peso]
           ,[pide_receta]
           ,[sobre_pedido]
           ,[descontinuado]
           ,[margen_precio_sugerido]
           ,[utilidad_minima])
     VALUES
           (@vendeSinExistencia
           ,@cmSuperAncho
           ,@cmSuperAlto
           ,@cmSuperLargo
           ,@cmSuperPeso
           ,@cmMayoreoAncho
           ,@cmMayoreoAlto
           ,@cmMayoreoLargo
           ,@cmMayoreoPeso
           ,@pideReceta
           ,@sobrePedido
           ,@descontinuado
           ,@margenPrecioSugerido
           ,@utilidadMinima)
	set @id = @@IDENTITY;	

	update articulo set id_articulo_adicionales = Cast(@id as int) where id_articulo = @idArticulo
	SELECT	Cast(@id as int) AS 'id_articulo_adicionales'
	
END
GO
