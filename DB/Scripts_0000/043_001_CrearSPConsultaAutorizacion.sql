GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:			Marco Gonzalez
-- Create date:		30 Mayo 2018
-- Description:		Verifica si el perfil tiene el permiso en el modulo solicitado
-- =============================================

CREATE PROCEDURE [dbo].[spConsultaAutorizacion]
	@idModulo	AS	INT,
	@idPermiso	AS	INT,
	@idPerfil	AS	INT
AS
BEGIN

	DECLARE @vRegistros	AS	INT;

	SELECT @vRegistros = COUNT(*) FROM perfil_modulo_permiso WHERE id_perfil = @idPerfil AND id_modulo = @idModulo AND id_permiso = @idPermiso

	IF(@vRegistros = 0)
	BEGIN
		SELECT 0 AS autorizacion;
	END
	ELSE
	BEGIN
		SELECT 1 AS autorizacion;
	END
END

GO


