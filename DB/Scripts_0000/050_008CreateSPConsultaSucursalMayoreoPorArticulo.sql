SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Aldo Barugola Martin
-- Create date: 05 junio 2018
-- Description:	Consulta sucursales de mayoreo por articulo
-- =============================================
CREATE PROCEDURE spConsultaArticuloSucursalMayoreoPorArticulo
	@idArticulo as int
AS
BEGIN
select asm.id_articulo_sucursal_mayoreo,s.id_sucursal,s.clave_sucursal as 'Clave',s.nombre as 'Nombre' from articulo_sucursal_mayoreo asm inner join sucursal s on s.id_sucursal = asm.id_sucursal 
where asm.id_articulo = @idArticulo
END
GO
