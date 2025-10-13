GO
/****** Object:  StoredProcedure [dbo].[spGuardaCategoria]    Script Date: 27/07/2019 01:47:05 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-07-27
-- Description:	Inserta o actualiza nivel de seguridad
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarConfiguracionSeguridad]
	@idNivelSeguridad INT,
	@intervalo INT
AS
BEGIN
	UPDATE
		nivel_seguridad
	SET
		intervalo_toma = @intervalo,
		fecha_modificacion = GETDATE()
	WHERE
		id_nivel_seguridad = @idNivelSeguridad
END
