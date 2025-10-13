SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[spConsultarBancoPorId]
	@id as int
AS
BEGIN
	SELECT * FROM banco WHERE id_banco = @id
END
GO


