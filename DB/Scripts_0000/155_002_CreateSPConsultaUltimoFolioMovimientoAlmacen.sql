
/****** Object:  StoredProcedure [dbo].[spConsultaUltimoFolioMovimientoAlmacen]    Script Date: 27/10/2018 12:54:14 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 27 octubre 2018
-- Description:	Consulta ultimo folio de movimiento almacen
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUltimoFolioMovimientoAlmacen]
	@idMovimientoAlmacenTipo as int
AS
BEGIN	
	select top 1 folio from movimiento_almacen where id_movimiento_almacen_tipo = @idMovimientoAlmacenTipo order by fecha_registro desc;
END
GO


