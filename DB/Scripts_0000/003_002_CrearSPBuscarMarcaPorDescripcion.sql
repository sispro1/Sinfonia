
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 09.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[sp_buscarMarcaPorDescripcion]
	@descripcion as nvarchar(100)
AS
BEGIN
Declare @mensaje varchar(20);
	set @mensaje = 'Ok'
	SELECT * ,@mensaje as mensaje FROM marca WHERE descripcion = @descripcion
END