
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 23 junio 2018
-- Description:	Consulta de Pretranferencia por folio
-- =============================================
CREATE PROCEDURE spConsultaPretransferenciaPorFolio
	@folio as nvarchar(10)
AS
BEGIN
	
	SELECT * FROM pretransferencia where folio = @folio;
END
GO
