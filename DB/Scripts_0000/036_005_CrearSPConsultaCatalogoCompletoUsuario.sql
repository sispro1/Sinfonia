
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 28.mayo.2018
-- Description:	Consulta catalogo completo usuario
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoUsuario]
AS
BEGIN
	SELECT * FROM usuario WHERE activo = 1
END