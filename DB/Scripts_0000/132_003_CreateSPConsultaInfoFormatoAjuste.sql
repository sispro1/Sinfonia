
/****** Object:  StoredProcedure [dbo].[spConsultaInfoFormatoAjusteCaja]    Script Date: 05/09/2018 04:03:42 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-05
-- Description:	Consulta formato ajuste de caja
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaInfoFormatoAjusteCaja]
	@folio as nvarchar(12),
	@tipoMovimiento as int
AS
BEGIN
select mc.id_movimiento_caja,
	mc.id_movimiento_caja_tipo,
	mc.id_movimiento_caja_concepto,
	s.nombre as sucursal,
	c.nombre as cajero,
	mc.fecha_registro,
	c.no_caja,
	u.nombre as autorizo,
	mc.folio,
	mc.importe_total,
	mc.observaciones

 from movimiento_caja mc 
 inner join sucursal s on s.id_sucursal = mc.id_sucursal 
 inner join caja c on c.id_caja = mc.id_caja
 inner join usuario u on u.id_usuario = mc.id_usuario_autorizo
	where mc.folio = @folio and mc.id_movimiento_caja_tipo = @tipoMovimiento;

END
GO


