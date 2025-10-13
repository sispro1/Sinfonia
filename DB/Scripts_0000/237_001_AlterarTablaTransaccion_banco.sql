-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-04-29
-- Description:	Se agregó coluna cancelada_por_usuario a la tabla transaccion_banco
-- =============================================
ALTER TABLE transaccion_banco ADD cancelada_por_usuario BIT NULL