GO

/****** Object:  StoredProcedure [dbo].[spConsultaPerfilPorId]    Script Date: 10/09/2019 06:43:45 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-09-10
-- Description:	Borrar monitoreos
-- =============================================
CREATE PROCEDURE [dbo].[spEliminarMonitoreos]
	@idSucursal AS INT,
	@origen AS NVARCHAR(100)
AS
BEGIN
	DECLARE @diasParaEliminarMonitoreo INT

	SELECT @diasParaEliminarMonitoreo = ISNULL(max_dias_almacenados,0) FROM configuracion_seguridad WHERE id_sucursal = @idSucursal

	DELETE
		ev
	FROM
		evmoni_detalle ev
		LEFT JOIN evmoni mon ON ev.id_evmoni = mon.id_evmoni
	WHERE
		(@origen = 'consolidacion' AND DATEDIFF(dd, mon.fecha_inicio, GETDATE()) = @diasParaEliminarMonitoreo) OR @origen = 'cierre_base'

	DELETE
		evmoni
	WHERE
		(@origen = 'consolidacion' AND DATEDIFF(dd, fecha_inicio, GETDATE()) = @diasParaEliminarMonitoreo) OR @origen = 'cierre_base'
END

GO


