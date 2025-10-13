GO

/****** Object:  StoredProcedure [dbo].[spInsertarProductoRecarga]    Script Date: 03/09/2018 12:53:52 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-10-16
-- Description:	Inserta los nuevos productos de Recargas
-- =============================================
CREATE PROCEDURE [dbo].[spInsertarProductoRecarga]
	@name as nvarchar(50),
	@info as nvarchar(100),
	@costo as decimal(18,4),
	@monto as int,
	@opid as int,
	@regex as nvarchar(50),
	@sku as nvarchar(50),
	@stype as int
AS
BEGIN
	INSERT INTO [dbo].[producto_recargas]
           ([name]
           ,[info]
           ,[costo]
           ,[monto]
           ,[opid]
           ,[regex]
           ,[sku]
           ,[stype]
           ,[fecha_registro])
     VALUES
           (@name
           ,@info
           ,@costo
           ,@monto
           ,@opid
           ,@regex
           ,@sku
           ,@stype
           ,getdate())
END
GO


