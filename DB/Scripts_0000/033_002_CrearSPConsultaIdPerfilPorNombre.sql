/**Marco Gonzalez**/
GO

/****** Object:  StoredProcedure [dbo].[spConsultaIdPerfilPorNombre]    Script Date: 26/05/2018 0:45:46 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[spConsultaIdPerfilPorNombre]
	@nombre	AS	NVARCHAR(50)
AS
BEGIN
	DECLARE @idPerfil AS INT;

	SET @idPerfil = NULL;

	SELECT @idPerfil = id_perfil FROM perfil WHERE nombre = @nombre

	SELECT ISNULL(@idPerfil, 0) AS id_perfil
END

GO


