
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 24.mayo.2018
-- Description:	Guarda cliente y consulta el ID
-- =============================================
Create PROCEDURE [dbo].[spActualizaCliente]
	@idCliente as int,
	@nombre as nvarchar(200),
	@observaciones as nvarchar(510),
	@idFormaPago as int,
	@tel1 as nvarchar(40),
	@idDatosFacturacion as int,
	@activo as int 
AS
BEGIN
Declare @id decimal;
	UPDATE cliente SET nombre = @nombre, observaciones = @observaciones,
		id_forma_pago = @idFormaPago, telefono1 = @tel1, id_datos_facturacion = @idDatosFacturacion, activo = @activo
	WHERE id_cliente = @idCliente
	set @id = @@IDENTITY;
	
	SELECT id_datos_facturacion from cliente where Cast(@id as int) = id_cliente
END