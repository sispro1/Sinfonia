

/****** Object:  StoredProcedure [dbo].[spCierreBitacoraImpresion]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Bitacora Impresion
-- =============================================
CREATE PROCEDURE [dbo].[spCierreBitacoraImpresion]

AS
BEGIN
	delete from bitacora_impresion
END
GO


