

/****** Object:  StoredProcedure [dbo].[spGuardaValeDevolucion]    Script Date: 24/08/2018 06:39:53 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-08-24
-- Description:	Guardar Vale de Devolucion
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaValeDevolucion]
	@id_sucursal as int
           ,@id_caja as int
           ,@id_devolucion as int
           ,@folio as nvarchar(12)
           ,@monto as decimal(18,4)
           ,@id_cliente as int
           ,@id_usuario_logueado as int
           ,@id_usuario_autorizo as int
AS
BEGIN
	Declare @id decimal;
	Declare @cliente int;
	select @cliente = case when @id_cliente = 0 then GETANSINULL() else @id_cliente end;

	INSERT INTO [dbo].[vale_devolucion]
           ([id_sucursal]
           ,[id_caja]
           ,[id_devolucion]
           ,[folio]
           ,[monto]
           ,[aplicado]
           ,[id_cliente]
           ,[fecha_registro]
           ,[id_usuario_logueado]
           ,[id_usuario_autorizo])
     VALUES
           (@id_sucursal
           ,@id_caja
           ,@id_devolucion
           ,@folio
           ,@monto
           ,0
           ,@cliente
           ,GETDATE()
           ,@id_usuario_logueado
           ,@id_usuario_autorizo)
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_vale_devolucion'

END
GO


