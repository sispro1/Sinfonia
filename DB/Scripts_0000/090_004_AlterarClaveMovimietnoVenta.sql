SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 21.julio.2018
-- Description:	Cambiar clave V por T movimiento Venta
-- =============================================

UPDATE [dbo].[movimiento_almacen_tipo]
   SET [clave] = 'T'
 WHERE [id_movimiento_almacen_tipo] = 12
GO


