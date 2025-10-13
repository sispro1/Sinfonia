

/****** Object:  StoredProcedure [dbo].[spConsultaLineaDePagoPorId]    Script Date: 17/05/2018 10:06:06 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[spConsultaLineaDePagoPorId]
	@id as int
AS
BEGIN
	SELECT * FROM linea_negocio WHERE id_linea_negocio = @id
END
GO


