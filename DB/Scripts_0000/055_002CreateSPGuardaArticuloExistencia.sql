
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 07 de Junio de 2018
-- Description:	Guardar Articulo existencias
-- =============================================
CREATE PROCEDURE spGuardaArticuloExistencias
	@idArticulo as int,
    @idAlmacen as int,
    @existenciaIni as decimal(18,4),
    @stockMinimo as decimal(18,4),
    @stockMaximo as decimal(18,4),
    @ubicacion as nvarchar(10)
AS
BEGIN
	INSERT INTO [dbo].[articulo_existencia]
           ([id_articulo]
           ,[id_almacen]
           ,[ubicacion]
           ,[stock_minimo]
           ,[stock_maximo]
           ,[existencia_inicial]

           ,[total_entradas]
           ,[total_salidas]
           ,[existencia_actual]
           ,[existencia_apartado]
           ,[existencia_venta]
           ,[costo_promedio]
           ,[costo_ultimo])
     VALUES
           (@idArticulo
           ,@idAlmacen
           ,@ubicacion
           ,@stockMinimo
           ,@stockMaximo
           ,@existenciaIni
		   ,0
		   ,0
		   ,0
		   ,0
		   ,0
		   ,0
		   ,0)
    -- Insert statements for procedure here
	SELECT * FROM articulo_existencia WHERE id_articulo = @idArticulo and id_almacen = @idAlmacen
END
GO
