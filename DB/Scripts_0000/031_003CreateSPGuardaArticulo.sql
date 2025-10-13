

/****** Object:  StoredProcedure [dbo].[spGuardaArticulo]    Script Date: 26/05/2018 10:17:28 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[spGuardaArticulo]
	@clave as nvarchar(10),
           @codigo_barras1 as nvarchar(36),
           @clave_sat as nvarchar(8),
           @id_agrupador_articulo as int,
           @id_linea_negocio as int,
           @id_subcategoria as int,
           @id_marca as int,
           @id_submarca as int,
           @desc_super as nvarchar(100),
           @desc_mayoreo as nvarchar(100),
           @tipo as nvarchar(15),
           @id_unidad_compra as int,
           @id_unidad_venta as int,
           @relacion_compra as decimal(12,4),
           @relacion_venta as decimal(12,4),
           @es_inventariable as tinyint,
           @id_iva_compra as int,
           @id_iva_venta as int,
           @id_ieps_compra as int,
           @id_ieps_venta as int,
           @codigo_barras2 as nvarchar(36),
		   @costo_ultimo as Decimal(18,4)
AS
BEGIN
	INSERT INTO [dbo].[articulo]
           ([clave]
           ,[codigo_barras1]
           ,[clave_sat]
           ,[id_agrupador_articulo]
           ,[id_linea_negocio]
           ,[id_subcategoria]
           ,[id_marca]
           ,[id_submarca]
           ,[desc_super]
           ,[desc_mayoreo]
           ,[tipo]
           ,[id_unidad_compra]
           ,[id_unidad_venta]
           ,[relacion_compra]
           ,[relacion_venta]
           ,[es_inventariable]
           ,[id_iva_compra]
           ,[id_iva_venta]
           ,[id_ieps_compra]
           ,[id_ieps_venta]
           ,[fecha_alta]
		   ,[fecha_ultima_modificacion]
           ,[activo]
           ,[codigo_barras2]
		   ,[costo_ultimo]
           ,[costo_promedio]
		   ,[id_articulo_adicionales])

     VALUES
           (@clave,
           @codigo_barras1,
           @clave_sat, 
           @id_agrupador_articulo, 
           @id_linea_negocio, 
           @id_subcategoria, 
           @id_marca, 
           @id_submarca, 
           @desc_super, 
           @desc_mayoreo, 
           @tipo, 
           @id_unidad_compra, 
           @id_unidad_venta, 
           @relacion_compra, 
           @relacion_venta, 
           @es_inventariable, 
           @id_iva_compra, 
           @id_iva_venta, 
           @id_ieps_compra, 
           @id_ieps_venta,
           GETDATE(), 
		   GETDATE(),
           1, 
           @codigo_barras2,
		   @costo_ultimo,
		   0,
		   1)
	
	SELECT * FROM articulo WHERE clave = @clave
END
GO


