SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Marco Gonzalez
-- Create date:		2018/06/22
-- Description:		Actualiza huella
-- =============================================

CREATE PROCEDURE [dbo].[spActualizarUsuarioHuella]
	@idUsuario	AS	int,
	@idSucursal	AS	int,
	@huella		AS	nvarchar(MAX),
	@idULog		AS	int
AS
BEGIN
	DECLARE @nReg AS int

	SELECT @nReg = COUNT(*) FROM [dbo].[usuario_huella] WHERE [id_usuario] = @idUsuario

	IF @nReg = 0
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
				   ,@idULog
				   ,1)
	ELSE
		UPDATE [dbo].[usuario_huella]
		   SET [huella] = @huella
		 WHERE [id_usuario] = @idUsuario
END
