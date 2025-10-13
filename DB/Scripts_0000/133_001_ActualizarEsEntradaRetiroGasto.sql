SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 05.septiembre.2018
-- Description:	Cambiar valor es_entrada para Retiro y Gasto
-- =============================================

UPDATE [dbo].[movimiento_caja_tipo]
   SET [es_entrada] = 0
 WHERE [clave] IN ('R', 'G')
GO