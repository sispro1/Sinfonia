
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.mayo.2018
-- Description:	Consulta caja por nombre
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCajaPorNombre]
	@nombre as varchar
AS
BEGIN
	SELECT * FROM caja WHERE nombre = @nombre
END