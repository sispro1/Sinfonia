-- =============================================
-- Author:		Carolina Franco
-- Create date: 2019-05-11
-- Description:	Consulta los productos de 
--				Recargas solamente con clave
-- =============================================
-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-10-16
-- Description:	Consulta los productos de Recargas
-- =============================================
ALTER PROCEDURE [dbo].[spConsultaCatalogoProductoRecarga]
AS
BEGIN
	SELECT * FROM producto_recargas WHERE clave IS NOT NULL AND compania IS NOT NULL;
END
