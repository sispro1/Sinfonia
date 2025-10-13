GO

/****** Object:  StoredProcedure [dbo].[spConsultaArticuloOferta]    Script Date: 09/08/2018 17:55:18 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-09
-- Description:	Consulta si un articulo solo puede venderse a unidades de compra
-- =============================================

CREATE PROCEDURE [dbo].[spConsultaVentaSoloUnidadCompra]
    @idArticulo AS	INT,
	@idSucursal	AS	INT
AS
BEGIN
    DECLARE @res	AS	BIT;
	SELECT @res = (CASE WHEN COUNT(a.id_articulo_sucursal_mayoreo) = 0 THEN 0 ELSE 1 END) FROM articulo_sucursal_mayoreo a WHERE id_articulo = @idArticulo AND id_sucursal = @idSucursal;
	SELECT @res AS ventaSoloUnidadCompra;
END
GO


