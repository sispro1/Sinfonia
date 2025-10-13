
/****** Object:  StoredProcedure [dbo].[spConsultaOrdenCompraVigentePorProveedor]    Script Date: 25/06/2018 10:32:53 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 25 junio 2018
-- Description:	Consulta de Ordenes de Compra por proveedor
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaOrdenCompraVigentePorProveedor]
	@idProveedor as int
AS
BEGIN
	
	SELECT * FROM orden_compra where id_proveedor = @idProveedor and getDate() < fecha_fin_vigencia and fecha_cancelado is null;
END
GO


