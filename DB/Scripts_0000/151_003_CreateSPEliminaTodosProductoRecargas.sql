GO

/****** Object:  StoredProcedure [dbo].[spEliminaTodosProductoRecarga]    Script Date: 03/09/2018 12:53:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-10-16
-- Description:	Elimina los productos de Recargas
-- =============================================
CREATE PROCEDURE [dbo].[spEliminaTodosProductoRecarga]
AS
BEGIN
	delete from producto_recargas;
	DBCC CHECKIDENT (producto_recargas, RESEED,1)
END
GO


