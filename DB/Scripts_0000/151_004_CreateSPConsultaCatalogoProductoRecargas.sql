GO

/****** Object:  StoredProcedure [dbo].[spConsultaCatalogoProductoRecarga]    Script Date: 03/09/2018 12:53:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-10-16
-- Description:	Consulta los productos de Recargas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoProductoRecarga]
AS
BEGIN
	select * from producto_recargas;
END
GO


