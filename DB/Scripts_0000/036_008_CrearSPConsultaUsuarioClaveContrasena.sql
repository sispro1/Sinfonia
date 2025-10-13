
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 28.mayo.2018
-- Description:	Consulta login
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUsuarioClaveContrasena]
	@clave as varchar,
	@contrasena as varchar
AS
BEGIN
	SELECT * FROM usuario WHERE clave = @clave AND contrasena = @contrasena
END