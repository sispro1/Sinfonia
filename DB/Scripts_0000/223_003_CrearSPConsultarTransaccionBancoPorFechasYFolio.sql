GO

/****** Object:  StoredProcedure [dbo.[spConsultarTransaccionBancoPorMovAlm    Script Date: 28/03/2019 01:02:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-28
-- Description:	Consulta Transacción por folio o por fechas
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarTransaccionBancoPorFechasYFolio]
	@folio			AS	NVARCHAR(20),
	@fechaInicio	AS	NVARCHAR(50),
	@fechaFin		AS	NVARCHAR(50)
AS
BEGIN
	DECLARE @fechaI AS	DATETIME
	DECLARE @fechaF	AS	DATETIME

	IF(@fechaInicio = '')
	BEGIN
		SELECT @fechaI = NULL
	END
	ELSE
	BEGIN
		SELECT @fechaI = @fechaInicio
	END
	
	IF(@fechaFin = '')
	BEGIN
		SELECT @fechaF = NULL
	END
	ELSE
	BEGIN
		SELECT @fechaF = @fechaFin
	END

	SELECT
		id_transaccion
		,id_sucursal
		,id_caja
		,ISNULL(id_ticket, 0) AS id_ticket
		,ISNULL(folio_ticket, 0) AS folio_ticket
		,ISNULL(id_movimiento_caja, 0) AS id_movimiento_caja
		,ISNULL(folio_mov_caja, 'VALE DEVOLUCION') AS folio_mov_caja
		,autorizado
		,ISNULL(id_vale_trans_devolucion, 0) AS id_vale_trans_devolucion
		,importe
		,comision
		,banco
		,ISNULL(referencia,'SIN REFERENCIA') AS referencia
		,ISNULL(numero_operacion, 'SIN OPERACION') AS numero_operacion
		,numero_autorizacion
		,id_usuario
		,fecha_registro
  FROM 
		transaccion_banco tb
  WHERE 
		((@fechaF IS NULL OR @fechaI IS NULL) AND folio_ticket LIKE '%' + @folio + '%') OR (folio_ticket LIKE '%' + @folio + '%' AND fecha_registro BETWEEN @fechaI AND @fechaF)
END


GO


