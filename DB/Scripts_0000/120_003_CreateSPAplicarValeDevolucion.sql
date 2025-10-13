

/****** Object:  StoredProcedure [dbo].[spAplicaValeDevolucion]    Script Date: 24/08/2018 06:39:53 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-08-24
-- Description:	Aplicar Vale de Devolucion
-- =============================================
CREATE PROCEDURE [dbo].[spAplicaValeDevolucion]
           @folio as nvarchar(12)
           ,@monto as decimal(18,4)
AS
BEGIN
	Declare @id decimal;
	set @id = 0
	select @id = id_vale_devolucion from vale_devolucion where folio = @folio and monto >= @monto and aplicado = 0;

	if @id != 0
		update vale_devolucion set aplicado = 1 where folio = @folio;
		
	SELECT Cast(@id as int) AS 'id_vale_devolucion'

END
GO


