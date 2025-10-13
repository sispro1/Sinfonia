
/****** Object:  StoredProcedure [dbo].[spConsultaArticuloExistenciaPorSucursal]    Script Date: 26/07/2018 11:16:01 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-27
-- Description:	Consulta de Articulo Existencia por Sucursal
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloExistenciaPorSucursal]
	@id_articulo AS	int,
	@id_sucursal AS	int
AS
BEGIN
	SELECT 
		al.id_almacen,
		al.clave as clave_almacen,
		al.nombre as nombre_almacen,
		a.existencia_actual,
		a.ubicacion
	FROM
		articulo_existencia a
	INNER JOIN almacen al ON al.id_almacen = a.id_almacen
	INNER JOIN sucursal s ON s.id_sucursal = al.id_sucursal
	WHERE
		a.id_articulo = @id_articulo and s.id_sucursal = @id_sucursal
END
GO


