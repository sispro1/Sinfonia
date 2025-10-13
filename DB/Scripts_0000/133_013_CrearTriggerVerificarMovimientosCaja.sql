SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Saúl Cruces
-- Create date: 13.septiembre.2018
-- Description:	Para actualizar un impuesto todos los movimientos de caja deben de tener un id_cierre
-- =============================================
CREATE TRIGGER VerificarMovimientosCaja
   ON  impuesto
   FOR UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    DECLARE @numMovCajasSinIdCierre AS int
	SELECT @numMovCajasSinIdCierre = COUNT(*) FROM movimiento_caja WHERE id_cierre IS NULL
	SET @numMovCajasSinIdCierre = ISNULL(@numMovCajasSinIdCierre, 0)
	IF @numMovCajasSinIdCierre > 0
	BEGIN
		RAISERROR('El impuesto no puede modificarse.', 10, 1)
		ROLLBACK TRANSACTION
	END
END
GO
