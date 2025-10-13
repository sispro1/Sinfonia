
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 10.mayo.2018
-- Description:	Consulta todo lo activo de la tabla denominacion
-- =============================================
CREATE PROCEDURE spConsultaCatalogoCompletoDenominacion
AS
BEGIN
	SELECT * FROM denominacion WHERE activo = 1
END
GO