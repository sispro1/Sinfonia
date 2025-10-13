

/****** Object:  StoredProcedure [dbo].[spGuardarLineaDeNegocio]    Script Date: 17/05/2018 01:21:19 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarLineaDeNegocio]
	@descripcion as nvarchar(50),
	@clave as nvarchar(50)
AS
BEGIN
	INSERT INTO linea_negocio (clave,descripcion,fecha_alta, activo) VALUES(@clave, @descripcion,GETDATE(), 1)

	SELECT * FROM linea_negocio WHERE clave = @clave
END
GO


