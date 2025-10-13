GO

/****** Object:  StoredProcedure [dbo].[spGuardarBanco]    Script Date: 17/08/2018 13:22:46 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-08-17
-- Description:	Guarda recetas
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarRecetaVenta]
	@listaRecetas	AS	RecetaVentaType READONLY
AS
BEGIN

	DECLARE @idSucursal					AS	INT;
	DECLARE @idMovimientoAlmacenDetalle AS	INT;
	DECLARE @idVenta					AS	INT;
	DECLARE @idArticulo					AS	INT;
	DECLARE @folioReceta				AS	NVARCHAR(20);
	DECLARE @cedulaProfesional			AS	NVARCHAR(20);
	DECLARE @observaciones				AS	NVARCHAR(200);
	DECLARE @idUsuarioLogueado			AS	INT;


	DECLARE recetaCursor CURSOR FOR
	SELECT * FROM @listaRecetas

	OPEN recetaCursor
	FETCH NEXT FROM recetaCursor
	INTO @idSucursal, @idMovimientoAlmacenDetalle, @idVenta, @idArticulo, @folioReceta, @cedulaProfesional, @observaciones, @idUsuarioLogueado


	WHILE @@FETCH_STATUS = 0
	BEGIN

		INSERT INTO
			receta_venta
		VALUES(
			@idSucursal,
			@idMovimientoAlmacenDetalle,
			@idVenta,
			@idArticulo,
			@folioReceta,
			@cedulaProfesional,
			@observaciones,
			GETDATE(),
			@idUsuarioLogueado
		)


		FETCH NEXT FROM recetaCursor
		INTO @idSucursal, @idMovimientoAlmacenDetalle, @idVenta, @idArticulo, @folioReceta, @cedulaProfesional, @observaciones, @idUsuarioLogueado
	END

	SELECT 'OK' AS respuesta
	
END
GO


