
/****** Object:  StoredProcedure [dbo].[spGuardaTiraBanco]    Script Date: 31/08/2018 11:07:51 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-08-31
-- Description:	Guarda Tira de Banco
-- =============================================
CREATE PROCEDURE [dbo].[spGuardaTiraBanco]
	@id_sucursal as int
           ,@id_caja as int
           ,@id_folio_inicial as int
           ,@folio_inicial as nvarchar(12)
           ,@id_folio_final as int
           ,@folio_final as nvarchar(12)
           ,@monto_total as decimal(18,4)
           ,@folio_panamericano as nvarchar(20)
           ,@observaciones as nvarchar(100)
           ,@id_usuario_logueado as int
           ,@id_usuario_autorizo as int
AS
BEGIN
	Declare @id decimal;
	INSERT INTO [dbo].[tira_banco]
           ([id_sucursal]
           ,[id_caja]
           ,[id_folio_inicial]
           ,[folio_inicial]
           ,[id_folio_final]
           ,[folio_final]
           ,[monto_total]
           ,[folio_panamericano]
           ,[observaciones]
           ,[fecha_registro]
           ,[id_usuario_logueado]
           ,[id_usuario_autorizo])
     VALUES
           (@id_sucursal
           ,@id_caja
           ,@id_folio_inicial
           ,@folio_inicial
           ,@id_folio_final
           ,@folio_final
           ,@monto_total
           ,@folio_panamericano
           ,@observaciones
           ,getdate()
           ,@id_usuario_logueado
           ,@id_usuario_autorizo)
	set @id = @@IDENTITY;
	
	SELECT	Cast(@id as int) AS 'id_tira_banco'

END
GO


