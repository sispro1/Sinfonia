
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 18.mayo.2018
-- Description:	Consulta unidad de medida por ID
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUnidadMedidaPorId]
	@id as int
AS
BEGIN
	SELECT * FROM unidad_medida WHERE id_unidad_medida = @id
END