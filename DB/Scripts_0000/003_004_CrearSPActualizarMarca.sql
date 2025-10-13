
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 09.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[sp_actualizarMarca]
	@clave as nvarchar(100),
	@descripcion as nvarchar(100),
	@activo as int
AS
BEGIN
	Declare @mensaje varchar(20);
	UPDATE Marca SET	descripcion=@descripcion, 
						activo= @activo
	WHERE clave= @clave
	set @mensaje = 'Ok'

	SELECT	id_marca,
			@mensaje AS mensaje 
			FROM marca 
			WHERE clave= @clave
END