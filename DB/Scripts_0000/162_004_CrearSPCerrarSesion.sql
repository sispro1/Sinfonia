
CREATE PROCEDURE [dbo].spCerrarSesion
	@idCaja	as int
AS
BEGIN
	UPDATE
		caja 
	SET 
		sesion_abierta = 0
	WHERE 
		id_caja = @idCaja

	select @idCaja as idCaja
END