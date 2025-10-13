SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:      CARLOS NEGRETE
-- Create date: 30.05.2018
-- Description: SP
-- =============================================
CREATE PROCEDURE [dbo].[sp_buscarDatosFacturacionPorRazon]
    @razon as nvarchar(10)
AS
BEGIN
    SELECT * FROM datos_facturacion WHERE razon_social = @razon
END