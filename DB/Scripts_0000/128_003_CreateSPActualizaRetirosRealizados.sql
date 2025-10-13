
/****** Object:  StoredProcedure [dbo].[spActualizaRetirosRealizados]    Script Date: 01/09/2018 10:16:54 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-09-01
-- Description:	Actualiza los retiros que han sido recolectados por el banco
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaRetirosRealizados]
	@id_sucursal  as int,
	@id_movimiento_caja_tipo as int,
	@id_movimiento_caja_concepto as int,
	@id_tira_banco as int
AS
BEGIN 
	UPDATE movimiento_caja SET id_tira_banco = @id_tira_banco
		WHERE id_movimiento_caja_tipo = @id_movimiento_caja_tipo 
		AND id_movimiento_caja_concepto = @id_movimiento_caja_concepto 
		AND id_tira_banco IS NULL
		AND id_sucursal = @id_sucursal
END

GO


