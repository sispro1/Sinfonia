

/****** Object:  StoredProcedure [dbo].[sp_buscarSubMarcaPorIdMarca]    Script Date: 25/05/2018 08:46:44 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Carlos Negrete
-- Create date: 14.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[sp_buscarSubMarcaPorIdMarca]
	@id as int
AS
BEGIN
	SELECT *  FROM submarca WHERE id_marca = @id and activo = 1
END
GO


