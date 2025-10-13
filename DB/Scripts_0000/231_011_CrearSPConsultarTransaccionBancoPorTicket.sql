-- =============================================
-- Author:		Saúl Cruces
-- Create date: 20.abril.2019
-- Description:	Consulta Transacción por ticket
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarTransaccionBancoPorTicket]
	@folioTicket AS nvarchar(20)
AS
BEGIN
	SELECT
		id_transaccion
		,tb.id_sucursal
		,tb.id_caja
		,ISNULL(id_ticket, 0) AS id_ticket
		,(CASE WHEN folio_ticket IS NULL THEN ISNULL(vdt.folio, '--') ELSE folio_ticket END) AS folio_ticket
		,ISNULL(id_movimiento_caja, 0) AS id_movimiento_caja
		,ISNULL(folio_mov_caja, 'VALE DEVOLUCION') AS folio_mov_caja
		,autorizado
		,ISNULL(id_vale_trans_devolucion, 0) AS id_vale_trans_devolucion
		,tb.importe
		,comision
		,banco
		,ISNULL(referencia,'SIN REFERENCIA') AS referencia
		,ISNULL(numero_operacion, 'SIN OPERACION') AS numero_operacion
		,numero_autorizacion
		,tb.id_usuario
		,tb.fecha_registro
  FROM 
		transaccion_banco tb
		LEFT JOIN vale_devolucion_transaccion vdt ON tb.id_vale_trans_devolucion = vdt.id_vale_devolucion_transaccion
  WHERE 
		tb.folio_ticket = @folioTicket
END