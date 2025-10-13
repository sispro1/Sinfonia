GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-03-20
-- Description:	Consultar ticket bancomer por id movimiento caja
-- =============================================
CREATE PROCEDURE [dbo].[spConsultarTicketBancoPorMovCaja]
	@idMovimientoCaja AS INT
AS
BEGIN
	SELECT
		ISNULL(id_ticket_bancomer,0) as id_ticket_bancomer,
		ISNULL(id_movimiento_almacen,0) as id_movimiento_almacen,
		ISNULL(id_movimiento_caja,0) as id_movimiento_caja,
		ISNULL(id_vale_dev_trans,0) as id_vale_dev_trans,
		ISNULL(id_transaccion_banco,0) as id_transaccion_banco,
		ISNULL(nombre_banco,'') as nombre_banco,
		ISNULL(nombre_comercio,'') as nombre_comercio,
		ISNULL(nombre_cliente,'') as nombre_cliente,
		ISNULL(domicilio_comercio,'') as domicilio_comercio,
		ISNULL(no_afiliacion,'') as no_afiliacion,
		ISNULL(terminal,'') as terminal,
		ISNULL(tipo_transaccion,'') as tipo_transaccion,
		ISNULL(vendedor,'') as vendedor,
		ISNULL(no_tarjeta,'') as no_tarjeta,
		ISNULL(tipo_tarjeta,'') as tipo_tarjeta,
		ISNULL(aprobada,'') as aprobada,
		ISNULL(ticket,'') as ticket,
		ISNULL(fecha_vencimiento,'') as fecha_vencimiento,
		ISNULL(importe,'') as importe,
		ISNULL(total_a_pagar,'') as total_a_pagar,
		ISNULL(no_autorizacion,'') as no_autorizacion,
		ISNULL(criptograma_chip,'') as criptograma_chip,
		ISNULL(fecha_transaccion,'') as fecha_transaccion,
		ISNULL(hora_transaccion,'') as hora_transaccion,
		ISNULL(no_secuencia_tnx,'') as no_secuencia_tnx,
		ISNULL(referencia_financiera,'') as referencia_financiera,
		ISNULL(formato_transaccion,'') as formato_transaccion,
		ISNULL(venta_con_puntos,0) as venta_con_puntos,
		ISNULL(con_chip,0) as con_chip,
		ISNULL(caja,'') as caja,
		ISNULL(aid,'') as aid,
		ISNULL(tipo_firma,0) as tipo_firma,
		ISNULL(fue_aprobada,0) as fue_aprobada,
		ISNULL(monto_pagado_con_puntos,'') as monto_pagado_con_puntos,
		ISNULL(saldo_anterior,'') as saldo_anterior,
		ISNULL(saldo_anterior_en_pesos,'') as saldo_anterior_en_pesos,
		ISNULL(puntos_redimidos,'') as puntos_redimidos,
		ISNULL(puntos_redimidos_en_pesos,'') as puntos_redimidos_en_pesos,
		ISNULL(saldo_actual,'') as saldo_actual,
		ISNULL(saldo_actual_en_pesos,'') as saldo_actual_en_pesos
	FROM 
		ticket_bancomer 
	WHERE
		id_movimiento_caja = @idMovimientoCaja

END
