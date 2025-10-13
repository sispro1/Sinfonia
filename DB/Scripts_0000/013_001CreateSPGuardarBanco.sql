

/****** Object:  StoredProcedure [dbo].[spGuardarSucursal]    Script Date: 15/05/2018 10:22:58 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spGuardarBanco]
	@descripcion as nvarchar(50),
	@puntoVenta as tinyint
AS
BEGIN
	INSERT INTO banco (descripcion,en_punto_venta,fecha_alta,activo) VALUES (@descripcion,@puntoVenta,GETDATE(),1)

	SELECT * FROM banco WHERE descripcion = @descripcion
END
GO


