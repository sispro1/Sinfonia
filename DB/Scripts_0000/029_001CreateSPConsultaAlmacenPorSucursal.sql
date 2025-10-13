

/****** Object:  StoredProcedure [dbo].[[spConsultaAlmacenPorSucursal]]    Script Date: 24/05/2018 10:56:22 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaAlmacenPorSucursal]
	@idSuc as int
AS
BEGIN
	SELECT * FROM almacen WHERE id_sucursal = @idSuc and activo = 1
END

GO


