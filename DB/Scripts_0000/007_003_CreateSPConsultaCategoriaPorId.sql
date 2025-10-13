
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.mayo.2018
-- Description:	Consulta categoria por ID
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCategoriaPorId]
	@id as int
AS
BEGIN
	SELECT * FROM categoria WHERE id_categoria = @id
END