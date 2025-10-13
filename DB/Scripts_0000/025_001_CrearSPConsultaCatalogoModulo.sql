
/**Marco Gonzalez**/
/****** Object:  StoredProcedure [dbo].[spConsultaCatalogoModulo]    Script Date: 24/05/2018 13:16:48 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[spConsultaCatalogoModulo]
AS
BEGIN
	SELECT 
		id_modulo,
		nombre,
		ISNULL(descripcion,'') AS descripcion,
		fecha_alta
	FROM 
		modulo
END

GO


