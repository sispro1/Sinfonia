

/****** Object:  StoredProcedure [dbo].[spActualizaFacturacionVenta]    Script Date: 27/12/2018 07:57:50 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-12-27
-- Description:	Actualiza el id de facturacion en las ventas
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaFacturacionVenta]
	@folios as varchar(800),
	@idFacturacion as int
AS
BEGIN

	UPDATE movimiento_almacen SET id_facturacion = @idFacturacion where folio in(select Value from funcListToTableString(@folios,','))

END


GO


