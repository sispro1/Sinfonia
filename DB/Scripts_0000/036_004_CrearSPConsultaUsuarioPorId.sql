
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 28.mayo.2018
-- Description:	Consulta usuario por id
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUsuarioPorId]
	@id as int
AS
BEGIN
	SELECT * FROM usuario WHERE id_usuario = @id
END