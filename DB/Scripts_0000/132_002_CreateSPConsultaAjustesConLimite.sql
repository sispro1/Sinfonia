
/****** Object:  StoredProcedure [dbo].[spConsultaAjustesConLimite]    Script Date: 05/09/2018 11:59:27 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-05
-- Description:	Consultar los movimientos de caja de retiro 
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaAjustesConLimite]
	@id_sucursal  as int,
	@id_movimiento_caja_tipo as int,
	@limite as int
AS
BEGIN
	SELECT TOP (@limite)
		mc.id_movimiento_caja,
		c.no_caja,
		mc.folio,
		mc.fecha_registro,
		mc.importe_total 
	 FROM movimiento_caja mc INNER JOIN caja c ON mc.id_caja = c.id_Caja
		WHERE mc.id_movimiento_caja_tipo = @id_movimiento_caja_tipo
		AND mc.id_sucursal = @id_sucursal ORDER BY mc.fecha_registro DESC
END

GO


