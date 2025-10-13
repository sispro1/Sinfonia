
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 24.mayo.2018
-- Description:	Consultar cliente por id
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaClientePorId]
	@id as int
AS
BEGIN
	SELECT * FROM cliente WHERE id_cliente = @id
END