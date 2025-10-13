
/****** Object:  StoredProcedure [dbo].[spConsultaInfoFormatoDesgloce]    Script Date: 05/09/2018 04:03:42 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-05
-- Description:	Consulta formato desgloce de caja
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaInfoFormatoDesgloce]
	@idMovimientoCaja as int
AS
BEGIN
select md.id_movimiento_caja_desglose,
	d.descripcion as denominacion,
	md.cantidad as cantidad,
	(md.cantidad * d.monto) as total

 from movimiento_caja_desglose md
 inner join denominacion d on d.id_denominacion = md.id_denominacion
	where md.id_movimiento_caja = @idMovimientoCaja;

END
GO


