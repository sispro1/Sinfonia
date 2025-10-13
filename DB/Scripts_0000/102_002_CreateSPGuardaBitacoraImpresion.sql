

/****** Object:  StoredProcedure [dbo].[spGuardaBitacoraImpresion]    Script Date: 26/07/2018 06:55:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-23
-- Description:	Guardar Bitacora de Impresion
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaBitacoraImpresion]
			@id_usuario as int
           ,@id_modulo as int
           ,@referencia as nvarchar(20)
AS
BEGIN
	Declare @id decimal;
	INSERT INTO [dbo].[bitacora_impresion]
           ([id_usuario]
           ,[id_modulo]
           ,[referencia]
           ,[contador]
           ,[fecha])
     VALUES
           (@id_usuario
           ,@id_modulo
           ,@referencia
           ,1
           ,GETDATE())
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_bitacora_impresion'

END
GO


