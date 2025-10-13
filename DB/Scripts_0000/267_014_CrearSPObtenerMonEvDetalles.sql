GO
/****** Object:  StoredProcedure [dbo].[spGuardaCategoria]    Script Date: 27/07/2019 01:47:05 a. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-07-27
-- Description:	Consulta mon ev detalle
-- =============================================
CREATE PROCEDURE [dbo].[spObtenerMonEvDetalles]
	@idEvMon INT
AS
BEGIN
	SELECT
		id_evmoni_detalle,
		id_evmoni,
		evmoni,
		fecha_registro
	FROM
		evmoni_detalle
	WHERE
		id_evmoni = @idEvMon
END
