

/****** Object:  StoredProcedure [dbo].[spConsultaArticuloProveedorPorArticuloDataTable]    Script Date: 29/05/2018 11:35:43 a. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[spConsultaArticuloProveedorPorArticuloDataTable]
	@idArticulo as int
AS
BEGIN
	SELECT ap.id_articulo_proveedor as 'Id Articulo Proveedor',ap.prioridad as 'Prioridad',p.clave as 'Clave',p.nombre as 'Nombre',ap.costo as 'Costo' FROM articulo_proveedor ap INNER JOIN proveedor p ON p.id_proveedor = ap.id_proveedor WHERE ap.id_articulo = @idArticulo
END
GO


