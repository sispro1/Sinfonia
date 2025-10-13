

/****** Object:  StoredProcedure [dbo].[spConsultaConfiguracionFacturacionPorSucursal]    Script Date: 24/11/2018 09:43:20 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018/11/24
-- Description:	Consulta configuracion facturacion por sucursal
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaConfiguracionFacturacionPorSucursal]
	@idSucursal as int
AS
BEGIN
	SELECT * FROM configuracion_facturacion WHERE id_sucursal = @idSucursal
END


GO


