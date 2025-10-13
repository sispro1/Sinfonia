

/****** Object:  StoredProcedure [dbo].[spConsultaBitacoraImpresionPorReferencia]    Script Date: 26/07/2018 06:55:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-23
-- Description:	Consulta Bitacora de Impresion por referencia
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaBitacoraImpresionPorReferencia]
           @referencia as nvarchar(20)
AS
BEGIN
	SELECT * FROM bitacora_impresion where referencia = @referencia

END
GO


