GO

/****** Object:  StoredProcedure [dbo].[spConsultaOrdenCompraPorId]    Script Date: 26/07/2018 1:02:02 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-26
-- Description:	Consulta variable de configuracion
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaVariableConfiguracion]
	@idSucursal		INT,
	@idCaja			INT,
	@nombre			NVARCHAR(50)
AS
BEGIN
	SELECT
		id_variable,
		id_sucursal,
		id_caja,
		nombre,
		valor,
		tipo
	FROM
		variable_config
	WHERE
		id_sucursal = @idSucursal AND
		id_caja = @idCaja AND
		nombre = @nombre
END
GO


