-- =============================================
-- Author:		Carolina Franco
-- Create date: 01 Junio 2018
-- Description:	Modificacion tabla permiso
-- =============================================

ALTER TABLE permiso ADD descripcion nvarchar(50) NOT NULL;
ALTER TABLE permiso ALTER COLUMN fecha_alta datetime NOT NULL;