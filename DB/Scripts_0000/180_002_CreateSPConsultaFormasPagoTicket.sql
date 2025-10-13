
/****** Object:  StoredProcedure [dbo].[spConsultaFormasPagoTicket]    Script Date: 04/01/2019 11:40:23 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola	
-- Create date: 2019-01-04
-- Description:	Consulta Formas de pago de ticket
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaFormasPagoTicket]
	@folio as nvarchar(12)
AS
BEGIN
	SELECT 
		fp.descripcion as formaPago, 
		mc.importe_total as importe 
	FROM movimiento_caja mc 
		INNER JOIN forma_pago fp ON fp.id_forma_pago = mc.id_forma_pago 
	WHERE folio_venta = @folio;


END

