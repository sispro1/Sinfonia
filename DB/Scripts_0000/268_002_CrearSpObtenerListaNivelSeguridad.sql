SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 27.julio.2019
-- Description:	SP obtener lista de niveles de seguridad
-- =============================================
CREATE PROCEDURE [dbo].[spObtenerListaNivelSeguridad]
	@idSucursal AS int
AS
BEGIN
	SELECT [id_nivel_seguridad]
		  ,[id_sucursal]
		  ,[nombre]
		  ,[intervalo_toma]
		  ,[fecha_alta]
		  ,[fecha_modificacion]
	  FROM [dbo].[nivel_seguridad]
	  WHERE [id_sucursal] = @idSucursal
END
