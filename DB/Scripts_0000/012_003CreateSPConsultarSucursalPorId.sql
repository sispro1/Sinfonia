
/****** Object:  StoredProcedure [dbo].[spConsultarSucursalPorId]    Script Date: 13/05/2018 01:35:40 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.mayo.2018
-- Description:	Consulta forma de pago por ID
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarSucursalPorId]
	@id as int
AS
BEGIN
	SELECT * FROM sucursal WHERE id_sucursal = @id
END

GO


