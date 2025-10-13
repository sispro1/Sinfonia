GO

/****** Object:  StoredProcedure [dbo].[spObtenerNombreSecuencia]    Script Date: 12/03/2019 08:57:32 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-12
-- Description:	Obtiene consecutivo para movimiento de almacen, de caja o la consolidación
-- =============================================
CREATE PROCEDURE [dbo].[spObtenerSiguienteConsecutivoMovimientos]
	@idOrigen AS int,
	@idSucursal AS int,
	@idCaja AS int,
	@origenConsecutivo	AS	int,
	@siguienteNumero AS nvarchar(max) OUTPUT
AS
BEGIN
	--DATO DE ORIGEN CONSECUTIVO
	--1: Movimiento Almacen
	--2: Movimiento Caja
	--3: Consolidacion
	DECLARE @max AS INT
	SET @max = 0
	IF(@origenConsecutivo = 1)
	BEGIN
		SELECT @max = MAX(consecutivo) FROM movimiento_almacen WHERE id_sucursal = @idSucursal AND id_caja = @idCaja AND id_movimiento_almacen_tipo = @idOrigen
	END
	ELSE IF(@origenConsecutivo = 2)
	BEGIN
		SELECT @max = MAX(consecutivo) FROM movimiento_caja WHERE id_sucursal = @idSucursal AND id_caja = @idCaja AND id_movimiento_caja_tipo = @idOrigen
	END
	ELSE IF(@origenConsecutivo = 3)
	BEGIN
		SELECT @max = MAX(consecutivo) FROM consolidacion WHERE id_sucursal = @idSucursal
	END
	SET @max = @max + 1
	SET @siguienteNumero = @max

END
GO


