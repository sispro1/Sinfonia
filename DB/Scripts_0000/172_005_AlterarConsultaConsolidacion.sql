
ALTER PROCEDURE [dbo].[spConsultaConsolidacion]
	@sucursal as int
AS
BEGIN
	if ((select valor from variable_config where nombre = 'CONSOLIDAR_POR_DIA' and id_sucursal= @sucursal) ='TRUE')
	begin
		select	
				CONVERT(nvarchar, fecha_registro, 103)as  fecha_registro_movimiento,
				mc.id_caja,
				no_caja,
				folio,
				count(distinct( id_movimiento_almacen))as tot_mov,
				(select min(fecha_registro )from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
				where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal)as fechaMin,
				(select max(fecha_registro ) from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
				where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal) as fechaMax
		from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
		where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal
		group by mc.id_caja, no_caja, folio, fecha_registro
	end
	ELSE
	begin
		select	
				CONVERT(nvarchar, fecha_registro, 103)as  fecha_registro_movimiento,
				mc.id_caja,
				no_caja,
				folio,
				count(distinct( id_movimiento_almacen))as tot_mov,
				(select min(fecha_registro )from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
				where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal)as fechaMin,
				(select max(fecha_registro ) from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
				where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal) as fechaMax
		from	movimiento_almacen mc LEFT JOIN
				caja c ON c.id_caja = mc.id_caja
		where id_movimiento_almacen_tipo =12 and id_consolidacion is null and id_facturacion is null and @sucursal = mc.id_sucursal
		group by mc.id_caja, no_caja, folio, fecha_registro
		order by no_caja asc
	end
END