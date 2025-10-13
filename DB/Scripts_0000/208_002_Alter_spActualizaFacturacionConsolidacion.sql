-- =============================================
-- Author:		Carolina Franco
-- Create date: 2019-03-09
-- Description:	Actualiza el id de facturacion en la consolidacion
-- =============================================
ALTER PROCEDURE [dbo].[spActualizaFacturacionConsolidacion]
	@idConsolidacion as int,
	@idFacturacion as int,
	@idCaja as int
AS
BEGIN

	DECLARE @folioFiscal AS nvarchar(40);

	UPDATE consolidacion SET id_facturacion = @idFacturacion where id_consolidacion  = @idConsolidacion;
	
	SELECT @folioFiscal = folio_fiscal from facturacion where id_facturacion = @idFacturacion;

	IF @folioFiscal IS NOT NULL
	BEGIN
		UPDATE caja SET folio_cons_int_actual = @folioFiscal where id_caja = @idCaja;
	END

END
