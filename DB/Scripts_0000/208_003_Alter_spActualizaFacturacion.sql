-- =============================================
-- Author:		Carolina Franco
-- Create date: 2019-03-09
-- Description:	Actualiza el id de facturacion en las venta
-- =============================================
ALTER PROCEDURE [dbo].[spActualizaFacturacion]
	@idFacturacion as int,
	@error as nvarchar(150),
	@folioFiscal as nvarchar(40),
	@idCaja as int
AS
BEGIN
	UPDATE [dbo].[facturacion]
	   SET [folio_fiscal] = @folioFiscal
		  ,[fecha_generado] = GETDATE()
		  ,[error] = @error
	 WHERE id_facturacion = @idFacturacion

	 IF @folioFiscal IS NOT NULL
	 BEGIN
		UPDATE [dbo].[caja]
			SET [folio_factura_actual] = @folioFiscal
		WHERE
			id_caja = @idCaja
	 END

	 select @idFacturacion as 'id_facturacion'
END
