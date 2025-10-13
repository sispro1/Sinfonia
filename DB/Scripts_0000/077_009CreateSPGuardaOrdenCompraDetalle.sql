
/****** Object:  StoredProcedure [dbo].[spGuardaOrdenCompraDetalle]    Script Date: 28/06/2018 04:48:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 28 junio 2018
-- Description:	Guardar orden compra detalle
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaOrdenCompraDetalle]
	@id_orden_compra as int
           ,@id_articulo as int
           ,@consecutivo as int
           ,@cantidad as decimal(18,2)
           ,@costo_unitario as decimal(18,2)
           ,@id_unidad_medida as int
           ,@descuento as decimal(18,2)
           ,@importe as decimal(18,2)
AS
BEGIN
	
	Declare @id decimal;
	INSERT INTO [dbo].[orden_compra_detalle]
           ([id_orden_compra]
           ,[id_articulo]
           ,[consecutivo]
           ,[cantidad]
           ,[costo_unitario]
           ,[id_unidad_medida]
           ,[descuento]
           ,[importe]
		   ,[ingresado])
     VALUES
           (@id_orden_compra
           ,@id_articulo
           ,@consecutivo
           ,@cantidad
           ,@costo_unitario
           ,@id_unidad_medida
           ,@descuento
           ,@importe
           ,0)
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_orden_compra_detalle'
END

GO


