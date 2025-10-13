
/****** Object:  StoredProcedure [dbo].[spConsultaPretransferenciaDetallePorIdPretransferencia]    Script Date: 27/06/2018 11:21:42 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 27 junio 2018
-- Description:	Consulta de Orden Compra Detalle pendientes por Orden de Compra
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaPretransferenciaDetallePorIdPretransferencia]
	@idPretransferencia as int
AS
BEGIN	
	SELECT pd.id_pretransferencia_detalle,a.id_articulo, a.desc_mayoreo FROM pretransferencia_detalle pd INNER JOIN articulo a ON a.id_articulo = pd.id_articulo WHERE pd.id_pretransferencia = @idPretransferencia;
END
GO


