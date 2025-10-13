/****** Object:  StoredProcedure [dbo].[spConsultaMovimientoCajaConceptoPorTipo]    Script Date: 19/08/2018 11:56:37 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 19/08/2018
-- Description:	Consulta MovimientoCajaConcepto por MovimientoCajaTipo
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaMovimientoCajaConceptoPorTipo]
	@tipo as int
AS
BEGIN
	SELECT * FROM movimiento_caja_concepto WHERE id_movimiento_caja_tipo = @tipo
END
GO


