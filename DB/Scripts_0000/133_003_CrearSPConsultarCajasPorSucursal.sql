SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 06.septiembre.2018
-- Description:	Cambiar valor es_entrada para Retiro y Gasto
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarCajasPorSucursal]
	@idSucursal AS INT
AS
BEGIN
	SELECT id_caja, nombre FROM caja
	WHERE id_sucursal = @idSucursal AND activo = 1
END