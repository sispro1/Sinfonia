
/****** Object:  StoredProcedure [dbo].[spConsultaMovimientoAlmacenPorFacturacionYTipo]    Script Date: 25/06/2018 12:23:15 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 25 junio 2018
-- Description:	Consulta de Movimiento de Almacen por facturacion y tipo de movimiento
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaMovimientoAlmacenPorFacturacionYTipo]
	@idFacturacion as nvarchar(40),
	@idMovimientoTipo as int
AS
BEGIN
	
	SELECT * FROM movimiento_almacen where id_facturacion = @idFacturacion and id_movimiento_almacen_tipo = @idMovimientoTipo;
END
GO


