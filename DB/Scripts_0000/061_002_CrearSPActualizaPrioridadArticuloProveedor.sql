GO

/****** Object:  StoredProcedure [dbo].[spActualizaArticuloProveedor]    Script Date: 11/06/2018 13:05:12 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-06-11
-- Description:	actualiza la prioridad del proveedor articulo
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaPrioridadArticuloProveedor]
	@idArticuloProveedor	AS	INT,
	@prioridad				AS	INT
AS
BEGIN
	UPDATE 
		articulo_proveedor
	SET 
		prioridad = @prioridad
	WHERE 
		id_articulo_proveedor = @idArticuloProveedor

	SELECT 
		id_articulo_proveedor 
	FROM 
		articulo_proveedor 
	WHERE 
		id_articulo_proveedor = @idArticuloProveedor
END
GO


