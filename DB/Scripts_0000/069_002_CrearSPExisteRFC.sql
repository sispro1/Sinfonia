USE [pv_sinfonia]
GO

/****** Object:  StoredProcedure [dbo].[spConsultarSucursalPorDescripcion]    Script Date: 15/06/2018 19:41:59 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date:	2018-06-15
-- Description:	Busca si un RFC ya está dado de alta
-- =============================================
CREATE PROCEDURE [dbo].[spExisteRFC]
	@rfc as nvarchar(50)
AS
BEGIN
	DECLARE @idDatos AS INT;
	SET @idDatos = 0;
	SELECT @idDatos = id_datos_facturacion FROM datos_facturacion WHERE rfc = @rfc
	SELECT CASE WHEN @idDatos > 0 THEN 1 ELSE 0 END AS existe;
END
GO


