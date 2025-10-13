-- =============================================
-- Author:		Carlos Negrete
-- Create date: 07/06/2018
-- Description:	Actualizar Oferta
-- =============================================
CREATE PROCEDURE [dbo].[spActualizarOferta]
	@IdArticuloOferta as int,
	@MargenUtilidad as decimal(18,2),
	@PrecioVenta as decimal(18,2),
	@Cantidad as int,
	@Utilidad as decimal(18,2),
	@FechaInicio as DateTime,
	@FechaTermino as DateTime
AS
BEGIN
Declare @activo as int
	if (@FechaInicio < GETDATE() and @FechaTermino >GETDATE())
	begin
		 set @activo = 1;
	end
	else 
	begin
		set @activo = 0;  
	end

	Update articulo_oferta
		   set 
		   margen_utilidad = @MargenUtilidad,
		   precio_venta = @PrecioVenta,
		   cantidad = @Cantidad,
		   utilidad= @Utilidad,
		   fecha_inicio = @FechaInicio,
		   fecha_termino = @FechaTermino,
		   fecha_modificacion = GETDATE(),
		   activo = @activo
     where id_articulo_oferta = @IdArticuloOferta

	SELECT id_articulo_oferta FROM articulo_oferta WHERE id_articulo_oferta = @IdArticuloOferta 
END