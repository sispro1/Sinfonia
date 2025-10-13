-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-04-17
-- Description:	Agregar permiso eliminar forma pago
-- =============================================
INSERT INTO permiso VALUES('eliminar_forma_pago', GETDATE(), 'EliminarFormaPago')
DECLARE @idPermiso AS INT
SELECT @idPermiso  = @@IDENTITY
IF(@idPermiso IS NOT NULL)
BEGIN
	INSERT INTO modulo_permiso VALUES(49,@idPermiso)--PV SUPER
	INSERT INTO modulo_permiso VALUES(50,@idPermiso)-- PV MAYOREO
END