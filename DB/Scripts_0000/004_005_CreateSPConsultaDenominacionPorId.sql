
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 10.mayo.2018
-- Description:	Consulta denominación por ID
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaDenominacionPorId]
	@id as int
AS
BEGIN
	SELECT * FROM denominacion WHERE id_denominacion = @id
END