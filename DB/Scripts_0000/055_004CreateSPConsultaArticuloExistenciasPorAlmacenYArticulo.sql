
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 07 de Junio de 2018
-- Description:	Consulta Articulo existencias por Articulo y Almacen
-- =============================================
CREATE PROCEDURE spConsultaArticuloExistenciaPorAlmacenYArticulo
	@idArticulo as int,
    @idAlmacen as int
AS
BEGIN
	if @idAlmacen = 0 
		SELECT 0 id_articulo_existencia
			,[id_articulo]
           ,0 [id_almacen]
           ,sum([total_entradas]) as total_entradas
           ,sum([total_salidas]) as [total_salidas]
           ,sum([existencia_actual]) [existencia_actual]
           ,sum([existencia_apartado]) [existencia_apartado]
           ,sum([existencia_venta]) [existencia_venta]
           ,sum([costo_promedio]) [costo_promedio]
           ,sum([costo_ultimo]) [costo_ultimo]
           ,'' [ubicacion]
           ,sum([stock_minimo]) [stock_minimo]
           ,sum([stock_maximo]) [stock_maximo]
           ,NULL [fecha_ultima_compra]
           ,NULL [fecha_ultima_venta]
           ,sum([existencia_inicial]) [existencia_inicial] FROM articulo_existencia WHERE id_articulo = @idArticulo GROUP BY id_articulo
	else 
		SELECT * FROM articulo_existencia WHERE id_articulo = @idArticulo and id_almacen = @idAlmacen
END
GO
