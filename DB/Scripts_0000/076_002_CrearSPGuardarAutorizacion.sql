GO

/****** Object:  StoredProcedure [dbo].[spConsultaAutorizacion]    Script Date: 22/06/2018 13:58:11 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:			Marco Gonzalez
-- Create date:		2018/06/22
-- Description:		Guarda Autorizacion dada
-- =============================================

CREATE PROCEDURE [dbo].[spGuardarAutorizacion]
	@idUsuario	AS	INT,
	@idPermiso	AS	INT,
	@idModulo	AS	INT,
	@idPerfil	AS	INT,
	@idCaja		AS	INT
AS
BEGIN

	DECLARE @vIDPerModPer	AS	INT;
	DECLARE @fecha AS	DATETIME;

	SELECT @fecha = GETDATE();

	SELECT @vIDPerModPer =  id_perf_mod_perm FROM perfil_modulo_permiso WHERE id_perfil = @idPerfil AND id_modulo = @idModulo AND id_permiso = @idPermiso;

	INSERT INTO autorizacion
	VALUES(
		@idUsuario,
		@idPerfil,
		@vIDPerModPer,
		@idCaja,
		@fecha
	)
	SELECT id_autorizacion FROM autorizacion WHERE fecha_autorizacion = @fecha;
END
GO


