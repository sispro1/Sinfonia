

/****** Object:  StoredProcedure [dbo].[spActualizarLineaDeNegocio]    Script Date: 17/05/2018 01:41:15 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarLineaDeNegocio]
	@activo as tinyint,
	@clave as nvarchar(50)
AS
BEGIN

	UPDATE linea_negocio SET activo = @activo WHERE clave = @clave

	SELECT * FROM linea_negocio WHERE clave = @clave
END
GO


