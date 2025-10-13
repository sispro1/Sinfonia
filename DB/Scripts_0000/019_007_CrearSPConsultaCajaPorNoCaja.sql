
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 17.mayo.2018
-- Description:	Consulta caja por numero de caja
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCajaPorNoCaja]
	@noCaja as int
AS
BEGIN
	SELECT * FROM caja WHERE no_caja = @noCaja
END