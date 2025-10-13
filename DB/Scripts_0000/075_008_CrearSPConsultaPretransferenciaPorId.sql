SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saul Cruces
-- Create date: 22.junio.2018
-- Description:	Consultar pretransferencia por id
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaPretransferenciaPorId]
	@idPretransferencia as int
AS
BEGIN
	SELECT [fecha_registro]
		  ,ISNULL([folio], '') AS 'folio'
		  ,[id_sucursal_origen]
		  ,[observaciones]
	  FROM [pretransferencia]
	  WHERE [id_pretransferencia] = @idPretransferencia
END