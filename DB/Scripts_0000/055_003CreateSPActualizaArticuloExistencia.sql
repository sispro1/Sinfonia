
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 07 de Junio de 2018
-- Description:	Actuliza Articulo existencias
-- =============================================
CREATE PROCEDURE spActualizaArticuloExistencias
	@idArticulo as int,
    @idAlmacen as int,
    @existenciaIni as decimal(18,4),
    @stockMinimo as decimal(18,4),
    @stockMaximo as decimal(18,4),
    @ubicacion as nvarchar(10)
AS
BEGIN
UPDATE [dbo].[articulo_existencia]
   SET [id_articulo] = @idArticulo
      ,[id_almacen] = @idAlmacen
      ,[ubicacion] = @ubicacion
      ,[stock_minimo] = @stockMinimo
      ,[stock_maximo] = @stockMaximo
      ,[existencia_inicial] = @existenciaIni
 WHERE id_articulo = @idArticulo and id_almacen = @idAlmacen

	SELECT * FROM articulo_existencia WHERE id_articulo = @idArticulo and id_almacen = @idAlmacen
END
GO
