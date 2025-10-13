SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Carlos Negrete
-- Create date: 24.mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarCatalogoTipodeCaja]
AS
BEGIN
	SELECT * FROM tipo_caja 
END