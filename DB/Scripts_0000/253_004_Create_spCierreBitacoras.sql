--=============================================
-- Author:		Carolina franco
-- Create date: 2019-06-19
-- Description:	Eliminar registros de articulo oferta
-- =============================================

CREATE PROCEDURE [dbo].[spCierreBitacoras]
	@bitImpre AS INT, --0=No borrar, 1=Borrar
	@bitAuto AS INT --0=No borrar, 1=Borrar
AS
BEGIN
	IF @bitImpre = 1
	BEGIN
		DELETE FROM bitacora_impresion 
		DBCC CHECKIDENT (bitacora_impresion, RESEED,0)
	END

	IF @bitAuto = 1
	BEGIN
		DELETE FROM autorizacion
		DBCC CHECKIDENT (autorizacion, RESEED,0)
	END

	SELECT 'OK' AS resp
END