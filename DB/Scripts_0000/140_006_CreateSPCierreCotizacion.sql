

/****** Object:  StoredProcedure [dbo].[spCierreCotizaciones]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Cotizaciones
-- =============================================
CREATE PROCEDURE [dbo].[spCierreCotizaciones]
	@fecha as date
AS
BEGIN
	delete from cotizacion_detalle where id_cotizacion in(select id_cotizacion from cotizacion where fecha_registro < @fecha);
	delete from cotizacion where fecha_registro < @fecha;
END
GO


