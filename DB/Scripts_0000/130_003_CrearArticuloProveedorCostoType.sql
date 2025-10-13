GO
-- =============================================
-- Author:		Marco Gonzalez
-- Modification date: 2018-09-03
-- Description:	Crear ArticuloProveedorCostoType
-- =============================================
CREATE TYPE [dbo].[ArticuloProveedorCostoType] AS TABLE(
	[id_articulo] [int] NULL,
	[id_proveedor] [int] NULL,
	[costo] [decimal](18,2) NULL
)
GO


