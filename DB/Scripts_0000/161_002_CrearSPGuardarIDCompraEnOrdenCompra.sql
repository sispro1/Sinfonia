GO
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-11-07
-- Description:	Guarda el id_compra en la tabla orden_compra
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarIDCompraEnOrdenCompra]
	@idCompra	AS	INT,
	@idsOrdenes	AS	ListaIDs READONLY
AS
BEGIN
	UPDATE
		orden_compra
	SET
		id_compra = @idCompra
	FROM
		@idsOrdenes o
	WHERE
		orden_compra.id_orden_compra = o.id
END

GO


