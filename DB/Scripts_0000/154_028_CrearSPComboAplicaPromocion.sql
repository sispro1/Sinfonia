-- =============================================
-- Author:		CARLOS NEGRETE
-- Create date: 25.05.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spComboAplicaPromocion]
AS
BEGIN
DECLARE @AplicProm TABLE  
    ( idPromAplica   INT,  
      nombre   NVARCHAR(50));
	    
INSERT INTO @AplicProm (idPromAplica, nombre) VALUES(0,'TODOS')
INSERT INTO @AplicProm (idPromAplica,nombre) SELECT id_promocion_aplicacion, descripcion from promocion_aplicacion
select idPromAplica, nombre from @AplicProm
END
GO


