

/****** Object:  StoredProcedure [dbo].[spCierreCortesCaja]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Cortes de Caja
-- =============================================
CREATE PROCEDURE [dbo].[spCierreCortesCaja]

AS
BEGIN
	delete from cierre
END
GO


