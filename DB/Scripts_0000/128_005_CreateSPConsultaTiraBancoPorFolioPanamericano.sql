
/****** Object:  StoredProcedure [dbo].[spConsultaTiraBancoPorFolioPanamericano]    Script Date: 04/09/2018 12:12:59 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-03
-- Description:	Consulta de tira de banco por folio Panamericano
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaTiraBancoPorFolioPanamericano]
	@folioPanamericano as nvarchar(20)
AS
BEGIN
	SELECT [id_tira_banco]
      ,[id_sucursal]
      ,[id_caja]
      ,[id_folio_inicial]
      ,[folio_inicial]
      ,[id_folio_final]
      ,[folio_final]
      ,[monto_total]
      ,[folio_panamericano]
      ,[observaciones]
      ,[fecha_registro]
      ,[id_usuario_logueado]
      ,[id_usuario_autorizo]
  FROM [dbo].[tira_banco] WHERE folio_panamericano = @folioPanamericano
END
GO


