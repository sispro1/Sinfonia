
/****** Object:  StoredProcedure [dbo].[spGuardaOrdenCompra]    Script Date: 28/06/2018 04:48:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 28 junio 2018
-- Description:	Guardar orden compra
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaOrdenCompra]
	@id_sucursal as int
           ,@folio as nvarchar(10)
           ,@observaciones as nvarchar(100)
           ,@subtotal as decimal(18,2)
           ,@descuento as decimal(18,2)
           ,@total_neto as decimal(18,2)
           ,@id_proveedor as int
           ,@fecha_fin_vigencia as datetime
           ,@estado as nvarchar(10)
AS
BEGIN
	Declare @id decimal;
	INSERT INTO [dbo].[orden_compra]
           ([id_sucursal]
           ,[folio]
           ,[observaciones]
           ,[subtotal]
           ,[descuento]
           ,[total_neto]
           ,[fecha_registro]
           ,[id_proveedor]
           ,[fecha_fin_vigencia]
		   ,[estado])
     VALUES
           (@id_sucursal
           ,@folio
           ,@observaciones
           ,@subtotal
           ,@descuento
           ,@total_neto
           ,getDate()
           ,@id_proveedor
           ,@fecha_fin_vigencia
           ,'Pendiente')
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_orden_compra'

END

GO


