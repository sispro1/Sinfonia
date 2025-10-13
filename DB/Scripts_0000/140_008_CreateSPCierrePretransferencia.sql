

/****** Object:  StoredProcedure [dbo].[spCierrePretransferencia]    Script Date: 20/09/2018 12:01:38 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--=============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-19
-- Description:	Eliminar registros de Pretransferencia
-- =============================================
CREATE PROCEDURE [dbo].[spCierrePretransferencia]
	@todas as tinyint
AS
BEGIN
	IF @todas = 1
	BEGIN
		delete from pretransferencia_detalle;
		delete from pretransferencia;
	END
	ELSE
	BEGIN
		delete from pretransferencia_detalle where id_pretransferencia in(select id_pretransferencia from pretransferencia where id_promovimiento_almacen_estado = 3);
		delete from pretransferencia where id_promovimiento_almacen_estado = 3;
	END
	
END
GO


