
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Actualizar articulo_adicionales
-- =============================================
CREATE PROCEDURE spActualizaArticuloAdicionales
	@idArticuloAdicionales as int,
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
	UPDATE [dbo].[articulo_adicionales]
   SET [vende_sin_existencia] = @vendeSinExistencia
      ,[cm_super_ancho] = @cmSuperAncho
      ,[cm_super_alto] = @cmSuperAlto
      ,[cm_super_largo] = @cmSuperLargo
      ,[cm_super_peso] = @cmSuperPeso
      ,[cm_mayoreo_ancho] = @cmMayoreoAncho
      ,[cm_mayoreo_alto] = @cmMayoreoAlto
      ,[cm_mayoreo_largo] = @cmMayoreoLargo
      ,[cm_mayoreo_peso] = @cmMayoreoPeso
      ,[pide_receta] = @pideReceta
      ,[sobre_pedido] = @sobrePedido
      ,[descontinuado] = @descontinuado
      ,[margen_precio_sugerido] = @margenPrecioSugerido
      ,[utilidad_minima] = @utilidadMinima
 WHERE id_articulo_adicionales = @idArticuloAdicionales
	select @idArticuloAdicionales
END
GO
