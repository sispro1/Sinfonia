GO
/****** Object:  StoredProcedure [dbo].[spGuardaCategoria]    Script Date: 27/07/2019 01:47:05 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-07-27
-- Description:	Consulta la configuracion de seguridad
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarConfiguracionSeguridad]
	@idSucursal INT
AS
BEGIN
	SELECT 
		*
	FROM
		configuracion_seguridad
	WHERE
		id_sucursal = @idSucursal
END
