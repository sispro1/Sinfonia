ALTER TABLE caja ALTER COLUMN sesion_abierta tinyint not null 
ALTER TABLE caja ADD CONSTRAINT DEFAULT_CAJA_SESION DEFAULT 0 FOR sesion_abierta;