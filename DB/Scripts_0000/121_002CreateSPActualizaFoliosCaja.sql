
/****** Object:  StoredProcedure [dbo].[spActualizaFoliosCaja]    Script Date: 26/08/2018 11:06:09 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Aldo Barugola
-- Create date: 25.agosto.2018
-- Description:	Actualiza caja y sus folios
-- =============================================
CREATE PROCEDURE [dbo].[spActualizaFoliosCaja]
	@idCaja as int,
	@folio_retiro_actual as nvarchar(12) = null,
    @folio_corte_actual as nvarchar(12) = null,
    @folio_ticket_actual as nvarchar(12) = null,
    @folio_factura_actual as nvarchar(12) = null,
    @folio_cotizacion_actual as nvarchar(12) = null,
    @folio_dev_cli_actual as nvarchar(12) = null,
    @folio_compra_actual as nvarchar(12) = null,
    @folio_dev_prov_actual as nvarchar(12) = null,
    @folio_aju_ent_actual as nvarchar(12) = null,
    @folio_aju_sal_actual as nvarchar(12) = null,
    @folio_trans_ent_actual as nvarchar(12) = null,
    @folio_trans_sal_actual as nvarchar(12) = null ,
    @folio_trans_alm_ent_actual as nvarchar(12) = null,
    @folio_trans_alm_sal_actual as nvarchar(12) = null,
    @folio_cons_int_actual as nvarchar(12) = null,
    @folio_gastos_actual as nvarchar(12) = null
AS
BEGIN
	UPDATE [dbo].[caja]
   SET [folio_retiro_actual] = isnull(@folio_retiro_actual,[folio_retiro_actual])
      ,[folio_corte_actual] = isnull(@folio_corte_actual,[folio_corte_actual])
      ,[folio_ticket_actual] = isnull(@folio_ticket_actual,[folio_ticket_actual])
      ,[folio_factura_actual] = isnull(@folio_factura_actual,[folio_factura_actual])
      ,[folio_cotizacion_actual] = isnull(@folio_cotizacion_actual,[folio_cotizacion_actual])
      ,[folio_dev_cli_actual] = isnull(@folio_dev_cli_actual,[folio_dev_cli_actual])
      ,[folio_compra_actual] = isnull(@folio_compra_actual,[folio_compra_actual])
      ,[folio_dev_prov_actual] = isnull(@folio_dev_prov_actual,[folio_dev_prov_actual])
      ,[folio_aju_ent_actual] = isnull(@folio_aju_ent_actual,[folio_aju_ent_actual])
      ,[folio_aju_sal_actual] = isnull(@folio_aju_sal_actual,[folio_aju_sal_actual])
      ,[folio_trans_ent_actual] = isnull(@folio_trans_ent_actual,[folio_trans_ent_actual])
      ,[folio_trans_sal_actual] = isnull(@folio_trans_sal_actual,[folio_trans_sal_actual])
      ,[folio_trans_alm_ent_actual] = isnull(@folio_trans_alm_ent_actual,[folio_trans_alm_ent_actual])
      ,[folio_trans_alm_sal_actual] = isnull(@folio_trans_alm_sal_actual,[folio_trans_alm_sal_actual])
      ,[folio_cons_int_actual] = isnull(@folio_cons_int_actual,[folio_cons_int_actual])
      ,[folio_gastos_actual] = isnull(@folio_gastos_actual,[folio_gastos_actual])
 WHERE id_caja = @idCaja

END
GO


