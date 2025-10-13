

/****** Object:  StoredProcedure [dbo].[spCierreOrdenesCompra]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Orden de Compra
-- =============================================
CREATE PROCEDURE [dbo].[spCierreOrdenesCompra]
	@todas as tinyint
AS
BEGIN
	IF @todas = 1
	BEGIN
		delete from orden_compra_detalle;
		delete from orden_compra;
	END
	ELSE
	BEGIN
		delete from orden_compra_detalle where id_orden_compra in(select id_orden_compra from orden_compra where id_promovimiento_almacen_estado = 3);
		delete from orden_compra where id_promovimiento_almacen_estado = 3;
	END
	
END
GO


