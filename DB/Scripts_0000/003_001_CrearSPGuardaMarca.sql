
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 09.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[sp_guardarMarca]
	@clave as nvarchar(100),
	@descripcion as nvarchar(100)
AS
BEGIN
Declare @mensaje varchar(20);

	INSERT INTO marca
	VALUES (@clave, @descripcion, GETDATE(), 1)
	
	set @mensaje = 'Ok'
	
	SELECT	@@IDENTITY AS 'id_marca',
			@mensaje AS mensaje;
END