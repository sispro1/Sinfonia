
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		CARLOS NEGRETE
-- Create date: 22.05.2018
-- Description:	SP
-- =============================================
Create PROCEDURE [dbo].[sp_buscarDatosFacturacionPorId]
	@id as int
AS
BEGIN
	SELECT * FROM datos_facturacion WHERE id_datos_facturacion = @id
END