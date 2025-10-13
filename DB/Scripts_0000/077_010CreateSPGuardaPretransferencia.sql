
/****** Object:  StoredProcedure [dbo].[spGuardaPretransferencia]    Script Date: 28/06/2018 04:48:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 28 junio 2018
-- Description:	Guardar Pretransferencia
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaPretransferencia]
	@id_sucursal as int
           ,@folio as nvarchar(10)
           ,@observaciones as nvarchar(100)
           ,@subtotal as decimal(18,2)
           ,@descuento as decimal(18,2)
           ,@total_neto as decimal(18,2)
           ,@id_sucursal_origen as int
           ,@fecha_fin_vigencia as datetime
AS
BEGIN
	
	Declare @id decimal;
	INSERT INTO [dbo].[pretransferencia]
           ([id_sucursal]
           ,[folio]
           ,[observaciones]
           ,[subtotal]
           ,[descuento]
           ,[total_neto]
           ,[fecha_registro]
           ,[id_sucursal_origen]
           ,[fecha_fin_vigencia]
		   ,[estado])
     VALUES
           (@id_sucursal
           ,@folio
           ,@observaciones
           ,@subtotal
           ,@descuento
           ,@total_neto
           ,getdate()
           ,@id_sucursal_origen
           ,@fecha_fin_vigencia
           ,'Pendiente')
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_pretransferencia'
END

GO


