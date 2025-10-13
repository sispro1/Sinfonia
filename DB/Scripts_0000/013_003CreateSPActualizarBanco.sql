

/****** Object:  StoredProcedure [dbo].[spActualizarBanco]    Script Date: 15/05/2018 10:49:59 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarBanco]
	@desc as nvarchar(50),
	@enPuntoVenta as tinyint,
	@activo as tinyint
AS
BEGIN

	UPDATE banco SET activo = @activo,en_punto_venta = @enPuntoVenta where descripcion = @desc

	SELECT * FROM banco WHERE descripcion = @desc
END
GO


