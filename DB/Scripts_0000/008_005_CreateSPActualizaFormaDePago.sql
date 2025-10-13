
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 11.mayo.2018
-- Description:	Actualiza forma de pago y consulta el ID
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaFormaDePago]
	@descripcion as nvarchar(100),
	@referencia as nvarchar(100),
	@daCambio as tinyint,
	@daCambioCualquierFp as tinyint,
	@repetirForma as tinyint,
	@usadaEnPuntoVenta as tinyint,
	@pideBanco as tinyint,
	@esTarjeta as tinyint,
	@esCredito as tinyint,
	@enlaceBanco as tinyint,
	@claveSAT as nvarchar(100),
	@porcentajeCargo as decimal,
	@activo as tinyint
AS
BEGIN
	UPDATE forma_pago SET descripcion = @descripcion,
							referencia = @referencia,
							da_cambio =	@daCambio,
							da_cambio_cualquier_fp = @daCambioCualquierFp,
							repetir_forma = @repetirForma,
							usada_en_punto_venta = @usadaEnPuntoVenta,
							pide_banco = @pideBanco,
							es_tarjeta = @esTarjeta,
							es_credito = @esCredito,
							enlace_banco = @enlaceBanco,
							clave_sat = @claveSAT,
							porcentaje_cargo = @porcentajeCargo,
							activo = @activo
	WHERE descripcion = @descripcion
	
	SELECT * FROM forma_pago WHERE descripcion = @descripcion
END