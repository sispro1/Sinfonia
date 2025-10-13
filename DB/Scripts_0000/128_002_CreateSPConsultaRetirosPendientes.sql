USE [pv_sinfonia]
GO

/****** Object:  StoredProcedure [dbo].[spConsultaRetirosPendientes]    Script Date: 01/09/2018 12:01:14 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-01
-- Description:	Consultar los movimientos de caja de retiro de billetes pendientes 
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaRetirosPendientes]
	@id_sucursal  as int,
	@id_movimiento_caja_tipo as int,
	@id_movimiento_caja_concepto as int
AS
BEGIN
	SELECT 
		mc.id_movimiento_caja,
		c.no_caja,
		mc.folio,
		mc.fecha_registro,
		(mc.importe_total * -1) as importe_total 
	 FROM movimiento_caja mc INNER JOIN caja c ON mc.id_caja = c.id_Caja
		WHERE mc.id_movimiento_caja_tipo = @id_movimiento_caja_tipo 
		AND mc.id_movimiento_caja_concepto = @id_movimiento_caja_concepto 
		AND mc.id_tira_banco IS NULL
		AND mc.id_sucursal = @id_sucursal
END
GO


