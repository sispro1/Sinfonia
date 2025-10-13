
/****** Object:  StoredProcedure [dbo].[spConsultaFacturacionPorFolio]    Script Date: 24/06/2018 12:55:17 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 24 junio 2018
-- Description:	Consulta de Facturacion por folio
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaFacturacionPorFolio]
	@folio as nvarchar(40)
AS
BEGIN
	
	SELECT * FROM facturacion where folio_fiscal = @folio;
END

GO


