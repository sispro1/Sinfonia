

/****** Object:  StoredProcedure [dbo].[spCierreFacturacion]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Facturacion
-- =============================================
CREATE PROCEDURE [dbo].[spCierreFacturacion]
	@fecha as date
AS
BEGIN
	update movimiento_almacen set id_consolidacion = null, id_facturacion = null where id_consolidacion in (select id_consolidacion from consolidacion where fecha_registro < @fecha);

	delete from facturacion where id_consolidacion in(select id_consolidacion from consolidacion where fecha_registro <@fecha);
	delete from consolidacion where fecha_registro < @fecha;	
END
GO


