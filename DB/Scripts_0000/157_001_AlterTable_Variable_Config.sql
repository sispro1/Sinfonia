-- =============================================
-- Author:        CAROLINA FRANCO
-- Create date: 27.10.2018
-- Description:    Modificación de Tabla Variable de Configuración
-- =============================================

DELETE FROM variable_config where id_caja IS NULL;
DELETE FROM variable_config where nombre = 'URL_PROMO_DEFAULT';
DELETE FROM variable_config where nombre = 'PIX_ALTO_IMG_PROMO';
DELETE FROM variable_config where nombre = 'PIX_ANCHO_IMG_PROMO';

ALTER TABLE variable_config

ALTER COLUMN descripcion varchar(250);