
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		CARLOS NEGRETE
-- Create date: 22.05.2018
-- Description:	SP
-- =============================================
create PROCEDURE [dbo].[sp_consultarCatalogoDatosFacturacion]
AS
BEGIN
	SELECT * FROM datos_facturacion 
END