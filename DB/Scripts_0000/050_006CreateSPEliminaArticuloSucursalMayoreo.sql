
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Elimina articulo_sucursal_mayoreo
-- =============================================
CREATE PROCEDURE spEliminaArticuloSucursalMayoreo
	@id as int
AS
BEGIN
	DELETE FROM [dbo].[articulo_sucursal_mayoreo]
      WHERE id_articulo_sucursal_mayoreo = @id
END
GO
