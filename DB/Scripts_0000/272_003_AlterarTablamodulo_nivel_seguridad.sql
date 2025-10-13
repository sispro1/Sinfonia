-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2019-09-21
-- Description:	Se agrega columna sucursal a modulo nivel seguridad
-- =============================================
GO
DELETE modulo_nivel_seguridad
GO
ALTER TABLE modulo_nivel_seguridad ADD id_sucursal INT NOT NULL
GO
ALTER TABLE modulo_nivel_seguridad ADD CONSTRAINT FK_modulo_nivel_seguridad_sucursal FOREIGN KEY(id_sucursal) REFERENCES sucursal(id_sucursal)