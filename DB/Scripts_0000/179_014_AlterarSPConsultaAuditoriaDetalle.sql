--==============================================
-- Author:		Carlos Negrete					
-- =============================================
ALTER PROCEDURE [dbo].[spConsultaAuditoriaDetalle]
	@id as int
AS
BEGIN
	select 
		id_auditoria,
		id_auditoria_detalle,
		a.id_articulo,
		desc_super,
		art.clave as clave,
		ex_total_inicio,
		ex_actual_conteo,
		ex_apartado_conteo,
		ex_venta_conteo,
		ex_total_conteo,
		ex_auditoria,
		diferencia
	from auditoria_detalle a 
	LEFT JOIN articulo art ON art.id_articulo = a.id_articulo
	where a.id_auditoria = @id
END