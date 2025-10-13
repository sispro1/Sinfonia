
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 18.mayo.2018
-- Description:	Consulta unidad de medida por clave SAT
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaUnidadMedidaPorClaveSAT]
	@claveSAT as nvarchar(10)
AS
BEGIN
	SELECT * FROM unidad_medida WHERE clave_sat = @claveSAT
END