SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date:	15.julio.2019
-- Description:	SP para obtener huella
-- =============================================
CREATE PROCEDURE [dbo].[spObtenerUsuarioHuella]
	@idUsuario AS int
AS
BEGIN
	SELECT [id_usuario_huella]
		  ,[id_usuario]
		  ,[id_sucursal]
		  ,[huella]
		  ,[fecha_alta]
		  ,[id_usuario_alta]
		  ,[activa]
	  FROM [dbo].[usuario_huella]
	  WHERE [id_usuario] = @idUsuario
END