

/****** Object:  StoredProcedure [dbo].[spGuardaRecarga]    Script Date: 06/12/2018 06:43:50 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:			Aldo Barugola
-- Create date:		2018-12-06
-- Description:		Guarda recarga
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaRecarga]
    @id_sucursal as int
    ,@id_caja as int
    ,@descripcion_producto as nvarchar(100)
    ,@monto as decimal(18,2)
    ,@telefono as nvarchar(20)
    ,@id_usuario as int
AS
BEGIN
	Declare @id decimal;
    INSERT INTO [dbo].[recarga]
           ([id_sucursal]
           ,[id_caja]
           ,[descripcion_producto]
           ,[monto]
           ,[telefono]
		   ,[fecha]
           ,[id_usuario])
     VALUES
           (@id_sucursal
           ,@id_caja
           ,@descripcion_producto
           ,@monto
           ,@telefono
           ,GETDATE()
           ,@id_usuario)

	set @id = @@IDENTITY;
	SELECT	Cast(@id as int) AS 'id_recarga'
END
GO


