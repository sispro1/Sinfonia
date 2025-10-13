/**Marco Gonzalez**/


/****** Object:  StoredProcedure [dbo].[spConsultaCatalogoPermiso]    Script Date: 24/05/2018 13:19:30 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[spConsultaCatalogoPermiso]
AS
BEGIN
	SELECT 
		id_permiso,
		nombre,
		fecha_alta
	FROM 
		permiso
END

GO


