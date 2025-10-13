

/****** Object:  StoredProcedure [dbo].[spActualizaBitacoraImpresion]    Script Date: 26/07/2018 06:55:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-07-23
-- Description:	Actualiza Bitacora de Impresion
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaBitacoraImpresion]
			@id_bitacora_impresion as int
			,@id_usuario as int
           ,@id_modulo as int
           ,@referencia as nvarchar(20)
		   ,@contador as int
AS
BEGIN
	UPDATE [dbo].[bitacora_impresion]
		SET [id_usuario] = @id_usuario
		  ,[id_modulo] = @id_modulo
		  ,[referencia] = @referencia
		  ,[contador] = @contador
	WHERE [id_bitacora_impresion] = @id_bitacora_impresion
	
	SELECT * FROM bitacora_impresion WHERE id_bitacora_impresion = @id_bitacora_impresion

END
GO


