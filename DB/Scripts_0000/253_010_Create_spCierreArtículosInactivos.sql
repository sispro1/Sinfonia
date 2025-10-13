--=============================================
-- Author:		Carolina franco
-- Create date: 2019-06-21
-- Description:	Eliminar registros de articulo oferta
-- =============================================

CREATE PROCEDURE [dbo].[spCierreArticulosInactivos]
	@artConfig AS INT --1=Inactivos, 2=Ninguno
AS
BEGIN
	/* Articulo Inactivos */
	IF @artConfig = 1
	BEGIN
		DELETE articulo_sucursal_mayoreo WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		DELETE articulo_proveedor WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		DELETE articulo_precio WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		DELETE articulo_oferta WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		DELETE articulo_existencia WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		DELETE articulo_equivalente WHERE id_articulo in (SELECT id_articulo FROM articulo WHERE activo = 0)
		UPDATE articulo SET id_articulo_adicionales = 1 WHERE activo = 0
		DELETE FROM articulo_adicionales WHERE id_articulo_adicionales in 
		(
			select	
				aa.id_articulo_adicionales
			from
				articulo as a right join articulo_adicionales as aa on a.id_articulo_adicionales = aa.id_articulo_adicionales
			where
				a.id_articulo IS NULL
		)
		DELETE FROM articulo WHERE activo = 0
	END 

	SELECT 'OK' AS resp
END