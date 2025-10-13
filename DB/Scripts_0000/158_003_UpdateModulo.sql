-- =============================================
-- Author:          Marco Gonzalez
-- Create date:		2018-10-29
-- Description:     Cambiar nombre y descripcion para auditoria entrada y salida
-- =============================================

UPDATE
	modulo
SET
	nombre = 'auditoria_ent',
	descripcion = 'Mov-AuditoriaEntrada'
WHERE
	id_modulo = 33

UPDATE
	modulo
SET
	nombre = 'auditoria_sal',
	descripcion = 'Mov-AuditoriaSalida'
WHERE
	id_modulo = 38