SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 27.julio.2019
-- Description:	SP actualizar nivel de seguridad de un módulo
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarModuloNivelSeguridad]
	@idMod AS int,
	@idNivSeg AS int
AS
BEGIN
	UPDATE [dbo].[modulo_nivel_seguridad]
	   SET [id_nivel_seguridad] = @idNivSeg
	 WHERE [id_modulo] = @idMod
END
