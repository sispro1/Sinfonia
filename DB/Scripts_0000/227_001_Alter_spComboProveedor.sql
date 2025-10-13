-- =============================================
-- Author:		CARLOS NEGRETE
-- Create date: 25.05.2018
-- Description:	SP
-- =============================================
ALTER PROCEDURE [dbo].[spComboProveedor]
AS
BEGIN
DECLARE @Prove TABLE  
    ( idProve   INT,  
      nombre   NVARCHAR(100));
	    
INSERT INTO @Prove (idProve, nombre) VALUES(0,'TODOS')
INSERT INTO @Prove (idProve,nombre) SELECT id_proveedor, clave + ' - ' + nombre  from proveedor order by clave
select idProve, nombre from @Prove
END