--==============================================
-- Author:		Carlos Negrete					
-- =============================================
ALTER PROCEDURE [dbo].[spConsultaAuditoriaDetalle]
	@id as int
AS
BEGIN
	declare @idAlmacen as int

	select @idAlmacen = id_almacen from auditoria where id_auditoria = @id

	begin
		merge auditoria_detalle as t
	using (select id_articulo, existencia_actual, existencia_apartado, existencia_venta, (isnull(existencia_actual,0) + isnull(existencia_apartado,0) +  isnull(existencia_venta,0)) as total
		from articulo_existencia where id_almacen = @idAlmacen) as s
	on (s.id_articulo = t.id_articulo)
	when matched
	then update	
		set	t.ex_actual_conteo = s.existencia_actual,
			t.ex_apartado_conteo = s.existencia_apartado,
			t.ex_venta_conteo = s.existencia_venta,
			t.ex_total_conteo = s.total,
			t.diferencia = t.ex_auditoria - s.total;
	end

	select 
		id_auditoria,
		id_auditoria_detalle,
		a.id_articulo,
		desc_super,
		art.clave as clave,
		ex_total_inicio,
		ISNULL(ex_actual_conteo, 0) AS ex_actual_conteo,
		ISNULL(ex_apartado_conteo, 0) AS ex_apartado_conteo,
		ISNULL(ex_venta_conteo, 0) AS ex_venta_conteo,
		ISNULL(ex_total_conteo, 0) AS ex_total_conteo,
		ISNULL(ex_auditoria, 0) AS ex_auditoria,
		ISNULL(diferencia, 0) AS diferencia
	from auditoria_detalle a 
	LEFT JOIN articulo art ON art.id_articulo = a.id_articulo
	where a.id_auditoria = @id
END