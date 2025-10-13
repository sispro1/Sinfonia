GO

/****** Object:  StoredProcedure [dbo].[spConsultaCatalogoCompletoUsuario]    Script Date: 29/05/2018 12:27:34 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoPerfil]
AS
BEGIN
	SELECT 
		id_perfil,
		nombre
	FROM
		perfil
END
GO


