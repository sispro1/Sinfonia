
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 24.mayo.2018
-- Description:	Consultar catálogo cliente
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaCatalogoCompletoCliente]
AS
BEGIN
	SELECT * FROM cliente
END