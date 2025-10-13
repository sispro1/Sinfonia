GO

/****** Object:  StoredProcedure [dbo].[spConsultaCajaPorId]    Script Date: 07/06/2018 3:18:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 07.mayo.2018
-- Description:	Consulta perfil por ID
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaPerfilPorId]
	@idPerfil as int
AS
BEGIN
	SELECT 
		id_perfil,
		nombre
	FROM 
		perfil 
	WHERE 
		id_perfil = @idPerfil
END
GO


