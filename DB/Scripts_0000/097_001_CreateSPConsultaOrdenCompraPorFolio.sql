USE [pv_sinfonia]
GO

/****** Object:  StoredProcedure [dbo].[spConsultaOrdenCompraPorFolio]    Script Date: 24/07/2018 12:38:33 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 24.julio.2018
-- Description:	Consultar orden compra por Folio
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaOrdenCompraPorFolio]
	@folio as nvarchar(10)
AS
BEGIN
	SELECT *
	  FROM [orden_compra]
	  WHERE [folio] = @folio
END
GO


