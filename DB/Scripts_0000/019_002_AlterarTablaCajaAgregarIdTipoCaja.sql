

-- =============================================
-- Author:        Carolina Franco
-- Create date: 20.mayo.2018
-- Description:    Se agrega id_tipo_caja y contraints
-- =============================================

ALTER TABLE 
    caja 
ADD 
    id_tipo_caja int NOT NULL;  

ALTER TABLE 
    caja
ADD CONSTRAINT 
    FK_caja_tipo_caja
FOREIGN KEY (id_tipo_caja) REFERENCES tipo_caja(id_tipo_caja);