
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.mayo.2018
-- Description:	Consulta categoria por descripción
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCategoriaPorDescripcion]
	@descripcion as nvarchar(100)
AS
BEGIN
	SELECT * FROM categoria WHERE descripcion = @descripcion
END