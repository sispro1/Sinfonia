-- =============================================
-- Author:		Marco Gonzalez
-- Create date: 2018-07-14
-- Description:	Crea ArticuloPorMovimiento
-- =============================================
GO

/****** Object:  UserDefinedTableType [dbo].[ArticuloPorMovimiento]    Script Date: 14/07/2018 12:47:22 ******/
CREATE TYPE [dbo].[ArticuloPorMovimiento] AS TABLE(
	[id_movimiento_almacen] [int] NULL,
	[id_articulo] [int] NULL
)
GO


