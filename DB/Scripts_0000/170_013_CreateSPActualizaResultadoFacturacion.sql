

/****** Object:  StoredProcedure [dbo].[spActualizaFacturacion]    Script Date: 27/12/2018 07:57:50 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 2018-12-27
-- Description:	Actualiza el id de facturacion en las venta
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaFacturacion]
	@idFacturacion as int,
	@error as nvarchar(150),
	@folioFiscal as nvarchar(40)
AS
BEGIN
	UPDATE [dbo].[facturacion]
	   SET [folio_fiscal] = @folioFiscal
		  ,[fecha_generado] = GETDATE()
		  ,[error] = @error
	 WHERE id_facturacion = @idFacturacion

	 select @idFacturacion as 'id_facturacion'

END


GO


