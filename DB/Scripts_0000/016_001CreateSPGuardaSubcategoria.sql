
/****** Object:  StoredProcedure [dbo].[spGuardaSubcategoria]    Script Date: 17/05/2018 11:14:34 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaSubcategoria]
	@desc as nvarchar(50),
	@idCat as int,
	@clave as nvarchar(50)
AS
BEGIN

	INSERT INTO subcategoria (id_categoria,clave,descripcion,fecha_alta,activo) VALUES (@idCat,@clave,@desc,GETDATE(),1)

	SELECT * FROM subcategoria WHERE clave = @clave
END

GO


