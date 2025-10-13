
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 28.mayo.2018
-- Description:	Consulta usuario por clave
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUsuarioPorClave]
	@clave as varchar
AS
BEGIN
	SELECT * FROM usuario WHERE clave = @clave
END