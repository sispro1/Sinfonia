SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 27.julio.2019
-- Description:	SP obtener lista de modulos con su nivel de seguridad
-- =============================================
ALTER PROCEDURE [dbo].[spObtenerListaModuloNivelSeguridad]
AS
BEGIN
	SELECT [id_nivel_seguridad]
		  ,mns.[id_modulo]
		  ,m.[descripcion]
	  FROM [dbo].[modulo_nivel_seguridad] mns
	  LEFT JOIN [dbo].[modulo] m ON m.[id_modulo] = mns.[id_modulo]
	  ORDER BY m.[descripcion] ASC
END
