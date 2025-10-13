

/****** Object:  StoredProcedure [dbo].[spActualizaSubcategoria]    Script Date: 17/05/2018 11:14:34 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaSubcategoria]
	@activo as tinyint,
	@idCat as int,
	@clave as nvarchar(50)
AS
BEGIN
	UPDATE subcategoria SET activo = @activo, id_categoria = @idCat where clave = @clave
	SELECT * FROM subcategoria where clave = @clave
END

GO


