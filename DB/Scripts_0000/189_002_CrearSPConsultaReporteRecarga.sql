
/****** Object:  StoredProcedure [dbo].[spConsultaReporteRecargas]    Script Date: 29/01/2019 03:01:15 p.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Carlos Negrete
-- Create date: 14.Mayo.2018
-- Description:	SP
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaReporteRecargas]
	@id_caja as int,
	@fechaIni as DATETIME,
	@fechaFin as DATETIME,
	@sucursal as int
AS
BEGIN
	IF(@sucursal=0 and @id_caja=0)
	BEGIN
		Select	id_suc,
				clave_sucursal,
				fecha_date,
				fecha,
				hora,
				Documento,
				autorizacion,
				telefono,
				monto,
				id_estatus,
				estatus,
				id_caja,
				no_caja
		From	VtReporteRecargas
		where	@fechaIni <= fecha_date  and 
				fecha_date <= @fechaFin 
	END
	ELSE IF(@sucursal=0 and @id_caja!=0)
	BEGIN
		Select	id_suc,
				clave_sucursal,
				fecha_date,
				fecha,
				hora,
				Documento,
				autorizacion,
				telefono,
				monto,
				id_estatus,
				estatus,
				id_caja,
				no_caja
		From	VtReporteRecargas
		where	@fechaIni <= fecha_date  and 
				fecha_date <= @fechaFin  and 
				@id_caja = id_caja
	END
	ELSE IF(@sucursal!=0 and @id_caja=0)
	BEGIN
		Select	id_suc,
				clave_sucursal,
				fecha_date,
				fecha,
				hora,
				Documento,
				autorizacion,
				telefono,
				monto,
				id_estatus,
				estatus,
				id_caja,
				no_caja
		From	VtReporteRecargas
		where	@fechaIni <= fecha_date  and 
				fecha_date <= @fechaFin and 
				id_suc = @sucursal
	END
	ELSE IF(@sucursal!=0  and @id_caja!=0)
	BEGIN
		Select	id_suc,
				clave_sucursal,
				fecha_date,
				fecha,
				hora,
				Documento,
				autorizacion,
				telefono,
				monto,
				id_estatus,
				estatus,
				id_caja,
				no_caja
		From	VtReporteRecargas
		where	@fechaIni <= fecha_date  and 
				fecha_date <= @fechaFin and 
				id_suc = @sucursal and 
				@id_caja = id_caja
	END
END
GO


