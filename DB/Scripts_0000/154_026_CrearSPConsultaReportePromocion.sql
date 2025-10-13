-- =============================================
-- Author:		Carlos Negrete
-- Create date: 14.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaReportePromocion]
	@sucursal as int,
	@monto as int,
	@tipo as int,
	@dateIni as DATETIME,
	@dateFin as DATETIME
AS
BEGIN
	IF(@sucursal = 0 and @monto = 0 and @tipo =0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion,
				id_promocion_aplicacion
		from	[VtReportePromocion] 
		where	@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal = 0 and @monto = 0 and @tipo != 0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion,
				id_promocion_aplicacion
		from	[VtReportePromocion] 
		where	id_promocion_tipo = @tipo and 
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal = 0 and @monto != 0 and @tipo =0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_promocion_aplicacion = @monto and
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal = 0 and @monto != 0 and @tipo !=0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_promocion_aplicacion = @monto and
				id_promocion_tipo = @tipo and
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal != 0 and @monto = 0 and @tipo =0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_sucursal = @sucursal and 
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal != 0 and @monto = 0 and @tipo !=0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_promocion_tipo = @tipo and 
				id_sucursal = @sucursal and 
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal != 0 and @monto != 0 and @tipo =0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_promocion_aplicacion = @monto and
				id_sucursal = @sucursal and 
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
	IF(@sucursal != 0 and @monto != 0 and @tipo !=0)
	BEGIN
		Select	clave, 
				id_promocion_tipo, 
				descripcion, 
				articulos,
				cantidades,
				convert(NVARCHAR, vigencia_inicio, 103) AS vigencia_inicio,
				convert(NVARCHAR, vigencia_fin, 103) AS vigencia_fin,
				limite_sucursal,
				nombre, 
				promocion
		from	[VtReportePromocion] 
		where	id_promocion_aplicacion = @monto and
				id_promocion_tipo = @tipo and 
				id_sucursal = @sucursal and 
				@dateIni <= vigencia_inicio  and 
				vigencia_inicio <= @dateFin
	END
				
END
GO


