-- =============================================
-- Author:		CARLOS NEGRETE
-- Create date: 25.05.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spComboTipoPromocion]
AS
BEGIN
DECLARE @tipoProm TABLE  
    ( idPromTipo   INT,  
      nombre   NVARCHAR(50));
	    
INSERT INTO @tipoProm (idPromTipo, nombre) VALUES(0,'TODOS')
INSERT INTO @tipoProm (idPromTipo,nombre) SELECT id_promocion_tipo, descripcion from promocion_tipo
select idPromTipo, nombre from @tipoProm
END
GO


