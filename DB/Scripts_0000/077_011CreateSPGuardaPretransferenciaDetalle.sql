USE [pv_sinfonia]
GO

/****** Object:  StoredProcedure [dbo].[spGuardaPretransferenciaDetalle]    Script Date: 28/06/2018 04:48:35 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 28 junio 2018
-- Description:	Guardar Pretransferencia Detalle
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaPretransferenciaDetalle]
	@id_pretransferencia as int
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
	INSERT INTO [dbo].[pretransferencia_detalle]
           ([id_pretransferencia]
           ,[id_articulo]
           ,[consecutivo]
           ,[cantidad]
           ,[costo_unitario]
           ,[id_unidad_medida]
           ,[descuento]
           ,[importe])
     VALUES
           (@id_pretransferencia
           ,@id_articulo
           ,@consecutivo
           ,@cantidad
           ,@costo_unitario
           ,@id_unidad_medida
           ,@descuento
           ,@importe)
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_pretransferencia_detalle'
END

GO


