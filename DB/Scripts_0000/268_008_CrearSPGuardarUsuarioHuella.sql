SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date:	15.julio.2019
-- Description:	SP para obtener huella
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarUsuarioHuella]
	@idUsuario AS int,
	@idSucursal AS int,
	@huella AS nvarchar(MAX),
	@idUsuarioAlta AS int,
	@activa AS bit
AS
BEGIN
	INSERT INTO [dbo].[usuario_huella]
           ([id_usuario]
           ,[id_sucursal]
           ,[huella]
           ,[fecha_alta]
           ,[id_usuario_alta]
           ,[activa])
     VALUES
           (@idUsuario
			,@idSucursal
			,@huella
			,GETDATE()
			,@idUsuarioAlta
			,@activa)
END